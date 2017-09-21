namespace Org.Sdmxsource.Sdmx.Util.Date
{
    using System;

    /// <summary>
    /// SDMXGregorianPeriod
    /// </summary>
    public class SDMXGregorianPeriod
    {
        private readonly string _frequency;
        private readonly DateTime _periodStart;

        /// <summary>
        /// SDMXGregorianPeriod
        /// </summary>
        /// <param name="periodStart"></param>
        /// <param name="frequency"></param>
        public SDMXGregorianPeriod(DateTime periodStart, string frequency)
        {
            this._periodStart = periodStart;
            this._frequency = frequency;
        }

        /// <summary>
        /// PeriodStart
        /// </summary>
        public DateTime PeriodStart
        {
            get { return this._periodStart; }
        }

        /// <summary>
        /// Frequency
        /// </summary>
        public string Frequency
        {
            get { return this._frequency; }
        }
    }
}