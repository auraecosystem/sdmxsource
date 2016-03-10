// -----------------------------------------------------------------------
// <copyright file="ITimeRange.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex
{
    using Org.Sdmxsource.Sdmx.Api.Model.Base;

    /// <summary>
    ///     TODO: Update summary.
    /// </summary>
    public interface ITimeRange
    {
        /**
         * Returns the End Date - if range is true, or the After date if range is false
         * @return
         */
        ISdmxDate EndDate { get; }

        /**
         * Returns true if the end date is included in the range
         * @return
         */

        /// <summary>
        /// </summary>
        bool IsEndInclusive { get; }

        /**
	 * If true then start date and end date both have a value, and the range is between the start and end dates.
	 * <p/>
	 * If false, then only the start date or end date will be populated, if the start date is populated then it this period refers
	 * to dates before the start date. If the end date is populated then it refers to dates after the end date.
	 * @return
	 */

        /// <summary>
        ///     If true then start date and end date both have a value, and the range is between the start and end dates.
        /// </summary>
        bool IsRange { get; }

        /**
         * Returns true if the start date is included in the range
         * @return
         */

        /// <summary>
        /// </summary>
        bool IsStartInclusive { get; }

        /**
         * Returns the Start Date - if range is true, or the Before date if range is false
         * @return
         */

        /// <summary>
        ///     Returns the Start Date - if range is true, or the Before date if range is false
        /// </summary>
        ISdmxDate StartDate { get; }
    }
}