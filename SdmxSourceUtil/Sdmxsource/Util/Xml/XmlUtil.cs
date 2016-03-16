// -----------------------------------------------------------------------
// <copyright file="XmlUtil.cs" company="EUROSTAT">
//   Date Created : 2016-03-15
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxSourceUtil.
//     SdmxSourceUtil is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxSourceUtil is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxSourceUtil.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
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
        /// <exception cref="ArgumentNullException"><paramref name="sourceData"/> is <see langword="null" />.</exception>
        /// <exception cref="SdmxSyntaxException">XML exception.</exception>
        public static string GetRootNode(IReadableDataLocation sourceData)
        {
            if (sourceData == null)
            {
                throw new ArgumentNullException("sourceData");
            }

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
        /// <exception cref="ArgumentNullException"><paramref name="sourceData"/> is <see langword="null" />.</exception>
        public static bool IsXML(IReadableDataLocation sourceData)
        {
            if (sourceData == null)
            {
                throw new ArgumentNullException("sourceData");
            }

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