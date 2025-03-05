using System;
using System.Collections.Generic;
using System.Text;
using Org.Sdmxsource.Sdmx.Api.Constants;

namespace Org
{
    /// <summary>
    /// Header util
    /// </summary>
    public static class HeaderUtil
    {
        /// <summary>
        /// Determines the structure format from accept header when requesting data
        /// </summary>
        /// <param name="acceptHeader"></param>
        public static StructureOutputFormatEnumType StructureFormatFrom(string acceptHeader)
        {
            if (!string.IsNullOrEmpty(acceptHeader))
            {
                if (acceptHeader.Contains("data+xml;version=3.0.0") ||
                    acceptHeader.Contains("data+csv;version=2.0.0") ||
                    acceptHeader.Contains("data+json;version=2.0.0"))
                {
                    return StructureOutputFormatEnumType.SdmxV3StructureDocument;
                }
                else
                {
                    return StructureOutputFormatEnumType.SdmxV21StructureDocument;
                }

            }
            else
            {
                return StructureOutputFormatEnumType.SdmxV21StructureDocument;
            }
        }
    }
}
