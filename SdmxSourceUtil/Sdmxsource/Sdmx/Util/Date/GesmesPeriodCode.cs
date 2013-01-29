// --------------------------------------------------------------------------------------------------------------------
// <copyright file="GesmesPeriodCode.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The gesmes period code.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Util.Date
{
    /// <summary>
    /// The gesmes period code.
    /// </summary>
    public enum GesmesPeriodCode
    {
        /// <summary>
        /// None (default)
        /// </summary>
        None = 0, 

        /// <summary>
        /// Time period range modifier. XOR this with the period code
        /// </summary>
        RangeModifier = 0xA4, 

        /// <summary>
        /// Annual modifier for period range. XOR this with <see cref="RangeModifier" /> and <see cref="Annual" /> to get the Annual time period range
        /// </summary>
        AnnualModifier = 0x40, 

        /// <summary>
        /// Daily modifier for period range. XOR this with <see cref="RangeModifier" /> and <see cref="Daily" /> to get the Daily time period range
        /// </summary>
        DailyModifier = 0x205, 

        /// <summary>
        /// Monthly CCYYMM
        /// </summary>
        Monthly = 610, 

        /// <summary>
        /// Annual CCYY
        /// </summary>
        Annual = 602, 

        /// <summary>
        /// Quarterly CCYYQ
        /// </summary>
        Quarterly = 608, 

        /// <summary>
        /// Biannual CCYYB
        /// </summary>
        Semester = 604, 

        /// <summary>
        /// Daily CCYYMMDD
        /// </summary>
        Daily = 102, 

        /// <summary>
        /// Weekly CCYYW
        /// </summary>
        Weekly = 616, 

        /// <summary>
        /// Up to minute detail CCYYMMDDHHMM (used in DTM+242 tag)
        /// </summary>
        Hourly = 203, 

        /// <summary>
        /// Monthly CCYYMM
        /// </summary>
        RangeMonthly = 710, 

        /// <summary>
        /// Annual CCYY
        /// </summary>
        RangeAnnual = 702, 

        /// <summary>
        /// Quarterly CCYYQ
        /// </summary>
        RangeQuarterly = 708, 

        /// <summary>
        /// Biannual CCYYB
        /// </summary>
        RangeSemester = 704, 

        /// <summary>
        /// Daily CCYYMMDD
        /// </summary>
        RangeDaily = 711, 

        /// <summary>
        /// Weekly CCYYW
        /// </summary>
        RangeWeekly = 716
    }
}