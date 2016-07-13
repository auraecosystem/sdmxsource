// -----------------------------------------------------------------------
// <copyright file="StructureParsingManager.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using log4net;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.Structureparser.Factory;
    using Org.Sdmxsource.Sdmx.Structureparser.Workspace;
    using Org.Sdmxsource.Util;
    using Org.Sdmxsource.Util.Log;
    using SdmxObjects.Model;
    /// <summary>
    ///     The structure parsing manager implementation.
    /// </summary>
    /// <example>
    ///     A sample implementation in C# of <see cref="StructureParsingManager" />.
    ///     <code source="..\ReUsingExamples\Structure\ReUsingStructureParsingManager.cs" lang="cs" />
    /// </example>
    public class StructureParsingJsonManager : StructureParsingManager
    {
        /// <summary>
        ///     The log.
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(StructureParsingManager));

        /// <summary>
        ///     The external reference manager.
        /// </summary>
        private readonly IExternalReferenceManager _externalReferenceManager;

        /// <summary>
        ///     The structure parser factory
        /// </summary>
        private readonly IList<IStructureParserFactory> _structureParserFactories;


        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureParsingManager" /> class.
        /// </summary>
        /// <param name="sdmxStructureJsonFormat">
        ///     The SDMX schema.
        /// </param>
        public StructureParsingJsonManager(SdmxStructureJsonFormat sdmxStructureJsonFormat)
        {

            this._structureParserFactories = new List<IStructureParserFactory>
                                                 {
                                                     new SdmxJsonStructureParserFactory(
                                                         MessageEnumType.Structure,
                                                         null,
                                                         sdmxStructureJsonFormat)
                                                 };

            this._externalReferenceManager = new ExternalReferenceManager(null, this);
        }

        public override IStructureWorkspace ParseStructures(
            IReadableDataLocation dataLocation,
            ResolutionSettings settings,
            ISdmxObjectRetrievalManager retrievalManager)
        {
            LoggingUtil.Debug(_log, "Parse Structure request, for xml at location: " + dataLocation);

            return this.BuildWorkspace(this.GetSdmxObjects(dataLocation), settings, retrievalManager);
        }

        /// <summary>
        ///     Gets the sdmx objects from the source data location..
        /// </summary>
        /// <param name="sourceData">
        ///     - the supplied structures
        /// </param>
        /// <returns>
        ///     The Sdmx objects
        /// </returns>
        private ISdmxObjects GetSdmxObjects(IReadableDataLocation sourceData)
        {
            foreach (var structureParserFactory in this._structureParserFactories)
            {
                ISdmxObjects beans = structureParserFactory.GetSdmxObjects(sourceData);
                if (beans != null)
                {
                    return beans;
                }
            }

            throw new SdmxNotImplementedException(
                "Can not parse structures.  Structure format is either not supported, or has an invalid syntax");
        }
    }
}