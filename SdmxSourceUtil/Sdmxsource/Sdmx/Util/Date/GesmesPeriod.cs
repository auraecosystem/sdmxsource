// --------------------------------------------------------------------------------------------------------------------
// <copyright file="GesmesPeriod.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   This class contains information related to a GESMES/TS periodicity
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Util.Date
{
    /// <summary>
    /// This class contains information related to a GESMES/TS periodicity
    /// </summary>
    public class GesmesPeriod
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the single period time format code
        /// </summary>
        public GesmesPeriodCode DateFormat { get; set; }

        /// <summary>
        /// Gets or sets the period number format
        /// </summary>
        public string PeriodFormat { get; set; }

        /// <summary>
        /// Gets or sets the maximum value of a period
        /// </summary>
        public int PeriodMax { get; set; }

        /// <summary>
        /// Gets or sets the extra modifiers that should be XOR'ed with <see cref="DateFormat" /> for the <see
        ///  cref="RangeTimeFormat" />
        /// </summary>
        public GesmesPeriodCode RangeFormat { get; set; }

        /// <summary>
        /// Gets the range period time format code
        /// </summary>
        public int RangeTimeFormat
        {
            get
            {
                return (int)this.RangeFormat;
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Gets the difference between <paramref name="first"/> and <paramref name="second"/>
        /// </summary>
        /// <param name="first">
        /// The first value 
        /// </param>
        /// <param name="second">
        /// The second value 
        /// </param>
        /// <returns>
        /// the difference between <paramref name="first"/> and <paramref name="second"/> 
        /// </returns>
        public int Diff(int first, int second)
        {
            if (string.IsNullOrEmpty(this.PeriodFormat))
            {
                return first - second;
            }

            int firstYear;
            int firstPeriod;
            int secondYear;
            int secondPeriod;
            if (first > 99999)
            {
                firstYear = first / 100;
                firstPeriod = first % 100;
            }
            else
            {
                firstYear = first / 10;
                firstPeriod = first % 10;
            }

            if (second > 99999)
            {
                secondYear = second / 100;
                secondPeriod = second % 100;
            }
            else
            {
                secondYear = second / 10;
                secondPeriod = second % 10;
            }

            return ((firstYear - secondYear) * this.PeriodMax) + (firstPeriod - secondPeriod);
        }

        #endregion
    }
}