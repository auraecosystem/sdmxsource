// -----------------------------------------------------------------------
// <copyright file="AbstractWritingEngine.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Engine.Writing
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Xml;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;

    using Xml.Schema.Linq;

    /// <summary>
    ///     The abstract writing engine.
    /// </summary>
    public abstract class AbstractWritingEngine : IStructureWriterEngine
    {
        /// <summary>
        ///     The output stream.
        /// </summary>
        private readonly Stream _outputStream;

        /// <summary>
        ///     controls if output should be pretty (indented and no duplicate namespaces)
        /// </summary>
        private readonly bool _prettyfy;

        /// <summary>
        ///     the schema version
        /// </summary>
        private readonly SdmxSchemaEnumType _schemaVersion;

        /// <summary>
        ///     The xml writer.
        /// </summary>
        private readonly XmlWriter _writer;

        private SchemaLocationWriter _schemaLocationWriter;

        /// <summary>
        ///     Initializes a new instance of the <see cref="AbstractWritingEngine" /> class.
        /// </summary>
        /// <param name="writer">
        ///     The writer.
        /// </param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="writer" /> is null
        /// </exception>
        protected AbstractWritingEngine(XmlWriter writer)
        {
            if (writer == null)
            {
                throw new ArgumentNullException("writer");
            }

            this._writer = writer;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="AbstractWritingEngine" /> class.
        /// </summary>
        /// <param name="outputStream">
        ///     The output stream.
        /// </param>
        /// <param name="prettyfy">
        ///     controls if output should be pretty (indented and no duplicate namespaces)
        /// </param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="outputStream" /> is null
        /// </exception>
        protected AbstractWritingEngine(SdmxSchemaEnumType schemaVersion, Stream outputStream, bool prettyfy)
        {
            if (outputStream == null)
            {
                throw new ArgumentNullException("outputStream");
            }

            this._outputStream = outputStream;
            this._schemaVersion = schemaVersion;
            this._prettyfy = prettyfy;
        }

        /// <summary>
        ///     Sets the schema location writer.
        /// </summary>
        /// <param name="schemaLocation">The schema location.</param>
        public void SetSchemaLocationWriter(SchemaLocationWriter schemaLocation)
        {
            this._schemaLocationWriter = schemaLocation;
        }

        /// <summary>
        ///     The write structure.
        /// </summary>
        /// <param name="bean">
        ///     The bean.
        /// </param>
        public virtual void WriteStructure(IMaintainableObject bean)
        {
            ISdmxObjects beans = new SdmxObjectsImpl();
            beans.AddIdentifiable(bean);
            this.WriteStructures(beans);
        }

        /// <summary>
        ///     Writes the beans to the output location in the format specified by the implementation
        /// </summary>
        /// <param name="beans">
        ///     The SDMX Objects to write
        /// </param>
        public virtual void WriteStructures(ISdmxObjects beans)
        {
            XTypedElement docV21 = this.Build(beans);
            if (this._writer != null)
            {
                Write(this._writer, docV21);
            }
            else
            {
                var settings = new XmlWriterSettings();
                if (this._schemaLocationWriter != null)
                {
                    List<string> schemaUri = new List<string>();
                    switch (_schemaVersion)
                    {
                        case SdmxSchemaEnumType.VersionOne:
                            schemaUri.Add(SdmxConstants.MessageNs10);
                            break;
                        case SdmxSchemaEnumType.VersionTwo:
                            schemaUri.Add(SdmxConstants.MessageNs20);
                            break;
                        case SdmxSchemaEnumType.VersionTwoPointOne:
                            schemaUri.Add(SdmxConstants.MessageNs21);
                            break;
                        default:
                            throw new SdmxNotImplementedException(
                                ExceptionCode.Unsupported, 
                                "Schema Version " + _schemaVersion);
                    }

                    this._schemaLocationWriter.WriteSchemaLocation(docV21, schemaUri.ToArray());
                }

                if (this._prettyfy)
                {
                    settings.Indent = true;
                    settings.NamespaceHandling = NamespaceHandling.OmitDuplicates;
                }

                using (XmlWriter xmlWriter = XmlWriter.Create(this._outputStream, settings))
                {
                    Write(xmlWriter, docV21);
                }

                this._outputStream.Flush();
            }
        }

        /// <summary>
        ///     Build the XSD generated class objects from the specified <paramref name="beans" />
        /// </summary>
        /// <param name="beans">
        ///     The beans.
        /// </param>
        /// <returns>
        ///     the XSD generated class objects from the specified <paramref name="beans" />
        /// </returns>
        protected internal abstract XTypedElement Build(ISdmxObjects beans);

        /// <summary>
        ///     Write the <paramref name="message" /> using <paramref name="xmlWriter" />
        /// </summary>
        /// <param name="xmlWriter">
        ///     The xml writer.
        /// </param>
        /// <param name="message">
        ///     The SDMX message
        /// </param>
        private static void Write(XmlWriter xmlWriter, XTypedElement message)
        {
            if (xmlWriter.WriteState == WriteState.Start)
            {
                message.Untyped.Save(xmlWriter);
            }
            else
            {
                //// this is needed for NSI WS & SOAP. We get a XmlWriter where the document has already started with SOAP envelope
                message.Untyped.WriteTo(xmlWriter);
            }

            xmlWriter.Flush();
        }
    }
}