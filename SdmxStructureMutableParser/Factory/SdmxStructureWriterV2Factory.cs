// -----------------------------------------------------------------------
// <copyright file="SdmxStructureWriterV2Factory.cs" company="EUROSTAT">
//   Date Created : 2013-03-20
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxStructureMutableParser.
//     SdmxStructureMutableParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxStructureMutableParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureMutableParser.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Estat.Sri.SdmxStructureMutableParser.Factory
{
    using System;
    using System.IO;
    using System.Xml;

    using Estat.Sri.SdmxStructureMutableParser.Engine.V2;
    using Estat.Sri.SdmxStructureMutableParser.Properties;

    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Model.Format;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Structureparser.Engine.Writing;
    using Org.Sdmxsource.Sdmx.Util.Objects;

    /// <summary>
    ///     The <c>SDMX</c> Structure writer engine factory that uses <see cref="StructureWriterV2" /> and
    ///     <see cref="RegistryInterfaceWriterV2" /> for SDMX v2.0
    /// </summary>
    public class SdmxStructureWriterV2Factory : IStructureWriterFactory
    {
        /// <summary>
        ///     The XML writer instance. May be null.
        /// </summary>
        private readonly XmlWriter _writer;

        /// <summary>
        /// The _component role builder
        /// </summary>
        private IBuilder<ComponentRole, IStructureReference> _componentRoleBuilder = new Sdmxv2ConceptRoleBuilder();

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxStructureWriterV2Factory" /> class.
        /// </summary>
        /// <param name="writer">
        ///     The XML writer instance to use with SDMX-ML <see cref="IStructureWriterEngine" />.
        /// </param>
        public SdmxStructureWriterV2Factory(XmlWriter writer)
        {
            this._writer = writer;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxStructureWriterV2Factory" /> class.
        /// </summary>
        public SdmxStructureWriterV2Factory()
        {
        }

        /// <summary>
        /// Gets or sets the component role builder.
        /// </summary>
        /// <value>
        /// The component role builder.
        /// </value>
        public IBuilder<ComponentRole, IStructureReference> ComponentRoleBuilder
        {
            get
            {
                return this._componentRoleBuilder;
            }

            set
            {
                this._componentRoleBuilder = value;
            }
        }

        /// <summary>
        ///     Obtains a StructureWritingEngine engine for the given output format
        /// </summary>
        /// <param name="structureFormat">
        ///     An implementation of the StructureFormat to describe the output format for the structures (required)
        /// </param>
        /// <param name="streamWriter">
        ///     The output stream to write to (can be null if it is not required)
        /// </param>
        /// <returns>
        ///     Null if this factory is not capable of creating a data writer engine in the requested format
        /// </returns>
        /// <exception cref="ArgumentException">Cannot write to stream.</exception>
        /// <exception cref="ArgumentNullException"><paramref name="structureFormat"/> is <see langword="null" />.</exception>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "False warning. Method returns IDisposable")]
        public IStructureWriterEngine GetStructureWriterEngine(IStructureFormat structureFormat, Stream streamWriter)
        {
            if (structureFormat == null)
            {
                throw new ArgumentNullException("structureFormat");
            }

            if (streamWriter != null && !streamWriter.CanWrite)
            {
                throw new ArgumentException(Resources.ExcepteptionCannotWriteToStream, "streamWriter");
            }

            if (structureFormat.SdmxOutputFormat != null)
            {
                var outputFormat = structureFormat.SdmxOutputFormat;
                SdmxSchema schemaVersion = outputFormat.OutputVersion;
                if (!outputFormat.IsQueryResponse && !outputFormat.IsRegistryDocument)
                {
                    return this.GetObjectEngine(schemaVersion, streamWriter);
                }

                if (outputFormat.EnumType == StructureOutputFormatEnumType.SdmxV2RegistryQueryResponseDocument)
                {
                    if (this._writer != null)
                    {
                        return new RegistryInterfaceWriterV2(this._writer) { ComponentRoleBuilder = this._componentRoleBuilder };
                    }

                    return new RegistryInterfaceWriterV2(streamWriter) { ComponentRoleBuilder = this._componentRoleBuilder };
                }
            }

            return null;
        }

        /// <summary>
        ///     Returns the <see cref="IStructureWriterEngine" /> engine.
        /// </summary>
        /// <param name="schemaVersion">
        ///     The schema version.
        /// </param>
        /// <param name="stream">
        ///     The stream.
        /// </param>
        /// <returns>
        ///     The <see cref="IStructureWriterEngine" />.
        /// </returns>
        /// <exception cref="SdmxNotImplementedException">
        ///     The specified value at <paramref name="schemaVersion" /> is not supported
        /// </exception>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "False warning. Methods returns the IDisposable")]
        private IStructureWriterEngine GetObjectEngine(
            BaseConstantType<SdmxSchemaEnumType> schemaVersion, 
            Stream stream)
        {
            switch (schemaVersion.EnumType)
            {
                case SdmxSchemaEnumType.VersionOne:
                    return this._writer != null
                               ? new StructureWriterEngineV1(this._writer)
                               : new StructureWriterEngineV1(stream);
                case SdmxSchemaEnumType.VersionTwo:
                    return this._writer != null ? new StructureWriterV2(this._writer) { ComponentRoleBuilder = this._componentRoleBuilder } : new StructureWriterV2(stream) { ComponentRoleBuilder = this._componentRoleBuilder };
                case SdmxSchemaEnumType.VersionTwoPointOne:
                    return this._writer != null
                               ? new StructureWriterEngineV21(this._writer)
                               : new StructureWriterEngineV21(stream);
                default:
                    throw new SdmxNotImplementedException(
                        ExceptionCode.Unsupported, 
                        schemaVersion + " - StructureWritingManagerImpl.writeStructure");
            }
        }
    }
}