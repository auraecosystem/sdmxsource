// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CrossReferenceRetrievalManager.cs" company="Eurostat">
//   Date Created : 2013-02-22
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The cross reference mutable retrieval manager.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.MappingStoreRetrieval.Manager
{
    using System;
    using System.Collections.Generic;
    using System.Configuration;

    using Estat.Sri.MappingStoreRetrieval.Builder;
    using Estat.Sri.MappingStoreRetrieval.Engine;
    using Estat.Sri.MappingStoreRetrieval.Extensions;
    using Estat.Sri.MappingStoreRetrieval.Helper;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Mutable;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Objects.Mutable;

    /// <summary>
    ///     The cross reference mutable retrieval manager.
    /// </summary>
    public class CrossReferenceRetrievalManager : ICrossReferenceMutableRetrievalManager
    {
        #region Fields

        /// <summary>
        /// The _detail.
        /// </summary>
        private readonly StructureQueryDetail _detail;

        /// <summary>
        /// The _from mutable.
        /// </summary>
        private readonly StructureReferenceFromMutableBuilder _fromMutable;

        /// <summary>
        ///     The retrieval engine container.
        /// </summary>
        private readonly RetrievalEngineContainer _retrievalEngineContainer;

        /// <summary>
        ///     The _cross reference.
        /// </summary>
        private readonly ISdmxMutableObjectRetrievalManager _retrievalManager;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CrossReferenceRetrievalManager"/> class.
        /// </summary>
        /// <param name="retrievalManager">
        /// The cross Reference.
        /// </param>
        /// <param name="connectionStringSettings">
        /// The connection String Settings.
        /// </param>
        /// <param name="allowedDataflows">
        /// The allowed Dataflows.
        /// </param>
        /// <param name="detail">
        /// The detail.
        /// </param>
        public CrossReferenceRetrievalManager(
            ISdmxMutableObjectRetrievalManager retrievalManager, ConnectionStringSettings connectionStringSettings, ICollection<IMaintainableRefObject> allowedDataflows, StructureQueryDetail detail)
        {
            if (retrievalManager == null)
            {
                throw new ArgumentNullException("retrievalManager");
            }

            this._retrievalManager = retrievalManager;
            this._detail = detail;
            this._retrievalEngineContainer = new RetrievalEngineContainer(new Database(connectionStringSettings), allowedDataflows);
            this._fromMutable = new StructureReferenceFromMutableBuilder();
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Returns a tree structure representing the <paramref name="maintainableObject"/> and all the structures that cross reference it, and the structures that reference them, and so on.
        /// </summary>
        /// <param name="maintainableObject">
        /// The maintainable object to build the tree for.
        /// </param>
        /// <returns>
        /// The <see cref="ICrossReferencingTree"/>.
        /// </returns>
        public ICrossReferencingTree GetCrossReferenceTree(IMaintainableMutableObject maintainableObject)
        {
            //// TODO change to Mutable cross-referencing tree
            throw new NotImplementedException();
        }

        /// <summary>
        /// Returns a list of MaintainableObject that cross reference the structure(s) that match the reference parameter
        /// </summary>
        /// <param name="structureReference">
        /// - What Do I Reference?
        /// </param>
        /// <param name="structures">
        /// an optional parameter to further filter the list by structure type
        /// </param>
        /// <returns>
        /// The <see cref="IList{IMaintainableMutableObject}"/>.
        /// </returns>
        public IList<IMaintainableMutableObject> GetCrossReferencedStructures(IStructureReference structureReference, params SdmxStructureType[] structures)
        {
            if (structureReference == null)
            {
                throw new ArgumentNullException("structureReference");
            }

            IMaintainableMutableObject maintainableObject = this._retrievalManager.GetMutableMaintainables(structureReference).GetOneOrNothing();

            return this.GetCrossReferencedStructures(maintainableObject, structures);
        }

        /// <summary>
        /// Returns a list of MaintainableObject that are cross referenced by the given identifiable structure
        /// </summary>
        /// <param name="identifiable">
        /// the identifiable bean to retrieve the references for - What Do I Reference?
        /// </param>
        /// <param name="structures">
        /// an optional parameter to further filter the list by structure type
        /// </param>
        /// <returns>
        /// The <see cref="IList{IMaintainableMutableObject}"/>.
        /// </returns>
        public IList<IMaintainableMutableObject> GetCrossReferencedStructures(IIdentifiableMutableObject identifiable, params SdmxStructureType[] structures)
        {
            if (!identifiable.StructureType.IsMaintainable)
            {
                throw new NotImplementedException(ErrorMessages.CrossReferenceIdentifiable + identifiable.StructureType);
            }

            var crossReferenceEngine = new CrossReferenceResolverMutableEngine(structures);
            return new List<IMaintainableMutableObject>(crossReferenceEngine.ResolveReferences(identifiable as IMaintainableMutableObject, 1, this._retrievalManager));
        }

        /// <summary>
        /// Returns a list of MaintainableObject that cross reference the structure(s) that match the reference parameter
        /// </summary>
        /// <param name="structureReference">
        /// Who References Me?
        /// </param>
        /// <param name="structures">
        /// an optional parameter to further filter the list by structure type
        /// </param>
        /// <returns>
        /// The <see cref="IList{IMaintainableMutableObject}"/>.
        /// </returns>
        public IList<IMaintainableMutableObject> GetCrossReferencingStructures(IStructureReference structureReference, params SdmxStructureType[] structures)
        {
            if (structureReference == null)
            {
                throw new ArgumentNullException("structureReference");
            }

            IMaintainableMutableObject maintainableObject = this._retrievalManager.GetMutableMaintainables(structureReference).GetOneOrNothing();

            return this.GetCrossReferencingStructures(maintainableObject, structures);
        }

        /// <summary>
        /// Returns a list of MaintainableObject that cross reference the given identifiable structure
        /// </summary>
        /// <param name="identifiable">
        /// the identifiable bean to retrieve the references for - Who References Me?
        /// </param>
        /// <param name="structures">
        /// an optional parameter to further filter the list by structure type
        /// </param>
        /// <returns>
        /// The <see cref="IList{IMaintainableMutableObject}"/>.
        /// </returns>
        public IList<IMaintainableMutableObject> GetCrossReferencingStructures(IIdentifiableMutableObject identifiable, params SdmxStructureType[] structures)
        {
            var maintainable = identifiable as IMaintainableMutableObject;
            if (maintainable == null)
            {
                throw new NotImplementedException("Only maintainable are supported by this implementation.");
            }

            var structureSet = new HashSet<SdmxStructureType>(structures ?? new SdmxStructureType[0]);
            IStructureReference structureReference = this._fromMutable.Build(maintainable);
            var mutableObjects = new List<IMaintainableMutableObject>();
            switch (identifiable.StructureType.EnumType)
            {
                case SdmxStructureEnumType.Dataflow:
                    {
                        if (structureSet.HasStructure(SdmxStructureEnumType.Categorisation))
                        {
                            ISet<ICategorisationMutableObject> referenced = this._retrievalEngineContainer.CategorisationFromDataflowRetrievalEngine.RetrieveFromReferenced(
                                structureReference, this._detail);
                            mutableObjects.AddRange(referenced);
                        }
                    }

                    break;
                case SdmxStructureEnumType.CodeList:
                    {
                        if (structureSet.HasStructure(SdmxStructureEnumType.Dsd))
                        {
                            ISet<IDataStructureMutableObject> referenced = this._retrievalEngineContainer.DSDRetrievalEngine.RetrieveFromReferenced(structureReference, this._detail);
                            mutableObjects.AddRange(referenced);
                        }

                        if (structureSet.HasStructure(SdmxStructureEnumType.HierarchicalCodelist))
                        {
                            ISet<IHierarchicalCodelistMutableObject> referenced2 = this._retrievalEngineContainer.HclRetrievalEngine.RetrieveFromReferenced(structureReference, this._detail);
                            mutableObjects.AddRange(referenced2);
                        }
                    }

                    break;
                case SdmxStructureEnumType.ConceptScheme:
                    {
                        if (structureSet.HasStructure(SdmxStructureEnumType.Dsd))
                        {
                            ISet<IDataStructureMutableObject> referenced = this._retrievalEngineContainer.DSDRetrievalEngine.RetrieveFromReferenced(structureReference, this._detail);
                            mutableObjects.AddRange(referenced);
                        }
                    }

                    break;
                case SdmxStructureEnumType.CategoryScheme:
                    {
                        if (structureSet.HasStructure(SdmxStructureEnumType.Categorisation))
                        {
                            ISet<ICategorisationMutableObject> referenced = this._retrievalEngineContainer.CategorisationFromCategoryRetrievalEngine.RetrieveFromReferenced(
                                structureReference, this._detail);
                            mutableObjects.AddRange(referenced);
                        }
                    }

                    break;

                case SdmxStructureEnumType.Dsd:
                    {
                        if (structureSet.HasStructure(SdmxStructureEnumType.Dataflow))
                        {
                            ISet<IDataflowMutableObject> referenced = this._retrievalEngineContainer.DataflowRetrievalEngine.RetrieveFromReferenced(structureReference, this._detail);
                            mutableObjects.AddRange(referenced);
                        }
                    }

                    break;
            }

            return mutableObjects;
        }

        #endregion
    }
}