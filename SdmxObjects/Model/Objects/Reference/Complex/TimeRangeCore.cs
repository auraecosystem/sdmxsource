// -----------------------------------------------------------------------
// <copyright file="TimeRangeCore.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference.Complex
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex;

    #endregion

    /// <summary>
    ///     The time range core.
    /// </summary>
    [Serializable]
    public class TimeRangeCore : ITimeRange
    {
        /// <summary>
        ///     The end date.
        /// </summary>
        private readonly ISdmxDate _endDate;

        /// <summary>
        ///     The end inclusive.
        /// </summary>
        private readonly bool _endInclusive = true;

        /// <summary>
        ///     The range.
        /// </summary>
        private readonly bool _range;

        /// <summary>
        ///     The start date.
        /// </summary>
        private readonly ISdmxDate _startDate;

        /// <summary>
        ///     The start inclusive.
        /// </summary>
        private readonly bool _startInclusive = true;

        /// <summary>
        ///     Initializes a new instance of the <see cref="TimeRangeCore" /> class.
        /// </summary>
        /// <param name="range">
        ///     The range.
        /// </param>
        /// <param name="startDate">
        ///     The start date.
        /// </param>
        /// <param name="endDate">
        ///     The end date.
        /// </param>
        /// <param name="startInclusive">
        ///     The start inclusive.
        /// </param>
        /// <param name="endInclusive">
        ///     The end inclusive.
        /// </param>
        public TimeRangeCore(bool range, ISdmxDate startDate, ISdmxDate endDate, bool startInclusive, bool endInclusive)
        {
            this._range = range;
            this._startDate = startDate;
            this._endDate = endDate;
            this._startInclusive = startInclusive;
            this._endInclusive = endInclusive;

            if (startDate == null && endDate == null)
            {
                throw new SdmxSemmanticException("When setting range, cannot have both start/end periods null.");
            }

            if (this._range)
            {
                if (startDate == null || endDate == null)
                {
                    throw new SdmxSemmanticException("When range is defined then both start/end periods should be set.");
                }
            }
            else
            {
                if (startDate != null && endDate != null)
                {
                    throw new SdmxSemmanticException(
                        "When it is not a range then not both start/end periods can be set.");
                }
            }
        }

        /// <summary>
        ///     Gets the end date.
        /// </summary>
        public virtual ISdmxDate EndDate
        {
            get
            {
                return this._endDate;
            }
        }

        /// <summary>
        /// Gets a value indicating whether this instance is end inclusive.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is end inclusive; otherwise, <c>false</c>.
        /// </value>
        public virtual bool IsEndInclusive
        {
            get
            {
                return this._endInclusive;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the start date is in range
        /// If true then start date and end date both have a value, and the range is between the start and end dates.
        /// If false, then only the start date or end date will be populated, if the start date is populated then it this period refers
        /// to dates before the start date. If the end date is populated then it refers to dates after the end date.
        /// </summary>
        public virtual bool IsRange
        {
            get
            {
                return this._range;
            }
        }

        /// <summary>
        /// Gets a value indicating whether this instance is start inclusive.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is start inclusive; otherwise, <c>false</c>.
        /// </value>
        public virtual bool IsStartInclusive
        {
            get
            {
                return this._startInclusive;
            }
        }

        /// <summary>
        /// Gets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        public virtual ISdmxDate StartDate
        {
            get
            {
                return this._startDate;
            }
        }
    }
}