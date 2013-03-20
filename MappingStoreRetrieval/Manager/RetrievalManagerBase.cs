// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RetrievalManagerBase.cs" company="Eurostat">
//   Date Created : 2013-03-04
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The retrieval manager base class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.MappingStoreRetrieval.Manager
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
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

    /// <summary>
    ///     The retrieval manager base class.
    /// </summary>
    public abstract class RetrievalManagerBase : ISdmxMutableObjectRetrievalManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Gets a single Agency Scheme, this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// The <see cref="IAgencySchemeMutableObject"/> .
        /// </returns>
        public abstract IAgencySchemeMutableObject GetMutableAgencyScheme(IMaintainableRefObject xref);

        /// <summary>
        /// Gets AgencySchemeMutableObject that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all CodelistObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public abstract ISet<IAgencySchemeMutableObject> GetMutableAgencySchemeObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Gets a single Categorization, this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// The <see cref="ICategorisationMutableObject"/> .
        /// </returns>
        public abstract ICategorisationMutableObject GetMutableCategorisation(IMaintainableRefObject xref);

        /// <summary>
        /// Gets CategorisationObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all CodelistObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public abstract ISet<ICategorisationMutableObject> GetMutableCategorisationObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Gets a single CategoryScheme , this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// The <see cref="ICategorySchemeMutableObject"/> .
        /// </returns>
        public abstract ICategorySchemeMutableObject GetMutableCategoryScheme(IMaintainableRefObject xref);

        /// <summary>
        /// Gets CategorySchemeObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all CategorySchemeObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public abstract ISet<ICategorySchemeMutableObject> GetMutableCategorySchemeObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Gets a single CodeList , this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// The <see cref="ICodelistMutableObject"/> .
        /// </returns>
        public abstract ICodelistMutableObject GetMutableCodelist(IMaintainableRefObject xref);

        /// <summary>
        /// Gets CodelistObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all CodelistObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public abstract ISet<ICodelistMutableObject> GetMutableCodelistObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Gets a single ConceptScheme , this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// The <see cref="IConceptSchemeMutableObject"/> .
        /// </returns>
        public abstract IConceptSchemeMutableObject GetMutableConceptScheme(IMaintainableRefObject xref);

        /// <summary>
        /// Gets ConceptSchemeObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all ConceptSchemeObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public abstract ISet<IConceptSchemeMutableObject> GetMutableConceptSchemeObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Gets a single data consumer scheme, this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// The <see cref="IDataConsumerSchemeMutableObject"/> .
        /// </returns>
        public abstract IDataConsumerSchemeMutableObject GetMutableDataConsumerScheme(IMaintainableRefObject xref);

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
        public abstract IContentConstraintMutableObject GetMutableContentConstraint(IMaintainableRefObject xref);

        /// <summary>
        /// Returns ContentConstraintBeans that match the parameters in the ref bean.  If the ref bean is null or 
        /// has no attributes set, then this will be interpreted as a search for all ContentConstraintObjects
        /// </summary>
        /// <param name="xref">the reference object defining the search parameters, can be empty or null</param>
        /// <returns>list of objects that match the search criteria</returns>
        public abstract ISet<IContentConstraintMutableObject> GetMutableContentConstraintObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Gets DataConsumerSchemeMutableObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all CodelistObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public abstract ISet<IDataConsumerSchemeMutableObject> GetMutableDataConsumerSchemeObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Gets a single Data Provider Scheme, this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// The <see cref="IDataProviderSchemeMutableObject"/> .
        /// </returns>
        public abstract IDataProviderSchemeMutableObject GetMutableDataProviderScheme(IMaintainableRefObject xref);

        /// <summary>
        /// Gets DataProviderSchemeMutableObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all CodelistObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public abstract ISet<IDataProviderSchemeMutableObject> GetMutableDataProviderSchemeObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Gets a single DataStructure.
        ///     This expects the ref object either to contain a URN or all the attributes required to uniquely identify the object.
        ///     If version information is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// The <see cref="IDataStructureMutableObject"/> .
        /// </returns>
        public abstract IDataStructureMutableObject GetMutableDataStructure(IMaintainableRefObject xref);

        /// <summary>
        /// Gets DataStructureObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all dataStructureObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public abstract ISet<IDataStructureMutableObject> GetMutableDataStructureObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Gets a single Dataflow , this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// The <see cref="IDataflowMutableObject"/> .
        /// </returns>
        public abstract IDataflowMutableObject GetMutableDataflow(IMaintainableRefObject xref);

        /// <summary>
        /// Gets DataflowObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all DataflowObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public abstract ISet<IDataflowMutableObject> GetMutableDataflowObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Gets a single HierarchicCodeList , this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// The <see cref="IHierarchicalCodelistMutableObject"/> .
        /// </returns>
        public abstract IHierarchicalCodelistMutableObject GetMutableHierarchicCodeList(IMaintainableRefObject xref);

        /// <summary>
        /// Gets HierarchicalCodelistObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all HierarchicalCodelistObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public abstract ISet<IHierarchicalCodelistMutableObject> GetMutableHierarchicCodeListObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Gets a set of maintainable objects which includes the maintainable being queried for, defined by the StructureQueryObject parameter.
        ///     <p/>
        ///     Expects only ONE maintainable to be returned from this query
        /// </summary>
        /// <param name="query">
        /// The query.
        /// </param>
        /// <returns>
        /// The <see cref="IMaintainableMutableObject"/> .
        /// </returns>
        public IMaintainableMutableObject GetMutableMaintainable(IStructureReference query)
        {
            IMaintainableRefObject xref = query.MaintainableReference;
            switch (query.MaintainableStructureEnumType.EnumType)
            {
                case SdmxStructureEnumType.AgencyScheme:
                    return this.GetMutableAgencyScheme(xref);
                case SdmxStructureEnumType.DataConsumerScheme:
                    return this.GetMutableDataConsumerScheme(xref);
                case SdmxStructureEnumType.DataProviderScheme:
                    return this.GetMutableDataProviderScheme(xref);
                case SdmxStructureEnumType.Categorisation:
                    return this.GetMutableCategorisation(xref);
                case SdmxStructureEnumType.CategoryScheme:
                    return this.GetMutableCategoryScheme(xref);
                case SdmxStructureEnumType.CodeList:
                    return this.GetMutableCodelist(xref);
                case SdmxStructureEnumType.ConceptScheme:
                    return this.GetMutableConceptScheme(xref);
                case SdmxStructureEnumType.Dataflow:
                    return this.GetMutableDataflow(xref);
                case SdmxStructureEnumType.HierarchicalCodelist:
                    return this.GetMutableHierarchicCodeList(xref);
                case SdmxStructureEnumType.Dsd:
                    return this.GetMutableDataStructure(xref);
                case SdmxStructureEnumType.MetadataFlow:
                    return this.GetMutableMetadataflow(xref);
                case SdmxStructureEnumType.Msd:
                    return this.GetMutableMetadataStructure(xref);
                case SdmxStructureEnumType.OrganisationUnitScheme:
                    return this.GetMutableOrganisationUnitScheme(xref);
                case SdmxStructureEnumType.Process:
                    return this.GetMutableProcessObject(xref);
                case SdmxStructureEnumType.ReportingTaxonomy:
                    return this.GetMutableReportingTaxonomy(xref);
                case SdmxStructureEnumType.StructureSet:
                    return this.GetMutableStructureSet(xref);
                case SdmxStructureEnumType.ProvisionAgreement:
                    return this.GetMutableProvisionAgreement(xref);
                case SdmxStructureEnumType.ContentConstraint:
                    return this.GetMutableContentConstraint(xref);
                default:
                    throw new UnsupportedException(ExceptionCode.Unsupported, query.TargetReference);
            }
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
        public abstract ISet<IMaintainableMutableObject> GetMutableMaintainableWithReferences(IStructureReference query);

        /// <summary>
        /// Gets a set of maintainable objects which includes the maintainable being queried for, defined by the StructureQueryObject parameter.
        /// </summary>
        /// <param name="query">
        /// The query.
        /// </param>
        /// <returns>
        /// The <see cref="ISet{IMaintainableMutableObject}"/> .
        /// </returns>
        public ISet<IMaintainableMutableObject> GetMutableMaintainables(IStructureReference query)
        {
            IMaintainableRefObject xref = query.MaintainableReference;
            switch (query.MaintainableStructureEnumType.EnumType)
            {
                case SdmxStructureEnumType.AgencyScheme:
                    return new HashSet<IMaintainableMutableObject>(this.GetMutableAgencySchemeObjects(xref));
                case SdmxStructureEnumType.DataConsumerScheme:
                    return new HashSet<IMaintainableMutableObject>(this.GetMutableDataConsumerSchemeObjects(xref));
                case SdmxStructureEnumType.DataProviderScheme:
                    return new HashSet<IMaintainableMutableObject>(this.GetMutableDataProviderSchemeObjects(xref));
                case SdmxStructureEnumType.Categorisation:
                    return new HashSet<IMaintainableMutableObject>(this.GetMutableCategorisationObjects(xref));
                case SdmxStructureEnumType.CategoryScheme:
                    return new HashSet<IMaintainableMutableObject>(this.GetMutableCategorySchemeObjects(xref));
                case SdmxStructureEnumType.CodeList:
                    return new HashSet<IMaintainableMutableObject>(this.GetMutableCodelistObjects(xref));
                case SdmxStructureEnumType.ConceptScheme:
                    return new HashSet<IMaintainableMutableObject>(this.GetMutableConceptSchemeObjects(xref));
                case SdmxStructureEnumType.Dataflow:
                    return new HashSet<IMaintainableMutableObject>(this.GetMutableDataflowObjects(xref));
                case SdmxStructureEnumType.HierarchicalCodelist:
                    return new HashSet<IMaintainableMutableObject>(this.GetMutableHierarchicCodeListObjects(xref));
                case SdmxStructureEnumType.Dsd:
                    return new HashSet<IMaintainableMutableObject>(this.GetMutableDataStructureObjects(xref));
                case SdmxStructureEnumType.MetadataFlow:
                    return new HashSet<IMaintainableMutableObject>(this.GetMutableMetadataflowObjects(xref));
                case SdmxStructureEnumType.Msd:
                    return new HashSet<IMaintainableMutableObject>(this.GetMutableMetadataStructureObjects(xref));
                case SdmxStructureEnumType.OrganisationUnitScheme:
                    return new HashSet<IMaintainableMutableObject>(this.GetMutableOrganisationUnitSchemeObjects(xref));
                case SdmxStructureEnumType.Process:
                    return new HashSet<IMaintainableMutableObject>(this.GetMutableProcessObjects(xref));
                case SdmxStructureEnumType.ReportingTaxonomy:
                    return new HashSet<IMaintainableMutableObject>(this.GetMutableReportingTaxonomyObjects(xref));
                case SdmxStructureEnumType.StructureSet:
                    return new HashSet<IMaintainableMutableObject>(this.GetMutableStructureSetObjects(xref));
                case SdmxStructureEnumType.ProvisionAgreement:
                    return new HashSet<IMaintainableMutableObject>(this.GetMutableProvisionAgreementBeans(xref));
                case SdmxStructureEnumType.ContentConstraint:
                    return new HashSet<IMaintainableMutableObject>(this.GetMutableContentConstraintObjects(xref));
                default:
                    throw new UnsupportedException(ExceptionCode.Unsupported, query.TargetReference);
            }
        }

        /// <summary>
        /// Gets a single MetadataStructure , this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// The <see cref="IMetadataStructureDefinitionMutableObject"/> .
        /// </returns>
        public abstract IMetadataStructureDefinitionMutableObject GetMutableMetadataStructure(IMaintainableRefObject xref);

        /// <summary>
        /// Gets MetadataStructureObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all MetadataStructureObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public abstract ISet<IMetadataStructureDefinitionMutableObject> GetMutableMetadataStructureObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Gets a single Metadataflow , this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// The <see cref="IMetadataFlowMutableObject"/> .
        /// </returns>
        public abstract IMetadataFlowMutableObject GetMutableMetadataflow(IMaintainableRefObject xref);

        /// <summary>
        /// Gets MetadataFlowObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all MetadataFlowObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public abstract ISet<IMetadataFlowMutableObject> GetMutableMetadataflowObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Gets a single organisation scheme, this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// The <see cref="IOrganisationUnitSchemeMutableObject"/> .
        /// </returns>
        public abstract IOrganisationUnitSchemeMutableObject GetMutableOrganisationUnitScheme(IMaintainableRefObject xref);

        /// <summary>
        /// Gets OrganisationUnitSchemeMutableObject that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all OrganisationUnitSchemeMutableObject
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public abstract ISet<IOrganisationUnitSchemeMutableObject> GetMutableOrganisationUnitSchemeObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Gets a process @object, this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// The <see cref="IProcessMutableObject"/> .
        /// </returns>
        public abstract IProcessMutableObject GetMutableProcessObject(IMaintainableRefObject xref);

        /// <summary>
        /// Gets ProcessObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all IProcessObject
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public abstract ISet<IProcessMutableObject> GetMutableProcessObjects(IMaintainableRefObject xref);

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
        public abstract IProvisionAgreementMutableObject GetMutableProvisionAgreement(IMaintainableRefObject xref);

        /// <summary>
        /// Returns ProvisionAgreement beans that match the parameters in the ref bean. If the ref bean is null or 
        /// has no attributes set, then this will be interpreted as a search for all ProvisionAgreement beans.
        /// </summary>
        /// <param name="xref">the reference object defining the search parameters, can be empty or null</param>
        /// <returns>list of objects that match the search criteria</returns>
        public abstract ISet<IProvisionAgreementMutableObject> GetMutableProvisionAgreementBeans(IMaintainableRefObject xref);

        /// <summary>
        /// Gets a reporting taxonomy @object, this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// The <see cref="IReportingTaxonomyMutableObject"/> .
        /// </returns>
        public abstract IReportingTaxonomyMutableObject GetMutableReportingTaxonomy(IMaintainableRefObject xref);

        /// <summary>
        /// Gets ReportingTaxonomyObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all ReportingTaxonomyObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public abstract ISet<IReportingTaxonomyMutableObject> GetMutableReportingTaxonomyObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Gets a structure set @object, this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// The <see cref="IStructureSetMutableObject"/> .
        /// </returns>
        public abstract IStructureSetMutableObject GetMutableStructureSet(IMaintainableRefObject xref);

        /// <summary>
        /// Gets StructureSetObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all StructureSetObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <returns>
        /// list of sdmxObjects that match the search criteria
        /// </returns>
        public abstract ISet<IStructureSetMutableObject> GetMutableStructureSetObjects(IMaintainableRefObject xref);

        #endregion
    }
}