// --------------------------------------------------------------------------------------------------------------------
// <copyright file="InMemoryRetrievalManager.cs" company="EUROSTAT">
//   TODO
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
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Categoryscheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Conceptscheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Datastructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Metadatastructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.StructureRetrieval.Engine;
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
        /// The log.
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(InMemoryRetrievalManager));

        #endregion

        #region Fields

        /// <summary>
        /// The beans.
        /// </summary>
        private readonly ISdmxObjects _beans;

        /// <summary>
        /// The cross ref control.
        /// </summary>
        private static ICrossReferenceRetrievalManager _crossRefControl;

        /// <summary>
        /// The structure parsing manager.
        /// </summary>
        private IStructureParsingManager structureParsingManager = new ;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="InMemoryRetrievalManager"/> class. 
        ///     Default constructor
        /// </summary>
        public InMemoryRetrievalManager()
        {
            this._beans = new SdmxObjectsImpl();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InMemoryRetrievalManager"/> class. 
        /// Create an in memory retrieval manager using a URI as a seed, the URI may reference a file (local or external on the web) or be a SDMX REST query
        /// </summary>
        /// <param name="seed">
        /// </param>
        public InMemoryRetrievalManager(IReadableDataLocation seed)
        {
            this._beans = new SdmxObjectsImpl();
            if (seed != null)
            {
                this._beans = structureParsingManager.ParseStructures(seed).GetStructureBeans(false);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InMemoryRetrievalManager"/> class.
        /// </summary>
        /// <param name="beans0">
        /// The beans 0.
        /// </param>
        /// <param name="crossRefControl1">
        /// The cross ref control 1.
        /// </param>
        public InMemoryRetrievalManager(ISdmxObjects beans0, ICrossReferenceRetrievalManager crossRefControl1)
        {
            this._beans = new SdmxObjectsImpl();
            this._beans = beans0;
            if (this._beans == null)
            {
                this._beans = new SdmxObjectsImpl();
            }

            this._crossRefControl = crossRefControl1;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InMemoryRetrievalManager"/> class.
        /// </summary>
        /// <param name="beans0">
        /// The beans 0.
        /// </param>
        public InMemoryRetrievalManager(ISdmxObjects beans0)
            : this(beans0, null)
        {
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// The delete structures.
        /// </summary>
        /// <param name="beans0">
        /// The beans 0.
        /// </param>
        public virtual void DeleteStructures(ISdmxObjects beans0)
        {
            /* foreach */
            foreach (IMaintainableObject currentMaint  in  beans0.GetAllMaintinables())
            {
                this._beans.RemoveMaintainable(currentMaint);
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
            /* foreach */
            foreach (IAgency currentAgencyBean  in  this._beans.Agencies)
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
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="IAgencyScheme"/>.
        /// </returns>
        public virtual IAgencyScheme GetAgencySchemeBean(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = Util.Objects.MaintainableUtil.ResolveReference(this._beans.AgenciesSchemes, xref);
            return (IAgencyScheme)maint;
        }

        /// <summary>
        /// The get agency scheme beans.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IAgencyScheme> GetAgencySchemeBeans(IMaintainableRefObject xref)
        {
            return this._beans.GetAgenciesSchemes(xref);
        }

        /// <summary>
        /// The get attachment constraint.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="IAttachmentConstraintObject"/>.
        /// </returns>
        public virtual IAttachmentConstraintObject GetAttachmentConstraint(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = Util.Objects.MaintainableUtil.ResolveReference(this._beans.AttachmentConstraints, xref);
            return (IAttachmentConstraintObject)maint;
        }

        /// <summary>
        /// The get attachment constraints.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IAttachmentConstraintObject> GetAttachmentConstraints(IMaintainableRefObject xref)
        {
            return this._beans.GetAttachmentConstraints(xref);
        }

        /// <summary>
        /// Returns a copy of the underlying beans for this retrieval Manager
        /// </summary>
        /// <returns>
        /// The <see cref="ISdmxObjects"/>.
        /// </returns>
        public ISdmxObjects GetBeans()
        {
            return new SdmxObjectsImpl(this._beans);
        }

        /// <summary>
        /// The get categorisation.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ICategorisationObject"/>.
        /// </returns>
        public virtual ICategorisationObject GetCategorisation(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = Util.Objects.MaintainableUtil.ResolveReference(this._beans.Categorisations, xref);
            return (ICategorisationObject)maint;
        }

        /// <summary>
        /// The get categorisation beans.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<ICategorisationObject> GetCategorisationBeans(IMaintainableRefObject xref)
        {
            return this._beans.GetCategorisations(xref);
        }

        /// <summary>
        /// The get category scheme.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ICategorySchemeObject"/>.
        /// </returns>
        public virtual ICategorySchemeObject GetCategoryScheme(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = Util.Objects.MaintainableUtil.ResolveReference(this._beans.CategorySchemes, xref);
            return (ICategorySchemeObject)maint;
        }

        /// <summary>
        /// The get category scheme beans.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<ICategorySchemeObject> GetCategorySchemeBeans(IMaintainableRefObject xref)
        {
            return this._beans.GetCategorySchemes(xref);
        }

        /// <summary>
        /// The get codelist.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ICodelistObject"/>.
        /// </returns>
        public virtual ICodelistObject GetCodelist(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = Util.Objects.MaintainableUtil.ResolveReference(this._beans.Codelists, xref);
            return (ICodelistObject)maint;
        }

        /// <summary>
        /// The get codelist beans.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<ICodelistObject> GetCodelistBeans(IMaintainableRefObject xref)
        {
            return this._beans.GetCodelists(xref);
        }

        /// <summary>
        /// The get concept scheme.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="IConceptSchemeObject"/>.
        /// </returns>
        public virtual IConceptSchemeObject GetConceptScheme(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = Util.Objects.MaintainableUtil.ResolveReference(this._beans.ConceptSchemes, xref);
            return (IConceptSchemeObject)maint;
        }

        /// <summary>
        /// The get concept scheme beans.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IConceptSchemeObject> GetConceptSchemeBeans(IMaintainableRefObject xref)
        {
            return this._beans.GetConceptSchemes(xref);
        }

        /// <summary>
        /// The get content constraint.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="IContentConstraintObject"/>.
        /// </returns>
        public virtual IContentConstraintObject GetContentConstraint(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = Util.Objects.MaintainableUtil.ResolveReference(this._beans.ContentConstraintBeans, xref);
            return (IContentConstraintObject)maint;
        }

        /// <summary>
        /// The get content constraints.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IContentConstraintObject> GetContentConstraints(IMaintainableRefObject xref)
        {
            return this._beans.GetContentConstraintBeans(xref);
        }

        /// <summary>
        /// The get data consumer scheme bean.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="IDataConsumerScheme"/>.
        /// </returns>
        public virtual IDataConsumerScheme GetDataConsumerSchemeBean(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = Util.Objects.MaintainableUtil.ResolveReference(this._beans.DataConsumerSchemes, xref);
            return (IDataConsumerScheme)maint;
        }

        /// <summary>
        /// The get data consumer scheme beans.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IDataConsumerScheme> GetDataConsumerSchemeBeans(IMaintainableRefObject xref)
        {
            return this._beans.GetDataConsumerSchemes(xref);
        }

        /// <summary>
        /// The get data provider scheme bean.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="IDataProviderScheme"/>.
        /// </returns>
        public virtual IDataProviderScheme GetDataProviderSchemeBean(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = Util.Objects.MaintainableUtil.ResolveReference(this._beans.DataProviderSchemes, xref);
            return (IDataProviderScheme)maint;
        }

        /// <summary>
        /// The get data provider scheme beans.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IDataProviderScheme> GetDataProviderSchemeBeans(IMaintainableRefObject xref)
        {
            return this._beans.GetDataProviderSchemes(xref);
        }

        /// <summary>
        /// The get data structure.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="IDataStructureObject"/>.
        /// </returns>
        public virtual IDataStructureObject GetDataStructure(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = Util.Objects.MaintainableUtil.ResolveReference(this._beans.DataStructures, xref);
            return (IDataStructureObject)maint;
        }

        /// <summary>
        /// The get data structure beans.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IDataStructureObject> GetDataStructureBeans(IMaintainableRefObject xref)
        {
            return this._beans.GetDataStructures(xref);
        }

        /// <summary>
        /// The get dataflow.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="IDataflowObject"/>.
        /// </returns>
        public virtual IDataflowObject GetDataflow(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = Util.Objects.MaintainableUtil.ResolveReference(this._beans.Dataflows, xref);
            return (IDataflowObject)maint;
        }

        /// <summary>
        /// The get dataflow beans.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IDataflowObject> GetDataflowBeans(IMaintainableRefObject xref)
        {
            return this._beans.GetDataflows(xref);
        }

        /// <summary>
        /// The get hierarchic code list.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="IHierarchicalCodelistObject"/>.
        /// </returns>
        public virtual IHierarchicalCodelistObject GetHierarchicCodeList(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = Util.Objects.MaintainableUtil.ResolveReference(this._beans.HierarchicalCodelists, xref);
            return (IHierarchicalCodelistObject)maint;
        }

        /// <summary>
        /// The get hierarchic code list beans.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IHierarchicalCodelistObject> GetHierarchicCodeListBeans(IMaintainableRefObject xref)
        {
            return this._beans.GetHierarchicalCodelists(xref);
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
        /// <exception cref="UnsupportedException">
        /// </exception>
        public virtual IMaintainableObject GetMaintainable(IStructureReference query)
        {
            IMaintainableRefObject xref = query.MaintainableReference;
            switch (query.MaintainableStructureType)
            {
                case SdmxStructureEnumType.AgencyScheme:
                    return GetAgencySchemeBean(xref);
                case SdmxStructureEnumType.AttachmentConstraint:
                    return GetAttachmentConstraint(xref);
                case SdmxStructureEnumType.ContentConstraint:
                    return GetContentConstraint(xref);
                case SdmxStructureEnumType.DataConsumerScheme:
                    return GetDataConsumerSchemeBean(xref);
                case SdmxStructureEnumType.DataProviderScheme:
                    return GetDataProviderSchemeBean(xref);
                case SdmxStructureEnumType.Categorisation:
                    return GetCategorisation(xref);
                case SdmxStructureEnumType.CategoryScheme:
                    return GetCategoryScheme(xref);
                case SdmxStructureEnumType.CodeList:
                    return GetCodelist(xref);
                case SdmxStructureEnumType.ConceptScheme:
                    return GetConceptScheme(xref);
                case SdmxStructureEnumType.Dataflow:
                    return GetDataflow(xref);
                case SdmxStructureEnumType.HierarchicalCodelist:
                    return GetHierarchicCodeList(xref);
                case SdmxStructureEnumType.Dsd:
                    return GetDataStructure(xref);
                case SdmxStructureEnumType.MetadataFlow:
                    return GetMetadataflow(xref);
                case SdmxStructureEnumType.Msd:
                    return GetMetadataStructure(xref);
                case SdmxStructureEnumType.OrganisationUnitScheme:
                    return GetOrganisationUnitScheme(xref);
                case SdmxStructureEnumType.Process:
                    return GetProcessBean(xref);
                case SdmxStructureEnumType.ReportingTaxonomy:
                    return GetReportingTaxonomy(xref);
                case SdmxStructureEnumType.StructureSet:
                    return GetStructureSet(xref);
                case SdmxStructureEnumType.ProvisionAgreement:
                    return GetProvisionAgreementBean(xref);
                default:
                    throw new UnsupportedException(ExceptionCode.Unsupported, query.TargetReference);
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
            ISet<IMaintainableObject> maintainables = GetMaintainables(query);
            ISdmxObjects beans0 = new SdmxObjectsImpl();
            beans0.AddIdentifiables(maintainables);
            ResolveReferences(beans0);
            return beans0.GetAllMaintinables();
        }

        /// <summary>
        /// The get metadata structure.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="IMetadataStructureDefinitionObject"/>.
        /// </returns>
        public virtual IMetadataStructureDefinitionObject GetMetadataStructure(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = Util.Objects.MaintainableUtil.ResolveReference(this._beans.MetadataStructures, xref);
            return (IMetadataStructureDefinitionObject)maint;
        }

        /// <summary>
        /// The get metadata structure beans.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IMetadataStructureDefinitionObject> GetMetadataStructureBeans(IMaintainableRefObject xref)
        {
            return this._beans.GetMetadataStructures(xref);
        }

        /// <summary>
        /// The get metadataflow.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="IMetadataFlow"/>.
        /// </returns>
        public virtual IMetadataFlow GetMetadataflow(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = Util.Objects.MaintainableUtil.ResolveReference(this._beans.Metadataflows, xref);
            return (IMetadataFlow)maint;
        }

        /// <summary>
        /// The get metadataflow beans.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IMetadataFlow> GetMetadataflowBeans(IMaintainableRefObject xref)
        {
            return this._beans.GetMetadataflows(xref);
        }

        /// <summary>
        /// The get organisation unit scheme.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="IOrganisationUnitSchemeObject"/>.
        /// </returns>
        public virtual IOrganisationUnitSchemeObject GetOrganisationUnitScheme(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = Util.Objects.MaintainableUtil.ResolveReference(this._beans.OrganisationUnitSchemes, xref);
            return (IOrganisationUnitSchemeObject)maint;
        }

        /// <summary>
        /// The get organisation unit scheme beans.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IOrganisationUnitSchemeObject> GetOrganisationUnitSchemeBeans(IMaintainableRefObject xref)
        {
            return this._beans.GetOrganisationUnitSchemes(xref);
        }

        /// <summary>
        /// The get process bean.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="IProcessObject"/>.
        /// </returns>
        public virtual IProcessObject GetProcessBean(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = Util.Objects.MaintainableUtil.ResolveReference(this._beans.Processes, xref);
            return (IProcessObject)maint;
        }

        /// <summary>
        /// The get process beans.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IProcessObject> GetProcessBeans(IMaintainableRefObject xref)
        {
            return this._beans.GetProcesses(xref);
        }

        /// <summary>
        /// The get provision agreement bean.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="IProvisionAgreementObject"/>.
        /// </returns>
        public virtual IProvisionAgreementObject GetProvisionAgreementBean(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = Util.Objects.MaintainableUtil.ResolveReference(this._beans.ProvisionAgreements, xref);
            return (IProvisionAgreementObject)maint;
        }

        /// <summary>
        /// The get provision agreement beans.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IProvisionAgreementObject> GetProvisionAgreementBeans(IMaintainableRefObject xref)
        {
            return this._beans.GetProvisionAgreements(xref);
        }

        /// <summary>
        /// The get reporting taxonomy.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="IReportingTaxonomyObject"/>.
        /// </returns>
        public virtual IReportingTaxonomyObject GetReportingTaxonomy(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = Util.Objects.MaintainableUtil.ResolveReference(this._beans.ReportingTaxonomys, xref);
            return (IReportingTaxonomyObject)maint;
        }

        /// <summary>
        /// The get reporting taxonomy beans.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IReportingTaxonomyObject> GetReportingTaxonomyBeans(IMaintainableRefObject xref)
        {
            return this._beans.GetReportingTaxonomys(xref);
        }

        /// <summary>
        /// The get structure set.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="IStructureSetObject"/>.
        /// </returns>
        public virtual IStructureSetObject GetStructureSet(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = Util.Objects.MaintainableUtil.ResolveReference(this._beans.StructureSets, xref);
            return (IStructureSetObject)maint;
        }

        /// <summary>
        /// The get structure set beans.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        public virtual ISet<IStructureSetObject> GetStructureSetBeans(IMaintainableRefObject xref)
        {
            return this._beans.GetStructureSets(xref);
        }

        /// <summary>
        /// The save structures.
        /// </summary>
        /// <param name="beans0">
        /// The beans 0.
        /// </param>
        public virtual void SaveStructures(ISdmxObjects beans0)
        {
            this._beans.Merge(beans0);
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
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="UnsupportedException">
        /// </exception>
        private ISet<IMaintainableObject> GetMaintainables(IStructureReference query)
        {
            if (!query.TargetReference.IsMaintainable())
            {
                throw new UnsupportedException(ExceptionCode.Unsupported, query.TargetReference + " is not maintainable");
            }

            IMaintainableRefObject xref = query.MaintainableReference;
            switch (query.TargetReference)
            {
                case SdmxStructureEnumType.AgencyScheme:
                    return GetAgencySchemeBeans(xref);
                case SdmxStructureEnumType.DataConsumerScheme:
                    return GetDataConsumerSchemeBeans(xref);
                case SdmxStructureEnumType.AttachmentConstraint:
                    return GetAttachmentConstraints(xref);
                case SdmxStructureEnumType.ContentConstraint:
                    return GetContentConstraints(xref);
                case SdmxStructureEnumType.DataProviderScheme:
                    return GetDataProviderSchemeBeans(xref);
                case SdmxStructureEnumType.Categorisation:
                    return GetCategorisationBeans(xref);
                case SdmxStructureEnumType.CategoryScheme:
                    return GetCategorySchemeBeans(xref);
                case SdmxStructureEnumType.CodeList:
                    return GetCodelistBeans(xref);
                case SdmxStructureEnumType.ConceptScheme:
                    return GetConceptSchemeBeans(xref);
                case SdmxStructureEnumType.Dataflow:
                    return GetDataflowBeans(xref);
                case SdmxStructureEnumType.HierarchicalCodelist:
                    return GetHierarchicCodeListBeans(xref);
                case SdmxStructureEnumType.Dsd:
                    return GetDataStructureBeans(xref);
                case SdmxStructureEnumType.MetadataFlow:
                    return GetMetadataflowBeans(xref);
                case SdmxStructureEnumType.Msd:
                    return GetMetadataStructureBeans(xref);
                case SdmxStructureEnumType.OrganisationUnitScheme:
                    return GetOrganisationUnitSchemeBeans(xref);
                case SdmxStructureEnumType.Process:
                    return GetProcessBeans(xref);
                case SdmxStructureEnumType.ReportingTaxonomy:
                    return GetReportingTaxonomyBeans(xref);
                case SdmxStructureEnumType.StructureSet:
                    return GetStructureSetBeans(xref);
                case SdmxStructureEnumType.ProvisionAgreement:
                    return GetProvisionAgreementBeans(xref);
                default:
                    throw new UnsupportedException(ExceptionCode.Unsupported, query.TargetReference);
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
            if (_crossRefControl != null)
            {
                _log.Debug("resolve references for beans use crossRefControl");

                int numberBeansCurrent = -1;

                ISdmxObjects allBeans = beans0;
                ISdmxObjects referencesToResolve = beans0;
                ISdmxObjects newReferencesToResolve = new SdmxObjectsImpl();

                int numberBeansLast = allBeans.GetAllMaintinables().Count;
                do
                {
                    numberBeansLast = numberBeansCurrent;

                    ISet<string> agencyReferences = new HashSet<string>();

                    /* foreach */
                    foreach (IMaintainableObject maint  in  referencesToResolve.GetAllMaintinables())
                    {
                        agencyReferences.Add(maint.AgencyId);
                        newReferencesToResolve.AddIdentifiables(_crossRefControl.GetCrossReferencedStructures(maint));

                        /* foreach */
                        foreach (IIdentifiableObject ident  in  maint.IdentifiableComposites)
                        {
                            newReferencesToResolve.AddIdentifiables(_crossRefControl.GetCrossReferencedStructures(ident));
                        }
                    }

                    /* foreach */
                    foreach (string currentRef  in  agencyReferences)
                    {
                        /* foreach */
                        foreach (IAgency acy  in  this._beans.Agencies)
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

                /* foreach */
                foreach (IIdentifiableObject key  in  new HashSet<IIdentifiableObject>(crossReferenceMap.Keys))
                {
                    beans0.AddIdentifiable(key);

                    /* foreach */
                    foreach (IIdentifiableObject valueren  in  (ISet<IIdentifiableObject>)crossReferenceMap.Get(key))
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