using System.Collections.Generic;
using System.Text;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data
{
    /// <summary>
    /// Class for defining Sdmx CSV options with delimiter
    /// </summary>
    public class SdmxCsvOptionsWithDelimiter : SdmxCsvOptions
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SdmxCsvOptions" /> class.
        /// </summary>
        /// <param name="encoding"></param>
        /// <param name="requestedComponentIds"></param>
        /// <param name="useCultureSpecificColumnAndDecimalSeparators"></param>
        /// <param name="isOldTestClientFormat"></param>
        /// <param name="includeHistory"></param>
        /// <param name="delimiter"></param>
        public SdmxCsvOptionsWithDelimiter(Encoding encoding = null, List<string> requestedComponentIds = null, bool useCultureSpecificColumnAndDecimalSeparators = false, bool isOldTestClientFormat = false, bool includeHistory = false,string delimiter = null) : base(encoding, requestedComponentIds, useCultureSpecificColumnAndDecimalSeparators, isOldTestClientFormat, includeHistory)
        {
            Delimiter = delimiter;
        }
    }
}
