// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CachedRetrievalManager.cs" company="Eurostat">
//   Date Created : 2013-03-01
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The cached retrieval manager.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.MappingStoreRetrieval.Manager
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Estat.Sri.MappingStoreRetrieval.Engine;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Mutable;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Process;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;
    using Org.Sdmxsource.Sdmx.Util.Objects.Mutable;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util.Collections;

    /// <summary>
    ///     The cached retrieval manager.
    /// </summary>
    public class CachedRetrievalManager : RetrievalManagerBase
    {
        #region Static Fields

        /// <summary>
        ///     The builder that builds a <see cref="IStructureReference" /> from a <see cref="IMaintainableMutableObject" />
        /// </summary>
        private static readonly StructureReferenceFromMutableBuilder _fromMutable = new StructureReferenceFromMutableBuilder();

        #endregion

        #region Fields

        /// <summary>
        /// The _request to artefacts.
        /// </summary>
        private readonly IDictionaryOfSets<IStructureReference, IMaintainableMutableObject> _requestToArtefacts;

        /// <summary>
        ///     The _maintainable mutable objects used as cache.
        /// </summary>
        private readonly Dictionary<IStructureReference, IMaintainableMutableObject> _requestToLatestArtefacts;

        /// <summary>
        ///     The retrieval manager.
        /// </summary>
        private readonly ISdmxMutableObjectRetrievalManager _retrievalManager;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CachedRetrievalManager"/> class.
        /// </summary>
        /// <param name="maintainableMutableObjects">
        /// The mutable objects.
        /// </param>
        /// <param name="retrievalManager">
        /// The retrieval manager.
        /// </param>
        public CachedRetrievalManager(
            IEnumerable<IMaintainableMutableObject> maintainableMutableObjects, ISdmxMutableObjectRetrievalManager retrievalManager)
        {
            this._retrievalManager = retrievalManager;
            this._requestToLatestArtefacts = new Dictionary<IStructureReference, IMaintainableMutableObject>();
            this._requestToArtefacts = new DictionaryOfSets<IStructureReference, IMaintainableMutableObject>();

            if (maintainableMutableObjects != null)
            {
                foreach (IMaintainableMutableObject mutableObject in maintainableMutableObjects)
                {
                    this._requestToArtefacts.Add(_fromMutable.Build(mutableObject), new HashSet<IMaintainableMutableObject> { mutableObject });
                }
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Gets a single Agency Scheme, this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// The <see cref="IAgencySchemeMutableObject"/> .
        /// </returns>
        public override IAgencySchemeMutableObject GetMutableAgencyScheme(IMaintainableRefObject xref)
        {
            return this.GetLatest(xref, SdmxStructureEnumType.AgencyScheme, this._retrievalManager.GetMutableAgencyScheme);
        }

        /// <summary>
        /// Gets AgencySchemeMutableObject that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all CodelistObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IAgencySchemeMutableObject> GetMutableAgencySchemeObjects(IMaintainableRefObject xref)
        {
            return this.GetArtefacts(xref, SdmxStructureEnumType.AgencyScheme, this._retrievalManager.GetMutableAgencySchemeObjects);
        }

        /// <summary>
        /// Gets a single Categorisation, this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// The <see cref="ICategorisationMutableObject"/> .
        /// </returns>
        public override ICategorisationMutableObject GetMutableCategorisation(IMaintainableRefObject xref)
        {
            return this.GetLatest(xref, SdmxStructureEnumType.Categorisation, this._retrievalManager.GetMutableCategorisation);
        }

        /// <summary>
        /// Gets CategorisationObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all CodelistObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<ICategorisationMutableObject> GetMutableCategorisationObjects(IMaintainableRefObject xref)
        {
            return this.GetArtefacts(xref, SdmxStructureEnumType.Categorisation, this._retrievalManager.GetMutableCategorisationObjects);
        }

        /// <summary>
        /// Gets a single CategoryScheme , this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// The <see cref="ICategorySchemeMutableObject"/> .
        /// </returns>
        public override ICategorySchemeMutableObject GetMutableCategoryScheme(IMaintainableRefObject xref)
        {
            return this.GetLatest(xref, SdmxStructureEnumType.CategoryScheme, this._retrievalManager.GetMutableCategoryScheme);
        }

        /// <summary>
        /// Gets CategorySchemeObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all CategorySchemeObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<ICategorySchemeMutableObject> GetMutableCategorySchemeObjects(IMaintainableRefObject xref)
        {
            return this.GetArtefacts(xref, SdmxStructureEnumType.CategoryScheme, this._retrievalManager.GetMutableCategorySchemeObjects);
        }

        /// <summary>
        /// Gets a single CodeList , this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// The <see cref="ICodelistMutableObject"/> .
        /// </returns>
        public override ICodelistMutableObject GetMutableCodelist(IMaintainableRefObject xref)
        {
            return this.GetLatest(xref, SdmxStructureEnumType.CodeList, this._retrievalManager.GetMutableCodelist);
        }

        /// <summary>
        /// Gets CodelistObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all CodelistObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<ICodelistMutableObject> GetMutableCodelistObjects(IMaintainableRefObject xref)
        {
            return this.GetArtefacts(xref, SdmxStructureEnumType.CodeList, this._retrievalManager.GetMutableCodelistObjects);
        }

        /// <summary>
        /// Gets a single ConceptScheme , this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// The <see cref="IConceptSchemeMutableObject"/> .
        /// </returns>
        public override IConceptSchemeMutableObject GetMutableConceptScheme(IMaintainableRefObject xref)
        {
            return this.GetLatest(xref, SdmxStructureEnumType.ConceptScheme, this._retrievalManager.GetMutableConceptScheme);
        }

        /// <summary>
        /// Gets ConceptSchemeObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all ConceptSchemeObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IConceptSchemeMutableObject> GetMutableConceptSchemeObjects(IMaintainableRefObject xref)
        {
            return this.GetArtefacts(xref, SdmxStructureEnumType.ConceptScheme, this._retrievalManager.GetMutableConceptSchemeObjects);
        }

        /// <summary>
        /// Gets a single data consumer scheme, this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// The <see cref="IDataConsumerSchemeMutableObject"/> .
        /// </returns>
        public override IDataConsumerSchemeMutableObject GetMutableDataConsumerScheme(IMaintainableRefObject xref)
        {
            return this.GetLatest(xref, SdmxStructureEnumType.DataConsumerScheme, this._retrievalManager.GetMutableDataConsumerScheme);
        }

        /// <summary>
        /// Returns a single Content Constraint, this expects the ref object either to contain
        /// a URN or all the attributes required to uniquely identify the object.  If version information
        /// is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// The <see cref="IContentConstraintMutableObject"/>.
        /// </returns>
        public override IContentConstraintMutableObject GetMutableContentConstraint(IMaintainableRefObject xref)
        {
            return this.GetLatest(xref, SdmxStructureEnumType.ContentConstraint, this._retrievalManager.GetMutableContentConstraint);
        }

        /// <summary>
        /// Returns ContentConstraintBeans that match the parameters in the ref bean.  If the ref bean is null or 
        /// has no attributes set, then this will be interpreted as a search for all ContentConstraintObjects
        /// </summary>
        /// <param name="xref">the reference object defining the search parameters, can be empty or null</param>
        /// <returns>list of objects that match the search criteria</returns>
        public override ISet<IContentConstraintMutableObject> GetMutableContentConstraintObjects(IMaintainableRefObject xref)
        {
            return this.GetArtefacts(xref, SdmxStructureEnumType.ContentConstraint, this._retrievalManager.GetMutableContentConstraintObjects);
        }

        /// <summary>
        /// Gets DataConsumerSchemeMutableObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all CodelistObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IDataConsumerSchemeMutableObject> GetMutableDataConsumerSchemeObjects(IMaintainableRefObject xref)
        {
            return this.GetArtefacts(xref, SdmxStructureEnumType.DataConsumerScheme, this._retrievalManager.GetMutableDataConsumerSchemeObjects);
        }

        /// <summary>
        /// Gets a single Data Provider Scheme, this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// The <see cref="IDataProviderSchemeMutableObject"/> .
        /// </returns>
        public override IDataProviderSchemeMutableObject GetMutableDataProviderScheme(IMaintainableRefObject xref)
        {
            return this.GetLatest(xref, SdmxStructureEnumType.DataProviderScheme, this._retrievalManager.GetMutableDataProviderScheme);
        }

        /// <summary>
        /// Gets DataProviderSchemeMutableObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all CodelistObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IDataProviderSchemeMutableObject> GetMutableDataProviderSchemeObjects(IMaintainableRefObject xref)
        {
            return this.GetArtefacts(xref, SdmxStructureEnumType.DataProviderScheme, this._retrievalManager.GetMutableDataProviderSchemeObjects);
        }

        /// <summary>
        /// Gets a single DataStructure.
        ///     This expects the ref object either to contain a URN or all the attributes required to uniquely identify the object.
        ///     If version information is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// The <see cref="IDataStructureMutableObject"/> .
        /// </returns>
        public override IDataStructureMutableObject GetMutableDataStructure(IMaintainableRefObject xref)
        {
            return this.GetLatest(xref, SdmxStructureEnumType.Dsd, this._retrievalManager.GetMutableDataStructure);
        }

        /// <summary>
        /// Gets DataStructureObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all dataStructureObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IDataStructureMutableObject> GetMutableDataStructureObjects(IMaintainableRefObject xref)
        {
            return this.GetArtefacts(xref, SdmxStructureEnumType.Dsd, this._retrievalManager.GetMutableDataStructureObjects);
        }

        /// <summary>
        /// Gets a single Dataflow , this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// The <see cref="IDataflowMutableObject"/> .
        /// </returns>
        public override IDataflowMutableObject GetMutableDataflow(IMaintainableRefObject xref)
        {
            return this.GetLatest(xref, SdmxStructureEnumType.Dataflow, this._retrievalManager.GetMutableDataflow);
        }

        /// <summary>
        /// Gets DataflowObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all DataflowObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IDataflowMutableObject> GetMutableDataflowObjects(IMaintainableRefObject xref)
        {
            return this.GetArtefacts(xref, SdmxStructureEnumType.Dataflow, this._retrievalManager.GetMutableDataflowObjects);
        }

        /// <summary>
        /// Gets a single HierarchicCodeList , this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// The <see cref="IHierarchicalCodelistMutableObject"/> .
        /// </returns>
        public override IHierarchicalCodelistMutableObject GetMutableHierarchicCodeList(IMaintainableRefObject xref)
        {
            return this.GetLatest(xref, SdmxStructureEnumType.HierarchicalCodelist, this._retrievalManager.GetMutableHierarchicCodeList);
        }

        /// <summary>
        /// Gets HierarchicalCodelistObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all HierarchicalCodelistObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IHierarchicalCodelistMutableObject> GetMutableHierarchicCodeListObjects(IMaintainableRefObject xref)
        {
            return this.GetArtefacts(xref, SdmxStructureEnumType.HierarchicalCodelist, this._retrievalManager.GetMutableHierarchicCodeListObjects);
        }

        /// <summary>
        /// Gets a set of maintainable objects which includes the maintainable(s) being queried for, defined by the StructureQueryObject parameter,
        ///     and all the objects that are cross referenced by either the returned maintainable or any other maintainable in the returned set.
        /// </summary>
        /// <param name="query">
        /// - containing both the referenced structure type and the attributes for that structure
        /// </param>
        /// <returns>
        /// The <see cref="ISet{IMaintainableMutableObject}"/> .
        /// </returns>
        public override ISet<IMaintainableMutableObject> GetMutableMaintainableWithReferences(IStructureReference query)
        {
            if (query == null)
            {
                throw new ArgumentNullException("query");
            }

            ISet<IMaintainableMutableObject> set = this.GetMutableMaintainables(query);
            
            var engine = new CrossReferenceResolverMutableEngine(set);

            var resolved = engine.ResolveReferences(new MutableObjectsImpl(set), 1, this);
            foreach (var resolvedObject in resolved.Values)
            {
                set.UnionWith(resolvedObject);
            }

            return set;
        }

        /// <summary>
        /// Gets a single MetadataStructure , this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// The <see cref="IMetadataStructureDefinitionMutableObject"/> .
        /// </returns>
        public override IMetadataStructureDefinitionMutableObject GetMutableMetadataStructure(IMaintainableRefObject xref)
        {
            return this.GetLatest(xref, SdmxStructureEnumType.Msd, this._retrievalManager.GetMutableMetadataStructure);
        }

        /// <summary>
        /// Gets MetadataStructureObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all MetadataStructureObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IMetadataStructureDefinitionMutableObject> GetMutableMetadataStructureObjects(IMaintainableRefObject xref)
        {
            return this.GetArtefacts(xref, SdmxStructureEnumType.Msd, this._retrievalManager.GetMutableMetadataStructureObjects);
        }

        /// <summary>
        /// Gets a single Metadataflow , this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// The <see cref="IMetadataFlowMutableObject"/> .
        /// </returns>
        public override IMetadataFlowMutableObject GetMutableMetadataflow(IMaintainableRefObject xref)
        {
            return this.GetLatest(xref, SdmxStructureEnumType.MetadataFlow, this._retrievalManager.GetMutableMetadataflow);
        }

        /// <summary>
        /// Gets MetadataFlowObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all MetadataFlowObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IMetadataFlowMutableObject> GetMutableMetadataflowObjects(IMaintainableRefObject xref)
        {
            return this.GetArtefacts(xref, SdmxStructureEnumType.MetadataFlow, this._retrievalManager.GetMutableMetadataflowObjects);
        }

        /// <summary>
        /// Gets a single organisation scheme, this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// The <see cref="IOrganisationUnitSchemeMutableObject"/> .
        /// </returns>
        public override IOrganisationUnitSchemeMutableObject GetMutableOrganisationUnitScheme(IMaintainableRefObject xref)
        {
            return this.GetLatest(xref, SdmxStructureEnumType.OrganisationUnitScheme, this._retrievalManager.GetMutableOrganisationUnitScheme);
        }

        /// <summary>
        /// Gets OrganisationUnitSchemeMutableObject that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all OrganisationUnitSchemeMutableObject
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IOrganisationUnitSchemeMutableObject> GetMutableOrganisationUnitSchemeObjects(IMaintainableRefObject xref)
        {
            return this.GetArtefacts(xref, SdmxStructureEnumType.OrganisationUnitScheme, this._retrievalManager.GetMutableOrganisationUnitSchemeObjects);
        }

        /// <summary>
        /// Gets a process @object, this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// The <see cref="IProcessMutableObject"/> .
        /// </returns>
        public override IProcessMutableObject GetMutableProcessObject(IMaintainableRefObject xref)
        {
            return this.GetLatest(xref, SdmxStructureEnumType.Process, this._retrievalManager.GetMutableProcessObject);
        }

        /// <summary>
        /// Gets ProcessObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all IProcessObject
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IProcessMutableObject> GetMutableProcessObjects(IMaintainableRefObject xref)
        {
            return this.GetArtefacts(xref, SdmxStructureEnumType.Process, this._retrievalManager.GetMutableProcessObjects);
        }

        /// <summary>
        /// Returns a provision agreement bean, this expects the ref object to contain
        /// all the attributes required to uniquely identify the object.  If version information
        /// is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// The <see cref="IProvisionAgreementMutableObject"/>.
        /// </returns>
        public override IProvisionAgreementMutableObject GetMutableProvisionAgreement(IMaintainableRefObject xref)
        {
            return this.GetLatest(xref, SdmxStructureEnumType.ProvisionAgreement, this._retrievalManager.GetMutableProvisionAgreement);
        }

        /// <summary>
        /// Returns ProvisionAgreement beans that match the parameters in the ref bean. If the ref bean is null or 
        /// has no attributes set, then this will be interpreted as a search for all ProvisionAgreement beans.
        /// </summary>
        /// <param name="xref">the reference object defining the search parameters, can be empty or null</param>
        /// <returns>list of objects that match the search criteria</returns>
        public override ISet<IProvisionAgreementMutableObject> GetMutableProvisionAgreementBeans(IMaintainableRefObject xref)
        {
            return this.GetArtefacts(xref, SdmxStructureEnumType.ProvisionAgreement, this._retrievalManager.GetMutableProvisionAgreementBeans);
        }

        /// <summary>
        /// Gets a reporting taxonomy @object, this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// The <see cref="IReportingTaxonomyMutableObject"/> .
        /// </returns>
        public override IReportingTaxonomyMutableObject GetMutableReportingTaxonomy(IMaintainableRefObject xref)
        {
            return this.GetLatest(xref, SdmxStructureEnumType.ReportingTaxonomy, this._retrievalManager.GetMutableReportingTaxonomy);
        }

        /// <summary>
        /// Gets ReportingTaxonomyObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all ReportingTaxonomyObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IReportingTaxonomyMutableObject> GetMutableReportingTaxonomyObjects(IMaintainableRefObject xref)
        {
            return this.GetArtefacts(xref, SdmxStructureEnumType.ReportingTaxonomy, this._retrievalManager.GetMutableReportingTaxonomyObjects);
        }

        /// <summary>
        /// Gets a structure set @object, this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// The <see cref="IStructureSetMutableObject"/> .
        /// </returns>
        public override IStructureSetMutableObject GetMutableStructureSet(IMaintainableRefObject xref)
        {
            return this.GetLatest(xref, SdmxStructureEnumType.StructureSet, this._retrievalManager.GetMutableStructureSet);
        }

        /// <summary>
        /// Gets StructureSetObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all StructureSetObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IStructureSetMutableObject> GetMutableStructureSetObjects(IMaintainableRefObject xref)
        {
            return this.GetArtefacts(xref, SdmxStructureEnumType.StructureSet, this._retrievalManager.GetMutableStructureSetObjects);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Returns the artefacts of <typeparamref name="T"/> that match <paramref name="xref"/>
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference. ID, Agency and/or Version can have a value or null. Null is considered a wildcard.
        /// </param>
        /// <param name="sdmxStructure">
        /// The SDMX structure type.
        /// </param>
        /// <param name="getter">
        /// The getter method to retrieve the artefacts if <see cref="_requestToArtefacts"/> doesn't not contain them.
        /// </param>
        /// <typeparam name="T">
        /// The type of the returned artefacts.
        /// </typeparam>
        /// <returns>
        /// The <see cref="ISet{T}"/>.
        /// </returns>
        private ISet<T> GetArtefacts<T>(IMaintainableRefObject xref, SdmxStructureEnumType sdmxStructure, Func<IMaintainableRefObject, ISet<T>> getter) where T : class, IMaintainableMutableObject
        {
            ISet<IMaintainableMutableObject> mutableObjects;
            ISet<T> retrievedObjects;
            IStructureReference structureReference = new StructureReferenceImpl(xref, sdmxStructure);
            if (!this._requestToArtefacts.TryGetValue(structureReference, out mutableObjects))
            {
                retrievedObjects = getter(xref);
                this._requestToArtefacts.Add(structureReference, new HashSet<IMaintainableMutableObject>(retrievedObjects));
                foreach (T retrievedObject in retrievedObjects)
                {
                    var reference = _fromMutable.Build(retrievedObject);
                    this._requestToArtefacts.AddToSet(reference, retrievedObject);
                }
            }
            else
            {
                retrievedObjects = new HashSet<T>(mutableObjects.Cast<T>());
            }

            return retrievedObjects;
        }

        /// <summary>
        /// Return the latest artefact of type <typeparamref name="T"/> that matches the <paramref name="xref"/>.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference. The version must be null.
        /// </param>
        /// <param name="sdmxStructure">
        /// The SDMX structure type.
        /// </param>
        /// <param name="getter">
        /// The getter method to retrieve the artefact if <see cref="_requestToLatestArtefacts"/> doesn't not contain it.
        /// </param>
        /// <typeparam name="T">
        /// The type of the requested artefact
        /// </typeparam>
        /// <returns>
        /// The <see cref="IMaintainableMutableObject"/> of type <typeparamref name="T"/>; otherwise null
        /// </returns>
        private T GetLatest<T>(IMaintainableRefObject xref, SdmxStructureEnumType sdmxStructure, Func<IMaintainableRefObject, T> getter) where T : class, IMaintainableMutableObject
        {
            IMaintainableMutableObject mutableObject;
            IStructureReference structureReference = new StructureReferenceImpl(xref, sdmxStructure);
            if (!this._requestToLatestArtefacts.TryGetValue(structureReference, out mutableObject))
            {
                T retrievedObject = getter(xref);
                this._requestToLatestArtefacts.Add(structureReference, retrievedObject);
                this._requestToArtefacts.AddToSet(_fromMutable.Build(retrievedObject), retrievedObject);
                return retrievedObject;
            }

            return mutableObject as T;
        }

        #endregion
    }
}