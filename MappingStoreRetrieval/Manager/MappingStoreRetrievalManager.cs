namespace Estat.Sri.MappingStoreRetrieval.Manager
{
    using System;
    using System.Collections.Generic;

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
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    public class MappingStoreRetrievalManager : ISdmxMutableObjectRetrievalManager
    {

        private readonly StructureQueryDetail _detail;

        private readonly Database _mappingStoreDB;

        private readonly IRetrievalEngine<ICategorisationMutableObject> _categorisationFromDataflowRetrievalEngine;

        private readonly IRetrievalEngine<ICategorySchemeMutableObject> _categorySchemeRetrievalEngine;

        private readonly IRetrievalEngine<ICodelistMutableObject> _codeListRetrievalEngine;

        private readonly IRetrievalEngine<IConceptSchemeMutableObject> _conceptSchemeRetrievalEngine;
        private readonly IRetrievalEngine<IDataflowMutableObject> _dataflowRetrievalEngine;
        private readonly IRetrievalEngine<IDataStructureMutableObject> _dsdRetrievalEngine;
        private readonly IRetrievalEngine<IHierarchicalCodelistMutableObject> _hclRetrievalEngine;

        /// <summary>
        /// Initializes a new instance of the <see cref="MappingStoreRetrievalManager"/> class. 
        /// </summary>
        /// <param name="detail">
        /// The detail.
        /// </param>
        /// <param name="mappingStoreDB">
        /// The mapping Store DB.
        /// </param>
        /// <param name="allowedDataflows">
        /// The allowed Dataflows.
        /// </param>
        public MappingStoreRetrievalManager(StructureQueryDetail detail, Database mappingStoreDB, ICollection<IMaintainableRefObject> allowedDataflows = null)
        {
            if (mappingStoreDB == null)
            {
                throw new ArgumentNullException("mappingStoreDB");
            }

            if (detail == StructureQueryDetail.Null)
            {
                detail = StructureQueryDetail.Full;
            }

            this._detail = detail;
            this._mappingStoreDB = mappingStoreDB;

            this._categorisationFromDataflowRetrievalEngine = new CategorisationFromDataflowRetrievalEngine(mappingStoreDB, allowedDataflows);
            this._categorySchemeRetrievalEngine = new CategorySchemeRetrievalEngine(mappingStoreDB);
            this._codeListRetrievalEngine = new CodeListRetrievalEngine(mappingStoreDB);
            this._conceptSchemeRetrievalEngine = new ConceptSchemeRetrievalEngine(mappingStoreDB);
            this._dataflowRetrievalEngine = new DataflowRetrievalEngine(mappingStoreDB, allowedDataflows);
            this._dsdRetrievalEngine = new DsdRetrievalEngine(mappingStoreDB);
            this._hclRetrievalEngine = new HierarchicalCodeListRetrievealEngine(mappingStoreDB);
        }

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
        public IAgencySchemeMutableObject GetMutableAgencyScheme(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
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
        public ISet<IAgencySchemeMutableObject> GetMutableAgencySchemeObjects(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Gets a single Categorization, this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// The <see cref="ICategorisationMutableObject"/> .
        /// </returns>
        public ICategorisationMutableObject GetMutableCategorisation(IMaintainableRefObject xref)
        {
            var set = this.GetMutableCategorisationObjects(xref);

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
        public ISet<ICategorisationMutableObject> GetMutableCategorisationObjects(IMaintainableRefObject xref)
        {
            //// TODO Change this when mapping store is modified to host proper categorisation artefacts
            return this._categorisationFromDataflowRetrievalEngine.Retrieve(xref, this._detail);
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
        public ICategorySchemeMutableObject GetMutableCategoryScheme(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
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
        public ISet<ICategorySchemeMutableObject> GetMutableCategorySchemeObjects(IMaintainableRefObject xref)
        {
            return this._categorySchemeRetrievalEngine.Retrieve(xref, this._detail);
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
        public ICodelistMutableObject GetMutableCodelist(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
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
        public ISet<ICodelistMutableObject> GetMutableCodelistObjects(IMaintainableRefObject xref)
        {
            return this._codeListRetrievalEngine.Retrieve(xref, this._detail);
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
        public IConceptSchemeMutableObject GetMutableConceptScheme(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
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
        public ISet<IConceptSchemeMutableObject> GetMutableConceptSchemeObjects(IMaintainableRefObject xref)
        {
            return this._conceptSchemeRetrievalEngine.Retrieve(xref, this._detail);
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
        public IDataConsumerSchemeMutableObject GetMutableDataConsumerScheme(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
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
        public ISet<IDataConsumerSchemeMutableObject> GetMutableDataConsumerSchemeObjects(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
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
        public IDataProviderSchemeMutableObject GetMutableDataProviderScheme(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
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
        public ISet<IDataProviderSchemeMutableObject> GetMutableDataProviderSchemeObjects(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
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
        public IDataStructureMutableObject GetMutableDataStructure(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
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
        public ISet<IDataStructureMutableObject> GetMutableDataStructureObjects(IMaintainableRefObject xref)
        {
            return this._dsdRetrievalEngine.Retrieve(xref, this._detail);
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
        public IDataflowMutableObject GetMutableDataflow(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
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
        public ISet<IDataflowMutableObject> GetMutableDataflowObjects(IMaintainableRefObject xref)
        {
            return this._dataflowRetrievalEngine.Retrieve(xref, this._detail);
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
        public IHierarchicalCodelistMutableObject GetMutableHierarchicCodeList(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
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
        public ISet<IHierarchicalCodelistMutableObject> GetMutableHierarchicCodeListObjects(IMaintainableRefObject xref)
        {
            return this._hclRetrievalEngine.Retrieve(xref, this._detail);
        }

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
            throw new NotImplementedException();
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
        public ISet<IMaintainableMutableObject> GetMutableMaintainableWithReferences(IStructureReference query)
        {
            throw new NotImplementedException();
        }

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
            throw new NotImplementedException();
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
        public IMetadataStructureDefinitionMutableObject GetMutableMetadataStructure(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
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
        public ISet<IMetadataStructureDefinitionMutableObject> GetMutableMetadataStructureObjects(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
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
        public IMetadataFlowMutableObject GetMutableMetadataflow(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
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
        public ISet<IMetadataFlowMutableObject> GetMutableMetadataflowObjects(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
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
        public IOrganisationUnitSchemeMutableObject GetMutableOrganisationUnitScheme(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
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
        public ISet<IOrganisationUnitSchemeMutableObject> GetMutableOrganisationUnitSchemeObjects(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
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
        public IProcessMutableObject GetMutableProcessObject(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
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
        public ISet<IProcessMutableObject> GetMutableProcessObjects(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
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
        public IReportingTaxonomyMutableObject GetMutableReportingTaxonomy(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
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
        public ISet<IReportingTaxonomyMutableObject> GetMutableReportingTaxonomyObjects(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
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
        public IStructureSetMutableObject GetMutableStructureSet(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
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
        public ISet<IStructureSetMutableObject> GetMutableStructureSetObjects(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }
    }
}
