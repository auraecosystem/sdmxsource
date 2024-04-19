// -----------------------------------------------------------------------
// <copyright file="TimeRangeUtil.cs" company="EUROSTAT">
//   Date Created : 2024-4-9
//   Copyright (c) 2024 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxObjects.
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Util.Date;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Util
{
    /// <summary>
    /// Contains utility methods to compare and merge lists of Time Ranges
    /// TODO for the future or Java port maybe <see cref="ISdmxPeriod"/> covers functionality of <see cref="ITimeRange"/> and this class.
    /// </summary>
    public static class TimeRangeUtil
    {

        /// <summary>
        /// Return an estimate of periods from the intersect of  <paramref name="constraintTimeRanges"/> and <paramref name="queryTimeRanges"/> for the given <paramref name="timeFormat"/>
        /// </summary>
        /// <param name="queryTimeRanges">The list of Time Ranges e.g. from a REST Query</param>
        /// <param name="constraintTimeRanges">THe other list of Time Ranges e.g. from a content constraint</param>
        /// <param name="timeFormat">The time format</param>
        /// <returns>The estimate or -1 if it cannot estimate</returns>
        public static int Estimate(IList<ITimeRange> queryTimeRanges, IList<ITimeRange> constraintTimeRanges, TimeFormat timeFormat)
        {
            var intersect = Intersect(queryTimeRanges, constraintTimeRanges);
            return Estimate(intersect, timeFormat);
        }


        /// <summary>
        /// Return an estimate of periods in <paramref name="timeRanges"/> for the given <paramref name="timeFormat"/>
        /// </summary>
        /// <param name="timeRanges">The list of time ranges. It assumes they are merged</param>
        /// <param name="timeFormat">The time format</param>
        /// <returns>The estimate or -1 if it cannot estimate</returns>
        public static int Estimate(IList<ITimeRange> timeRanges, TimeFormat timeFormat)
        {
            int estimate = 0;
            foreach(var timeRange in timeRanges)
            {
                if (timeRange.Range)
                {
                    DateTimeOffset fromDate = ExtractFromPeriod(timeRange);
                    // start period = 2004-02-04 means for Monthly is 2004-03 and for annual 2005.
                    fromDate = PeriodicityFactory.Create(timeFormat).EnsureBeginingOfPeriod(fromDate);

                    // TODO change to DateTimeOffset
                    DateTime endDate = timeRange.EndDate.PeriodEndDate;
                    if (!timeRange.EndInclusive)
                    {
                        IPeriodicity periodicity = PeriodicityFactory.Create(timeRange.EndDate.TimeFormatOfDate.EnumType);
                        // TODO HACK add remove period
                        var add = periodicity.AddPeriod(endDate);
                        endDate -= (add - endDate);
                    }

                    if (Fits(fromDate.UtcDateTime, endDate, timeFormat))
                    {
                        estimate += DateUtil.CreateTimeValues(fromDate.UtcDateTime, endDate, timeFormat).Count;
                    }
                }
                else
                {
                    // cannot estimate open ended start/end
                    return -1; 
                }
            }

            return estimate;
        }

        private static DateTimeOffset ExtractFromPeriod(ITimeRange timeRange)
        {
            if (!timeRange.StartInclusive)
            {
                IPeriodicity startPeriodicity = PeriodicityFactory.Create(timeRange.StartDate.TimeFormatOfDate.EnumType);
                return startPeriodicity.AddPeriod(timeRange.StartDate.DateWithOffset);
            }

            return timeRange.StartDate.DateWithOffset;
        }

        private static bool Fits(DateTime fromDate, DateTime endDate, TimeFormat format)
        {
            var periodicity = PeriodicityFactory.Create(format.EnumType);
            return periodicity.AddPeriod(fromDate) < endDate;

        }

        /// <summary>
        /// Merge to lists of time ranges performing an intersect when there is an overlap 
        /// or use the one the lists if the other is empty
        /// </summary>
        /// <param name="queryTimeRange">The first time range lists e.g. from a REST v2 query</param>
        /// <param name="constraintTimeRange">The second time range lists e.g. from DataConstraint</param>
        /// <returns>The intersect of the overlapping of the two lists, or the one set or an empty list</returns>
        public static IList<ITimeRange> Intersect(IList<ITimeRange> queryTimeRange, IList<ITimeRange> constraintTimeRange)
        {
            if (queryTimeRange.Count == 0)
            {
                // the user didn't provide start/end period date
                return MergeOverlaps(Sort(constraintTimeRange));
            }

            if (constraintTimeRange.Count == 0)
            {
                return Sort(queryTimeRange);
            }

            List<ITimeRange> result = new List<ITimeRange>();
         
            var querySorted = new Stack<ITimeRange>(MergeOverlaps(Sort(queryTimeRange)));
            var constraintSorted = new Stack<ITimeRange>(MergeOverlaps(Sort(constraintTimeRange)));
            // find first overlapping time range
            while(querySorted.Count > 0 && constraintSorted.Count > 0)
            {
                var query = querySorted.Pop();
                var constraint = constraintSorted.Pop();
                // TODO make sure there is no overlaping with each other
                if (IsAfter(query, constraint))
                {
                    // query=(2004, 2006) > constraint=( any, 2003)
                    querySorted.Push(query);
                }
                else if (IsAfter(constraint, query))
                {
                    // constraint=(2008, any) > query=( any, 2004)
                    constraintSorted.Push(constraint);
                }
                else if (UseEqualOperator(query) && IsIncluded(constraint, query.StartDate))
                {
                    // x is equals to specific period, query = 2015-02 and is in the constraint.start, end (2015-01, 2015-04)
                    result.Add(query);
                }
                else if (UseEqualOperator(constraint) && IsIncluded(query, constraint.StartDate))
                {
                    // x is equals to specific period, constraint = 2015-01 and is in the query.start, end (2015-01, 2015-04)
                    result.Add(constraint);
                }
                else
                {
                    TimeRangeMutableCore old = Intersect(query, constraint);

                    if (old?.EndDate != null || old?.StartDate != null)
                    {
                        // workaround a validation check in Time Range immutable
                        WorkaroundTimeRangeValidation(old);
                        result.Add(old.CreateImmutableInstance(null));
                    }
                }
            }

            return result;
        }

        private static TimeRangeMutableCore Intersect(ITimeRange query, ITimeRange constraint)
        {
            var old = new TimeRangeMutableCore(constraint);

            if (IncludesStartDate(constraint, query))
            {
                // query=(2004, any) in constraint=( 2003, 2005)
                old.StartDate = query.StartDate;
                old.IsStartInclusive = query.StartInclusive;
            }
            else if (IncludesStartDate(query, constraint))
            {
                // constraint=(2004, any) in query=( 2003, 2005)
                old.StartDate = constraint.StartDate;
                old.IsStartInclusive = constraint.StartInclusive;
            }
            if (IncludesEndDate(constraint, query))
            {
                // query=(any, 2004) in constraint=( 2003, 2005)
                old.EndDate = query.EndDate;
                old.IsEndInclusive = query.EndInclusive;
            }
            else if (IncludesEndDate(query, constraint))
            {
                // constraint=(any, 2004) in query=( 2003, 2005)
                old.EndDate = constraint.EndDate;
                old.IsEndInclusive = constraint.EndInclusive;
            }
            else
            {
                old = null;
            }

            return old;
        }

        private static void WorkaroundTimeRangeValidation(TimeRangeMutableCore old)
        {
            old.IsRange = old.EndDate != null && old.StartDate != null;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="sortedTimeRange"></param>
        /// <returns></returns>

        public static List<ITimeRange> MergeOverlaps(IList<ITimeRange> sortedTimeRange)
        {
            if (sortedTimeRange.Count < 2)
            {
                // we have one or zero Time Ranges , no need for merging
                return sortedTimeRange.ToList();
            }
            List<ITimeRange> result = sortedTimeRange.ToList();
            List<int> toDelete = new List<int>();
            for(int i = 1; i < result.Count; i++)
            {
                var before = result[i-1];
                var after = result[i];
                if (IsIncluded(after, before.StartDate))
                {
                    // after ( 2003, 2005) + before ( 2003,2004) = (2003, 2005)
                    // this should also cover cases where startdate == enddate
                    // if beofre end date is included in after, then we just use after and remove before
                    // if it is not included merge them
                    if (!IsIncluded(after, before.EndDate))
                    {
                        // after ( 2003, 2005) + before ( 2003,2006) = (2003, 2006)
                        TimeRangeMutableCore mutable = UpdateEndDate(after, before);
                        result[i] = mutable.CreateImmutableInstance(null);
                    }
                    // remove before
                    toDelete.Add(i-1);
                }
                else if (IsIncluded(after, before.EndDate))
                {
                    // after ( 2003, 2005) + before ( 2002,2004) = (2002, 2005)
                    TimeRangeMutableCore mutable = UpdateStartDate(after, before);
                    result[i] = mutable.CreateImmutableInstance(null);
                    // remove before
                    toDelete.Add(i - 1);
                }
                else if (IsIncluded(before, after.StartDate))
                {
                    if (!IsIncluded(before, after.EndDate))
                    {
                        // after ( 2003, 2005) + before ( 2002,2004) = (2002, 2005)
                        TimeRangeMutableCore mutable = UpdateEndDate(before, after);
                        result[i] = mutable.CreateImmutableInstance(null);
                    }
                    else
                    {
                        // after ( 2003, 2005) + before ( 2002,2006) = (2002, 2006)
                        result[i] = before;
                    }
                    // remove before
                    toDelete.Add(i-1);
                }
            }

            for(int i= toDelete.Count-1; i>=0; i--)
            {
                result.RemoveAt(toDelete[i]);
            }

            result.Reverse();
            return result;
        }

        private static TimeRangeMutableCore UpdateStartDate(ITimeRange source, ITimeRange targetStartDate)
        {
            var mutable = new TimeRangeMutableCore(source);
            mutable.StartDate = targetStartDate.StartDate;
            mutable.IsStartInclusive = targetStartDate.StartInclusive;
            WorkaroundTimeRangeValidation(mutable);
            return mutable;
        }

        private static TimeRangeMutableCore UpdateEndDate(ITimeRange source, ITimeRange targetEndDate)
        {
            var mutable = new TimeRangeMutableCore(source);
            mutable.EndDate = targetEndDate.EndDate;
            mutable.IsEndInclusive = targetEndDate.EndInclusive;
            WorkaroundTimeRangeValidation(mutable);
            return mutable;
        }

        /// <summary>
        /// Checks if left start date is after the right end date
        /// </summary>
        /// <param name="left">The left <see cref="ITimeRange"/> </param>
        /// <param name="right">The right <see cref="ITimeRange"/></param>
        /// <returns></returns>
        public static bool IsAfter(ITimeRange left, ITimeRange right)
        {
            return left.StartDate != null
                && right.EndDate != null
                && (left.StartDate.IsLater(right.EndDate)
                || ( IsEqual(left.StartDate, right.EndDate)  && !left.StartInclusive));
        }


        private static bool UseEqualOperator(ITimeRange range)
        {
            // Range must be set to true only when defining a closed range e.g. (2003,2004)
            // and false when we have either an open start or end e.g. before 2003 (null, 2003) or after 2003 (2003, null)
            // so it cannot be used for = 2003. To workaround this we set start = end with range = true
            return range.Range && range.StartDate.Equals(range.EndDate);
        }

        private static bool IsIncluded(ITimeRange range, ISdmxDate sdmxDate)
        {
            return sdmxDate != null && (
                (range.StartDate == null || (range.StartInclusive && IsEqual(sdmxDate, range.StartDate)) || sdmxDate.IsLater(range.StartDate))
                && (range.EndDate == null || (range.EndInclusive && IsEqual(sdmxDate, range.EndDate)) || range.EndDate.IsLater(sdmxDate)));
        }
        private static bool IncludesStartDate(ITimeRange range, ITimeRange startDate)
        {
            return startDate.StartDate != null && (
                (range.StartDate == null || (range.StartInclusive == startDate.StartInclusive && IsEqual(startDate.StartDate, range.StartDate)) || startDate.StartDate.IsLater(range.StartDate))
                && (range.EndDate == null || (range.EndInclusive && startDate.StartInclusive && IsEqual(startDate.StartDate, range.EndDate)) || range.EndDate.IsLater(startDate.StartDate)));
        }
        private static bool IncludesEndDate(ITimeRange range, ITimeRange endDate)
        {
            return endDate.EndDate != null && (
                (range.StartDate == null || (range.StartInclusive && endDate.EndInclusive && IsEqual(endDate.EndDate, range.StartDate)) || endDate.EndDate.IsLater(range.StartDate))
                && (range.EndDate == null || (range.EndInclusive == endDate.EndInclusive && IsEqual(endDate.EndDate, range.EndDate)) || range.EndDate.IsLater(endDate.EndDate)));
        }


        private static bool IsEqual(ISdmxDate left, ISdmxDate right)
        {
            if (left == null && right == null)
            {
                return true;
            }
            else if (left == null ||  right == null)
            {
                return false;
            }
            return (left.DateWithOffset.UtcTicks / 10000) == (right.DateWithOffset.UtcTicks / 10000);
        }

        /// <summary>
        /// Sort the give list of time ranges
        /// </summary>
        /// <param name="timeRanges">The list of time range</param>
        /// <returns>The sorted list</returns>
        public static List<ITimeRange> Sort(IList<ITimeRange> timeRanges)
        {
            var sorted = timeRanges.ToList();
            sorted.Sort(TimeRangeComparison);
            return sorted;
        }

        /// <summary>
        /// Compare the <paramref name="left"/> against the <paramref name="right"/>
        /// It implements the <see cref="Comparison{T}"/>
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns>-1 if <paramref name="left"/> start date is before <paramref name="right"/> start date, 0 if equal else 1 </returns>
        public static int TimeRangeComparison(ITimeRange left, ITimeRange right)
        {
            // assume we can't have null x or y
            if (left.StartDate == null && right.StartDate == null)
            {
                return CompareEndDate(left, right);
            }

            if (left.StartDate == null)
            {
                return -1;
            }

            if (right.StartDate == null)
            {
                return 1;
            }

            if (left.StartDate.IsLater(right.StartDate))
            {
                return 1;
            }

            if (left.StartDate.Equals(right.StartDate))
            {
                if (left.StartInclusive == right.StartInclusive)
                {
                    return CompareEndDate(left, right);
                }

                if (left.StartInclusive)
                {
                    return -1;
                }

                return 1;
            }

            return -1;
        }

        private static int CompareEndDate(ITimeRange x, ITimeRange y)
        {
            if (x.EndDate == null && y.EndDate == null)
            {
                return 0;
            }

            if (x.EndDate == null)
            {
                // null means it ends in infinity
                return 1;
            }

            if (y.EndDate == null)
            {
                return -1;
            }

            if (x.EndDate.IsLater(y.EndDate))
            {
                return 1;
            }
            if (x.EndDate.Equals(y.EndDate))
            {
                if (x.EndInclusive == y.EndInclusive)
                {
                    return 0;
                }

                if (x.EndInclusive)
                {
                    return -1;
                }

                return 1;
            }

            return -1;
        }


    }
}
