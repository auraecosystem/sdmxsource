// -----------------------------------------------------------------------
// <copyright file="XmlUtil.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Util.Xml
{
    using System;
    using System.Xml;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Util;

    /// <summary>
    ///     Utility class providing helper methods to aid with XML.
    /// </summary>
    public static class XmlUtil
    {
        /// <summary>
        ///     Formats the specified XML String so it has indentation
        /// </summary>
        /// <param name="unformattedXml">
        ///     A string representation of some XML
        /// </param>
        /// <returns>
        ///     a formatted version of the input XML.
        /// </returns>
        public static string FormatXml(string unformattedXml)
        {
            throw new NotImplementedException(
                "in .NET XmlWriter can format output see XmlWriterSettings.Indent and XmlWriter.Create(,XmlWriterSettings)");

            ////try {
            ////  XslCompiledTransform transformer = ILOG.J2CsMapping.XML.XmlTransformerFactory.NewInstance().NewTransformer();
            ////  transformer.SetOutputProperty(Javax.Xml.Transform.OutputKeys.INDENT, "yes");
            ////  XmlWriter result = XmlWriter.Create(new StringWriter(System.Globalization.NumberFormatInfo.InvariantInfo));

            ////  XmlDocumentBuilderFactory dbf = ILOG.J2CsMapping.XML.XmlDocumentBuilderFactory.NewInstance();
            ////  XmlDocumentBuilder db = dbf.NewDocumentBuilder();
            ////  XmlReader mask0 = XmlReader.Create(new StringReader(unformattedXml));
            ////  XmlDocument doc = db.Parse(mask0);

            ////  XmlDocument source = doc;
            ////  transformer.Transform(source, result);
            ////  return result.GetWriter().ToString();
            ////} catch (Exception th) {
            ////  throw new Exception(th.Message, th);
            ////}
        }

        /// <summary>
        ///     Gets the root node of the XML file..
        /// </summary>
        /// <param name="sourceData">The source data.</param>
        /// <returns>The root node</returns>
        public static string GetRootNode(IReadableDataLocation sourceData)
        {
            try
            {
                var xmlReaderSettings = new XmlReaderSettings
                                            {
                                                IgnoreComments = true, 
                                                IgnoreProcessingInstructions = true, 
                                                IgnoreWhitespace = true
                                            };
                using (var stream = sourceData.InputStream)
                using (var parser = XmlReader.Create(stream, xmlReaderSettings))
                {
                    while (parser.Read())
                    {
                        switch (parser.NodeType)
                        {
                            case XmlNodeType.Element:
                                {
                                    return parser.LocalName;
                                }
                        }
                    }
                }

                return null;
            }
            catch (XmlException e)
            {
                throw new SdmxSyntaxException(e, ExceptionCode.XmlParseException);
            }
        }

        /// <summary>
        ///     Returns true if the specified ReadableDataLocation contains valid XML.
        /// </summary>
        /// <param name="sourceData">
        ///     The ReadableDataLocation to test
        /// </param>
        /// <returns>
        ///     true if the specified ReadableDataLocation contains valid XML.
        /// </returns>
        public static bool IsXML(IReadableDataLocation sourceData)
        {
            try
            {
                var settings = new XmlReaderSettings();
                settings.IgnoreComments = true;
                settings.IgnoreProcessingInstructions = true;
                settings.IgnoreWhitespace = true;
                settings.ValidationType = ValidationType.None;
                using (XmlReader reader = XmlReader.Create(sourceData.InputStream))
                {
                    return reader.Read();
                }
            }
            catch (XmlException)
            {
                return false;
            }

            ////SAXReader reader = new SAXReader();
            ////reader.SetValidation(false);
            ////try {
            ////  reader.Read(sourceData.GetInputStream());
            ////} catch (Exception th) {
            ////  return false;
            ////}
            ////return true;
        }
    }
}