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
    using Org.Sdmxsource.Sdmx.Structureretrieval.Manager;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;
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
            IStructureParsingManager parsingManager = new StructureParsingManager();
            ISdmxObjects objects = new SdmxObjectsImpl();
            using (IReadableDataLocation location = new FileReadableDataLocation("ESTAT+STS+2.0.xml"))
            {
                objects.Merge(parsingManager.ParseStructures(location).GetStructureObjects(false));
            }

            using (IReadableDataLocation location = new FileReadableDataLocation("ESTAT+SSTSCONS_PROD_M+2.0.xml"))
            {
                objects.Merge(parsingManager.ParseStructures(location).GetStructureObjects(false));
            }

            ISdmxObjectRetrievalManager retrievalManager = new InMemoryRetrievalManager(objects);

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
            /// Returns a single agency scheme , this expects the ref object to contain
            /// all the attributes required to uniquely identify the object.  If version information
            /// is missing then the latest version is assumed.
            /// </summary>
            /// <param name="xref">
            /// The <see cref="IMaintainableRefObject"/>
            /// </param>
            /// <param name="returnStub">
            /// </param>
            /// <returns>
            /// The <see cref="IAgencyScheme"/> .
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IAgencyScheme GetAgencySchemeObject(IMaintainableRefObject xref, bool returnStub)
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
            /// Returns the agency scheme beans.
            /// </summary>
            /// <param name="xref">
            /// The maintainable object reference.
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// The set of requested objects.
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IAgencyScheme> GetAgencySchemeObjects(IMaintainableRefObject xref, bool returnStub)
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
            /// Returns a single attachment constraint, this expects the ref object to contain
            /// all the attributes required to uniquely identify the object.  If version information
            /// is missing then the latest version is assumed.
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, this is expected to uniquely identify one object
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// The <see cref="IAttachmentConstraintObject"/> .
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IAttachmentConstraintObject GetAttachmentConstraint(IMaintainableRefObject xref, bool returnStub)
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
            /// Returns AttachmentConstraintBeans that match the parameters in the ref object.  If the ref object is null or
            /// has no attributes set, then this will be interpreted as a search for all CodelistObjects
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, can be empty or null
            /// </param>
            /// <param name="returnLatest">
            /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
            /// then it will be ignored
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// set of sdmxObjects that match the search criteria
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IAttachmentConstraintObject> GetAttachmentConstraints(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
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
            /// Returns a single Categorisation, this expects the ref object to contain
            /// all the attributes required to uniquely identify the object.  If version information
            /// is missing then the latest version is assumed.
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, this is expected to uniquely identify one object
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// The <see cref="ICategorisationObject"/> .
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ICategorisationObject GetCategorisation(IMaintainableRefObject xref, bool returnStub)
            {
                throw new NotImplementedException();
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
            /// Returns CategorisationObjects that match the parameters in the ref object.  If the ref object is null or
            /// has no attributes set, then this will be interpreted as a search for all CodelistObjects
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, can be empty or null
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// Set of sdmxObjects that match the search criteria
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<ICategorisationObject> GetCategorisationObjects(IMaintainableRefObject xref, bool returnStub)
            {
                throw new NotImplementedException();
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
            /// Returns a single CategoryScheme , this expects the ref object to contain
            /// all the attributes required to uniquely identify the object.  If version information
            /// is missing then the latest version is assumed.
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, this is expected to uniquely identify one object
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// The <see cref="ICategorySchemeObject"/> .
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ICategorySchemeObject GetCategoryScheme(IMaintainableRefObject xref, bool returnStub)
            {
                throw new NotImplementedException();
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
            /// Returns CategorySchemeObjects that match the parameters in the ref object.  If the ref object is null or
            /// has no attributes set, then this will be interpreted as a search for all CategorySchemeObjects
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, can be empty or null
            /// </param>
            /// <param name="returnLatest">
            /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
            /// then it will be ignored
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// Set of sdmxObjects that match the search criteria
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<ICategorySchemeObject> GetCategorySchemeObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
            {
                throw new NotImplementedException();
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
            /// Returns a single CodeList , this expects the reference object to contain
            /// all the attributes required to uniquely identify the object.  If version information
            /// is missing then the latest version is assumed.
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, this is expected to uniquely identify one object
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// The <see cref="ICodelistObject"/> .
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ICodelistObject GetCodelist(IMaintainableRefObject xref, bool returnStub)
            {
                throw new NotImplementedException();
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
            /// Returns CodelistObjects that match the parameters in the ref object.  If the ref object is null or
            /// has no attributes set, then this will be interpreted as a search for all CodelistObjects
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, can be empty or null
            /// </param>
            /// <param name="returnLatest">
            /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
            /// then it will be ignored
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// Set of sdmxObjects that match the search criteria
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<ICodelistObject> GetCodelistObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
            {
                throw new NotImplementedException();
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
            /// Returns a single ConceptScheme , this expects the ref object to contain
            /// all the attributes required to uniquely identify the object.  If version information
            /// is missing then the latest version is assumed.
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, this is expected to uniquely identify one object
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// The <see cref="IConceptSchemeObject"/> .
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IConceptSchemeObject GetConceptScheme(IMaintainableRefObject xref, bool returnStub)
            {
                throw new NotImplementedException();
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
            /// Returns ConceptSchemeObjects that match the parameters in the ref object.  If the ref object is null or
            /// has no attributes set, then this will be interpreted as a search for all ConceptSchemeObjects
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, can be empty or null
            /// </param>
            /// <param name="returnLatest">
            /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
            /// then it will be ignored
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// Set of sdmxObjects that match the search criteria
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IConceptSchemeObject> GetConceptSchemeObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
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
            /// Returns a single content constraint, this expects the ref object to contain
            /// all the attributes required to uniquely identify the object.  If version information
            /// is missing then the latest version is assumed.
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, this is expected to uniquely identify one object
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// The <see cref="IContentConstraintObject"/> .
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IContentConstraintObject GetContentConstraint(IMaintainableRefObject xref, bool returnStub)
            {
                throw new NotImplementedException();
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
            /// Returns ContentConstraintObjects that match the parameters in the ref object.  If the ref object is null or
            /// has no attributes set, then this will be interpreted as a search for all CodelistObjects
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, can be empty or null
            /// </param>
            /// <param name="returnLatest">
            /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
            /// then it will be ignored
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// Set of sdmxObjects that match the search criteria
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IContentConstraintObject> GetContentConstraints(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
            {
                throw new NotImplementedException();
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
            /// Returns a single data consumer scheme , this expects the ref object to contain
            /// all the attributes required to uniquely identify the object.  If version information
            /// is missing then the latest version is assumed.
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, this is expected to uniquely identify one object
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// The <see cref="IDataConsumerScheme"/> .
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IDataConsumerScheme GetDataConsumerSchemeObject(IMaintainableRefObject xref, bool returnStub)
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
            /// Returns DataConsumerSchemeObjects that match the parameters in the ref object.  If the ref object is null or
            /// has no attributes set, then this will be interpreted as a search for all DataConsumerSchemeObjects
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, can be empty or null
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// Set of sdmxObjects that match the search criteria
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IDataConsumerScheme> GetDataConsumerSchemeObjects(IMaintainableRefObject xref, bool returnStub)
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
            /// Returns a single data provider scheme , this expects the ref object to contain
            /// all the attributes required to uniquely identify the object.  If version information
            /// is missing then the latest version is assumed.
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, this is expected to uniquely identify one object
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// The <see cref="IDataProviderScheme"/> .
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IDataProviderScheme GetDataProviderSchemeObject(IMaintainableRefObject xref, bool returnStub)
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
            /// Returns DataProviderSchemeObjects that match the parameters in the ref object.  If the ref object is null or
            /// has no attributes set, then this will be interpreted as a search for all DataProviderSchemeObjects
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, can be empty or null
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// Set of sdmxObjects that match the search criteria
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IDataProviderScheme> GetDataProviderSchemeObjects(IMaintainableRefObject xref, bool returnStub)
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
            /// Returns a single DataStructure.
            /// This expects the ref object to contain all the attributes required to uniquely identify the object.
            /// If version information is missing then the latest version is assumed.
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, this is expected to uniquely identify one object
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// The <see cref="IDataStructureObject"/> .
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IDataStructureObject GetDataStructure(IMaintainableRefObject xref, bool returnStub)
            {
                throw new NotImplementedException();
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
            /// Returns DataStructureObjects that match the parameters in the ref object.  If the ref object is null or
            /// has no attributes set, then this will be interpreted as a search for all DataStructureObjects
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, can be empty or null
            /// </param>
            /// <param name="returnLatest">
            /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
            /// then it will be ignored
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// Set of sdmxObjects that match the search criteria
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IDataStructureObject> GetDataStructureObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
            {
                throw new NotImplementedException();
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
            /// Returns a single Dataflow , this expects the ref object to contain
            /// all the attributes required to uniquely identify the object.  If version information
            /// is missing then the latest version is assumed.
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, this is expected to uniquely identify one object
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// The <see cref="IDataflowObject"/> .
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IDataflowObject GetDataflow(IMaintainableRefObject xref, bool returnStub)
            {
                throw new NotImplementedException();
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
            /// Returns DataflowObjects that match the parameters in the ref object.  If the ref object is null or
            /// has no attributes set, then this will be interpreted as a search for all DataflowObjects
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, can be empty or null
            /// </param>
            /// <param name="returnLatest">
            /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
            /// then it will be ignored
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// Set of sdmxObjects that match the search criteria
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IDataflowObject> GetDataflowObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
            {
                throw new NotImplementedException();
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
            /// Returns a single HierarchicCodeList , this expects the ref object to contain
            /// all the attributes required to uniquely identify the object.  If version information
            /// is missing then the latest version is assumed.
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, this is expected to uniquely identify one object
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// The <see cref="IHierarchicalCodelistObject"/> .
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IHierarchicalCodelistObject GetHierarchicCodeList(IMaintainableRefObject xref, bool returnStub)
            {
                throw new NotImplementedException();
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
            /// Returns HierarchicalCodelistObjects that match the parameters in the ref object.  If the ref object is null or
            /// has no attributes set, then this will be interpreted as a search for all HierarchicalCodelistObjects
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, can be empty or null
            /// </param>
            /// <param name="returnLatest">
            /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
            /// then it will be ignored
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// Set of sdmxObjects that match the search criteria
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IHierarchicalCodelistObject> GetHierarchicCodeListObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Gets a maintainable defined by the StructureQueryObject parameter.
            ///     <p/>
            ///     Expects only ONE maintainable to be returned from this query
            /// </summary>
            /// <param name="sRref">
            /// The query.
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// The <see cref="IMaintainableObject"/> .
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IMaintainableObject GetMaintainable(IStructureReference sRref, bool returnStub)
            {
                IMaintainableRefObject xref = sRref.MaintainableReference;
                switch (sRref.MaintainableStructureEnumType.EnumType)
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
                        throw new SdmxNotImplementedException(ExceptionCode.Unsupported, sRref.TargetReference);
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
            /// Returns a single MetadataStructure , this expects the ref object to contain
            /// all the attributes required to uniquely identify the object.  If version information
            /// is missing then the latest version is assumed.
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, this is expected to uniquely identify one object
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// The <see cref="IMetadataStructureDefinitionObject"/> .
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IMetadataStructureDefinitionObject GetMetadataStructure(IMaintainableRefObject xref, bool returnStub)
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
            /// Returns MetadataStructureObjects that match the parameters in the ref object.  If the ref object is null or
            /// has no attributes set, then this will be interpreted as a search for all MetadataStructureObjects
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, can be empty or null
            /// </param>
            /// <param name="returnLatest">
            /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
            /// then it will be ignored
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// Set of sdmxObjects that match the search criteria
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IMetadataStructureDefinitionObject> GetMetadataStructureObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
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
            /// Returns a single Metadataflow , this expects the ref object to contain
            /// all the attributes required to uniquely identify the object.  If version information
            /// is missing then the latest version is assumed.
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, this is expected to uniquely identify one object
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// The <see cref="IMetadataFlow"/> .
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IMetadataFlow GetMetadataflow(IMaintainableRefObject xref, bool returnStub)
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
            /// Returns MetadataFlowObjects that match the parameters in the ref object.  If the ref object is null or
            /// has no attributes set, then this will be interpreted as a search for all MetadataFlowObjects
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, can be empty or null
            /// </param>
            /// <param name="returnLatest">
            /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
            /// then it will be ignored
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// Set of sdmxObjects that match the search criteria
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IMetadataFlow> GetMetadataflowObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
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
            /// Returns a single organisation unit scheme, this expects the ref object to contain
            /// all the attributes required to uniquely identify the object.  If version information
            /// is missing then the latest version is assumed.
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, this is expected to uniquely identify one object
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// The <see cref="IOrganisationUnitSchemeObject"/> .
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IOrganisationUnitSchemeObject GetOrganisationUnitScheme(IMaintainableRefObject xref, bool returnStub)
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
            /// Returns OrganisationUnitSchemeObjects that match the parameters in the ref object.  If the ref object is null or 
            /// has no attributes set, then this will be interpreted as a search for all OrganisationUnitSchemeObjects
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, can be empty or null
            /// </param>
            /// <param name="returnLatest">
            /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
            /// then it will be ignored
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// Set of sdmxObjects that match the search criteria
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IOrganisationUnitSchemeObject> GetOrganisationUnitSchemeObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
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
            /// Returns a process bean, this expects the ref object to contain
            /// all the attributes required to uniquely identify the object.  If version information
            /// is missing then the latest version is assumed.
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, this is expected to uniquely identify one object
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// The <see cref="IProcessObject"/> .
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IProcessObject GetProcessObject(IMaintainableRefObject xref, bool returnStub)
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
            /// Returns ProcessObjects that match the parameters in the ref object.  If the ref object is null or
            /// has no attributes set, then this will be interpreted as a search for all ProcessObjects
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, can be empty or null
            /// </param>
            /// <param name="returnLatest">
            /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
            /// then it will be ignored
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// Set of sdmxObjects that match the search criteria
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IProcessObject> GetProcessObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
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
            /// Returns a provision agreement bean, this expects the ref object to contain
            /// all the attributes required to uniquely identify the object.  If version information
            /// is missing then the latest version is assumed.
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, this is expected to uniquely identify one object
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// The <see cref="IProvisionAgreementObject"/> .
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IProvisionAgreementObject GetProvisionAgreementObject(IMaintainableRefObject xref, bool returnStub)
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
            /// Returns ProvisionAgreementObjects that match the parameters in the ref object.  If the ref object is null or
            /// has no attributes set, then this will be interpreted as a search for all ProvisionAgreementObjects
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, can be empty or null
            /// </param>
            /// <param name="returnLatest">
            /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
            /// then it will be ignored
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// Set of sdmxObjects that match the search criteria
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IProvisionAgreementObject> GetProvisionAgreementObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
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
            /// Returns a reporting taxonomy bean, this expects the ref object to contain
            /// all the attributes required to uniquely identify the object.  If version information
            /// is missing then the latest version is assumed.
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, this is expected to uniquely identify one object
            /// </param>
            /// <param name="returnStub">
            ///  If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// The <see cref="IReportingTaxonomyObject"/> .
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IReportingTaxonomyObject GetReportingTaxonomy(IMaintainableRefObject xref, bool returnStub)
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
            /// Returns ReportingTaxonomyObjects that match the parameters in the ref object.  If the ref object is null or
            /// has no attributes set, then this will be interpreted as a search for all ReportingTaxonomyObjects
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, can be empty or null
            /// </param>
            /// <param name="returnLatest">
            /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
            /// then it will be ignored
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// Set of sdmxObjects that match the search criteria
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IReportingTaxonomyObject> GetReportingTaxonomyObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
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
            /// Returns a structure set bean, this expects the ref object to contain
            /// all the attributes required to uniquely identify the object.  If version information
            /// is missing then the latest version is assumed.
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, this is expected to uniquely identify one object
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// The <see cref="IStructureSetObject"/> .
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public IStructureSetObject GetStructureSet(IMaintainableRefObject xref, bool returnStub)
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

            /// <summary>
            /// Returns StructureSetObjects that match the parameters in the ref object.  If the ref object is null or
            /// has no attributes set, then this will be interpreted as a search for all StructureSetObjects
            /// </summary>
            /// <param name="xref">
            /// The reference object defining the search parameters, can be empty or null
            /// </param>
            /// <param name="returnLatest">
            /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
            /// then it will be ignored
            /// </param>
            /// <param name="returnStub">
            /// If true then a stub object will be returned
            /// </param>
            /// <returns>
            /// Set of sdmxObjects that match the search criteria
            /// </returns>
            /// <exception cref="NotImplementedException">
            /// Not implemented.
            /// </exception>
            public ISet<IStructureSetObject> GetStructureSetObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
            {
                throw new NotImplementedException();
            }

            #endregion

        }
    }
}