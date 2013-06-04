// --------------------------------------------------------------------------------------------------------------------
// <copyright file="XmlUtil.cs" company="EUROSTAT">
// Copyright (c) 2012 Metadata Technology Ltd.
// All rights reserved. This program and the accompanying materials
// are made available under the terms of the GNU Public License v3.0
// which accompanies this distribution, and is available at
// http://www.gnu.org/licenses/gpl.html
// 
// This file is part of the SDMX Component Library.
// 
// The SDMX Component Library is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// The SDMX Component Library is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with The SDMX Component Library If not, see <http://www.gnu.org/licenses/>.
// 
// Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// <summary>
//   Utility class providing helper methods to aid with XML.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Util.Xml
{
    using System;
    using System.Xml;

    using Org.Sdmxsource.Sdmx.Api.Util;

    /// <summary>
    ///  Utility class providing helper methods to aid with XML.
    /// </summary>
    public class XmlUtil
    {
        #region Public Methods and Operators

        /// <summary>
        /// Formats the specified XML String so it has indentation
        /// </summary>
        /// <param name="unformattedXml">
        /// A string representation of some XML 
        /// </param>
        /// <returns>
        /// a formatted version of the input XML. 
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
        /// Returns true if the specified ReadableDataLocation contains valid XML.
        /// </summary>
        /// <param name="sourceData">
        /// The ReadableDataLocation to test 
        /// </param>
        /// <returns>
        /// true if the specified ReadableDataLocation contains valid XML. 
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

        #endregion
    }
}