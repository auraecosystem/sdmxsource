namespace Org.Sdmxsource.Sdmx.Util.Date
{
    using System;

    using Api.Constants;

    /// <summary>
    /// SDMXGregorianPeriod
    /// </summary>
    public class SDMXGregorianPeriod
    {
        private readonly TimeFormat _frequency;
        private readonly DateTime _periodStart;

        /// <summary>
        /// SDMXGregorianPeriod
        /// </summary>
        /// <param name="periodStart"></param>
        /// <param name="frequency"></param>
        public SDMXGregorianPeriod(DateTime periodStart, TimeFormat frequency)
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
        public TimeFormat Frequency
        {
            get { return this._frequency; }
        }
    }
}