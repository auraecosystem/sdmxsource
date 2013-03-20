// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CrossReferenceResolverMutableEngine.cs" company="Eurostat">
//   Date Created : 2013-03-04
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The cross reference resolver mutable engine.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.MappingStoreRetrieval.Engine
{
    using System.Collections.Generic;

    using Estat.Sri.MappingStoreRetrieval.Builder;
    using Estat.Sri.MappingStoreRetrieval.Extensions;
    using Estat.Sri.MappingStoreRetrieval.Helper;
    using Estat.Sri.MappingStoreRetrieval.Model;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Mutable;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;
    using Org.Sdmxsource.Sdmx.Util.Objects.Mutable;
    using Org.Sdmxsource.Util.Collections;

    /// <summary>
    ///     The cross reference resolver mutable engine.
    /// </summary>
    public class CrossReferenceResolverMutableEngine : ICrossReferenceResolverMutableEngine
    {
        #region Static Fields

        /// <summary>
        ///     The builder that builds a <see cref="ISet{T}" /> from a <see cref="IIdentifiableMutableObject" />
        /// </summary>
        private static readonly CrossReferenceChildBuilder _childBuilder = new CrossReferenceChildBuilder();

        /// <summary>
        /// The _from mutable.
        /// </summary>
        private static readonly StructureReferenceFromMutableBuilder _fromMutable = new StructureReferenceFromMutableBuilder();

        #endregion

        #region Fields

        /// <summary>
        /// The _structure type set.
        /// </summary>
        private readonly HashSet<SdmxStructureType> _structureTypeSet;

        /// <summary>
        /// The cache.
        /// </summary>
        private readonly Dictionary<IStructureReference, IMaintainableMutableObject> _cache = new Dictionary<IStructureReference, IMaintainableMutableObject>();

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CrossReferenceResolverMutableEngine"/> class.
        /// </summary>
        public CrossReferenceResolverMutableEngine()
            : this(null, null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CrossReferenceResolverMutableEngine"/> class.
        /// </summary>
        /// <param name="objects">
        /// The objects.
        /// </param>
        /// <param name="sdmxStructureTypes">
        /// The SDMX structure types.
        /// </param>
        public CrossReferenceResolverMutableEngine(IEnumerable<IMaintainableMutableObject> objects, params SdmxStructureType[] sdmxStructureTypes)
            : this(sdmxStructureTypes)
        {
            if (objects != null)
            {
                foreach (var mutableObject in objects)
                {
                    IStructureReference reference = _fromMutable.Build(mutableObject);
                    this._cache.Add(reference, mutableObject);
                }
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CrossReferenceResolverMutableEngine"/> class.
        /// </summary>
        /// <param name="structures">
        /// The structures.
        /// </param>
        public CrossReferenceResolverMutableEngine(IEnumerable<SdmxStructureType> structures)
        {
            this._structureTypeSet = new HashSet<SdmxStructureType>(structures ?? new SdmxStructureType[0]);
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Gets a Dictionary of <see cref="IIdentifiableMutableObject"/> alongside any cross references they declare that could not be found in the set of
        ///     <paramref name="beans"/>
        ///     provided, and the <paramref name="retrievalManager"/> (if given).
        ///     <p/>
        ///     <b>NOTE :</b>An empty Map is returned if all cross references are present.
        /// </summary>
        /// <param name="beans">
        /// - the objects to return the Map of missing references for
        /// </param>
        /// <param name="numberLevelsDeep">
        /// references, an argument of 0 (zero) implies there is no limit, and the resolver engine will continue re-cursing  until it has found every directly and indirectly referenced
        /// </param>
        /// <param name="retrievalManager">
        /// - Used to resolve the structure references. Can be null, if supplied this is used to resolve any references that do not exist in the supplied beans
        /// </param>
        /// <returns>
        /// Map of IIdentifiableMutableObject with a Set of CrossReferences that could not be resolved for the IIdentifiableMutableObject - an empty Map is returned if all cross references are present
        /// </returns>
        public MaintainableReferenceDictionary GetMissingCrossReferences(
            IMutableObjects beans, int numberLevelsDeep, ISdmxMutableObjectRetrievalManager retrievalManager)
        {
            var missingReferences = new MaintainableReferenceDictionary();
            this.ResolveReferencesInternal(beans, numberLevelsDeep, retrievalManager, missingReferences);
            return missingReferences;
        }

        /// <summary>
        /// Resolves all references and returns a Map containing all the input beans and the objects that are cross referenced,
        ///     the Map's key set contains the Identifiable that is the referencing object and the Map's value collection contains the referenced artifacts.
        /// </summary>
        /// <param name="beans">
        /// - the <see cref="IMutableObjects"/> container, containing all the beans to check references for
        /// </param>
        /// <param name="numberLevelsDeep">
        /// references, an argument of 0 (zero) implies there is no limit, and the resolver engine will continue re-cursing until it has found every directly and indirectly referenced artifact. Note that there is no risk of infinite recursion in calling this.
        /// </param>
        /// <param name="retrievalManager">
        /// - Used to resolve the structure references. Can be null, if supplied this is used to resolve any references that do not exist in the supplied beans
        /// </param>
        /// <returns>
        /// Map of referencing versus  references
        /// </returns>
        /// <exception cref="ReferenceException">
        /// - if any of the references could not be resolved
        /// </exception>
        public MaintainableDictionary<IMaintainableMutableObject> ResolveReferences(
            IMutableObjects beans, int numberLevelsDeep, ISdmxMutableObjectRetrievalManager retrievalManager)
        {
            var missingReferences = new DictionaryOfSets<IMaintainableMutableObject, IStructureReference>(MaintainableMutableComparer.Instance);
            var returnMap = this.ResolveReferencesInternal(beans, numberLevelsDeep, retrievalManager, missingReferences);
            if (missingReferences.Count > 0)
            {
                //// TODO include missing references in the exception
                throw new ReferenceException(ExceptionCode.ReferenceErrorUnresolvable, missingReferences);
            }

            return returnMap;
        }

        /// <summary>
        /// Returns a set of IdentifiableBeans that the IMaintainableMutableObject cross references
        /// </summary>
        /// <param name="artefact">
        /// The bean.
        /// </param>
        /// <param name="numberLevelsDeep">
        /// references, an argument of 0 (zero) implies there is no limit, and the resolver engine will continue re-cursing until it has found every directly and indirectly referenced artifact. Note that there is no risk of infinite recursion in calling this.
        /// </param>
        /// <param name="retrievalManager">
        /// - Used to resolve the structure references. Can be null, if supplied this is used to resolve any references that do not exist in the supplied beans
        /// </param>
        /// <exception cref="ReferenceException">
        /// - if any of the references could not be resolved
        /// </exception>
        /// <returns>
        /// a set of IdentifiableBeans that the IMaintainableMutableObject cross references
        /// </returns>
        public ISet<IMaintainableMutableObject> ResolveReferences(IMaintainableMutableObject artefact, int numberLevelsDeep, ISdmxMutableObjectRetrievalManager retrievalManager)
        {
            IMutableObjects objects = new MutableObjectsImpl();
            objects.AddIdentifiable(artefact);
            IDictionaryOfSets<IMaintainableMutableObject, IMaintainableMutableObject> dictionaryOfSets = this.ResolveReferences(objects, numberLevelsDeep, retrievalManager);
            ISet<IMaintainableMutableObject> set;
            if (!dictionaryOfSets.TryGetValue(artefact, out set))
            {
                set = new HashSet<IMaintainableMutableObject>();
            }

            return set;
        }

        #endregion

        #region Methods

        /// <summary>
        /// The resolve references internal.
        /// </summary>
        /// <param name="beans">
        /// The beans.
        /// </param>
        /// <param name="numberLevelsDeep">
        /// The number levels deep.
        /// </param>
        /// <param name="retrievalManager">
        /// The retrieval manager.
        /// </param>
        /// <param name="missingReferences">
        /// The missing references.
        /// </param>
        /// <returns>
        /// The <see cref="MaintainableDictionary{IMaintainableMutableObject}"/>.
        /// </returns>
        private MaintainableDictionary<IMaintainableMutableObject> ResolveReferencesInternal(
            IMutableObjects beans, int numberLevelsDeep, ISdmxMutableObjectRetrievalManager retrievalManager, IDictionaryOfSets<IMaintainableMutableObject, IStructureReference> missingReferences)
        {
            var returnMap = new MaintainableDictionary<IMaintainableMutableObject>();
            var outerLevel = new Queue<IMaintainableMutableObject>();
            foreach (IMaintainableMutableObject artefact in beans.AllMaintinables)
            {
                outerLevel.Enqueue(artefact);
            }

            int count = 0;
            do
            {
                var innerLevel = new Queue<IMaintainableMutableObject>();
                while (outerLevel.Count > 0)
                {
                    IMaintainableMutableObject parent = outerLevel.Dequeue();
                    if (!parent.Stub)
                    {
                        ISet<IStructureReference> structureReferences = _childBuilder.Build(parent);

                        foreach (IStructureReference structureReference in structureReferences)
                        {
                            if (this._structureTypeSet.HasStructure(structureReference.MaintainableStructureEnumType))
                            {
                                IMaintainableMutableObject resolved = this.GetMutableObject(retrievalManager, structureReference);

                                if (resolved != null)
                                {
                                    returnMap.AddToSet(parent, resolved);
                                    if (numberLevelsDeep == 0 && numberLevelsDeep > count)
                                    {
                                        innerLevel.Enqueue(resolved);
                                    }
                                }
                                else if (missingReferences != null)
                                {
                                    missingReferences.AddToSet(parent, structureReference);
                                }
                            }
                        }
                    }
                }

                count++;
                outerLevel = innerLevel;
            }
            while (count < numberLevelsDeep);

            return returnMap;
        }

        /// <summary>
        /// Returns a mutable object that matches <paramref name="structureReference"/> from either <see cref="_cache"/> or <paramref name="retrievalManager"/>
        /// </summary>
        /// <param name="retrievalManager">
        /// The retrieval manager.
        /// </param>
        /// <param name="structureReference">
        /// The structure reference.
        /// </param>
        /// <returns>
        /// The <see cref="IMaintainableMutableObject"/>.
        /// </returns>
        private IMaintainableMutableObject GetMutableObject(ISdmxMutableObjectRetrievalManager retrievalManager, IStructureReference structureReference)
        {
            IMaintainableMutableObject resolved;
            if (!this._cache.TryGetValue(structureReference, out resolved))
            {
                resolved = structureReference.MaintainableReference.HasVersion()
                               ? retrievalManager.GetMutableMaintainables(structureReference).GetOneOrNothing()
                               : retrievalManager.GetMutableMaintainable(structureReference);

                if (resolved != null)
                {
                    this._cache.Add(structureReference, resolved);
                }
            }

            return resolved;
        }

        #endregion
    }
}