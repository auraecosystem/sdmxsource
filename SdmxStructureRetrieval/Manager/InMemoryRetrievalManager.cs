// --------------------------------------------------------------------------------------------------------------------
// <copyright file="InMemoryRetrievalManager.cs" company="Eurostat">
//   Date Created : 2013-01-29
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The local retrieval manager provides interfaces to retrieve structures off an in memory storage of the ISdmxObjects.
//   <p />
//   This class is able to updated its cache as if it were a local storage with the interface methods provided by the StructurePersistenceManager.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureretrieval.Manager
{
    using System;
    using System.Collections.Generic;

    using log4net;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
    using Org.Sdmxsource.Sdmx.Api.Manager.Persist;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.StructureRetrieval.Engine;
    using Org.Sdmxsource.Sdmx.Util.Objects;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;

    /// <summary>
    ///     The local retrieval manager provides interfaces to retrieve structures off an in memory storage of the ISdmxObjects.
    ///     <p />
    ///     This class is able to updated its cache as if it were a local storage with the interface methods provided by the StructurePersistenceManager.
    /// </summary>
    public class InMemoryRetrievalManager : ISdmxObjectRetrievalManager, IStructurePersistenceManager
    {
        #region Static Fields

        /// <summary>
        ///     The log.
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(InMemoryRetrievalManager));

        #endregion

        #region Fields

        /// <summary>
        ///     The cross ref control.
        /// </summary>
        private readonly ICrossReferenceRetrievalManager _crossRefControl;

        /// <summary>
        ///     The beans.
        /// </summary>
        private readonly ISdmxObjects _sdmxObjects;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="InMemoryRetrievalManager"/> class.
        ///     Default constructor
        /// </summary>
        public InMemoryRetrievalManager()
        {
            this._sdmxObjects = new SdmxObjectsImpl();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InMemoryRetrievalManager"/> class.
        ///     Create an in memory retrieval manager using a URI as a seed, the URI may reference a file (local or external on the web) or be a SDMX REST query
        /// </summary>
        /// <param name="seed">
        /// The <see cref="IReadableDataLocation"/> which points to structural metadata.
        /// </param>
        /// <param name="structureParsingManager">
        /// The structure Parsing Manager.
        /// </param>
        /// <param name="crossReferenceRetrievalManager">
        /// The cross Reference Retrieval Manager.
        /// </param>
        public InMemoryRetrievalManager(IReadableDataLocation seed, IStructureParsingManager structureParsingManager, ICrossReferenceRetrievalManager crossReferenceRetrievalManager)
        {
            this._sdmxObjects = new SdmxObjectsImpl();
            this._crossRefControl = crossReferenceRetrievalManager;
            if (seed != null)
            {
                this._sdmxObjects = structureParsingManager.ParseStructures(seed).GetStructureObjects(false);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InMemoryRetrievalManager"/> class.
        /// </summary>
        /// <param name="objects">
        /// The beans 0.
        /// </param>
        /// <param name="crossReferenceRetrievalManager">
        /// The cross Reference Retrieval Manager.
        /// </param>
        public InMemoryRetrievalManager(ISdmxObjects objects, ICrossReferenceRetrievalManager crossReferenceRetrievalManager)
        {
            this._sdmxObjects = objects ?? new SdmxObjectsImpl();

            this._crossRefControl = crossReferenceRetrievalManager;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InMemoryRetrievalManager"/> class.
        /// </summary>
        /// <param name="objects">
        /// The beans 0.
        /// </param>
        /// <param name="structureParsingManager">
        /// The structure Parsing Manager.
        /// </param>
        public InMemoryRetrievalManager(ISdmxObjects objects, IStructureParsingManager structureParsingManager)
            : this(objects, (ICrossReferenceRetrievalManager)null)
        {
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Deletes the maintainable structures in the supplied objects
        /// </summary>
        /// <param name="maintainable">
        /// The maintainable.
        /// </param>
        public void DeleteStructure(IMaintainableObject maintainable)
        {
            this._sdmxObjects.RemoveMaintainable(maintainable);
        }

        /// <summary>
        /// The delete structures.
        /// </summary>
        /// <param name="beans0">
        /// The beans 0.
        /// </param>
        public virtual void DeleteStructures(ISdmxObjects beans0)
        {
            foreach (IMaintainableObject currentMaint in beans0.GetAllMaintinables())
            {
                this._sdmxObjects.RemoveMaintainable(currentMaint);
            }
        }

        /// <summary>
        /// The get agency.
        /// </summary>
        /// <param name="id">
        /// The id.
        /// </param>
        /// <returns>
        /// The <see cref="IAgency"/>.
        /// </returns>
        public virtual IAgency GetAgency(string id)
        {
            foreach (IAgency currentAgencyBean in this._sdmxObjects.Agencies)
            {
                if (currentAgencyBean.FullId.Equals(id))
                {
                    return currentAgencyBean;
                }
            }

            return null;
        }

        /// <summary>
        /// The get agency scheme bean.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="IAgencyScheme"/>.
        /// </returns>
        public virtual IAgencyScheme GetAgencySchemeObject(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = MaintainableUtil<IAgencyScheme>.ResolveReference(this._sdmxObjects.AgenciesSchemes, xref);
            return (IAgencyScheme)maint;
        }

        /// <summary>
        /// The get agency scheme beans.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="ISet{IAgencyScheme}"/>.
        /// </returns>
        public virtual ISet<IAgencyScheme> GetAgencySchemeObjects(IMaintainableRefObject xref)
        {
            return this._sdmxObjects.GetAgenciesSchemes(xref);
        }

        /// <summary>
        /// The get attachment constraint.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="IAttachmentConstraintObject"/>.
        /// </returns>
        public virtual IAttachmentConstraintObject GetAttachmentConstraint(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = MaintainableUtil<IAttachmentConstraintObject>.ResolveReference(this._sdmxObjects.AttachmentConstraints, xref);
            return (IAttachmentConstraintObject)maint;
        }

        /// <summary>
        /// The get attachment constraints.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="ISet{IAttachmentConstraintObject}"/>.
        /// </returns>
        public virtual ISet<IAttachmentConstraintObject> GetAttachmentConstraints(IMaintainableRefObject xref)
        {
            return this._sdmxObjects.GetAttachmentConstraints(xref);
        }

        /// <summary>
        /// The get categorisation.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="ICategorisationObject"/>.
        /// </returns>
        public virtual ICategorisationObject GetCategorisation(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = MaintainableUtil<ICategorisationObject>.ResolveReference(this._sdmxObjects.Categorisations, xref);
            return (ICategorisationObject)maint;
        }

        /// <summary>
        /// The get categorisation beans.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<ICategorisationObject> GetCategorisationObjects(IMaintainableRefObject xref)
        {
            return this._sdmxObjects.GetCategorisations(xref);
        }

        /// <summary>
        /// The get category scheme.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="ICategorySchemeObject"/>.
        /// </returns>
        public virtual ICategorySchemeObject GetCategoryScheme(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = MaintainableUtil<ICategorySchemeObject>.ResolveReference(this._sdmxObjects.CategorySchemes, xref);
            return (ICategorySchemeObject)maint;
        }

        /// <summary>
        /// The get category scheme beans.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<ICategorySchemeObject> GetCategorySchemeObjects(IMaintainableRefObject xref)
        {
            return this._sdmxObjects.GetCategorySchemes(xref);
        }

        /// <summary>
        /// The get codelist.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="ICodelistObject"/>.
        /// </returns>
        public virtual ICodelistObject GetCodelist(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = MaintainableUtil<ICodelistObject>.ResolveReference(this._sdmxObjects.Codelists, xref);
            return (ICodelistObject)maint;
        }

        /// <summary>
        /// The get codelist beans.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<ICodelistObject> GetCodelistObjects(IMaintainableRefObject xref)
        {
            return this._sdmxObjects.GetCodelists(xref);
        }

        /// <summary>
        /// The get concept scheme.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="IConceptSchemeObject"/>.
        /// </returns>
        public virtual IConceptSchemeObject GetConceptScheme(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = MaintainableUtil<IConceptSchemeObject>.ResolveReference(this._sdmxObjects.ConceptSchemes, xref);
            return (IConceptSchemeObject)maint;
        }

        /// <summary>
        /// The get concept scheme beans.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IConceptSchemeObject> GetConceptSchemeObjects(IMaintainableRefObject xref)
        {
            return this._sdmxObjects.GetConceptSchemes(xref);
        }

        /// <summary>
        /// The get content constraint.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="IContentConstraintObject"/>.
        /// </returns>
        public virtual IContentConstraintObject GetContentConstraint(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = MaintainableUtil<IContentConstraintObject>.ResolveReference(this._sdmxObjects.ContentConstraintObjects, xref);
            return (IContentConstraintObject)maint;
        }

        /// <summary>
        /// The get content constraints.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IContentConstraintObject> GetContentConstraints(IMaintainableRefObject xref)
        {
            return this._sdmxObjects.GetContentConstraintObjects(xref);
        }

        /// <summary>
        /// The get data consumer scheme bean.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="IDataConsumerScheme"/>.
        /// </returns>
        public virtual IDataConsumerScheme GetDataConsumerSchemeObject(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = MaintainableUtil<IDataConsumerScheme>.ResolveReference(this._sdmxObjects.DataConsumerSchemes, xref);
            return (IDataConsumerScheme)maint;
        }

        /// <summary>
        /// The get data consumer scheme beans.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IDataConsumerScheme> GetDataConsumerSchemeObjects(IMaintainableRefObject xref)
        {
            return this._sdmxObjects.GetDataConsumerSchemes(xref);
        }

        /// <summary>
        /// The get data provider scheme bean.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="IDataProviderScheme"/>.
        /// </returns>
        public virtual IDataProviderScheme GetDataProviderSchemeObject(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = MaintainableUtil<IDataProviderScheme>.ResolveReference(this._sdmxObjects.DataProviderSchemes, xref);
            return (IDataProviderScheme)maint;
        }

        /// <summary>
        /// The get data provider scheme beans.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IDataProviderScheme> GetDataProviderSchemeObjects(IMaintainableRefObject xref)
        {
            return this._sdmxObjects.GetDataProviderSchemes(xref);
        }

        /// <summary>
        /// The get data structure.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="IDataStructureObject"/>.
        /// </returns>
        public virtual IDataStructureObject GetDataStructure(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = MaintainableUtil<IDataStructureObject>.ResolveReference(this._sdmxObjects.DataStructures, xref);
            return (IDataStructureObject)maint;
        }

        /// <summary>
        /// The get data structure beans.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IDataStructureObject> GetDataStructureObjects(IMaintainableRefObject xref)
        {
            return this._sdmxObjects.GetDataStructures(xref);
        }

        /// <summary>
        /// The get dataflow.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="IDataflowObject"/>.
        /// </returns>
        public virtual IDataflowObject GetDataflow(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = MaintainableUtil<IDataflowObject>.ResolveReference(this._sdmxObjects.Dataflows, xref);
            return (IDataflowObject)maint;
        }

        /// <summary>
        /// The get dataflow beans.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IDataflowObject> GetDataflowObjects(IMaintainableRefObject xref)
        {
            return this._sdmxObjects.GetDataflows(xref);
        }

        /// <summary>
        /// The get hierarchic code list.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="IHierarchicalCodelistObject"/>.
        /// </returns>
        public virtual IHierarchicalCodelistObject GetHierarchicCodeList(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = MaintainableUtil<IHierarchicalCodelistObject>.ResolveReference(this._sdmxObjects.HierarchicalCodelists, xref);
            return (IHierarchicalCodelistObject)maint;
        }

        /// <summary>
        /// The get hierarchic code list beans.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IHierarchicalCodelistObject> GetHierarchicCodeListObjects(IMaintainableRefObject xref)
        {
            return this._sdmxObjects.GetHierarchicalCodelists(xref);
        }

        /// <summary>
        /// The get maintainable.
        /// </summary>
        /// <param name="query">
        /// The query.
        /// </param>
        /// <returns>
        /// The <see cref="IMaintainableObject"/>.
        /// </returns>
        /// <exception cref="SdmxNotImplementedException">
        /// </exception>
        public virtual IMaintainableObject GetMaintainable(IStructureReference query)
        {
            IMaintainableRefObject xref = query.MaintainableReference;
            switch (query.MaintainableStructureEnumType.EnumType)
            {
                case SdmxStructureEnumType.AgencyScheme:
                    return this.GetAgencySchemeObject(xref);
                case SdmxStructureEnumType.AttachmentConstraint:
                    return this.GetAttachmentConstraint(xref);
                case SdmxStructureEnumType.ContentConstraint:
                    return this.GetContentConstraint(xref);
                case SdmxStructureEnumType.DataConsumerScheme:
                    return this.GetDataConsumerSchemeObject(xref);
                case SdmxStructureEnumType.DataProviderScheme:
                    return this.GetDataProviderSchemeObject(xref);
                case SdmxStructureEnumType.Categorisation:
                    return this.GetCategorisation(xref);
                case SdmxStructureEnumType.CategoryScheme:
                    return this.GetCategoryScheme(xref);
                case SdmxStructureEnumType.CodeList:
                    return this.GetCodelist(xref);
                case SdmxStructureEnumType.ConceptScheme:
                    return this.GetConceptScheme(xref);
                case SdmxStructureEnumType.Dataflow:
                    return this.GetDataflow(xref);
                case SdmxStructureEnumType.HierarchicalCodelist:
                    return this.GetHierarchicCodeList(xref);
                case SdmxStructureEnumType.Dsd:
                    return this.GetDataStructure(xref);
                case SdmxStructureEnumType.MetadataFlow:
                    return this.GetMetadataflow(xref);
                case SdmxStructureEnumType.Msd:
                    return this.GetMetadataStructure(xref);
                case SdmxStructureEnumType.OrganisationUnitScheme:
                    return this.GetOrganisationUnitScheme(xref);
                case SdmxStructureEnumType.Process:
                    return this.GetProcessObject(xref);
                case SdmxStructureEnumType.ReportingTaxonomy:
                    return this.GetReportingTaxonomy(xref);
                case SdmxStructureEnumType.StructureSet:
                    return this.GetStructureSet(xref);
                case SdmxStructureEnumType.ProvisionAgreement:
                    return this.GetProvisionAgreementObject(xref);
                default:
                    throw new SdmxNotImplementedException(ExceptionCode.Unsupported, query.TargetReference);
            }
        }

        /// <summary>
        /// The get maintainable with references.
        /// </summary>
        /// <param name="query">
        /// The query.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IMaintainableObject> GetMaintainableWithReferences(IStructureReference query)
        {
            ISet<IMaintainableObject> maintainables = this.GetMaintainables(query);
            ISdmxObjects beans0 = new SdmxObjectsImpl();
            beans0.AddIdentifiables(maintainables);
            this.ResolveReferences(beans0);
            return beans0.GetAllMaintinables();
        }

        /// <summary>
        /// The get metadata structure.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="IMetadataStructureDefinitionObject"/>.
        /// </returns>
        public virtual IMetadataStructureDefinitionObject GetMetadataStructure(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = MaintainableUtil<IMetadataStructureDefinitionObject>.ResolveReference(this._sdmxObjects.MetadataStructures, xref);
            return (IMetadataStructureDefinitionObject)maint;
        }

        /// <summary>
        /// The get metadata structure beans.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IMetadataStructureDefinitionObject> GetMetadataStructureObjects(IMaintainableRefObject xref)
        {
            return this._sdmxObjects.GetMetadataStructures(xref);
        }

        /// <summary>
        /// The get metadataflow.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="IMetadataFlow"/>.
        /// </returns>
        public virtual IMetadataFlow GetMetadataflow(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = MaintainableUtil<IMetadataFlow>.ResolveReference(this._sdmxObjects.Metadataflows, xref);
            return (IMetadataFlow)maint;
        }

        /// <summary>
        /// The get metadataflow beans.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IMetadataFlow> GetMetadataflowObjects(IMaintainableRefObject xref)
        {
            return this._sdmxObjects.GetMetadataflows(xref);
        }

        /// <summary>
        ///     Returns a copy of the underlying beans for this retrieval Manager
        /// </summary>
        /// <returns>
        ///     The <see cref="ISdmxObjects" />.
        /// </returns>
        public ISdmxObjects GetObjects()
        {
            return new SdmxObjectsImpl(this._sdmxObjects);
        }

        /// <summary>
        /// The get organisation unit scheme.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="IOrganisationUnitSchemeObject"/>.
        /// </returns>
        public virtual IOrganisationUnitSchemeObject GetOrganisationUnitScheme(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = MaintainableUtil<IOrganisationUnitSchemeObject>.ResolveReference(this._sdmxObjects.OrganisationUnitSchemes, xref);
            return (IOrganisationUnitSchemeObject)maint;
        }

        /// <summary>
        /// The get organisation unit scheme beans.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IOrganisationUnitSchemeObject> GetOrganisationUnitSchemeObjects(IMaintainableRefObject xref)
        {
            return this._sdmxObjects.GetOrganisationUnitSchemes(xref);
        }

        /// <summary>
        /// The get process bean.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="IProcessObject"/>.
        /// </returns>
        public virtual IProcessObject GetProcessObject(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = MaintainableUtil<IProcessObject>.ResolveReference(this._sdmxObjects.Processes, xref);
            return (IProcessObject)maint;
        }

        /// <summary>
        /// The get process beans.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IProcessObject> GetProcessObjects(IMaintainableRefObject xref)
        {
            return this._sdmxObjects.GetProcesses(xref);
        }

        /// <summary>
        /// The get provision agreement bean.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="IProvisionAgreementObject"/>.
        /// </returns>
        public virtual IProvisionAgreementObject GetProvisionAgreementObject(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = MaintainableUtil<IProvisionAgreementObject>.ResolveReference(this._sdmxObjects.ProvisionAgreements, xref);
            return (IProvisionAgreementObject)maint;
        }

        /// <summary>
        /// The get provision agreement beans.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IProvisionAgreementObject> GetProvisionAgreementObjects(IMaintainableRefObject xref)
        {
            return this._sdmxObjects.GetProvisionAgreements(xref);
        }

        /// <summary>
        /// The get reporting taxonomy.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="IReportingTaxonomyObject"/>.
        /// </returns>
        public virtual IReportingTaxonomyObject GetReportingTaxonomy(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = MaintainableUtil<IReportingTaxonomyObject>.ResolveReference(this._sdmxObjects.ReportingTaxonomys, xref);
            return (IReportingTaxonomyObject)maint;
        }

        /// <summary>
        /// The get reporting taxonomy beans.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IReportingTaxonomyObject> GetReportingTaxonomyObjects(IMaintainableRefObject xref)
        {
            return this._sdmxObjects.GetReportingTaxonomys(xref);
        }

        /// <summary>
        /// The get structure set.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="IStructureSetObject"/>.
        /// </returns>
        public virtual IStructureSetObject GetStructureSet(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = MaintainableUtil<IStructureSetObject>.ResolveReference(this._sdmxObjects.StructureSets, xref);
            return (IStructureSetObject)maint;
        }

        /// <summary>
        /// The get structure set beans.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference..
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IStructureSetObject> GetStructureSetObjects(IMaintainableRefObject xref)
        {
            return this._sdmxObjects.GetStructureSets(xref);
        }

        /// <summary>
        /// Saves the maintainable
        /// </summary>
        /// <param name="maintainable">
        /// The maintainable.
        /// </param>
        public void SaveStructure(IMaintainableObject maintainable)
        {
            this._sdmxObjects.AddIdentifiable(maintainable);
        }

        /// <summary>
        /// The save structures.
        /// </summary>
        /// <param name="beans0">
        /// The beans 0.
        /// </param>
        public virtual void SaveStructures(ISdmxObjects beans0)
        {
            this._sdmxObjects.Merge(beans0);
        }

        #endregion

        #region Methods

        /// <summary>
        /// The get maintainables.
        /// </summary>
        /// <param name="query">
        /// The query.
        /// </param>
        /// <returns>
        /// The <see cref="ISet{IMaintainableObject}"/>.
        /// </returns>
        /// <exception cref="SdmxNotImplementedException">
        /// <paramref name="query"/> is not for a maintainable.
        /// </exception>
        private ISet<IMaintainableObject> GetMaintainables(IStructureReference query)
        {
            if (!query.TargetReference.IsMaintainable)
            {
                throw new SdmxNotImplementedException(ExceptionCode.Unsupported, query.TargetReference + " is not maintainable");
            }

            IMaintainableRefObject xref = query.MaintainableReference;
            switch (query.TargetReference.EnumType)
            {
                case SdmxStructureEnumType.AgencyScheme:
                    return new HashSet<IMaintainableObject>(this.GetAgencySchemeObjects(xref));
                case SdmxStructureEnumType.DataConsumerScheme:
                    return new HashSet<IMaintainableObject>(this.GetDataConsumerSchemeObjects(xref));
                case SdmxStructureEnumType.AttachmentConstraint:
                    return new HashSet<IMaintainableObject>(this.GetAttachmentConstraints(xref));
                case SdmxStructureEnumType.ContentConstraint:
                    return new HashSet<IMaintainableObject>(this.GetContentConstraints(xref));
                case SdmxStructureEnumType.DataProviderScheme:
                    return new HashSet<IMaintainableObject>(this.GetDataProviderSchemeObjects(xref));
                case SdmxStructureEnumType.Categorisation:
                    return new HashSet<IMaintainableObject>(this.GetCategorisationObjects(xref));
                case SdmxStructureEnumType.CategoryScheme:
                    return new HashSet<IMaintainableObject>(this.GetCategorySchemeObjects(xref));
                case SdmxStructureEnumType.CodeList:
                    return new HashSet<IMaintainableObject>(this.GetCodelistObjects(xref));
                case SdmxStructureEnumType.ConceptScheme:
                    return new HashSet<IMaintainableObject>(this.GetConceptSchemeObjects(xref));
                case SdmxStructureEnumType.Dataflow:
                    return new HashSet<IMaintainableObject>(this.GetDataflowObjects(xref));
                case SdmxStructureEnumType.HierarchicalCodelist:
                    return new HashSet<IMaintainableObject>(this.GetHierarchicCodeListObjects(xref));
                case SdmxStructureEnumType.Dsd:
                    return new HashSet<IMaintainableObject>(this.GetDataStructureObjects(xref));
                case SdmxStructureEnumType.MetadataFlow:
                    return new HashSet<IMaintainableObject>(this.GetMetadataflowObjects(xref));
                case SdmxStructureEnumType.Msd:
                    return new HashSet<IMaintainableObject>(this.GetMetadataStructureObjects(xref));
                case SdmxStructureEnumType.OrganisationUnitScheme:
                    return new HashSet<IMaintainableObject>(this.GetOrganisationUnitSchemeObjects(xref));
                case SdmxStructureEnumType.Process:
                    return new HashSet<IMaintainableObject>(this.GetProcessObjects(xref));
                case SdmxStructureEnumType.ReportingTaxonomy:
                    return new HashSet<IMaintainableObject>(this.GetReportingTaxonomyObjects(xref));
                case SdmxStructureEnumType.StructureSet:
                    return new HashSet<IMaintainableObject>(this.GetStructureSetObjects(xref));
                case SdmxStructureEnumType.ProvisionAgreement:
                    return new HashSet<IMaintainableObject>(this.GetProvisionAgreementObjects(xref));
                default:
                    throw new SdmxNotImplementedException(ExceptionCode.Unsupported, query.TargetReference);
            }
        }

        /// <summary>
        /// The resolve references.
        /// </summary>
        /// <param name="beans0">
        /// The beans 0.
        /// </param>
        private void ResolveReferences(ISdmxObjects beans0)
        {
            if (this._crossRefControl != null)
            {
                _log.Debug("resolve references for beans use crossRefControl");

                int numberBeansCurrent = -1;

                ISdmxObjects allBeans = beans0;
                ISdmxObjects referencesToResolve = beans0;
                ISdmxObjects newReferencesToResolve = new SdmxObjectsImpl();

                int numberBeansLast;
                do
                {
                    numberBeansLast = numberBeansCurrent;

                    ISet<string> agencyReferences = new HashSet<string>(StringComparer.Ordinal);

                    foreach (IMaintainableObject maint in referencesToResolve.GetAllMaintinables())
                    {
                        agencyReferences.Add(maint.AgencyId);
                        newReferencesToResolve.AddIdentifiables(this._crossRefControl.GetCrossReferencedStructures(maint));

                        foreach (IIdentifiableObject ident in maint.IdentifiableComposites)
                        {
                            newReferencesToResolve.AddIdentifiables(this._crossRefControl.GetCrossReferencedStructures(ident));
                        }
                    }

                    foreach (string currentRef in agencyReferences)
                    {
                        foreach (IAgency acy in this._sdmxObjects.Agencies)
                        {
                            if (acy.FullId.Equals(currentRef))
                            {
                                newReferencesToResolve.AddIdentifiable(acy);
                                break;
                            }
                        }
                    }

                    allBeans.Merge(newReferencesToResolve);
                    referencesToResolve = newReferencesToResolve;
                    numberBeansCurrent = allBeans.GetAllMaintinables().Count;
                }
                while (numberBeansCurrent != numberBeansLast);
            }
            else
            {
                _log.Debug("resolve references for beans create new cross reference resolver engine");
                ICrossReferenceResolverEngine resolver = new CrossReferenceResolverEngineCore();
                IDictionary<IIdentifiableObject, ISet<IIdentifiableObject>> crossReferenceMap = resolver.ResolveReferences(beans0, false, 0, this);

                foreach (var keyValuePair in crossReferenceMap)
                {
                    beans0.AddIdentifiable(keyValuePair.Key);

                    foreach (IIdentifiableObject valueren in keyValuePair.Value)
                    {
                        beans0.AddIdentifiable(valueren);
                    }
                }
            }

            _log.Debug("resolve references complete");
        }

        #endregion
    }
}