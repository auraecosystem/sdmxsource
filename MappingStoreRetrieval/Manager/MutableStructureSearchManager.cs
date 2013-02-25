// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MutableStructureSearchManager.cs" company="Eurostat">
//   Date Created : 2013-02-22
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The mutable structure search manager implementation.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.MappingStoreRetrieval.Manager
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;

    using log4net;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Mutable;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util.Extensions;

    /// <summary>
    ///     The mutable structure search manager implementation.
    /// </summary>
    public class MutableStructureSearchManager : IMutableStructureSearchManager
    {
        #region Static Fields

        /// <summary>
        ///     The log.
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(MutableStructureSearchManager));

        #endregion

        #region Fields

        /// <summary>
        ///     The _cross reference manager.
        /// </summary>
        private readonly ICrossReferenceMutableRetrievalManager _crossReferenceManager;

        /// <summary>
        ///     The _full retrieval manager.
        /// </summary>
        private readonly ISdmxMutableObjectRetrievalManager _fullRetrievalManager;

        /// <summary>
        /// The _stub cross reference manager.
        /// </summary>
        private readonly ICrossReferenceMutableRetrievalManager _stubCrossReferenceManager;

        /// <summary>
        ///     The _stub retrieval manager.
        /// </summary>
        private readonly ISdmxMutableObjectRetrievalManager _stubRetrievalManager;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MutableStructureSearchManager"/> class.
        /// </summary>
        /// <param name="fullRetrievalManager">
        /// The full retrieval manager. Used for <see cref="StructureQueryDetail.Full"/> or
        ///     <see cref="StructureQueryDetail.ReferencedStubs"/>
        /// </param>
        /// <param name="stubRetrievalManager">
        /// The stub retrieval manager. Set it to be able to retrieve stubs Used for <see cref="StructureQueryDetail.AllStubs"/>
        /// </param>
        /// <param name="crossReferenceManager">
        /// The cross reference manager. Set it to be able to retrieve cross references. Used for
        ///     <see cref="StructureQueryDetail.Full"/>
        ///     .
        /// </param>
        /// <param name="stubCrossReferenceManager">
        /// The cross reference manager. Set it to be able to retrieve cross references. Used for
        ///     <see cref="StructureQueryDetail.AllStubs"/>
        ///     or <see cref="StructureQueryDetail.ReferencedStubs"/>.
        /// </param>
        public MutableStructureSearchManager(
            ISdmxMutableObjectRetrievalManager fullRetrievalManager, 
            ISdmxMutableObjectRetrievalManager stubRetrievalManager, 
            ICrossReferenceMutableRetrievalManager crossReferenceManager, 
            ICrossReferenceMutableRetrievalManager stubCrossReferenceManager)
        {
            if (fullRetrievalManager == null)
            {
                throw new ArgumentNullException("fullRetrievalManager");
            }

            this._fullRetrievalManager = fullRetrievalManager;
            this._stubRetrievalManager = stubRetrievalManager;
            this._crossReferenceManager = crossReferenceManager;
            this._stubCrossReferenceManager = stubCrossReferenceManager;
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Returns the latest version of the maintainable for the given maintainable input
        /// </summary>
        /// <param name="maintainableObject">
        /// The maintainable Object.
        /// </param>
        /// <returns>
        /// The <see cref="IMaintainableMutableObject"/>.
        /// </returns>
        public IMaintainableMutableObject GetLatest(IMaintainableMutableObject maintainableObject)
        {
            if (maintainableObject == null)
            {
                return null;
            }

            // Create a reference *without* the version, because we want the latest.
            IStructureReference reference = new StructureReferenceImpl(maintainableObject.AgencyId, maintainableObject.Id, null, maintainableObject.StructureType);
            return this._fullRetrievalManager.GetMutableMaintainable(reference);
        }

        /// <summary>
        /// Returns a set of maintainable that match the given query parameters
        /// </summary>
        /// <param name="structureQuery">
        /// The structure Query.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="structureQuery"/> is null
        /// </exception>
        /// <returns>
        /// The <see cref="IMutableObjects"/>.
        /// </returns>
        public IMutableObjects GetMaintainables(IStructureQuery structureQuery)
        {
            _log.InfoFormat(CultureInfo.InvariantCulture, "Query for maintainable artefact(s): {0}", structureQuery);
            if (structureQuery == null)
            {
                throw new ArgumentNullException("structureQuery");
            }

            IMutableObjects mutableObjects = new MutableObjectsImpl();
            ISdmxMutableObjectRetrievalManager retrievalManager;
            ICrossReferenceMutableRetrievalManager crossReference;
            switch (structureQuery.StructureQueryDetail)
            {
                case StructureQueryDetail.Full:
                    retrievalManager = this._fullRetrievalManager;
                    crossReference = this._crossReferenceManager;
                    break;
                case StructureQueryDetail.AllStubs:
                    retrievalManager = this._stubRetrievalManager;
                    crossReference = this._stubCrossReferenceManager;
                    break;
                case StructureQueryDetail.ReferencedStubs:
                    retrievalManager = this._fullRetrievalManager;
                    crossReference = this._stubCrossReferenceManager;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            if (retrievalManager == null)
            {
                string message = string.Format(CultureInfo.InvariantCulture, "Retrieval manager for {0} not supported", structureQuery.StructureQueryDetail);
                _log.Error(message);
                throw new InvalidOperationException(message);
            }

            if (structureQuery.ReturnLatest)
            {
                IMaintainableMutableObject maintainableMutableObject = retrievalManager.GetMutableMaintainable(structureQuery.StructureReference);
                mutableObjects.AddIdentifiable(maintainableMutableObject);
            }
            else
            {
                ISet<IMaintainableMutableObject> mutables = retrievalManager.GetMutableMaintainables(structureQuery.StructureReference);
                mutableObjects.AddIdentifiables(mutables);
            }

            _log.InfoFormat("Reference detail: {0}", structureQuery.StructureReferenceDetail);

            switch (structureQuery.StructureReferenceDetail.EnumType)
            {
                case StructureReferenceDetailEnumType.Null:
                case StructureReferenceDetailEnumType.None:
                    break;
                case StructureReferenceDetailEnumType.Parents:
                    ResolveParents(mutableObjects, crossReference);
                    break;
                case StructureReferenceDetailEnumType.ParentsSiblings:
                    throw new NotImplementedException("Reference detail ParentsSiblings is not supported");
                case StructureReferenceDetailEnumType.Children:
                    ResolveChildren(mutableObjects, crossReference);
                    break;
                case StructureReferenceDetailEnumType.Descendants:
                    throw new NotImplementedException("Reference detail Descendants is not supported");
                case StructureReferenceDetailEnumType.All:
                    throw new NotImplementedException("Reference detail All is not supported");
                case StructureReferenceDetailEnumType.Specific:
                    ResolveSpecific(mutableObjects, crossReference, structureQuery.SpecificStructureReference);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            return mutableObjects;
        }

        /// <summary>
        /// Retrieves all structures that match the given query parameters in the list of query objects.  The list
        ///     must contain at least one StructureQueryObject.
        /// </summary>
        /// <param name="queries">
        /// The queries.
        /// </param>
        /// <param name="resolveReferences">
        /// - if set to true then any cross referenced structures will also be available in the SdmxObjects container
        /// </param>
        /// <returns>
        /// The <see cref="IMutableObjects"/>.
        /// </returns>
        public IMutableObjects RetrieveStructures(IList<IStructureReference> queries, bool resolveReferences)
        {
            IMutableObjects mutableObjects = new MutableObjectsImpl();
            Func<IStructureReference, ISet<IMaintainableMutableObject>> getMaintainable;
            if (resolveReferences)
            {
                getMaintainable = reference => this._fullRetrievalManager.GetMutableMaintainableWithReferences(reference);
            }
            else
            {
                getMaintainable = reference => this._fullRetrievalManager.GetMutableMaintainables(reference);
            }

            for (int i = 0; i < queries.Count; i++)
            {
                var structureReference = queries[i];
                mutableObjects.AddIdentifiables(getMaintainable(structureReference));
            }

            return mutableObjects;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Resolve references of the specified <paramref name="mutableObjects"/> using the specified
        ///     <paramref name="reference"/>
        ///     and <paramref name="getReference"/>
        /// </summary>
        /// <param name="mutableObjects">
        /// The mutable objects.
        /// </param>
        /// <param name="reference">
        /// The cross reference resolver manager.
        /// </param>
        /// <param name="getReference">
        /// The method to retrieve cross reference
        /// </param>
        private static void Resolve(
            IMutableObjects mutableObjects, 
            ICrossReferenceMutableRetrievalManager reference, 
            Func<ICrossReferenceMutableRetrievalManager, IMaintainableMutableObject, IList<IMaintainableMutableObject>> getReference)
        {
            var original = new HashSet<IMaintainableMutableObject>(mutableObjects.AllMaintinables);
            var cached = new HashSet<IMaintainableMutableObject>(original);
            ICrossReferenceMutableRetrievalManager crossReference = new CachingCrossReferenceRetrievalManager(cached, reference);

            int count = 0;
            foreach (IMaintainableMutableObject resolveFor in original)
            {
                IList<IMaintainableMutableObject> referencingStructures = getReference(crossReference, resolveFor);
                count += referencingStructures.Count;
                mutableObjects.AddIdentifiables(referencingStructures);
                cached.UnionWith(referencingStructures);
            }

            _log.InfoFormat(CultureInfo.InvariantCulture, "Found {0} references.", count);
        }

        /// <summary>
        /// Resolve children of the specified <paramref name="mutableObjects"/> using the specified
        ///     <paramref name="crossReference"/>
        /// </summary>
        /// <param name="mutableObjects">
        /// The mutable objects.
        /// </param>
        /// <param name="crossReference">
        /// The cross reference.
        /// </param>
        private static void ResolveChildren(IMutableObjects mutableObjects, ICrossReferenceMutableRetrievalManager crossReference)
        {
            Resolve(mutableObjects, crossReference, (manager, maintainableMutableObject) => manager.GetCrossReferencedStructures(maintainableMutableObject));
        }

        /// <summary>
        /// Resolve parents of the specified <paramref name="mutableObjects"/> using the specified
        ///     <paramref name="crossReference"/>
        /// </summary>
        /// <param name="mutableObjects">
        /// The mutable objects.
        /// </param>
        /// <param name="crossReference">
        /// The cross reference resolver manager.
        /// </param>
        private static void ResolveParents(IMutableObjects mutableObjects, ICrossReferenceMutableRetrievalManager crossReference)
        {
            Resolve(mutableObjects, crossReference, (manager, maintainableMutableObject) => manager.GetCrossReferencingStructures(maintainableMutableObject));
        }

        /// <summary>
        /// Resolve the specified <paramref name="specificStructureReference"/> only reference from <paramref name="mutableObjects"/> using the specified <paramref name="crossReference"/>
        /// </summary>
        /// <param name="mutableObjects">
        /// The mutable objects.
        /// </param>
        /// <param name="crossReference">
        /// The cross reference.
        /// </param>
        /// <param name="specificStructureReference">
        /// The specific structure reference.
        /// </param>
        private static void ResolveSpecific(IMutableObjects mutableObjects, ICrossReferenceMutableRetrievalManager crossReference, SdmxStructureType specificStructureReference)
        {
            Resolve(
                mutableObjects, 
                crossReference, 
                (manager, maintainableMutableObject) =>
                    {
                        var referencedStructures = manager.GetCrossReferencedStructures(maintainableMutableObject, specificStructureReference);
                        referencedStructures.AddAll(manager.GetCrossReferencingStructures(maintainableMutableObject, specificStructureReference));
                        return referencedStructures;
                    });
        }

        #endregion
    }
}