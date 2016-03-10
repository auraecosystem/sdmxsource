// -----------------------------------------------------------------------
// <copyright file="EdiTimeFormat.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Util.Date
{
    /// <summary>
    ///     The GESMES (EDI) period code.
    /// </summary>
    public enum EdiTimeFormat
    {
        /// <summary>
        ///     None (default)
        /// </summary>
        None = 0, 

        /// <summary>
        ///     Monthly CCYYMM
        /// </summary>
        Month = 610, 

        /// <summary>
        ///     Annual CCYY
        /// </summary>
        Year = 602, 

        /// <summary>
        ///     Quarterly CCYYQ
        /// </summary>
        QuarterOfYear = 608, 

        /// <summary>
        ///     Biannual CCYYB
        /// </summary>
        HalfOfYear = 604, 

        /// <summary>
        ///     Daily YYMMDD
        /// </summary>
        DailyTwoDigYear = 101, 

        /// <summary>
        ///     Daily CCYYMMDD
        /// </summary>
        DailyFourDigYear = 102, 

        /// <summary>
        ///     Weekly CCYYW
        /// </summary>
        Week = 616, 

        /// <summary>
        ///     Up to minute detail YYDDHHMM
        /// </summary>
        MinuteTwoDigYear = 201, 

        /// <summary>
        ///     Up to minute detail CCYYMMDDHHMM (used in DTM+242 tag)
        /// </summary>
        MinuteFourDigYear = 203, 

        /// <summary>
        ///     Monthly CCYYMM
        /// </summary>
        RangeMonthly = 710, 

        /// <summary>
        ///     Annual CCYY
        /// </summary>
        RangeYear = 702, 

        /// <summary>
        ///     Quarterly CCYYQ
        /// </summary>
        RangeQuarterOfYear = 708, 

        /// <summary>
        ///     Biannual CCYYB
        /// </summary>
        RangeHalfOfYear = 704, 

        /// <summary>
        ///     Daily CCYYMMDD
        /// </summary>
        RangeDaily = 711, 

        /// <summary>
        ///     Weekly CCYYW
        /// </summary>
        RangeWeekly = 716
    }
}