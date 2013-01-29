// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PeriodicityFactory.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The periodicity factory.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Util.Date
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    /// <summary>
    /// The periodicity factory.
    /// </summary>
    public static class PeriodicityFactory
    {
        #region Public Methods and Operators

        /// <summary>
        /// The create.
        /// </summary>
        /// <param name="timeFormat">
        /// The time format.
        /// </param>
        /// <returns>
        /// The <see cref="IPeriodicity"/>.
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException">Throws ArgumentOutOfRangeException
        /// </exception>
        public static IPeriodicity Create(TimeFormatEnumType timeFormat)
        {
            switch (timeFormat)
            {
                case TimeFormatEnumType.Year:
                    return Annual.Instance;
                case TimeFormatEnumType.HalfOfYear:
                    return Semester.Instance;
                case TimeFormatEnumType.ThirdOfYear:
                    return TriAnnual.Instance;
                case TimeFormatEnumType.QuarterOfYear:
                    return Quarterly.Instance;
                case TimeFormatEnumType.Month:
                    return Monthly.Instance;
                case TimeFormatEnumType.Week:
                    return Weekly.Instance;
                case TimeFormatEnumType.Date:
                    return Daily.Instance;
                case TimeFormatEnumType.DateTime:
                case TimeFormatEnumType.Hour:
                    return Hourly.Instance;
                default:
                    throw new ArgumentOutOfRangeException("timeFormat");
            }
        }

        #endregion
    }
}