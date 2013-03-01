// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CachingCrossReferenceRetrievalManager.cs" company="Eurostat">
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
    using System.Linq;

    using Estat.Sri.MappingStoreRetrieval.Builder;
    using Estat.Sri.MappingStoreRetrieval.Extensions;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Mutable;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    ///     The cross reference mutable retrieval manager.
    /// </summary>
    public class CachingCrossReferenceRetrievalManager : ICrossReferenceMutableRetrievalManager
    {
        #region Static Fields

        /// <summary>
        /// The builder that builds a <see cref="IStructureReference"/> from a <see cref="IMaintainableMutableObject"/>
        /// </summary>
        private static readonly StructureReferenceFromMutableBuilder _fromMutable = new StructureReferenceFromMutableBuilder();

        /// <summary>
        /// The builder that builds a <see cref="ISet{IStructureReference}"/> from a <see cref="IIdentifiableMutableObject"/>
        /// </summary>
        private static readonly CrossReferenceChildBuilder _childBuilder = new CrossReferenceChildBuilder();

        #endregion

        #region Fields

        /// <summary>
        ///     The _maintainable mutable objects used as cache.
        /// </summary>
        private readonly Dictionary<IStructureReference, IMaintainableMutableObject> _maintainableMutableObjects;

        /// <summary>
        ///     The _cross reference.
        /// </summary>
        private readonly ISdmxMutableObjectRetrievalManager _retrievalManager;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CachingCrossReferenceRetrievalManager"/> class.
        /// </summary>
        /// <param name="maintainableMutableObjects">
        /// The maintainable mutable objects.
        /// </param>
        /// <param name="retrievalManager">
        /// The cross Reference.
        /// </param>
        public CachingCrossReferenceRetrievalManager(IEnumerable<IMaintainableMutableObject> maintainableMutableObjects, ISdmxMutableObjectRetrievalManager retrievalManager)
        {
            if (maintainableMutableObjects == null)
            {
                throw new ArgumentNullException("maintainableMutableObjects");
            }

            if (retrievalManager == null)
            {
                throw new ArgumentNullException("retrievalManager");
            }

            this._maintainableMutableObjects = new Dictionary<IStructureReference, IMaintainableMutableObject>();
            foreach (IMaintainableMutableObject mutableObject in maintainableMutableObjects)
            {
                this._maintainableMutableObjects.Add(_fromMutable.Build(mutableObject), mutableObject);
            }

            this._retrievalManager = retrievalManager;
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

            IMaintainableMutableObject maintainableObject;
            if (!this._maintainableMutableObjects.TryGetValue(structureReference, out maintainableObject))
            {
                maintainableObject = this._retrievalManager.GetMutableMaintainables(structureReference).GetOneOrNothing();
                this._maintainableMutableObjects.Add(structureReference, maintainableObject);
            }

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
            var structureReferences = _childBuilder.Build(identifiable);

            var structureTypeSet = new HashSet<SdmxStructureType>(structures ?? new SdmxStructureType[0]);
            var ret = new List<IMaintainableMutableObject>();
            var missingReferences = new List<IStructureReference>();
            foreach (IStructureReference structureReference in structureReferences)
            {
                if (structureTypeSet.Count == 0 || structureTypeSet.Contains(structureReference.MaintainableStructureEnumType))
                {
                    IMaintainableMutableObject maintainableObject;
                    if (!this._maintainableMutableObjects.TryGetValue(structureReference, out maintainableObject))
                    {
                        maintainableObject = structureReference.MaintainableReference.HasVersion()
                                                 ? this._retrievalManager.GetMutableMaintainables(structureReference).GetOneOrNothing()
                                                 : this._retrievalManager.GetMutableMaintainable(structureReference);

                        this._maintainableMutableObjects.Add(structureReference, maintainableObject);
                    }

                    if (maintainableObject != null)
                    {
                        ret.Add(maintainableObject);
                    }
                    else
                    {
                        missingReferences.Add(structureReference);
                    }
                }
            }

            if (missingReferences.Count > 0)
            {
                // FIXME TODO verify that we should throw and what.
                throw new ReferenceException(ExceptionCode.ReferenceErrorUnresolvable, missingReferences.Cast<object>().ToArray());
            }

            return ret;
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
            throw new NotImplementedException();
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
            throw new NotImplementedException();
        }

        #endregion

    }
}