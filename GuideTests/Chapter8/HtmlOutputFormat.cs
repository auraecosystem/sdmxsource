// -----------------------------------------------------------------------
// <copyright file="HtmlOutputFormat.cs" company="EUROSTAT">
//   Date Created : 2015-05-14
//   Copyright (c) 2015 by the European   Commission, represented by Eurostat.   All rights reserved.
// 
//   Licensed under the European Union Public License (EUPL) version 1.1. 
//   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// -----------------------------------------------------------------------
namespace GuideTests.Chapter8
{
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Format;

    public class HtmlOutputFormat : IStructureFormat
    {
        /// <summary>
        /// Gets the SDMX Structure Output Type that this interface is describing.
        /// If this is not describing an SDMX message then this will return null and the implementation class will be expected to expose additional methods
        /// to describe the output format
        /// </summary>
        public StructureOutputFormat SdmxOutputFormat
        {
            get
            {
                return null;
            }
        }

        /// <summary>
        /// Gets a string representation of the format, that can be used for auditing and debugging purposes.
        /// <p/>
        /// This is expected to return a not null response.
        /// </summary>
        public string FormatAsString
        {
            get
            {
                return "HTML";
            }
        }
    }
}