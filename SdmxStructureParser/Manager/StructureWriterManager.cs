// -----------------------------------------------------------------------
// <copyright file="StructureWriterManager.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxStructureParser.
//     SdmxStructureParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxStructureParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureParser.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Manager
{
    using System.Collections.Generic;
    using System.IO;

    using log4net;

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Manager.Output;
    using Org.Sdmxsource.Sdmx.Api.Model.Format;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Structureparser.Factory;
    using Org.Sdmxsource.Util;

    /// <summary>
    /// Class Structure Writer Manager.
    /// </summary>
    /// <seealso cref="Org.Sdmxsource.Sdmx.Api.Manager.Output.IStructureWriterManager" />
    public class StructureWriterManager : IStructureWriterManager
    {
        /// <summary>
        ///     The log.
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(StructureWriterManager));

        /// <summary>
        ///     The structure writer factory.
        /// </summary>
        private readonly List<IStructureWriterFactory> _structureWriterFactory;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureWriterManager" /> class.
        /// </summary>
        /// <param name="structureWriterFactory">
        ///     The structure writer factory. If set to null the default factory will be used:
        ///     <see cref="SdmxStructureWriterFactory" />
        /// </param>
        public StructureWriterManager(params IStructureWriterFactory[] structureWriterFactory)
        {
            if (!ObjectUtil.ValidCollection<IStructureWriterFactory>(structureWriterFactory))
            {
                this._structureWriterFactory = new List<IStructureWriterFactory> { new SdmxStructureWriterFactory() };
            }
            else
            {
                this._structureWriterFactory = new List<IStructureWriterFactory>(structureWriterFactory);
            }
        }

        /// <summary>
        ///     Writes the contents of the bean out to the output stream in the version specified.
        /// </summary>
        /// <param name="sdmxObject">
        ///     The sdmxObjects to write to the output stream
        /// </param>
        /// <param name="header">
        ///     can be null, if null will create a default header
        /// </param>
        /// <param name="outputFormat">
        ///     the output format of the message (required)
        /// </param>
        /// <param name="outputStream">
        ///     the stream to write to, the stream is NOT closed on completion, this can be null if not required (i.e the
        ///     outputFormat may contain a writer)
        /// </param>
        public void WriteStructure(
            IMaintainableObject sdmxObject, 
            IHeader header, 
            IStructureFormat outputFormat, 
            Stream outputStream)
        {
            _log.DebugFormat("Write Structure '{0}' as {1}", sdmxObject, outputFormat);
            using (var structureWritingEngine = this.GetStructureWritingEngine(outputFormat, outputStream))
            {
                structureWritingEngine.WriteStructure(sdmxObject);
            }
        }

        /// <summary>
        ///     Writes the contents of the beans out to the output stream in the format specified.
        ///     Will write the header information contained within the SdmxBeans container if there is a header present.  If the
        ///     header
        ///     is not present a default header will be created
        /// </summary>
        /// <param name="sdmxObjects">
        ///     The SDMX objects to write to the output stream.
        /// </param>
        /// <param name="outputFormat">
        ///     The output format of the message (required)
        /// </param>
        /// <param name="outputStream">
        ///     the stream to write to, the stream is closed on completion, this can be null if not required (i.e the outputFormat
        ///     may contain a writer)
        /// </param>
        public void WriteStructures(ISdmxObjects sdmxObjects, IStructureFormat outputFormat, Stream outputStream)
        {
            _log.DebugFormat("Write Structures as {0}", outputFormat);
            var compatibleObjects = StructureSdmxStandardUtil.EnsureCompatibilityWithOutputFormat(outputFormat, sdmxObjects);
            this.GetStructureWritingEngine(outputFormat, outputStream).WriteStructures(compatibleObjects);
        }

        /// <summary>
        ///     Return structure writing engine.
        /// </summary>
        /// <param name="outputFormat">
        ///     The output format.
        /// </param>
        /// <param name="outputStream">
        ///     The output stream.
        /// </param>
        /// <returns>
        ///     The <see cref="IStructureWriterEngine" />.
        /// </returns>
        private IStructureWriterEngine GetStructureWritingEngine(IStructureFormat outputFormat, Stream outputStream)
        {
            foreach (var structureWriterFactory in this._structureWriterFactory)
            {
                IStructureWriterEngine engine = structureWriterFactory.GetStructureWriterEngine(
                    outputFormat, 
                    outputStream);
                if (engine != null)
                {
                    return engine;
                }
            }

            throw new SdmxNotImplementedException("Could not write structures out in format: " + outputFormat);
        }
    }
}