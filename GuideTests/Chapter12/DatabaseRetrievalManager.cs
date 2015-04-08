// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DatabaseRetrievalManager.cs" company="Eurostat">
//   Date Created : 2014-03-06
//   //   Copyright (c) 2014 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The database retrieval manager.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace SkeletonApplication
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;
    using System.IO;
    using System.Linq;
    using System.Reflection;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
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
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    /// <summary>
    /// The database retrieval manager.
    /// </summary>
    ///// Step 1. Creating an implementation of  the ISdmxObjectRetrievalManager interface
    public class DatabaseRetrievalManager :  BaseSdmxObjectRetrievalManager, ISdmxObjectRetrievalManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// The get agency.
        /// </summary>
        /// <param name="id">
        /// The id.
        /// </param>
        /// <returns>
        /// The <see cref="IAgency"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IAgency GetAgency(string id)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get agency scheme object.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="IAgencyScheme"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IAgencyScheme GetAgencySchemeObject(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get agency scheme object.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="IAgencyScheme"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IAgencyScheme GetAgencySchemeObject(IMaintainableRefObject xref, bool returnStub)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get agency scheme objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IAgencyScheme> GetAgencySchemeObjects(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get agency scheme objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IAgencyScheme> GetAgencySchemeObjects(IMaintainableRefObject xref, bool returnStub)
        {
            throw new NotImplementedException();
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
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IAttachmentConstraintObject GetAttachmentConstraint(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get attachment constraint.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="IAttachmentConstraintObject"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IAttachmentConstraintObject GetAttachmentConstraint(IMaintainableRefObject xref, bool returnStub)
        {
            throw new NotImplementedException();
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
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IAttachmentConstraintObject> GetAttachmentConstraints(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get attachment constraints.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnLatest">
        /// The return latest.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IAttachmentConstraintObject> GetAttachmentConstraints(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
        {
            throw new NotImplementedException();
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
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ICategorisationObject GetCategorisation(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get categorisation.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="ICategorisationObject"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ICategorisationObject GetCategorisation(IMaintainableRefObject xref, bool returnStub)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get categorisation objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<ICategorisationObject> GetCategorisationObjects(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get categorisation objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<ICategorisationObject> GetCategorisationObjects(IMaintainableRefObject xref, bool returnStub)
        {
            throw new NotImplementedException();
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
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ICategorySchemeObject GetCategoryScheme(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get category scheme.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="ICategorySchemeObject"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ICategorySchemeObject GetCategoryScheme(IMaintainableRefObject xref, bool returnStub)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get category scheme objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<ICategorySchemeObject> GetCategorySchemeObjects(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get category scheme objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnLatest">
        /// The return latest.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<ICategorySchemeObject> GetCategorySchemeObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
        {
            throw new NotImplementedException();
        }

        // DatabaseRetrievalManager: Step 2. Implementing ISdmxObjectRetrievalManager GetCodelist* methods.
        /// <summary>
        /// Gets the codelist.
        /// </summary>
        /// <param name="query">
        /// The query.
        /// </param>
        /// <returns>
        /// The requested codelist; otherwise null.
        /// </returns>
        public ICodelistObject GetCodelist(IMaintainableRefObject query)
        {
            return this.GetCodelist(query, false);
        }

        /// <summary>
        /// Gets the codelist.
        /// </summary>
        /// <param name="query">
        /// The query.
        /// </param>
        /// <param name="returnStub">
        /// if set to <c>true</c> [return stub].
        /// </param>
        /// <returns>
        /// The requested codelist; otherwise null.
        /// </returns>
        public ICodelistObject GetCodelist(IMaintainableRefObject query, bool returnStub)
        {
            var returnLatest = query == null || query.HasVersion();
            return this.GetCodelistObjects(query, returnLatest, returnStub).FirstOrDefault();
        }

        /// <summary>
        /// Gets the codelist objects.
        /// </summary>
        /// <param name="query">
        /// The query.
        /// </param>
        /// <returns>
        /// The set of requested code-lists; otherwise an empty set.
        /// </returns>
        public ISet<ICodelistObject> GetCodelistObjects(IMaintainableRefObject query)
        {
            return this.GetCodelistObjects(query, false, false);
        }

        /// <summary>
        /// Gets the codelist objects.
        /// </summary>
        /// <param name="query">
        /// The query.
        /// </param>
        /// <param name="returnLatest">
        /// if set to <c>true</c> [return latest].
        /// </param>
        /// <param name="returnStub">
        /// if set to <c>true</c> [return stub].
        /// </param>
        /// <returns>
        /// The set of requested code-lists; otherwise an empty set.
        /// </returns>
        public ISet<ICodelistObject> GetCodelistObjects(IMaintainableRefObject query, bool returnLatest, bool returnStub)
        {
            // Create the database connection string
            var builder = new SqlConnectionStringBuilder
                              {
                                  DataSource = ".\\SQLEXPRESS", 
                                  AttachDBFilename = Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), @"DATABASE SCRIPTS\USECASE1.MDF"), 
                                  IntegratedSecurity = true, 
                                  UserInstance = true /* , UserID = "uc1user", Password = "123" */
                              };
            builder.Add("DATABASE", "USE_CASE1");

            // create a map that holds the primary keys of code-lists and the mutable codelist objects. 
            // We need that in order to store the code-lists but also retrieve the codes and annotations associated with each codelist.
            Dictionary<long, ICodelistMutableObject> codelistMap;

            // create a connection
            using (DbConnection connection = new SqlConnection())
            {
                // add the connection string
                connection.ConnectionString = builder.ConnectionString;

                // open the connection
                connection.Open();

                 // Step 3. Retrieving codelists from database. 
                codelistMap = RetrieveCodelistsFromDatabase(connection, query);

                if (!returnStub)
                {
                    // Step 4. Retrieving Codes from the database.
                    // Get the code from database and add them to the corresponding codelists
                    RetrieveCodesFromDatabase(connection, codelistMap);
                }
            }

            // create the set of immutable code lists
            ISet<ICodelistObject> codelistObjects = new HashSet<ICodelistObject>();
            foreach (var codelistMutableObject in codelistMap.Values)
            {
                var immutableInstance = codelistMutableObject.ImmutableInstance;

                // depending on the value of returnStub parameter add full or stub objects.
                codelistObjects.Add(returnStub ? immutableInstance.GetStub(new Uri("http://changeme.to"), false) : immutableInstance);
            }

            if (!returnLatest)
            {
                return codelistObjects;
            }

            // in case we should return latest versions of the code lists grouped by ID and AgencyID
            // ISdmxObjects implementation SdmxObjectsImpl will return the latest versions if version is null.
            var immutableObjects = new SdmxObjectsImpl(null, codelistObjects);
            return immutableObjects.GetCodelists(new MaintainableRefObjectImpl(query.AgencyId, query.MaintainableId, null));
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
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IConceptSchemeObject GetConceptScheme(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get concept scheme.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="IConceptSchemeObject"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IConceptSchemeObject GetConceptScheme(IMaintainableRefObject xref, bool returnStub)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get concept scheme objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IConceptSchemeObject> GetConceptSchemeObjects(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get concept scheme objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnLatest">
        /// The return latest.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IConceptSchemeObject> GetConceptSchemeObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
        {
            throw new NotImplementedException();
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
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IContentConstraintObject GetContentConstraint(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get content constraint.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="IContentConstraintObject"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IContentConstraintObject GetContentConstraint(IMaintainableRefObject xref, bool returnStub)
        {
            throw new NotImplementedException();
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
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IContentConstraintObject> GetContentConstraints(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get content constraints.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnLatest">
        /// The return latest.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IContentConstraintObject> GetContentConstraints(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get data consumer scheme object.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="IDataConsumerScheme"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IDataConsumerScheme GetDataConsumerSchemeObject(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get data consumer scheme object.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="IDataConsumerScheme"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IDataConsumerScheme GetDataConsumerSchemeObject(IMaintainableRefObject xref, bool returnStub)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get data consumer scheme objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IDataConsumerScheme> GetDataConsumerSchemeObjects(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get data consumer scheme objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IDataConsumerScheme> GetDataConsumerSchemeObjects(IMaintainableRefObject xref, bool returnStub)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get data provider scheme object.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="IDataProviderScheme"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IDataProviderScheme GetDataProviderSchemeObject(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get data provider scheme object.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="IDataProviderScheme"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IDataProviderScheme GetDataProviderSchemeObject(IMaintainableRefObject xref, bool returnStub)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get data provider scheme objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IDataProviderScheme> GetDataProviderSchemeObjects(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get data provider scheme objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IDataProviderScheme> GetDataProviderSchemeObjects(IMaintainableRefObject xref, bool returnStub)
        {
            throw new NotImplementedException();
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
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IDataStructureObject GetDataStructure(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get data structure.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="IDataStructureObject"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IDataStructureObject GetDataStructure(IMaintainableRefObject xref, bool returnStub)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get data structure objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IDataStructureObject> GetDataStructureObjects(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get data structure objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnLatest">
        /// The return latest.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IDataStructureObject> GetDataStructureObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
        {
            throw new NotImplementedException();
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
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IDataflowObject GetDataflow(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get dataflow.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="IDataflowObject"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IDataflowObject GetDataflow(IMaintainableRefObject xref, bool returnStub)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get dataflow objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IDataflowObject> GetDataflowObjects(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get dataflow objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnLatest">
        /// The return latest.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IDataflowObject> GetDataflowObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
        {
            throw new NotImplementedException();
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
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IHierarchicalCodelistObject GetHierarchicCodeList(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get hierarchic code list.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="IHierarchicalCodelistObject"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IHierarchicalCodelistObject GetHierarchicCodeList(IMaintainableRefObject xref, bool returnStub)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get hierarchic code list objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IHierarchicalCodelistObject> GetHierarchicCodeListObjects(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get hierarchic code list objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnLatest">
        /// The return latest.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IHierarchicalCodelistObject> GetHierarchicCodeListObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get maintainable.
        /// </summary>
        /// <param name="sRref">
        /// The s rref.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="IMaintainableObject"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IMaintainableObject GetMaintainable(IStructureReference sRref, bool returnStub)
        {
            throw new NotImplementedException();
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
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IMetadataStructureDefinitionObject GetMetadataStructure(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get metadata structure.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="IMetadataStructureDefinitionObject"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IMetadataStructureDefinitionObject GetMetadataStructure(IMaintainableRefObject xref, bool returnStub)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get metadata structure objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IMetadataStructureDefinitionObject> GetMetadataStructureObjects(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get metadata structure objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnLatest">
        /// The return latest.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IMetadataStructureDefinitionObject> GetMetadataStructureObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
        {
            throw new NotImplementedException();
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
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IMetadataFlow GetMetadataflow(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get metadataflow.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="IMetadataFlow"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IMetadataFlow GetMetadataflow(IMaintainableRefObject xref, bool returnStub)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get metadataflow objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IMetadataFlow> GetMetadataflowObjects(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get metadataflow objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnLatest">
        /// The return latest.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IMetadataFlow> GetMetadataflowObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
        {
            throw new NotImplementedException();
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
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IOrganisationUnitSchemeObject GetOrganisationUnitScheme(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get organisation unit scheme.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="IOrganisationUnitSchemeObject"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IOrganisationUnitSchemeObject GetOrganisationUnitScheme(IMaintainableRefObject xref, bool returnStub)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get organisation unit scheme objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IOrganisationUnitSchemeObject> GetOrganisationUnitSchemeObjects(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get organisation unit scheme objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnLatest">
        /// The return latest.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IOrganisationUnitSchemeObject> GetOrganisationUnitSchemeObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get process object.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="IProcessObject"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IProcessObject GetProcessObject(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get process object.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="IProcessObject"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IProcessObject GetProcessObject(IMaintainableRefObject xref, bool returnStub)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get process objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IProcessObject> GetProcessObjects(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get process objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnLatest">
        /// The return latest.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IProcessObject> GetProcessObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get provision agreement object.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="IProvisionAgreementObject"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IProvisionAgreementObject GetProvisionAgreementObject(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get provision agreement object.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="IProvisionAgreementObject"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IProvisionAgreementObject GetProvisionAgreementObject(IMaintainableRefObject xref, bool returnStub)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get provision agreement objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IProvisionAgreementObject> GetProvisionAgreementObjects(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get provision agreement objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnLatest">
        /// The return latest.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IProvisionAgreementObject> GetProvisionAgreementObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
        {
            throw new NotImplementedException();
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
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IReportingTaxonomyObject GetReportingTaxonomy(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get reporting taxonomy.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="IReportingTaxonomyObject"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IReportingTaxonomyObject GetReportingTaxonomy(IMaintainableRefObject xref, bool returnStub)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get reporting taxonomy objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IReportingTaxonomyObject> GetReportingTaxonomyObjects(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get reporting taxonomy objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnLatest">
        /// The return latest.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IReportingTaxonomyObject> GetReportingTaxonomyObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
        {
            throw new NotImplementedException();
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
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IStructureSetObject GetStructureSet(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get structure set.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="IStructureSetObject"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public IStructureSetObject GetStructureSet(IMaintainableRefObject xref, bool returnStub)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get structure set objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IStructureSetObject> GetStructureSetObjects(IMaintainableRefObject xref)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The get structure set objects.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="returnLatest">
        /// The return latest.
        /// </param>
        /// <param name="returnStub">
        /// The return stub.
        /// </param>
        /// <returns>
        /// The <see cref="ISet"/>.
        /// </returns>
        /// <exception cref="NotImplementedException">
        /// </exception>
        public ISet<IStructureSetObject> GetStructureSetObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Populates the annotation.
        /// </summary>
        /// <typeparam name="T">
        /// The <see cref="IAnnotableMutableObject"/> based type
        /// </typeparam>
        /// <param name="connection">
        /// The connection.
        /// </param>
        /// <param name="annotableMap">
        /// The <c>Annotable</c> map.
        /// </param>
        /// <param name="commandText">
        /// The command text.
        /// </param>
        private static void PopulateAnnotation<T>(DbConnection connection, IDictionary<long, T> annotableMap, string commandText) where T : IAnnotableMutableObject
        {
            using (var command = connection.CreateCommand())
            {
                command.CommandText = commandText;
                using (var reader = command.ExecuteReader())
                {
                    long previousAnnotationID = long.MinValue;
                    IAnnotationMutableObject annotation = null;

                    while (reader.Read())
                    {
                        long codelistId = DatabaseHelper.GetInt64(reader, "SYSID");
                        long currentAnnotationID = DatabaseHelper.GetInt64(reader, "AN_ID");
                        if (previousAnnotationID != currentAnnotationID || annotation == null)
                        {
                            previousAnnotationID = currentAnnotationID;
                            annotation = new AnnotationMutableCore();
                            T mutable;
                            if (annotableMap.TryGetValue(codelistId, out mutable))
                            {
                                annotation.Id = DatabaseHelper.GetString(reader, "ID");
                                annotation.Title = DatabaseHelper.GetString(reader, "TITLE");
                                annotation.Type = DatabaseHelper.GetString(reader, "ATYPE");
                                annotation.Uri = DatabaseHelper.GetUri(reader, "URI");
                                mutable.AddAnnotation(annotation);
                            }
                        }

                        string lang = DatabaseHelper.GetString(reader, "LANGUAGE");
                        string text = DatabaseHelper.GetString(reader, "TEXT");
                        if (!string.IsNullOrWhiteSpace(lang) && !string.IsNullOrWhiteSpace(text))
                        {
                            annotation.AddText(lang, text);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Populates the name description.
        /// </summary>
        /// <param name="reader">
        /// The reader.
        /// </param>
        /// <param name="mutable">
        /// The mutable.
        /// </param>
        private static void PopulateNameDescription(IDataRecord reader, INameableMutableObject mutable)
        {
            string lang = DatabaseHelper.GetString(reader, "LANGUAGE");
            string text = DatabaseHelper.GetString(reader, "TEXT");
            if (DatabaseHelper.GetBoolean(reader, "IS_DESCRIPTION"))
            {
                mutable.AddDescription(lang, text);
            }
            else
            {
                mutable.AddName(lang, text);
            }
        }

        /// <summary>
        /// Retrieves the <c>Codelists</c> from the database as mutable objects.
        /// </summary>
        /// <param name="connection">
        /// The connection.
        /// </param>
        /// <param name="query">
        /// The query
        /// </param>
        /// <returns>
        /// A map between <c>Codelist</c> primary key value and the <c>ICodelistMutableObject</c>
        /// </returns>
        private static Dictionary<long, ICodelistMutableObject> RetrieveCodelistsFromDatabase(DbConnection connection, IMaintainableRefObject query)
        {
            // create a map that holds the primary keys of codelists and the mutable codelist objects. 
            // We need that in order to store the codelists but also retrieve the codes and annotations associated with each codelist.
            var codelistMap = new Dictionary<long, ICodelistMutableObject>();

            using (DbCommand command = connection.CreateCommand())
            {
                // query the codelist and the localised codelist and string tables. 
                // This SQL query will return one row for each name or description for each code list. 
                command.CommandText =
                    "select C.*, LC.IS_DESCRIPTION, LS.LANGUAGE, LS.TEXT FROM CODELIST C INNER JOIN LOCALISED_CODELIST LC ON C.CL_ID = LC.CL_ID INNER JOIN LOCALISED_STRING LS ON LC.LS_ID = LS.LS_ID WHERE (@agency is null or C.AGENCY=@agency) and (@id is null or C.ID = @id) and (@cversion is null or C.CVERSION = @cversion) ORDER BY C.CL_ID";

                // create the parameters.
                var agencyParameter = command.CreateParameter();
                agencyParameter.DbType = DbType.AnsiString;
                agencyParameter.Direction = ParameterDirection.Input;
                agencyParameter.ParameterName = "@agency";

                var idParameter = command.CreateParameter();
                idParameter.DbType = DbType.AnsiString;
                idParameter.Direction = ParameterDirection.Input;
                idParameter.ParameterName = "@id";

                var versionParameter = command.CreateParameter();
                versionParameter.DbType = DbType.AnsiString;
                versionParameter.Direction = ParameterDirection.Input;
                versionParameter.ParameterName = "@cversion";

                if (query != null)
                {
                    agencyParameter.Value = query.HasAgencyId() ? (object)query.AgencyId : DBNull.Value;
                    idParameter.Value = query.HasMaintainableId() ? (object)query.MaintainableId : DBNull.Value;
                    versionParameter.Value = query.HasVersion() ? (object)query.Version : DBNull.Value;
                }
                else
                {
                    agencyParameter.Value = DBNull.Value;
                    idParameter.Value = DBNull.Value;
                    versionParameter.Value = DBNull.Value;
                }

                command.Parameters.Add(agencyParameter);
                command.Parameters.Add(idParameter);
                command.Parameters.Add(versionParameter);

                using (var reader = command.ExecuteReader())
                {
                    long previousCodelistId = long.MinValue;
                    ICodelistMutableObject mutable = null;
                    while (reader.Read())
                    {
                        // This SQL query will return one row for each name or description for each code. 
                        // So we check first if we already handled this code.
                        var currentCodelistId = DatabaseHelper.GetInt64(reader, "CL_ID");
                        if (previousCodelistId != currentCodelistId || mutable == null)
                        {
                            previousCodelistId = currentCodelistId;

                            // Create a new mutable codelist Add ID, AGENCY, VERSION, FinalStructure, IsPartial.
                            mutable = new CodelistMutableCore
                                          {
                                              Id = DatabaseHelper.GetString(reader, "ID"), 
                                              AgencyId = DatabaseHelper.GetString(reader, "AGENCY"), 
                                              Version = DatabaseHelper.GetString(reader, "CVERSION"), 
                                              StartDate = DatabaseHelper.GetDateTime(reader, "VALID_FROM"), 
                                              EndDate = DatabaseHelper.GetDateTime(reader, "VALID_TO"), 
                                              FinalStructure = TertiaryBool.ParseBoolean(DatabaseHelper.GetBoolean(reader, "IS_FINAL")), 
                                              IsPartial = DatabaseHelper.GetBoolean(reader, "IS_PARTIAL"), 
                                              Uri = DatabaseHelper.GetUri(reader, "URI")
                                          };

                            codelistMap.Add(currentCodelistId, mutable);
                        }

                        PopulateNameDescription(reader, mutable);
                    }
                }
            }

            // retrieve the codelist annotations and populate the codelist annotations, if any,
            PopulateAnnotation(
                connection, 
                codelistMap, 
                "select LC.CL_ID as SYSID, AN.*, LS.LANGUAGE, LS.TEXT from ANNOTATION_CODELIST LC INNER JOIN ANNOTATION AN ON LC.AN_ID = AN.AN_ID INNER JOIN LOCALISED_ANNOTATION LA ON AN.AN_ID = LA.AN_ID INNER JOIN LOCALISED_STRING LS ON LS.LS_ID = LA.LS_ID");

            return codelistMap;
        }

        /// <summary>
        /// Retrieves the codes from database.
        /// </summary>
        /// <param name="connection">
        /// The connection.
        /// </param>
        /// <param name="codelistMap">
        /// The <c>Codelist</c> map.
        /// </param>
        private static void RetrieveCodesFromDatabase(DbConnection connection, IDictionary<long, ICodelistMutableObject> codelistMap)
        {
            var codeMap = new Dictionary<long, ICodeMutableObject>();
            using (DbCommand command = connection.CreateCommand())
            {
                command.CommandText =
                    "select C.*, LC.IS_DESCRIPTION, LS.LANGUAGE, LS.TEXT FROM CODE C INNER JOIN LOCALISED_CODE LC ON C.C_ID = LC.C_ID INNER JOIN LOCALISED_STRING LS ON LC.LS_ID = LS.LS_ID ORDER BY C.C_ID";
                using (var reader = command.ExecuteReader())
                {
                    long previousCodeId = long.MinValue;
                    ICodeMutableObject mutable = null;
                    while (reader.Read())
                    {
                        // This SQL query will return one row for each name or description for each code. 
                        // So we check first if we already handled this code.
                        var currentCodeId = DatabaseHelper.GetInt64(reader, "C_ID");
                        if (currentCodeId != previousCodeId || mutable == null)
                        {
                            previousCodeId = currentCodeId;

                            // Create a new mutable code
                            mutable = new CodeMutableCore { Id = DatabaseHelper.GetString(reader, "ID"), ParentCode = DatabaseHelper.GetString(reader, "PARENT_CODE_ID"), Uri = DatabaseHelper.GetUri(reader, "URI") };

                            // Add the code to the corresponding codelist
                            var clid = DatabaseHelper.GetInt64(reader, "CL_ID");
                            ICodelistMutableObject codelist;
                            if (codelistMap.TryGetValue(clid, out codelist))
                            {
                                codeMap.Add(currentCodeId, mutable);
                                codelist.AddItem(mutable);
                            }
                        }

                        PopulateNameDescription(reader, mutable);
                    }
                }
            }

            // retrieve the code annotations and populate the code annotations, if any,
            PopulateAnnotation(
                connection, 
                codeMap, 
                "select LC.C_ID as SYSID, AN.* from ANNOTATION_CODE LC INNER JOIN ANNOTATION AN ON LC.AN_ID = AN.AN_ID INNER JOIN LOCALISED_ANNOTATION LA ON AN.AN_ID = LA.AN_ID INNER JOIN LOCALISED_STRING LS ON LS.LS_ID = LA.LS_ID");
        }

        #endregion
    }
}