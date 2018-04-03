using System;
using Org.Sdmxsource.Sdmx.Api.Constants;

namespace Org.Sdmxsource.Sdmx.Util.Date
{
    using System.Globalization;
    using System.Xml;

    /// <summary>
    /// Periodicity for time range
    /// </summary>
    public class TimeRangePeriodicity : IPeriodicity
    {
        /// <summary>
        /// The minimum size of the start date
        /// </summary>
        private static readonly int _minStartSize = "yyyy-MM-dd".Length;

        /// <inheritdoc />
        public byte DigitStart
        {
            get
            {
                return 0;
            }

        }

        /// <inheritdoc />
        public string Format
        {
            get
            {
                return string.Empty;
            }
        }

        /// <inheritdoc />
        public GesmesPeriod Gesmes
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        /// <inheritdoc />
        public byte MonthsPerPeriod { get; set; }

        /// <inheritdoc />
        public short PeriodCount { get; set; }

        /// <summary>
        ///     Gets the period prefix if any
        /// </summary>
        public char PeriodPrefix
        {
            get
            {
                return FrequencyConstants.Null;
            }
        }

        /// <inheritdoc />
        public TimeFormat TimeFormat
        {
            get
            {
                return TimeFormat.TimeRange;
            }
        }

        /// <inheritdoc />
        public DateTime AddPeriod(DateTime dateTime)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc />
        public bool IsValidPeriod(string sdmxPeriod)
        {
            var durationSeparator = sdmxPeriod.IndexOf('/');
            if (durationSeparator >= _minStartSize)
            {
                // Time Range
                var durationStart = sdmxPeriod.IndexOf('P');
                if (durationStart == durationSeparator + 1)
                {
                    var isoStartDate = sdmxPeriod.Substring(0, durationSeparator);
                    string[] formats = new [] {"o", "s", "u", Hourly.SdmxDateTimeFormat, Hourly.SdmxDateTimeFormatOffset, Daily.SdmxDateTimeFormat, Daily.SdmxDateTimeFormatWithOffset };
                    DateTimeOffset ret;
                    if (!DateTimeOffset.TryParseExact(isoStartDate, formats, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out ret))
                    {
                        return false;
                    }

                    var isoDuration = sdmxPeriod.Substring(durationStart);
                    
                    return TimeDuration.Check(isoDuration);

                }

            }

            return false;
        }

        /// <inheritdoc />
        public DateTime ToDateTime(string sdmxPeriod, bool start)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc />
        public DateTimeOffset ToDateTimeOffSet(string sdmxPeriod, bool start)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc />
        public string ToString(DateTime time)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc />
        public string ToString(DateTimeOffset time)
        {
            throw new NotImplementedException();
        }
    }
}