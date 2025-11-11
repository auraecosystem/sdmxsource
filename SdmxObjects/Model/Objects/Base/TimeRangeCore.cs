// -----------------------------------------------------------------------
// <copyright file="TimeRangeCore.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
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
using System.Text;
using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Util;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base
{
    /// <summary>
    ///     The time range core.
    /// </summary>
    [Serializable]
    public class TimeRangeCore : SdmxStructureCore, ITimeRange
    {
        /// <summary>
        ///     The _end date.
        /// </summary>
        private readonly ISdmxDate _endDate;

        /// <summary>
        ///     The _is end inclusive.
        /// </summary>
        private readonly bool _isEndInclusive;

        /// <summary>
        ///     The _is range.
        /// </summary>
        private readonly bool _isRange;

        /// <summary>
        ///     The _is start inclusive.
        /// </summary>
        private readonly bool _isStartInclusive;

        /// <summary>
        ///     The _start date.
        /// </summary>
        private readonly ISdmxDate _startDate;

        /// <summary>
        ///     Initializes a new instance of the <see cref="TimeRangeCore" /> class.
        /// </summary>
        /// <param name="mutable">
        ///     The mutable.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="mutable"/> is <see langword="null" />.</exception>
        public TimeRangeCore(ITimeRangeMutableObject mutable, ISdmxStructure parent)
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.TimeRange), parent)
        {
            if (mutable == null)
            {
                throw new ArgumentNullException("mutable");
            }

            if (mutable.StartDate != null)
            {
                _startDate = mutable.StartDate;
            }

            if (mutable.EndDate != null)
            {
                _endDate = mutable.EndDate;
            }

            _isRange = mutable.IsRange;
            _isStartInclusive = mutable.IsStartInclusive;
            _isEndInclusive = mutable.IsEndInclusive;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="TimeRangeCore" /> class.
        /// </summary>
        /// <param name="type">
        ///     The type.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="type"/> is <see langword="null" />.</exception>
        public TimeRangeCore(TimeRangeValueType type, ISdmxStructure parent)
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.TimeRange), parent)
        {
            if (type == null)
            {
                throw new ArgumentNullException("type");
            }

            if (type.AfterPeriod != null)
            {
                _isRange = false;

                // FUNC 2.1 ObservationalTimePeriodType - does this work?
                _startDate = new SdmxDateCore(type.AfterPeriod.TypedValue.ToString());
                _isStartInclusive = type.AfterPeriod.isInclusive;
            }

            if (type.BeforePeriod != null)
            {
                _isRange = false;
                _endDate = new SdmxDateCore(type.BeforePeriod.TypedValue.ToString());
                _isEndInclusive = type.BeforePeriod.isInclusive;
            }

            if (type.StartPeriod != null)
            {
                _isRange = true;
                _startDate = new SdmxDateCore(type.StartPeriod.TypedValue.ToString());
                _isStartInclusive = type.StartPeriod.isInclusive;
            }

            if (type.EndPeriod != null)
            {
                _isRange = true;
                _endDate = new SdmxDateCore(type.EndPeriod.TypedValue.ToString());
                _isEndInclusive = type.EndPeriod.isInclusive;
            }

            Validate();
        }

        /// <summary>
        ///     Gets the end date.
        /// </summary>
        public virtual ISdmxDate EndDate
        {
            get
            {
                return _endDate;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether end inclusive.
        /// </summary>
        public virtual bool EndInclusive
        {
            get
            {
                return _isEndInclusive;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP EQUALS                             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Gets a value indicating whether range.
        /// </summary>
        public virtual bool Range
        {
            get
            {
                return _isRange;
            }
        }

        /// <summary>
        ///     Gets the start date.
        /// </summary>
        public virtual ISdmxDate StartDate
        {
            get
            {
                return _startDate;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether start inclusive.
        /// </summary>
        public virtual bool StartInclusive
        {
            get
            {
                return _isStartInclusive;
            }
        }

        /// <summary>
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="includeFinalProperties">The include final properties flag.</param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties)
        {
            if (sdmxObject == null)
            {
                return false;
            }

            if (sdmxObject.StructureType == StructureType)
            {
                var that = (ITimeRange)sdmxObject;
                if (!ObjectUtil.Equivalent(_startDate, that.StartDate))
                {
                    return false;
                }

                if (!ObjectUtil.Equivalent(_endDate, that.EndDate))
                {
                    return false;
                }

                if (_isRange != that.Range)
                {
                    return false;
                }

                if (_isStartInclusive != that.StartInclusive)
                {
                    return false;
                }

                if (_isEndInclusive != that.EndInclusive)
                {
                    return false;
                }

                return true;
            }

            return false;
        }

        /// <summary>
        ///     The validate.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        private void Validate()
        {
            if (_startDate == null && _endDate == null)
            {
                throw new SdmxSemmanticException("Time period must define at least one date");
            }

            if (_isRange)
            {
                if (_startDate == null || _endDate == null)
                {
                    throw new SdmxSemmanticException("Time period with a range requires both a start and end period");
                }

                if (_startDate.IsLater(_endDate))
                {
                    throw new SdmxSemmanticException("Time range can not specify start period after end period");
                }
            }
            else
            {
                if (_startDate != null && _endDate != null)
                {
                    throw new SdmxSemmanticException("Time period can not define both a before period and after period");
                }
            }
        }

        /// <inheritdoc/>
        public override string ToString()
        {
            StringBuilder result = new StringBuilder();
            if (StartInclusive)
            {
                result.Append("[");
                result.Append(_startDate?.DateInSdmxFormat ?? "-inf");
                result.Append("]");
            }
            else
            {
                result.Append("(");
                result.Append(_startDate?.DateInSdmxFormat ?? "-inf");
                result.Append(")");
            }

            if (EndInclusive)
            {
                result.Append("[");
                result.Append(_endDate?.DateInSdmxFormat ?? "+inf");
                result.Append("]");
            }
            else
            {
                result.Append("(");
                result.Append(_endDate?.DateInSdmxFormat ?? "+inf");
                result.Append(")");
            }

            return result.ToString();
        }


        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATE                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM MUTABLE OBJECT                 //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
    }
}