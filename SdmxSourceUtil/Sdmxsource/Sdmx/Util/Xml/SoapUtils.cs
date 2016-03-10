// -----------------------------------------------------------------------
// <copyright file="SoapUtils.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Util.Xml
{
    using System.IO;
    using System.Xml;

    using Org.Sdmxsource.Sdmx.Util.Sdmx;

    /// <summary>
    ///     The soap utils.
    /// </summary>
    public class SoapUtils
    {
        /// <summary>
        ///     Extract message from soap
        /// </summary>
        /// <param name="input">
        ///     The input
        /// </param>
        /// <param name="writer">
        ///     The writer
        /// </param>
        public static void ExtractSdmxMessage(Stream input, XmlWriter writer)
        {
            using (var reader = XmlReader.Create(input))
            {
                SdmxMessageUtil.FindSdmx(reader);
                if (reader.EOF)
                {
                    return;
                }

                writer.WriteStartDocument();
                writer.WriteNode(reader, false);
            }
        }
    }
}