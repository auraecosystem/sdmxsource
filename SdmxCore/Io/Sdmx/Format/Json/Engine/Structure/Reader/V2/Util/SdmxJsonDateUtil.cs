using Org.Sdmxsource.Sdmx.Util.Date;
using SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2;
using System;

namespace SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2.Util
{
    public class SdmxJsonDateUtil
    {
        //public static DateTime ReadDate(JsonReader jReader)
        //{
        //    // must avoid conversion of date to string
        //    // should be datetime with offset       
        //    return jReader.GetValueAsDate().GetValueOrDefault();
        //    //return DateUtil.FormatDate(dateString, true);
        //}
     
        public static DateTime ReadDate(JsonReader jReader)
        {
           
            DateTime? dateTime = jReader.GetValueAsDate();
            if (dateTime.HasValue)
            {
                return dateTime.Value;
            }

            // Get the raw string value from JSON
            string dateString = jReader.GetValueAsString();
            if (!string.IsNullOrEmpty(dateString))
            {
                try
                {
                    // Use DateTimeOffset.Parse with invariant culture to ensure consistent parsing
                    return DateTimeOffset.Parse(
                        dateString,
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.RoundtripKind).DateTime;
                }
                catch (FormatException)
                {
                    throw new FormatException($"Unable to parse date from: {dateString}");
                }
            }
            else
            {
                return default;
            }        
        }

    }
}