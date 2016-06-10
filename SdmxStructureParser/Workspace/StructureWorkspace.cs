// -----------------------------------------------------------------------
// <copyright file="StructureWorkspace.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Workspace
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Manager.Output;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.SuperObjects;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager;
    using Org.Sdmxsource.Sdmx.StructureRetrieval.Engine;
    using Org.Sdmxsource.Sdmx.Util.Objects;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;
    using Org.Sdmxsource.Util.Collections;
    using Org.Sdmxsource.Util.Extensions;

    /// <summary>
    ///     The structure workspace implementation.
    /// </summary>
    public class StructureWorkspace : IStructureWorkspace
    {
        /// <summary>
        ///     The header.TODO
        /// </summary>
        private readonly IHeader _header = new HeaderImpl("UNASSIGNED", "UNKNOWN");

        /// <summary>
        ///     The resolution depth.
        /// </summary>
        private readonly int _resolutionDepth;

        /// <summary>
        ///     The retrieval manager.
        /// </summary>
        private readonly IIdentifiableRetrievalManager _retrievalManager;

        /// <summary>
        ///     The retrieve agencies.
        /// </summary>
        private readonly bool _retrieveAgencies;

        /// <summary>
        ///     The retrieve cross references.
        /// </summary>
        private readonly bool _retrieveCrossRefefences;

        /// <summary>
        ///     The structure writing manager.
        /// </summary>
        private readonly IStructureWriterManager _structureWritingManager = new StructureWriterManager();

        /// <summary>
        /// The super beans builder
        /// </summary>
        private readonly SuperObjectsBuilder _superBeansBuilder = new SuperObjectsBuilder();

        /// <summary>
        ///     The all sdmxObjects.
        /// </summary>
        private ISdmxObjects _allSdmxObjects;

        /// <summary>
        ///     The cross referenced sdmxObjects.
        /// </summary>
        private IDictionaryOfSets<IIdentifiableObject, IIdentifiableObject> _crossReferencedObjects;

        /// <summary>
        ///     The sdmxObjects.
        /// </summary>
        private ISdmxObjects _sdmxObjects;

        /// <summary>
        /// The _super objects
        /// </summary>
        private ISuperObjects _superObjects;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureWorkspace" /> class.
        /// </summary>
        /// <param name="sdmxObjects">
        ///     The SDMX Objects
        /// </param>
        public StructureWorkspace(ISdmxObjects sdmxObjects)
            : this(sdmxObjects, null, false, false, 0)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureWorkspace" /> class.
        ///     Creates a workspace, gets all cross referenced objects using the retrieval manager (if it is not null)
        /// </summary>
        /// <param name="sdmxObjects">
        ///     - the sdmxObjects to populate the workspace with
        /// </param>
        /// <param name="retrievalManager">
        ///     - this will be used to retrieve all the cross references if it is not null
        /// </param>
        /// <param name="retrieveCrossReferences">
        ///     The retrieve Cross References.
        /// </param>
        /// <param name="retrieveAgencies">
        ///     - this will also retrieve all the agencies if true
        /// </param>
        /// <param name="resolutionDepth4">
        ///     The resolution Depth.
        /// </param>
        /// <exception cref="ArgumentException">Cannot instantiate a StructureWorkspace with beans as a null reference.</exception>
        public StructureWorkspace(ISdmxObjects sdmxObjects, IIdentifiableRetrievalManager retrievalManager, bool retrieveCrossReferences, bool retrieveAgencies, int resolutionDepth4)
        {
            if (sdmxObjects == null)
            {
                throw new ArgumentException("Cannot instantiate a StructureWorkspace with beans as a null reference.");
            }

            this._sdmxObjects = sdmxObjects;
            this._retrievalManager = retrievalManager;
            this._retrieveCrossRefefences = retrieveCrossReferences;
            this._retrieveAgencies = retrieveAgencies;
            this._resolutionDepth = resolutionDepth4;
            this.Init();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureWorkspace" /> class.
        ///     Creates a workspace
        /// </summary>
        /// <param name="sdmxObjects">
        ///     The SDMX Objects
        /// </param>
        /// <param name="crossReferencedBeans1">
        ///     The cross Referenced Objects .
        /// </param>
        private StructureWorkspace(ISdmxObjects sdmxObjects, IDictionaryOfSets<IIdentifiableObject, IIdentifiableObject> crossReferencedBeans1)
        {
            if (sdmxObjects == null)
            {
                throw new ArgumentException("Cannot instantiate a StructureWorkspace with beans as a null reference.");
            }

            this._sdmxObjects = sdmxObjects;
            this._crossReferencedObjects = crossReferencedBeans1;
            this.Init();
        }

        /// <summary>
        ///     Gets the cross references, if it is null then the references were never resolved as there was no retrieval
        ///     manager provided on the construction of this class
        /// </summary>
        public virtual IDictionaryOfSets<IIdentifiableObject, IIdentifiableObject> CrossReferences
        {
            get
            {
                return this._crossReferencedObjects;
            }
        }

        /// <summary>
        ///     Gets the header that was present with the file
        /// </summary>
        /// <value></value>
        public virtual IHeader Header
        {
            get
            {
                return this._header;
            }
        }

        /// <summary>
        ///     Gets the super sdmxObjects.
        /// </summary>
        public virtual ISuperObjects SuperObjects
        {
            get
            {
                if (this._superObjects == null)
                {
                    this._superObjects = this._superBeansBuilder.Build(this._allSdmxObjects);
                }

                return this._superObjects;
            }
        }

        /// <summary>
        ///     Gets structure sdmxObjects.
        /// </summary>
        /// <param name="includeCrossReferences">
        ///     The include cross references.
        /// </param>
        /// <returns>
        ///     The <see cref="ISdmxObjects" />.
        /// </returns>
        public virtual ISdmxObjects GetStructureObjects(bool includeCrossReferences)
        {
            if (includeCrossReferences && this._crossReferencedObjects != null)
            {
                return this._allSdmxObjects;
            }

            return this._sdmxObjects;
        }

        /// <summary>
        ///     Get subset workspace from <paramref name="query" />
        /// </summary>
        /// <param name="query">
        ///     The query.
        /// </param>
        /// <returns>
        ///     The <see cref="IStructureWorkspace" />.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="query"/> is <see langword="null" />.</exception>
        public virtual IStructureWorkspace GetSubsetWorkspace(params IStructureReference[] query)
        {
            if (query == null)
            {
                throw new ArgumentNullException("query");
            }

            ISet<IMaintainableObject> maintainablesSubset = new HashSet<IMaintainableObject>();
            IDictionaryOfSets<IIdentifiableObject, IIdentifiableObject> crossReferencedSubset = new DictionaryOfSets<IIdentifiableObject, IIdentifiableObject>();

            for (int i = 0; i < query.Length; i++)
            {
                IStructureReference currentQuery = query[i];
                ISet<IMaintainableObject> maintainableForStructure = this._sdmxObjects.GetMaintainables(currentQuery.MaintainableStructureEnumType.EnumType);
                ISet<IMaintainableObject> maintainableMatches = MaintainableUtil<IMaintainableObject>.FindMatches(maintainableForStructure, currentQuery);
                maintainablesSubset.AddAll(maintainableMatches);

                /* foreach */
                foreach (IMaintainableObject currentMatch in maintainableMatches)
                {
                    ISet<IIdentifiableObject> identifiables = (this._crossReferencedObjects == null) ? (new HashSet<IIdentifiableObject>()) : this._crossReferencedObjects.GetOrDefault(currentMatch);
                    if (identifiables != null)
                    {
                        crossReferencedSubset.Add(currentMatch, identifiables);
                    }
                }
            }

            ISdmxObjects beansSubset = new SdmxObjectsImpl(this._sdmxObjects.Header, maintainablesSubset);
            return new StructureWorkspace(beansSubset, crossReferencedSubset);
        }

        /// <summary>
        ///     The merge workspace.
        /// </summary>
        /// <param name="workspace">
        ///     The workspace.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="workspace"/> is <see langword="null" />.</exception>
        public virtual void MergeWorkspace(IStructureWorkspace workspace)
        {
            if (workspace == null)
            {
                throw new ArgumentNullException("workspace");
            }

            this._allSdmxObjects = new SdmxObjectsImpl(this._allSdmxObjects, workspace.GetStructureObjects(true));
            this._sdmxObjects = new SdmxObjectsImpl(this._sdmxObjects, workspace.GetStructureObjects(false));
            this._superObjects = null;
            IDictionary<IIdentifiableObject, ISet<IIdentifiableObject>> localCrossReferencedBeans = workspace.CrossReferences;
            if (localCrossReferencedBeans != null)
            {
                foreach (var currentKey in localCrossReferencedBeans)
                {
                    ISet<IIdentifiableObject> currentSet;
                    if (!this._crossReferencedObjects.TryGetValue(currentKey.Key, out currentSet))
                    {
                        currentSet = new HashSet<IIdentifiableObject>();
                        this._crossReferencedObjects.Add(currentKey.Key, currentSet);
                    }

                    currentSet.AddAll(currentKey.Value);
                }
            }
        }

        /// <summary>
        ///     The write structures.
        /// </summary>
        /// <param name="structureType">
        ///     The structure type.
        /// </param>
        /// <param name="outputStream">
        ///     The output Stream.
        /// </param>
        /// <param name="includeCrossReferences">
        ///     The include cross references.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="structureType"/> is <see langword="null" />.</exception>
        public virtual void WriteStructures(SdmxSchema structureType, Stream outputStream, bool includeCrossReferences)
        {
            if (structureType == null)
            {
                throw new ArgumentNullException("structureType");
            }

            if (outputStream == null)
            {
                throw new ArgumentNullException("outputStream");
            }

            var outputFormat = StructureOutputFormatEnumType.Null /* was: null */;
            switch (structureType.EnumType)
            {
                case SdmxSchemaEnumType.Csv:
                    outputFormat = StructureOutputFormatEnumType.Csv;
                    break;
                case SdmxSchemaEnumType.Edi:
                    outputFormat = StructureOutputFormatEnumType.Edi;
                    break;
                case SdmxSchemaEnumType.VersionOne:
                    outputFormat = StructureOutputFormatEnumType.SdmxV1StructureDocument;
                    break;
                case SdmxSchemaEnumType.VersionTwo:
                    outputFormat = StructureOutputFormatEnumType.SdmxV2StructureDocument;
                    break;
                case SdmxSchemaEnumType.VersionTwoPointOne:
                    outputFormat = StructureOutputFormatEnumType.SdmxV21StructureDocument;
                    break;
            }

            StructureOutputFormat output = StructureOutputFormat.GetFromEnum(outputFormat);
            if (includeCrossReferences)
            {
                this._structureWritingManager.WriteStructures(this._allSdmxObjects, new SdmxStructureFormat(output), outputStream);
            }
            else
            {
                this._structureWritingManager.WriteStructures(this._sdmxObjects, new SdmxStructureFormat(output), outputStream);
            }
        }

        /// <summary>
        ///     Initialize the instance.
        /// </summary>
        private void Init()
        {
            if (this._retrieveCrossRefefences)
            {
                ICrossReferenceResolverEngine crossRefResolver = new CrossReferenceResolverEngineCore();
                this._crossReferencedObjects = crossRefResolver.ResolveReferences(this._sdmxObjects, this._retrieveAgencies, this._resolutionDepth, this._retrievalManager);
            }

            this._allSdmxObjects = new SdmxObjectsImpl(this._sdmxObjects);
            if (this._crossReferencedObjects != null)
            {
                /* foreach */
                foreach (ISet<IIdentifiableObject> currentBeanSet in this._crossReferencedObjects.Values)
                {
                    /* foreach */
                    foreach (IIdentifiableObject currentBean in currentBeanSet)
                    {
                        this._allSdmxObjects.AddIdentifiable(currentBean);
                    }
                }
            }
        }
    }
}