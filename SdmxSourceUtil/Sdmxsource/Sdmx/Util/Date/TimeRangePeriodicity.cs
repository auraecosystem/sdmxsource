using System;
using Org.Sdmxsource.Sdmx.Api.Constants;

namespace Org.Sdmxsource.Sdmx.Util.Date
{
    using System.Globalization;
    using System.Xml;
    using Org.Sdmxsource.Sdmx.Api.Exception;

    /// <summary>
    /// Periodicity for time range
    /// </summary>
    public class TimeRangePeriodicity : IPeriodicity
    {
        /// <summary>
        /// The minimum size of the start date
        /// </summary>
        private static readonly int _minStartSize = "yyyy-MM-dd".Length;

        private static readonly string[] _formats = {"o", "s", "u", Hourly.SdmxDateTimeFormat, Hourly.SdmxDateTimeFormatOffset, Hourly.SdmxDateTimeFormatZ, Daily.SdmxDateTimeFormat, Daily.SdmxDateTimeFormatWithOffset };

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
           return ToDateTimeOffsetDuration(sdmxPeriod) != null;
        }

        /// <inheritdoc />
        public DateTime ToDateTime(string sdmxPeriod, bool start)
        {
            return ToDateTimeOffSet(sdmxPeriod, start).DateTime;
        }

        /// <inheritdoc />
        public DateTimeOffset ToDateTimeOffSet(string sdmxPeriod, bool start)
        {
            var dateDuration = ToDateTimeOffsetDuration(sdmxPeriod);
            if (dateDuration != null)
            {
                return dateDuration.Date;
            }

            throw new SdmxSemmanticException(ExceptionCode.InvalidDateFormat, sdmxPeriod);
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

        /// <summary>
        /// Converts the specified period to a Date Time with duration.
        /// </summary>
        /// <param name="sdmxPeriod">The SDMX period.</param>
        /// <returns>The <see cref="DateTimeOffsetDuration" />.</returns>
        public DateTimeOffsetDuration ToDateTimeOffsetDuration(string sdmxPeriod)
        {
            var durationSeparator = sdmxPeriod.IndexOf('/');
            if (durationSeparator >= _minStartSize)
            {
                // Time Range
                var durationStart = sdmxPeriod.IndexOf('P');
                if (durationStart == durationSeparator + 1)
                {
                    var isoStartDate = sdmxPeriod.Substring(0, durationSeparator);
                    DateTimeOffset ret;
                    if (!DateTimeOffset.TryParseExact(isoStartDate, _formats, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out ret))
                    {
                        return null;
                    }

                    var isoDuration = sdmxPeriod.Substring(durationStart);

                    if (!TimeDuration.Check(isoDuration))
                    {
                        return null;
                    }

                    return new DateTimeOffsetDuration(ret, TimeDuration.Parse(isoDuration));
                }
            }

            return null;
        }

        /// <inheritdoc />
        public string ToString(DateTimeOffsetDuration dateDuration)
        {
            if (dateDuration == null)
            {
                throw new ArgumentNullException(nameof(dateDuration));
            }

            // There is no way to detect if there is time or not
            if (dateDuration.Date.Offset == TimeSpan.Zero && dateDuration.Date.TimeOfDay == TimeSpan.Zero)
            {
                return string.Format(CultureInfo.InvariantCulture, "{0:s}/{1}", dateDuration.Date, dateDuration.Duration);
            }

            return string.Format(CultureInfo.InvariantCulture, "{0:" + Hourly.SdmxDateTimeFormatOffset + "}/{1}", dateDuration.Date, dateDuration.Duration);
        }
    }
}