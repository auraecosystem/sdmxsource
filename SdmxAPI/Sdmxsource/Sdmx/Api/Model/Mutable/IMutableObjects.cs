// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IMutableObjects.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   MutableObjects is a container for MaintainableMutableObjects
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Datastructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Metadatastructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Process;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;

    #endregion

    /// <summary>
    ///     MutableObjects is a container for MaintainableMutableObjects
    /// </summary>
    public interface IMutableObjects
    {
        // ADD
        #region Public Properties

        /// <summary>
        ///     Gets the agency scheme mutable objects.
        /// </summary>
        ISet<IAgencySchemeMutableObject> AgencySchemeMutableObjects { get; }

        /// <summary>
        ///     Gets all the maintainables
        /// </summary>
        /// <value> </value>
        ISet<IMaintainableMutableObject> AllMaintinables { get; }

        /// <summary>
        ///     Gets the categorisations.
        /// </summary>
        ISet<ICategorisationMutableObject> Categorisations { get; }

        /// <summary>
        ///     Gets the category schemes.
        /// </summary>
        ISet<ICategorySchemeMutableObject> CategorySchemes { get; }

        /// <summary>
        ///     Gets the codelists.
        /// </summary>
        ISet<ICodelistMutableObject> Codelists { get; }

        /// <summary>
        ///     Gets the concept schemes.
        /// </summary>
        ISet<IConceptSchemeMutableObject> ConceptSchemes { get; }

        /// <summary>
        ///     Gets the content constraints.
        /// </summary>
        ISet<IContentConstraintMutableObject> ContentConstraints { get; }

        /// <summary>
        ///     Gets the data consumber scheme mutable objects.
        /// </summary>
        ISet<IDataConsumerSchemeMutableObject> DataConsumberSchemeMutableObjects { get; }

        /// <summary>
        ///     Gets the data provider scheme mutable objects.
        /// </summary>
        ISet<IDataProviderSchemeMutableObject> DataProviderSchemeMutableObjects { get; }

        /// <summary>
        ///     Gets the data structures.
        /// </summary>
        ISet<IDataStructureMutableObject> DataStructures { get; }

        /// <summary>
        ///     Gets the dataflows.
        /// </summary>
        ISet<IDataflowMutableObject> Dataflows { get; }

        /// <summary>
        ///     Gets the hierarchical codelists.
        /// </summary>
        ISet<IHierarchicalCodelistMutableObject> HierarchicalCodelists { get; }

        /// <summary>
        ///     Gets an SDMX objects package containing the immutable objects instances of the mutable objects
        ///     contained within this package
        /// </summary>
        /// <value> </value>
        ISdmxObjects ImmutableObjects { get; }

        /// <summary>
        ///     Gets the metadata structures.
        /// </summary>
        ISet<IMetadataStructureDefinitionMutableObject> MetadataStructures { get; }

        /// <summary>
        ///     Gets the metadataflows.
        /// </summary>
        ISet<IMetadataFlowMutableObject> Metadataflows { get; }

        /// <summary>
        ///     Gets the organisation unit schemes.
        /// </summary>
        ISet<IOrganisationUnitSchemeMutableObject> OrganisationUnitSchemes { get; }

        /// <summary>
        ///     Gets the processes.
        /// </summary>
        ISet<IProcessMutableObject> Processes { get; }

        /// <summary>
        ///     Gets the provisions.
        /// </summary>
        ISet<IProvisionAgreementMutableObject> Provisions { get; }

        /// <summary>
        ///     Gets the registrations.
        /// </summary>
        ISet<IRegistrationMutableObject> Registrations { get; }

        /// <summary>
        ///     Gets the reporting taxonomies.
        /// </summary>
        ISet<IReportingTaxonomyMutableObject> ReportingTaxonomys { get; }

        /// <summary>
        ///     Gets the structure sets.
        /// </summary>
        ISet<IStructureSetMutableObject> StructureSets { get; }

        /// <summary>
        ///     Gets the subscriptions.
        /// </summary>
        ISet<ISubscriptionMutableObject> Subscriptions { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// The add agency scheme.
        /// </summary>
        /// <param name="agencySchemeMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void AddAgencyScheme(IAgencySchemeMutableObject agencySchemeMutableObject);

        // FUNC - implement AttachmentConstraintMutableObject
        // void addAttachmentConstraint(AttachmentConstraintMutableObject agencySchemeMutableObject);

        /// <summary>
        /// The add categorisation.
        /// </summary>
        /// <param name="categorisationMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void AddCategorisation(ICategorisationMutableObject categorisationMutableObject);

        /// <summary>
        /// The add category scheme.
        /// </summary>
        /// <param name="categorySchemeMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void AddCategoryScheme(ICategorySchemeMutableObject categorySchemeMutableObject);

        /// <summary>
        /// The add codelist.
        /// </summary>
        /// <param name="codelistMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void AddCodelist(ICodelistMutableObject codelistMutableObject);

        /// <summary>
        /// The add concept scheme.
        /// </summary>
        /// <param name="conceptSchemeMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void AddConceptScheme(IConceptSchemeMutableObject conceptSchemeMutableObject);

        /// <summary>
        /// The add content constraint.
        /// </summary>
        /// <param name="contentConstraintMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void AddContentConstraint(IContentConstraintMutableObject contentConstraintMutableObject);

        /// <summary>
        /// The add data consumer scheme.
        /// </summary>
        /// <param name="dataConsumerSchemeMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void AddDataConsumerScheme(IDataConsumerSchemeMutableObject dataConsumerSchemeMutableObject);

        /// <summary>
        /// The add data provider scheme.
        /// </summary>
        /// <param name="dataProviderSchemeMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void AddDataProviderScheme(IDataProviderSchemeMutableObject dataProviderSchemeMutableObject);

        /// <summary>
        /// The add data structure.
        /// </summary>
        /// <param name="dataStructureMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void AddDataStructure(IDataStructureMutableObject dataStructureMutableObject);

        /// <summary>
        /// The add dataflow.
        /// </summary>
        /// <param name="dataflowMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void AddDataflow(IDataflowMutableObject dataflowMutableObject);

        /// <summary>
        /// The add hierarchical codelist.
        /// </summary>
        /// <param name="hierarchicalCodelistMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void AddHierarchicalCodelist(IHierarchicalCodelistMutableObject hierarchicalCodelistMutableObject);

        /// <summary>
        /// The add identifiable.
        /// </summary>
        /// <param name="identifiableMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void AddIdentifiable(IIdentifiableMutableObject identifiableMutableObject);

        /// <summary>
        /// Adds an identifiable to the SdmxObjects container.  If the agencySchemeMutableObject is a maintainable
        ///     then it will be added directly into the container.  If the agencySchemeMutableObject is an identifiable that
        ///     has a maintainable ancestor, then the maintainable ancestor will be added to the container,
        ///     and will be retrievable through the respective getter method.
        /// </summary>
        /// <typeparam name="T">The generic type parameter.
        /// </typeparam>
        /// <param name="collection">
        /// The agencySchemeMutableObject.
        /// </param>
        void AddIdentifiables<T>(ICollection<T> collection) where T : IIdentifiableMutableObject;

        /// <summary>
        /// The add metadata flow.
        /// </summary>
        /// <param name="metadataFlowMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void AddMetadataFlow(IMetadataFlowMutableObject metadataFlowMutableObject);

        /// <summary>
        /// The add metadata structure.
        /// </summary>
        /// <param name="metadataStructureDefinitionMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void AddMetadataStructure(IMetadataStructureDefinitionMutableObject metadataStructureDefinitionMutableObject);

        /// <summary>
        /// The add organisation unit scheme.
        /// </summary>
        /// <param name="organisationUnitSchemeMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void AddOrganisationUnitScheme(IOrganisationUnitSchemeMutableObject organisationUnitSchemeMutableObject);

        /// <summary>
        /// The add process.
        /// </summary>
        /// <param name="processMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void AddProcess(IProcessMutableObject processMutableObject);

        /// <summary>
        /// The add provision.
        /// </summary>
        /// <param name="provisionAgreementMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void AddProvision(IProvisionAgreementMutableObject provisionAgreementMutableObject);

        /// <summary>
        /// The add registration.
        /// </summary>
        /// <param name="registrationMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void AddRegistration(IRegistrationMutableObject registrationMutableObject);

        /// <summary>
        /// The add reporting taxonomy.
        /// </summary>
        /// <param name="reportingTaxonomyMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void AddReportingTaxonomy(IReportingTaxonomyMutableObject reportingTaxonomyMutableObject);

        /// <summary>
        /// The add structure set.
        /// </summary>
        /// <param name="structureSetMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void AddStructureSet(IStructureSetMutableObject structureSetMutableObject);

        /// <summary>
        /// The add subscription.
        /// </summary>
        /// <param name="subscriptionMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void AddSubscription(ISubscriptionMutableObject subscriptionMutableObject);

        /// <summary>
        /// Gets all the maintainables of a given type
        /// </summary>
        /// <param name="structureType">Structure type
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/> .
        /// </returns>
        ISet<IMaintainableMutableObject> GetMaintinables(SdmxStructureType structureType);

        // REMOVE

        /// <summary>
        /// The remove agency scheme mutable objects.
        /// </summary>
        /// <param name="agencySchemeMutableObject">
        /// The agency Scheme Mutable Object.
        /// </param>
        void RemoveAgencySchemeMutableObjects(IAgencySchemeMutableObject agencySchemeMutableObject);

        // FUNC - implement AttachmentConstraintMutableObject
        // void removeAttachmentConstraint(AttachmentConstraintMutableObject agencySchemeMutableObject);

        /// <summary>
        /// The remove categorisation.
        /// </summary>
        /// <param name="categorisationMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void RemoveCategorisation(ICategorisationMutableObject categorisationMutableObject);

        /// <summary>
        /// The remove category scheme.
        /// </summary>
        /// <param name="categorySchemeMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void RemoveCategoryScheme(ICategorySchemeMutableObject categorySchemeMutableObject);

        /// <summary>
        /// The remove codelist.
        /// </summary>
        /// <param name="codelistMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void RemoveCodelist(ICodelistMutableObject codelistMutableObject);

        /// <summary>
        /// The remove concept scheme.
        /// </summary>
        /// <param name="conceptSchemeMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void RemoveConceptScheme(IConceptSchemeMutableObject conceptSchemeMutableObject);

        /// <summary>
        /// The remove content constraint.
        /// </summary>
        /// <param name="contentConstraintMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void RemoveContentConstraint(IContentConstraintMutableObject contentConstraintMutableObject);

        /// <summary>
        /// The remove data consumber scheme mutable objects.
        /// </summary>
        /// <param name="dataConsumerSchemeMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void RemoveDataConsumberSchemeMutableObjects(IDataConsumerSchemeMutableObject dataConsumerSchemeMutableObject);

        /// <summary>
        /// The remove data provider scheme mutable objects.
        /// </summary>
        /// <param name="dataProviderSchemeMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void RemoveDataProviderSchemeMutableObjects(IDataProviderSchemeMutableObject dataProviderSchemeMutableObject);

        /// <summary>
        /// The remove data structure.
        /// </summary>
        /// <param name="dataStructureMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void RemoveDataStructure(IDataStructureMutableObject dataStructureMutableObject);

        /// <summary>
        /// The remove dataflow.
        /// </summary>
        /// <param name="dataflowMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void RemoveDataflow(IDataflowMutableObject dataflowMutableObject);

        /// <summary>
        /// The remove hierarchical codelist.
        /// </summary>
        /// <param name="hierarchicalCodelistMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void RemoveHierarchicalCodelist(IHierarchicalCodelistMutableObject hierarchicalCodelistMutableObject);

        /// <summary>
        /// The remove metadata flow.
        /// </summary>
        /// <param name="metadataFlowMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void RemoveMetadataFlow(IMetadataFlowMutableObject metadataFlowMutableObject);

        /// <summary>
        /// The remove metadata structure.
        /// </summary>
        /// <param name="metadataStructureDefinitionMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void RemoveMetadataStructure(IMetadataStructureDefinitionMutableObject metadataStructureDefinitionMutableObject);

        /// <summary>
        /// The remove organisation unit scheme.
        /// </summary>
        /// <param name="organisationUnitSchemeMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void RemoveOrganisationUnitScheme(IOrganisationUnitSchemeMutableObject organisationUnitSchemeMutableObject);

        /// <summary>
        /// The remove process.
        /// </summary>
        /// <param name="processMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void RemoveProcess(IProcessMutableObject processMutableObject);

        /// <summary>
        /// The remove provision.
        /// </summary>
        /// <param name="provisionAgreementMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void RemoveProvision(IProvisionAgreementMutableObject provisionAgreementMutableObject);

        /// <summary>
        /// The remove registration.
        /// </summary>
        /// <param name="registrationMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void RemoveRegistration(IRegistrationMutableObject registrationMutableObject);

        /// <summary>
        /// The remove reporting taxonomy.
        /// </summary>
        /// <param name="reportingTaxonomyMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void RemoveReportingTaxonomy(IReportingTaxonomyMutableObject reportingTaxonomyMutableObject);

        /// <summary>
        /// The remove structure set.
        /// </summary>
        /// <param name="structureSetMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void RemoveStructureSet(IStructureSetMutableObject structureSetMutableObject);

        /// <summary>
        /// The remove subscription.
        /// </summary>
        /// <param name="subscriptionMutableObject">
        /// The agencySchemeMutableObject.
        /// </param>
        void RemoveSubscription(ISubscriptionMutableObject subscriptionMutableObject);

        #endregion
    }
}