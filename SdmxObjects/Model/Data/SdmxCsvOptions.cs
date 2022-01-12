using System.Collections.Generic;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data
{
    using System.Text;

    /// <summary>
    /// Class for defining Sdmx CSV options
    /// </summary>
    public class SdmxCsvOptions
    {
        /// <summary>
        /// Use labels in headers, in dimension & attribute columns
        /// </summary>
        public bool UseLabels { get; set; }

        /// <summary>
        /// Use normalized time
        /// </summary>
        public bool UseNormalizedTime { get; set; }

        /// <summary>
        /// Csv column delimiter
        /// </summary>
        public char Delimiter { get; private set; }

        /// <summary>
        /// Csv encoding
        /// </summary>
        public Encoding Encoding { get; private set; }

        /// <summary>
        /// Delimiter within a CSV column for multiple value fields.
        /// </summary>
        public char? MultipleValueDelimiter { get; set; }

        /// <summary>
        /// The SDMX ids of the components (attributes and measures) that should be included as columns in the csv.
        /// </summary>
        public List<string> RequestedComponentIds { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="delimiter"></param>
        /// <param name="encoding"></param>
        /// <param name="requestedComponentIds"></param>
        public SdmxCsvOptions(char delimiter = ',', Encoding encoding = null, List<string> requestedComponentIds = null)
        {
            this.Delimiter = delimiter;
            this.Encoding = encoding ?? Encoding.UTF8;
            this.RequestedComponentIds = requestedComponentIds ?? new List<string>();
        }

    }
}
