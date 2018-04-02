using System;
using Org.Sdmxsource.Sdmx.Api.Constants;

namespace Org.Sdmxsource.Sdmx.Util.Date
{
    public class TimeRangePeriodicity : IPeriodicity
    {
        public string Format => throw new NotImplementedException();

        public GesmesPeriod Gesmes => throw new NotImplementedException();

        public byte MonthsPerPeriod => throw new NotImplementedException();

        public short PeriodCount => throw new NotImplementedException();

        public char PeriodPrefix => throw new NotImplementedException();

        public TimeFormat TimeFormat => TimeFormat.TimeRange;

        public DateTime AddPeriod(DateTime dateTime)
        {
            throw new NotImplementedException();
        }

        public bool IsValidPeriod(string sdmxPeriod)
        {
          if (sdmxPeriod.Contains("/")) 
            {
                // Time Range
                var durationSeparator = sdmxPeriod.IndexOf('/');
                var durationStart = sdmxPeriod.IndexOf('P');
                if (sdmxPeriod[0] == 'P')
                {
                    // duration/<end date(time)?>
                     
                }
                else if (sdmxPeriod[durationSeparator + 1] == 'P')
                {
                   // <start date>/<duration>
                }
                else 
                {
                    // start/end
                }

            }

            return false;
        }

        public DateTime ToDateTime(string sdmxPeriod, bool start)
        {
            throw new NotImplementedException();
        }

        public DateTimeOffset ToDateTimeOffSet(string sdmxPeriod, bool start)
        {
            throw new NotImplementedException();
        }

        public string ToString(DateTime time)
        {
            throw new NotImplementedException();
        }

        public string ToString(DateTimeOffset time)
        {
            throw new NotImplementedException();
        }
    }
}