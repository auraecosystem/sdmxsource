// -----------------------------------------------------------------------
// <copyright file="ConstraintUtils.cs" company="EUROSTAT">
//   Date Created : 2024-4-8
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
using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
using Org.Sdmxsource.Sdmx.Api.Model.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
using Org.Sdmxsource.Sdmx.Api.Model.Query;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
using Org.Sdmxsource.Util.Extensions;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Util
{
    /// <summary>
    /// A set of utilities for data constraints. 
    /// Filter values of a content constraint cube region
    /// Get the estimate of observations
    /// </summary>
    public static class ConstraintUtils
    {



        public static int GetEstimation(IBaseDataQuery dataQuery, IList<IContentConstraintObject> constrainableObjects, bool onlyDimensions = true)
        {
            // get criteria specified in the query except TIME
            Dictionary<string, ISet<string>> queryCriteria = ExtractCriteria(dataQuery);

            // get constraints per component
            Dictionary<string, ISet<string>> constraintCriteria = new Dictionary<string, ISet<string>>(StringComparer.Ordinal);
            ExtractValuesFromContraint(constrainableObjects, constraintCriteria, s => GetKeyValues(s));
            if (!onlyDimensions)
            {
                ExtractValuesFromContraint(constrainableObjects, constraintCriteria, s => GetComponentValues(s));
            }

            List<IComponent> components = dataQuery.DataStructure.GetDimensions(SdmxStructureEnumType.Dimension, SdmxStructureEnumType.MeasureDimension).Cast<IComponent>().ToList();
            if (!onlyDimensions)
            {
                components.AddRange(dataQuery.DataStructure.Attributes);
            }

            int estimate = MergeToConstraintCriteriaAndEstimate(components, queryCriteria, constraintCriteria);

            if (estimate <= 0)
            {
                return estimate;
            }

            if (dataQuery.DataStructure.TimeDimension != null)
            {
                // get frequency dimension (This is needed to calculate the periods)
                if (!dataQuery.DataStructure.HasFrequencyDimension() 
                    || !constraintCriteria.TryGetValue(dataQuery.DataStructure.FrequencyDimension.Id, out ISet<string> freqCriteria))
                {
                    return -1;
                }

                // extract time range from data query and constraints
                var queryTimeRange = ExtractTimeRange(dataQuery);
                var constraintTimeRange = ExtractTimeRange(constrainableObjects);

                var timeEstimate = 0;
                foreach (var freqCode in freqCriteria)
                {
                    var timeFormat = TimeFormat.GetTimeFormatFromCodeId(freqCode);
                    // merge query time range and constraint time range
                    timeEstimate += TimeRangeUtil.Estimate(queryTimeRange, constraintTimeRange, timeFormat);
                }
                estimate *= timeEstimate;
            }

            return estimate;
        }

        private static int MergeToConstraintCriteriaAndEstimate(List<IComponent> components,  Dictionary<string, ISet<string>> queryCriteria, Dictionary<string, ISet<string>> constraintCriteria )
        {
           int estimate = 1;

            foreach (var component in components)
            {
                if (!queryCriteria.TryGetValue(component.Id, out ISet<string> queryValues))
                {
                    queryValues = new HashSet<string>();
                }
                if (!constraintCriteria.TryGetValue(component.Id, out ISet<string> constraintValues))
                {
                    constraintValues = new HashSet<string>();
                }

                if (queryValues.Count > 0)
                {
                    if (constraintValues.Count > 0)
                    {
                        constraintValues.IntersectWith(queryValues);
                        if (constraintValues.Count == 0)
                        {
                            // there is no overlap between query criteria and constraint criteria
                            return 0;
                        }
                    }
                    else
                    {
                        constraintValues.UnionWith(queryValues);
                    }

                }
                else if (constraintValues.Count == 0 && component.StructureType.EnumType == SdmxStructureEnumType.Dimension)
                {
                    // we cannot estimate if there is no query criteria and no constraint on a dimension
                    return -1;
                }

                estimate *= constraintValues.Count;
            }

            return estimate;
        }

        private static IList<ITimeRange> ExtractTimeRange(IList<IContentConstraintObject> constrainableObjects)
        {
            return constrainableObjects
                .SelectMany(cc => cc.IncludedCubeRegion.KeyValues)
                .Where(k => IsTimeDimension(k.Id))
                .Select(k => k.TimeRange)
                .ToArray();
        }

        private static IList<ITimeRange> ExtractTimeRange(IBaseDataQuery dataQuery)
        {
            if (!dataQuery.HasSelections())
            {
                return new ITimeRange[0];
            }

            if (dataQuery is IDataQueryV2 queryV2)
            {
                return ExtractTimeRangev2(queryV2);
            }

            if (dataQuery is IDataQuery queryV1)
            {
                return ExtractTimeRangev1(queryV1);
            }
            if (dataQuery is IComplexDataQuery querySoap21)
            {
                return ExtractTimeRangeSoapV21(querySoap21);
            }

            return new ITimeRange[0];
        }

        private static IList<ITimeRange> ExtractTimeRangeSoapV21(IComplexDataQuery querySoap21)
        {
            return querySoap21
                .SelectionGroups
                .Where(s => s.DateTo != null || s.DateFrom != null)
                .Where(s => s.DateFromOperator == null || s.DateFromOperator.EnumType.IsOneOf(OrderedOperatorEnumType.Equal, OrderedOperatorEnumType.GreaterThanOrEqual, OrderedOperatorEnumType.GreaterThan))
                .Where(s => s.DateToOperator == null || s.DateToOperator.EnumType.IsOneOf(OrderedOperatorEnumType.Equal, OrderedOperatorEnumType.LessThanOrEqual, OrderedOperatorEnumType.LessThan))
                .Select(s => BuildTimeRange(s))
                .Select(s => s.CreateImmutableInstance(null))
                .ToArray();
        }

        private static TimeRangeMutableCore BuildTimeRange(IComplexDataQuerySelectionGroup s)
        {
            var mutable = new TimeRangeMutableCore
            {
                StartDate = s.DateFrom,
                EndDate = s.DateFromOperator.EnumType != OrderedOperatorEnumType.Equal ? s.DateTo : s.DateFrom,
                IsStartInclusive = s.DateFromOperator.EnumType.IsOneOf(OrderedOperatorEnumType.Equal, OrderedOperatorEnumType.GreaterThanOrEqual),
                IsEndInclusive = s.DateToOperator.EnumType == OrderedOperatorEnumType.LessThanOrEqual,
            };


            mutable.IsRange = mutable.EndDate != null && mutable.StartDate != null;
            return mutable;
        }

        private static IList<ITimeRange> ExtractTimeRangev1(IDataQuery queryV1)
        {
            return queryV1
                .SelectionGroups
                .Where(s => s.DateTo != null || s.DateFrom != null)
                .Select(s => new TimeRangeMutableCore { StartDate = s.DateFrom, EndDate = s.DateTo, IsStartInclusive = true, IsEndInclusive = true, IsRange = s.DateFrom != null && s.DateTo != null } )
                .Select(s => s.CreateImmutableInstance(null))
                .ToArray();
        }

        private static IList<ITimeRange> ExtractTimeRangev2(IDataQueryV2 queryV2)
        {
            ComponentFilter componentFilter = queryV2.ComponentFilters.FirstOrDefault(c => c.IsTimeRange);
            if (componentFilter == null)
            {
                return new ITimeRange[0];
            }

            return componentFilter.GetTimeRange();
        }

        private static void ExtractValuesFromContraint(IList<IContentConstraintObject> constrainableObjects, Dictionary<string, ISet<string>> constraintCriteria, Func<IContentConstraintObject, IList<IKeyValues>> dimensionConstraintSelector)
        {
            foreach (var kv in constrainableObjects.SelectMany(dimensionConstraintSelector))
            {
                if (!constraintCriteria.TryGetValue(kv.Id, out ISet<string> values))
                {
                    values = new HashSet<string>(StringComparer.Ordinal);
                    constraintCriteria.Add(kv.Id, values);
                }

                // avoid wildcards 
                values.UnionWith(kv.Values.Where(v => !v.EndsWith("%")));
            }
        }

        private static IList<IKeyValues> GetKeyValues(IContentConstraintObject s)
        {
            return s.IncludedCubeRegion.KeyValues.Where(k => !IsTimeDimension(k.Id)).ToArray();
        }
        private static IList<IKeyValues> GetComponentValues(IContentConstraintObject s)
        {
            return s.IncludedCubeRegion.AttributeValues;
        }

        private static Dictionary<string, ISet<string>> ExtractCriteria(IBaseDataQuery dataQuery)
        {
            if (!dataQuery.HasSelections())
            {
                return new Dictionary<string, ISet<string>>();
            }
            if (dataQuery is IDataQueryV2 queryV2)
            {
                return ExtractCriteriaV2(queryV2);
            }

            if (dataQuery is IDataQuery queryV1)
            {
                return queryV1.SelectionGroups.SelectMany(g => g.Selections).ToDictionary(k => k.ComponentId, v => v.HasMultipleValues ? v.Values : new HashSet<string> ( new[] { v.Value }), StringComparer.Ordinal);
            }
            if (dataQuery is IComplexDataQuery querySoap21)
            {
                return ExtractCriteriaSoapV21(querySoap21);
            }
            return new Dictionary<string, ISet<string>>();
        }

        private static Dictionary<string, ISet<string>> ExtractCriteriaSoapV21(IComplexDataQuery querySoap21)
        {
            Dictionary<string, ISet<string>> criteria = new Dictionary<string, ISet<string>>(StringComparer.Ordinal);
            foreach (var selection in querySoap21.SelectionGroups.SelectMany(g => g.Selections))
            {
                if (selection.HasMultipleValues())
                {
                    var equalCriteria = ExtractComplexMultipleValues(selection).ToArray();
                    if (equalCriteria.Length > 0)
                    {
                        criteria.Add(selection.ComponentId, new HashSet<string>(equalCriteria));
                    }
                }
                else if (selection.Value.OrderedOperator == null || selection.Value.OrderedOperator.EnumType == OrderedOperatorEnumType.Equal)
                {
                    criteria.Add(selection.ComponentId, new HashSet<string>() { selection.Value.Value });
                }
            }

            return criteria;
        }

        private static IEnumerable<string> ExtractComplexMultipleValues(IComplexDataQuerySelection v)
        {
            return v.Values.Where(c => IsEqual(c)).Select(c => c.Value);
        }

        private static bool IsEqual(IComplexComponentValue c)
        {
            return c.OrderedOperator == null || c.OrderedOperator.EnumType == OrderedOperatorEnumType.Equal;
        }

        private static Dictionary<string, ISet<string>> ExtractCriteriaV2(IDataQueryV2 queryV2)
        {
            var dimensionCritera = queryV2
                .SelectionGroups
                .SelectMany(g => g.Selections)
                .ToDictionary(k => k.ComponentId, 
                    v => v.HasMultipleValues ? v.Values : new HashSet<string>() { v.Value }, StringComparer.Ordinal);
            if (queryV2.ComponentFilters != null)
            {
                foreach (var filter in EqualsCriteria(queryV2))
                {
                    ISet<string> criteria;
                    if (dimensionCritera.TryGetValue(filter.ComponentName, out ISet<string> values))
                    {
                        criteria = values;
                    }
                    else
                    {
                        criteria = new HashSet<string>();
                        dimensionCritera.Add(filter.ComponentName, criteria);
                    }

                    if (filter.HasArrayValues)
                    {
                        criteria.UnionWith(filter.ArrayValues.SelectMany(s => s));

                    }
                    else
                    {
                        criteria.UnionWith(filter.Values);
                    }
                }
            }

            return dimensionCritera;
        }

        private static IEnumerable<ComponentFilter> EqualsCriteria(IDataQueryV2 queryV2)
        {
            return queryV2.ComponentFilters.Where(c => !IsTimeDimension(c.ComponentName) // time dimension is a special case
                    && (c.OperatorType == null || c.OperatorType.EnumType == RESTQueryOperatorEnumType.Equals));
        }

        private static bool IsTimeDimension(string c)
        {
            return DimensionObject.TimeDimensionFixedId.Equals(c);
        }
    }
}
