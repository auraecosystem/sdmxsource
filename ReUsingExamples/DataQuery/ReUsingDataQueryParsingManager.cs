// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ReUsingDataQueryParsingManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The re using data query parsing manager.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace ReUsingExamples.DataQuery
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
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
    using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
    using Org.Sdmxsource.Util.Io;

    /// <summary>
    /// The re using data query parsing manager.
    /// </summary>
    public static class ReUsingDataQueryParsingManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// The main.
        /// </summary>
        /// <param name="args">
        /// The args.
        /// </param>
        public static void Main(string[] args)
        {
            // 1. initialize the ISdmxObjectRetrievalManager we will use for retrieving Dataflow and DSD. 
            // Depending on the implementation, they could be retrieved from the registry or mapping store.
            // but in this example we used a simple implementation which retrieves them from files.
            ISdmxObjectRetrievalManager retrievalManager = new TestRetrievalManager("ESTAT+SSTSCONS_PROD_M+2.0.xml", "ESTAT+STS+2.0.xml");

            // 2. initialize the IDataQueryParseManager implementation. 
            IDataQueryParseManager parseManager = new DataQueryParseManager(SdmxSchemaEnumType.VersionTwo);

            // 3. Create a IReadableDataLocation. Since we work with files we use the FileReadableDataLocation implementation.
            IList<IDataQuery> buildDataQuery;
            using (IReadableDataLocation readable = new FileReadableDataLocation("query.xml"))
            {
                // 4. we call BuildDataQuery to process the query.xml and get a list of IDataQuery
                buildDataQuery = parseManager.BuildDataQuery(readable, retrievalManager);
            }

            // below we print to console the contents of each IDataQuery
            foreach (var dataQuery in buildDataQuery)
            {
                Console.WriteLine("Dataflow: {0}", dataQuery.Dataflow.Id);
                Console.WriteLine("DSD: {0}", dataQuery.DataStructure.Id);
                Console.WriteLine("Maximum number of observations (DefaultLimit): {0}", dataQuery.FirstNObservations);
                Console.WriteLine("Has selections: {0}", dataQuery.HasSelections());
                Console.WriteLine("(");
                foreach (var selectionGroup in dataQuery.SelectionGroups)
                {
                    if (selectionGroup.DateFrom != null)
                    {
                        Console.WriteLine("\tPeriod from {0}", selectionGroup.DateFrom);
                        Console.WriteLine(" AND ");
                    }

                    if (selectionGroup.DateTo != null)
                    {
                        Console.WriteLine("\tPeriod to {0}", selectionGroup.DateTo);
                        Console.WriteLine(" AND ");
                    }

                    foreach (var selection in selectionGroup.Selections)
                    {
                        var s = selection.HasMultipleValues ? string.Join(" OR ", selection.Values) : selection.Value;
                        Console.WriteLine("{0} = ( {1} )", selection.ComponentId, s);
                        Console.WriteLine(" AND ");
                    }
                }
            }
        }

        #endregion

        /// <summary>
        ///     This is just an example retrieval manager. Normally a <see cref="ISdmxObjectRetrievalManager" /> implementation that retrieves structures
        ///     from structural metadata sources such the Registry or SDMX-RI Mapping Store should be used.
        /// </summary>
        private class TestRetrievalManager : ISdmxObjectRetrievalManager
        {
            #region Fields

            /// <summary>
            ///     The parsing manager.
            /// </summary>
            private readonly IStructureParsingManager _parsingManager = new StructureParsingManager(SdmxSchemaEnumType.VersionTwo);

            /// <summary>
            ///     The sdmx objects.
            /// </summary>
            private readonly ISdmxObjects _sdmxObjects;

            #endregion

            #region Constructors and Destructors

            /// <summary>
            /// Initializes a new instance of the <see cref="TestRetrievalManager"/> class.
            /// </summary>
            /// <param name="dataflowFile">
            /// The dataflow file.
            /// </param>
            /// <param name="dsdFile">
            /// The DSD (KeyFamily/Data Structure Definition) file.
            /// </param>
            public TestRetrievalManager(string dataflowFile, string dsdFile)
            {
                using (var readable = new FileReadableDataLocation(dsdFile))
                {
                    this._sdmxObjects = this._parsingManager.ParseStructures(readable).GetStructureObjects(false);
                }

                using (var readable = new FileReadableDataLocation(dataflowFile))
                {
                    this._sdmxObjects.Merge(this._parsingManager.ParseStructures(readable).GetStructureObjects(false));
                }
            }

            #endregion

            #region Public Methods and Operators

            /// <summary>
            /// Gets the agency with the given Id
            /// </summary>
            /// <param name="id">
            /// The id parameter.
            /// </param>
            /// <returns>
            /// The <see cref="IAgency"/> .
            /// </returns>
            public IAgency GetAgency(string id)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Gets a single agency scheme , this expects the ref object to contain
            ///     all the attributes required to uniquely identify the object.  If version information
            ///     is missing then the latest version is assumed.
            /// </summary>
            /// <param name="xref">
            /// The <see cref="IMaintainableRefObject"/>
            /// </param>
            /// <returns>
            /// The <see cref="IAgencyScheme"/> .
            /// </returns>
            public IAgencyScheme GetAgencySchemeObject(IMaintainableRefObject xref)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Returns the agency scheme beans.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The set of requested objects.
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IAgencyScheme> GetAgencySchemeObjects(IMaintainableRefObject xref)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Returns the attachment constraint.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The <see cref="IAttachmentConstraintObject"/>.
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IAttachmentConstraintObject GetAttachmentConstraint(IMaintainableRefObject xref)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Returns the attachment constraints.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The set of requested objects.
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IAttachmentConstraintObject> GetAttachmentConstraints(IMaintainableRefObject xref)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Returns the categorisation.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The <see cref="ICategorisationObject"/>.
            /// </returns>
            public ICategorisationObject GetCategorisation(IMaintainableRefObject xref)
            {
                ISet<ICategorisationObject> objects = this._sdmxObjects.GetCategorisations(xref);
                return objects.FirstOrDefault();
            }

            /// <summary>
            /// Returns the categorisation beans.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The set of requested objects.
            /// </returns>
            public ISet<ICategorisationObject> GetCategorisationObjects(IMaintainableRefObject xref)
            {
                return this._sdmxObjects.GetCategorisations(xref);
            }

            /// <summary>
            /// Returns the category scheme.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The <see cref="ICategorySchemeObject"/>.
            /// </returns>
            public ICategorySchemeObject GetCategoryScheme(IMaintainableRefObject xref)
            {
                ISet<ICategorySchemeObject> objects = this._sdmxObjects.GetCategorySchemes(xref);
                return objects.FirstOrDefault();
            }

            /// <summary>
            /// Returns the category scheme beans.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The set of requested objects.
            /// </returns>
            public ISet<ICategorySchemeObject> GetCategorySchemeObjects(IMaintainableRefObject xref)
            {
                return this._sdmxObjects.GetCategorySchemes(xref);
            }

            /// <summary>
            /// Returns the codelist.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The <see cref="ICodelistObject"/>.
            /// </returns>
            public ICodelistObject GetCodelist(IMaintainableRefObject xref)
            {
                ISet<ICodelistObject> objects = this._sdmxObjects.GetCodelists(xref);
                return objects.FirstOrDefault();
            }

            /// <summary>
            /// Returns the codelist beans.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The set of requested objects.
            /// </returns>
            public ISet<ICodelistObject> GetCodelistObjects(IMaintainableRefObject xref)
            {
                return this._sdmxObjects.GetCodelists(xref);
            }

            /// <summary>
            /// Returns the concept scheme.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The <see cref="IConceptSchemeObject"/>.
            /// </returns>
            public IConceptSchemeObject GetConceptScheme(IMaintainableRefObject xref)
            {
                ISet<IConceptSchemeObject> objects = this._sdmxObjects.GetConceptSchemes(xref);
                return objects.FirstOrDefault();
            }

            /// <summary>
            /// Returns the concept scheme beans.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The set of requested objects.
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IConceptSchemeObject> GetConceptSchemeObjects(IMaintainableRefObject xref)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Returns the content constraint.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The <see cref="IContentConstraintObject"/>.
            /// </returns>
            public IContentConstraintObject GetContentConstraint(IMaintainableRefObject xref)
            {
                ISet<IContentConstraintObject> objects = this._sdmxObjects.GetContentConstraintObjects(xref);
                return objects.FirstOrDefault();
            }

            /// <summary>
            /// Returns the content constraints.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The set of requested objects.
            /// </returns>
            public ISet<IContentConstraintObject> GetContentConstraints(IMaintainableRefObject xref)
            {
                return this._sdmxObjects.GetContentConstraintObjects(xref);
            }

            /// <summary>
            /// Returns the data consumer scheme bean.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The <see cref="IDataConsumerScheme"/>.
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IDataConsumerScheme GetDataConsumerSchemeObject(IMaintainableRefObject xref)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Returns the data consumer scheme beans.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The set of requested objects.
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IDataConsumerScheme> GetDataConsumerSchemeObjects(IMaintainableRefObject xref)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Returns the data provider scheme bean.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The <see cref="IDataProviderScheme"/>.
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IDataProviderScheme GetDataProviderSchemeObject(IMaintainableRefObject xref)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Returns the data provider scheme beans.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The set of requested objects.
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IDataProviderScheme> GetDataProviderSchemeObjects(IMaintainableRefObject xref)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Returns the data structure.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The <see cref="IDataStructureObject"/>.
            /// </returns>
            public IDataStructureObject GetDataStructure(IMaintainableRefObject xref)
            {
                ISet<IDataStructureObject> objects = this._sdmxObjects.GetDataStructures(xref);
                return objects.FirstOrDefault();
            }

            /// <summary>
            /// Returns the data structure beans.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The set of requested objects.
            /// </returns>
            public ISet<IDataStructureObject> GetDataStructureObjects(IMaintainableRefObject xref)
            {
                return this._sdmxObjects.GetDataStructures(xref);
            }

            /// <summary>
            /// Returns the dataflow.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The <see cref="IDataflowObject"/>.
            /// </returns>
            public IDataflowObject GetDataflow(IMaintainableRefObject xref)
            {
                ISet<IDataflowObject> dataflowObjects = this._sdmxObjects.GetDataflows(xref);
                return dataflowObjects.FirstOrDefault();
            }

            /// <summary>
            /// Returns the dataflow beans.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The set of requested objects.
            /// </returns>
            public ISet<IDataflowObject> GetDataflowObjects(IMaintainableRefObject xref)
            {
                return this._sdmxObjects.GetDataflows(xref);
            }

            /// <summary>
            /// Returns the hierarchic code list.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The <see cref="IHierarchicalCodelistObject"/>.
            /// </returns>
            public IHierarchicalCodelistObject GetHierarchicCodeList(IMaintainableRefObject xref)
            {
                ISet<IHierarchicalCodelistObject> objects = this._sdmxObjects.GetHierarchicalCodelists(xref);
                return objects.FirstOrDefault();
            }

            /// <summary>
            /// Returns the hierarchic code list beans.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The set of requested objects.
            /// </returns>
            public ISet<IHierarchicalCodelistObject> GetHierarchicCodeListObjects(IMaintainableRefObject xref)
            {
                return this._sdmxObjects.GetHierarchicalCodelists(xref);
            }

            /// <summary>
            /// Returns the maintainable.
            /// </summary>
            /// <param name="query">
            /// The query.
            /// </param>
            /// <returns>
            /// The <see cref="IMaintainableObject"/>.
            /// </returns>
            /// <exception cref="SdmxNotImplementedException">
            /// Unsupported query
            /// </exception>
            public IMaintainableObject GetMaintainable(IStructureReference query)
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
            /// Returns the maintainable with references.
            /// </summary>
            /// <param name="query">
            /// The query.
            /// </param>
            /// <returns>
            /// The set of requested objects.
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IMaintainableObject> GetMaintainableWithReferences(IStructureReference query)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Returns the metadata structure.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The <see cref="IMetadataStructureDefinitionObject"/>.
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IMetadataStructureDefinitionObject GetMetadataStructure(IMaintainableRefObject xref)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Returns the metadata structure beans.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The set of requested objects.
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IMetadataStructureDefinitionObject> GetMetadataStructureObjects(IMaintainableRefObject xref)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Returns the metadataflow.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The <see cref="IMetadataFlow"/>.
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IMetadataFlow GetMetadataflow(IMaintainableRefObject xref)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Returns the metadataflow beans.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The set of requested objects.
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IMetadataFlow> GetMetadataflowObjects(IMaintainableRefObject xref)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Returns the organisation unit scheme.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The <see cref="IOrganisationUnitSchemeObject"/>.
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IOrganisationUnitSchemeObject GetOrganisationUnitScheme(IMaintainableRefObject xref)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Returns the organisation unit scheme beans.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The set of requested objects.
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IOrganisationUnitSchemeObject> GetOrganisationUnitSchemeObjects(IMaintainableRefObject xref)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Returns the process bean.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The <see cref="IProcessObject"/>.
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IProcessObject GetProcessObject(IMaintainableRefObject xref)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Returns the process beans.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The set of requested objects.
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IProcessObject> GetProcessObjects(IMaintainableRefObject xref)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Returns the provision agreement bean.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The <see cref="IProvisionAgreementObject"/>.
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IProvisionAgreementObject GetProvisionAgreementObject(IMaintainableRefObject xref)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Returns the provision agreement beans.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The set of requested objects.
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IProvisionAgreementObject> GetProvisionAgreementObjects(IMaintainableRefObject xref)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Returns the reporting taxonomy.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The <see cref="IReportingTaxonomyObject"/>.
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IReportingTaxonomyObject GetReportingTaxonomy(IMaintainableRefObject xref)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Returns the reporting taxonomy beans.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The set of requested objects.
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IReportingTaxonomyObject> GetReportingTaxonomyObjects(IMaintainableRefObject xref)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Returns the structure set.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The <see cref="IStructureSetObject"/>.
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IStructureSetObject GetStructureSet(IMaintainableRefObject xref)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Returns the structure set beans.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <returns>
            /// The set of requested objects.
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IStructureSetObject> GetStructureSetObjects(IMaintainableRefObject xref)
            {
                throw new NotImplementedException();
            }

            #endregion
        }
    }
}