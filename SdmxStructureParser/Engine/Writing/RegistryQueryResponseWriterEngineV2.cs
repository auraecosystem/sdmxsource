// -----------------------------------------------------------------------
// <copyright file="RegistryQueryResponseWriterEngineV2.cs" company="EUROSTAT">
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
    using System.IO;
    using System.Xml;

    using log4net;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.Registry.Response.V2;

    using Xml.Schema.Linq;

    /// <summary>
    ///     The registry query response writing engine v 2.
    /// </summary>
    public class RegistryQueryResponseWriterEngineV2 : AbstractWritingEngine
    {
        /// <summary>
        ///     The _log.
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(RegistryQueryResponseWriterEngineV2));

        /// <summary>
        ///     The query structure response builder v 2.
        /// </summary>
        private readonly QueryStructureResponseBuilderV2 _queryStructureResponseBuilderV2 =
            new QueryStructureResponseBuilderV2();

        /// <summary>
        ///     Initializes a new instance of the <see cref="RegistryQueryResponseWriterEngineV2" /> class.
        /// </summary>
        /// <param name="writer">
        ///     The writer.
        /// </param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="writer" /> is null
        /// </exception>
        public RegistryQueryResponseWriterEngineV2(XmlWriter writer)
            : base(writer)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="RegistryQueryResponseWriterEngineV2" /> class.
        /// </summary>
        /// <param name="outputStream">
        ///     The output stream.
        /// </param>
        /// <param name="prettyFy">
        ///     controls if output should be pretty (indented and no duplicate namespaces)
        /// </param>
        public RegistryQueryResponseWriterEngineV2(Stream outputStream, bool prettyFy)
            : base(SdmxSchemaEnumType.VersionTwo, outputStream, prettyFy)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="RegistryQueryResponseWriterEngineV2" /> class.
        /// </summary>
        /// <param name="outputStream">
        ///     The output stream.
        /// </param>
        public RegistryQueryResponseWriterEngineV2(Stream outputStream)
            : base(SdmxSchemaEnumType.VersionTwo, outputStream, true)
        {
        }

        /// <summary>
        ///     Build the XSD generated class objects from the specified <paramref name="beans" />
        /// </summary>
        /// <param name="beans">
        ///     The sdmxObjects.
        /// </param>
        /// <returns>
        ///     the XSD generated class objects from the specified <paramref name="beans" />
        /// </returns>
        protected internal override XTypedElement Build(ISdmxObjects beans)
        {
            _log.Info("Write structures as a SDMX 2.0 Registry response message");
            return this._queryStructureResponseBuilderV2.BuildSuccessResponse(beans);
        }
    }
}