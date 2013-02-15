// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StructureAccess.cs" company="Eurostat">
//   Date Created : 2011-12-15
//   Copyright (c) 2011 by the European   Commission, represented by Eurostat. All rights reserved.
//   Licensed under the European Union Public License (EUPL) version 1.1. 
//   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   This is a class that retrieves structural metadata from the a mapping store. It differs from DataAccess class in that it's methods return SDMX Model objects instead of MappingObjectModel object and deals only with Structural Metadata, ignoring other entities. This way pulling non-structural metadata entities from mapping store like mapping set, dataset .e.t.c. is avoided, changes to MappingObjectModel or DataAccess are avoded and code size is reduced since conversion from MappingObjectModel to SDMX Model will not be needed.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Estat.Sri.MappingStoreRetrieval
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Globalization;
    using System.Text;

    using Estat.Sri.MappingStoreRetrieval.Config;
    using Estat.Sri.MappingStoreRetrieval.Constants;
    using Estat.Sri.MappingStoreRetrieval.Helper;
    using Estat.Sri.MappingStoreRetrieval.Manager;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    /// This is a class that retrieves structural metadata from the a mapping store. It differs from DataAccess class in that it's methods return SDMX Model objects instead of MappingObjectModel object and deals only with Structural Metadata, ignoring other entities. This way pulling non-structural metadata entities from mapping store like mapping set, dataset .e.t.c. is avoided, changes to MappingObjectModel or DataAccess are avoded and code size is reduced since conversion from MappingObjectModel to SDMX Model will not be needed.
    /// </summary>
    public class StructureAccess
    {
        #region Constants and Fields

        /// <summary>
        ///   This field holds the Enteprise Library Database object.
        /// </summary>
        private readonly Database _mappingStoreDb;

        /// <summary>
        ///   This field holds the collection of SQL ORDER BY that should be appended to the corresponding SQL query if set.
        /// </summary>
        private readonly Dictionary<SqlQuery, string> _sqlOrderByCollection = new Dictionary<SqlQuery, string>();

        /// <summary>
        ///   This field holds the collection of SQL Queries
        /// </summary>
        private readonly Dictionary<SqlQuery, string> _sqlQueryCollection = new Dictionary<SqlQuery, string>();

        /// <summary>
        /// The mapping store provider name
        /// </summary>
        private readonly string _providerName;

        /// <summary>
        ///   the list of dataflows that are allowed to show. Set to null to allow all.
        /// </summary>
        private ICollection<IMaintainableRefObject> _allowedDataflows;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="StructureAccess"/> class. 
        /// </summary>
        /// <exception cref="System.ArgumentNullException">
        /// connectionStringSettings is null
        /// </exception>
        /// <param name="connectionStringSettings">
        /// The connection string parameters used to connect to the Mapping Store Database 
        /// </param>
        public StructureAccess(ConnectionStringSettings connectionStringSettings)
        {
            if (connectionStringSettings == null)
            {
                throw new ArgumentNullException("connectionStringSettings");
            }

            this.MaxSqlParameters = 1000;
            this.ReturnDetails = true;
            this._providerName = connectionStringSettings.ProviderName;

            this._mappingStoreDb = new Database(connectionStringSettings);

            this.InitializeSqlQueries();
        }

        #endregion

        #region Delegates

        /// <summary>
        /// This delegate is used for methods that retrieve Items of a ItemScheme and populate the output List
        /// </summary>
        /// <param name="itemSchemeBean">
        /// The <see cref="ItemSchemeBean"/> to fill with <see cref="ItemBean"/> 
        /// </param>
        /// <param name="parentSysId">
        /// The primary key of the Item Scheme from Mapping Store table ARTEFACT.ART_ID field 
        /// </param>
        private delegate void FillItemsDelegate(ItemSchemeBean itemSchemeBean, long parentSysId);

        /// <summary>
        /// The handle item child delegate.
        /// </summary>
        /// <param name="itemSchemeBean">
        /// The item scheme bean. 
        /// </param>
        /// <param name="allItems">
        /// The all items. 
        /// </param>
        /// <param name="childItems">
        /// The child items. 
        /// </param>
        /// <param name="childSysId">
        /// The child sys id. 
        /// </param>
        /// <param name="child">
        /// The child. 
        /// </param>
        private delegate void HandleItemChildDelegate(
            ItemSchemeBean itemSchemeBean, 
            Dictionary<long, ItemBean> allItems, 
            Dictionary<long, long> childItems, 
            long childSysId, 
            ItemBean child);

        #endregion

        #region Enums

        /// <summary>
        /// The sql query.
        /// </summary>
        private enum SqlQuery
        {
            /// <summary>
            ///   Category Ref (From dataflows)
            /// </summary>
            CategoryRef, 

            /// <summary>
            ///   KeyFamily Ref (From dataflows)
            /// </summary>
            KeyFamilyRef, 

            /// <summary>
            ///   Dataflow Ref (From categories)
            /// </summary>
            DataflowRef, 

/*
            /// <summary>
            ///   LOCALISED_STRING for Artefacts
            /// </summary>
            ArtefactText, 
*/

/*
            /// <summary>
            ///   LOCALISED_STRING for Items
            /// </summary>
            ItemText, 
*/

            /// <summary>
            ///   Attribute attachment groups
            /// </summary>
            AttachmentGroups, 

            /// <summary>
            ///   Query for getting the component
            /// </summary>
            Component, 

            /*
                        /// <summary>
                        /// Query for getting the MAPPED COMPONENT
                        /// </summary>
                        MAPPED_COMPONENT, 
            */

            /// <summary>
            ///   DSD GROUP
            /// </summary>
            DsdGroup, 

            /// <summary>
            ///   Query for getting the CATEGORY
            /// </summary>
            Category, 

            /// <summary>
            ///   Query for getting the CONCEPT
            /// </summary>
            Concept, 

            /// <summary>
            ///   Query for getting the DSD_CODE
            /// </summary>
            DsdCode, 

            /// <summary>
            ///   Query for getting the CONCEPT_SCHEME
            /// </summary>
            ConceptScheme, 

            /// <summary>
            ///   Query for getting the CATEGORY_SCHEME
            /// </summary>
            CategoryScheme, 

            /// <summary>
            ///   Query for getting the DATAFLOW
            /// </summary>
            Dataflow, 

            /// <summary>
            ///   Query for getting the DSD
            /// </summary>
            Dsd, 

            /// <summary>
            ///   Query for getting the CODELIST
            /// </summary>
            CodeList, 

            /// <summary>
            ///   Query to get the dataflows with mapping set and without any 1-N and N-1 mappings without transcoding
            /// </summary>
            DataflowPublished,

            /*
                        /// <summary>
                        ///   Check if all non-measure dimensions and mandatory attributes are mapped
                        /// </summary>
                        CheckMandatory, 


                        /// <summary>
                        ///   Check if measure dimension and pm are mapped
                        /// </summary>
                        CheckPk, 

                        /// <summary>
                        ///   Check if XS measures are mapped
                        /// </summary>
                        CheckXS, 

                        /// <summary>
                        ///   Check if XS measures exist
                        /// </summary>
                        HasXS, 
                        */

            /// <summary>
            ///   Query to get the HCL
            /// </summary>
            Hcl, 

            /// <summary>
            ///   Query to get the hierarchies
            /// </summary>
            Hierarchy, 

            /// <summary>
            ///   Query to get the HCL levels
            /// </summary>
            Level, 

            /// <summary>
            ///   Query to get the HCL_CODE (CodelistRef in XML)
            /// </summary>
            HclCode, 

            /// <summary>
            ///   QUery to get CodelistRef of a HCL
            /// </summary>
            HclCodelistRef, 

            /// <summary>
            ///   Query to get a KeyFamily by Dataflow
            /// </summary>
            DsdByDataflow, 

            /// <summary>
            ///   Query to get the transcoded codes
            /// </summary>
            TranscodedCodes,

            /// <summary>
            ///  Query to get the local codes
            /// </summary>
            LocalCodes
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///   Gets or sets the number of maximum parameters for prepared statements. It defaults to 1000.
        /// </summary>
        /// <remarks>
        ///   The default value 1000 works at least for MS SQL Server 2005, Oracle 10g and MySQL 5.1. Higher versions should work as well.
        /// </remarks>
        public int MaxSqlParameters { get; set; }

        /// <summary>
        ///   Gets or sets a value indicating whether to return details or not
        /// </summary>
        /// <remarks>
        ///   Eurostat addition to the standard SDMX XML implementation. This is used for return the details of the referenced artefact or not (e.g. the codes of a Codelist). The default value is true in order to support the same behaviour with the standard implementation (i.e. the attribute is missing)
        /// </remarks>
        public bool ReturnDetails { get; set; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Get a list of CategoryScheme matching the given id, version and agencyID. If any of the parameter is null or empty it will act as wildcard
        /// </summary>
        /// <param name="id">
        /// The ID or leave empty to act as wildcard 
        /// </param>
        /// <param name="version">
        /// The Version or leave empty to act as wildcard 
        /// </param>
        /// <param name="agencyId">
        /// The AgencyID or leave empty to act as wildcard 
        /// </param>
        /// <returns>
        /// The list of matched CategorySchemeBean objects 
        /// </returns>
        public Collection<CategorySchemeBean> GetCategoryScheme(string id, string version, string agencyId)
        {
            Collection<CategorySchemeBean> ret = this.GetItemScheme<CategorySchemeBean>(
                id, version, agencyId, SqlQuery.CategoryScheme, this.FillCategories);
            return ret;
        }

        /// <summary>
        /// Get a list of CodeList matching the given id, version and agencyID. If any of the parameter is null or empty it will act as wildcard
        /// </summary>
        /// <param name="id">
        /// The ID or leave empty to act as wildcard 
        /// </param>
        /// <param name="version">
        /// The Version or leave empty to act as wildcard 
        /// </param>
        /// <param name="agencyId">
        /// The AgencyID or leave empty to act as wildcard 
        /// </param>
        /// <returns>
        /// The list of matched CodeListBean objects 
        /// </returns>
        public Collection<CodeListBean> GetCodeList(string id, string version, string agencyId)
        {
            Collection<CodeListBean> ret = this.GetItemScheme<CodeListBean>(
                id, version, agencyId, SqlQuery.CodeList, this.FillCodes);

            return ret;
        }

        /// <summary>
        /// Get a list of CodeList matching the given id, version and agencyID. If any of the parameter is null or empty it will act as wildcard
        /// </summary>
        /// <param name="id">
        ///   The ID or leave empty to act as wildcard 
        /// </param>
        /// <param name="version">
        ///   The Version or leave empty to act as wildcard 
        /// </param>
        /// <param name="agencyId">
        ///   The AgencyID or leave empty to act as wildcard 
        /// </param>
        /// <param name="dataflowId">
        ///   The dataflow id 
        /// </param>
        /// <param name="dataflowVersion">
        ///   The dataflow Version. 
        /// </param>
        /// <param name="dataflowAgencyId">
        ///   The dataflow Agency Id. 
        /// </param>
        /// <param name="componentConceptRef">
        ///   The component Concept Ref. 
        /// </param>
        /// <param name="isTranscoded"> 
        ///     Set to true if component is transcoded; otherwise false 
        /// </param>
        /// <returns>
        /// The list of matched CodeListBean objects 
        /// </returns>
        public Collection<CodeListBean> GetCodeList(string id, string version, string agencyId, string dataflowId, string dataflowVersion, string dataflowAgencyId, string componentConceptRef, bool isTranscoded)
        {
            var dataflowRefBean = new DataflowRefBean { Id = dataflowId, Version = dataflowVersion, AgencyID = dataflowAgencyId };
            Collection<CodeListBean> ret = this.GetItemScheme<CodeListBean>(
                id, 
                version, 
                agencyId, 
                SqlQuery.CodeList, 
                (x, y) => this.FillCodes(x, y, dataflowRefBean, componentConceptRef, isTranscoded));

            return ret;
        }

        /// <summary>
        /// Get a list of CodeList matching the given id, version and agencyID. If any of the parameter is null or empty it will act as wildcard
        /// </summary>
        /// <param name="id">
        /// The ID or leave empty to act as wildcard 
        /// </param>
        /// <param name="version">
        /// The Version or leave empty to act as wildcard 
        /// </param>
        /// <param name="agencyId">
        /// The AgencyID or leave empty to act as wildcard 
        /// </param>
        /// <param name="subset">
        /// The list of items to retrieve 
        /// </param>
        /// <returns>
        /// The list of matched CodeListBean objects 
        /// </returns>
        public Collection<CodeListBean> GetCodeList(string id, string version, string agencyId, IList<string> subset)
        {
            FillItemsDelegate hashMethod = (itemSchemeBean, parentSysId) => this.FillCodesHash(itemSchemeBean, parentSysId, subset);
            FillItemsDelegate whereInMethod = (itemSchemeBean, parentSysId) => this.FillCodes(itemSchemeBean, parentSysId, subset);
            FillItemsDelegate selected = whereInMethod;
            switch (this._providerName)
            {
                case MappingStoreDefaultConstants.SqlServerProvider:
                    // SQL server performs very bad with 'IN'
                    selected = hashMethod;

                    break;
                case MappingStoreDefaultConstants.MySqlProvider:
                    if (subset.Count > 2000)
                    {
                        selected = hashMethod;
                    }

                    break;
                case MappingStoreDefaultConstants.OracleProvider:
                case MappingStoreDefaultConstants.OracleProviderOdp:
                    if (subset.Count > 4000)
                    {
                        selected = hashMethod;
                    }

                    break;
                default:
                    if (subset.Count > 1000)
                    {
                        selected = hashMethod;
                    }

                    break;
            }

            Collection<CodeListBean> ret = this.GetItemScheme<CodeListBean>(
                id, 
                version, 
                agencyId, 
                SqlQuery.CodeList, 
                selected);

            return ret;
        }

        /// <summary>
        /// Get a list of ConceptScheme matching the given id, version and agencyID. If any of the parameter is null or empty it will act as wildcard
        /// </summary>
        /// <param name="id">
        /// The ID or leave empty to act as wildcard 
        /// </param>
        /// <param name="version">
        /// The Version or leave empty to act as wildcard 
        /// </param>
        /// <param name="agencyId">
        /// The AgencyID or leave empty to act as wildcard 
        /// </param>
        /// <returns>
        /// The list of matched ConceptSchemeBean objects 
        /// </returns>
        public Collection<ConceptSchemeBean> GetConceptScheme(string id, string version, string agencyId)
        {
            Collection<ConceptSchemeBean> ret = this.GetItemScheme<ConceptSchemeBean>(
                id, version, agencyId, SqlQuery.ConceptScheme, this.FillConcepts);
            return ret;
        }

        /// <summary>
        /// Get a list of Dataflow matching the given id, version and agencyID. If any of the parameter is null or empty it will act as wildcard
        /// </summary>
        /// <param name="id">
        /// The ID or leave empty to act as wildcard 
        /// </param>
        /// <param name="version">
        /// The Version or leave empty to act as wildcard 
        /// </param>
        /// <param name="agencyId">
        /// The AgencyID or leave empty to act as wildcard 
        /// </param>
        /// <returns>
        /// The list of matched DataflowBean objects 
        /// </returns>
        public Collection<DataflowBean> GetDataflow(string id, string version, string agencyId)
        {
            var ret = new Collection<DataflowBean>();

            // This dictionary is used to retrieve Name & Description
            var sysIdArtefacts = new List<KeyValuePair<long, DataflowBean>>();
            var securityHelper = new SecurityHelper(this._allowedDataflows, this._mappingStoreDb);
            using (
                DbCommand command = this.CreateCommandForDataflow(
                    SqlQuery.Dataflow, id, version, agencyId, securityHelper))
            {
                if (securityHelper.ShouldCancel)
                {
                    return ret;
                }

                this.AddArtefactParameters(command, id, version, agencyId);
                securityHelper.AddParameters(command);
                this.RetrieveArtefacts(sysIdArtefacts, command);
            }

            foreach (KeyValuePair<long, DataflowBean> sysIdArt in sysIdArtefacts)
            {
                long sysId = sysIdArt.Key;
                DataflowBean artefact = sysIdArt.Value;
                if (this.ReturnDetails)
                {
                    artefact.KeyFamilyRef = this.GetKeyFamilyRef(sysId);
                    this.PopulateCategoryRefs(sysId, artefact);
                }

                if (artefact.Names.Count == 0)
                {
                    artefact.Names.Add(new TextTypeBean(artefact.Id, "en"));
                }

                ret.Add(artefact);
            }

            return ret;
        }

        /// <summary>
        /// Get a list of published Dataflow matching the given id, version and agencyID. If any of the parameter is null or empty it will act as wildcard
        /// </summary>
        /// <param name="id">
        /// The ID or leave empty to act as wildcard 
        /// </param>
        /// <param name="version">
        /// The Version or leave empty to act as wildcard 
        /// </param>
        /// <param name="agencyId">
        /// The AgencyID or leave empty to act as wildcard 
        /// </param>
        /// <returns>
        /// The list of matched DataflowBean objects 
        /// </returns>
        public Collection<DataflowBean> GetDataflowPublished(string id, string version, string agencyId)
        {
            var ret = new Collection<DataflowBean>();

            // This dictionary is used to retrieve Name & Description
            var sysIdArtefacts = new List<KeyValuePair<long, DataflowBean>>();
            var securityHelper = new SecurityHelper(this._allowedDataflows, this._mappingStoreDb);
            using (
                DbCommand command = this.CreateCommandForDataflow(
                    SqlQuery.DataflowPublished, id, version, agencyId, securityHelper))
            {
                if (securityHelper.ShouldCancel)
                {
                    return ret;
                }

                this.AddArtefactParameters(command, id, version, agencyId);
                securityHelper.AddParameters(command);
                this.RetrieveArtefacts(sysIdArtefacts, command);
            }

            // first find the latest complete versions of each dataflow
            var idAgencyToDataflow = new Dictionary<string, long>();
            var sysIdDataflow = new Dictionary<long, DataflowBean>();
            foreach (KeyValuePair<long, DataflowBean> sysIdArt in sysIdArtefacts)
            {
                long sysId = sysIdArt.Key;
                DataflowBean artefact = sysIdArt.Value;
                string key = artefact.Id + artefact.AgencyId;

                // NOTE it expects the SQL Query to have a ORDER BY ID, VERSION, AGENCY
                idAgencyToDataflow[key] = sysId;
                sysIdDataflow.Add(sysId, artefact);
                ////if (this.IsCompleteMapping(sysId))
                ////{
                ////    // NOTE it expects the SQL Query to have a ORDER BY ID, VERSION, AGENCY
                ////    idAgencyToDataflow[key] = sysId;
                ////    sysIdDataflow.Add(sysId, artefact);
                ////}
            }

            // then populate the complete
            foreach (long sysId in idAgencyToDataflow.Values)
            {
                DataflowBean artefact = sysIdDataflow[sysId];
                if (this.ReturnDetails)
                {
                    artefact.KeyFamilyRef = this.GetKeyFamilyRef(sysId);
                    this.PopulateCategoryRefs(sysId, artefact);
                }

                if (artefact.Names.Count == 0)
                {
                    artefact.Names.Add(new TextTypeBean(artefact.Id, "en"));
                }

                ret.Add(artefact);
            }

            return ret;
        }

        /// <summary>
        /// Get a list of Hierarchical CodeList matching the given id, version and agencyID. If any of the parameter is null or empty it will act as wildcard
        /// </summary>
        /// <param name="id">
        /// The ID or leave empty to act as wildcard 
        /// </param>
        /// <param name="version">
        /// The Version or leave empty to act as wildcard 
        /// </param>
        /// <param name="agencyId">
        /// The AgencyID or leave empty to act as wildcard 
        /// </param>
        /// <returns>
        /// The list of matched HierarchicalCodelistBean objects 
        /// </returns>
        public Collection<HierarchicalCodelistBean> GetHierarchicalCodeList(string id, string version, string agencyId)
        {
            var ret = new Collection<HierarchicalCodelistBean>();
            var sysIdArtefacts = new List<KeyValuePair<long, HierarchicalCodelistBean>>();

            using (DbCommand command = this.CreateCommandForArtefact(SqlQuery.Hcl, id, version, agencyId))
            {
                this.AddArtefactParameters(command, id, version, agencyId);
                this.RetrieveArtefacts(sysIdArtefacts, command);
            }

            foreach (KeyValuePair<long, HierarchicalCodelistBean> sysIdArtefact in sysIdArtefacts)
            {
                long sysId = sysIdArtefact.Key;
                HierarchicalCodelistBean hcl = sysIdArtefact.Value;
                if (this.ReturnDetails)
                {
                    this.GetCodelistRefs(sysId, hcl.CodelistRefs);
                    this.FillHierarchy(hcl, sysId);
                }

                if (hcl.Names.Count == 0)
                {
                    hcl.Names.Add(new TextTypeBean(hcl.Id, "en"));
                }

                ret.Add(hcl);
            }

            return ret;
        }

        /// <summary>
        /// Get a list of KeyFamily matching the given id, version and agencyID. If any of the parameter is null or empty it will act as wildcard
        /// </summary>
        /// <param name="id">
        /// The ID or leave empty to act as wildcard 
        /// </param>
        /// <param name="version">
        /// The Version or leave empty to act as wildcard 
        /// </param>
        /// <param name="agencyId">
        /// The AgencyID or leave empty to act as wildcard 
        /// </param>
        /// <returns>
        /// The list of matched KeyFamilyBean objects 
        /// </returns>
        public Collection<KeyFamilyBean> GetKeyFamily(string id, string version, string agencyId)
        {
            var ret = new Collection<KeyFamilyBean>();
            var sysIdArtefacts = new List<KeyValuePair<long, KeyFamilyBean>>();

            using (DbCommand command = this.CreateCommandForArtefact(SqlQuery.Dsd, id, version, agencyId))
            {
                this.AddArtefactParameters(command, id, version, agencyId);
                this.RetrieveArtefacts(sysIdArtefacts, command);
            }

            foreach (KeyValuePair<long, KeyFamilyBean> sysIdArt in sysIdArtefacts)
            {
                long sysId = sysIdArt.Key;
                KeyFamilyBean artefact = sysIdArt.Value;
                if (this.ReturnDetails)
                {
                    this.PopulateGroups(sysId, artefact);
                    this.FillComponents(artefact, sysId);
                }

                if (artefact.Names.Count == 0)
                {
                    artefact.Names.Add(new TextTypeBean(artefact.Id, "en"));
                }

                ret.Add(artefact);
            }

            return ret;
        }

        /// <summary>
        /// Gets the KeyFamily from a dataflow matching the given id, version and agencyID. If any of the parameter is null or empty it will act as wildcard
        /// </summary>
        /// <param name="id">
        /// The ID 
        /// </param>
        /// <param name="version">
        /// The Version or leave empty to act as wildcard 
        /// </param>
        /// <param name="agencyId">
        /// The AgencyID or leave empty to act as wildcard 
        /// </param>
        /// <returns>
        /// The list of matched KeyFamilyBean objects 
        /// </returns>
        public KeyFamilyBean GetKeyFamilyFromDataflow(string id, string version, string agencyId)
        {
            var sysIdArtefacts = new List<KeyValuePair<long, KeyFamilyBean>>();
            var securityHelper = new SecurityHelper(this._allowedDataflows, this._mappingStoreDb);
            using (
                DbCommand command = this.CreateCommandForGetDsdByDataflow(
                    SqlQuery.DsdByDataflow, id, version, agencyId, securityHelper))
            {
                this.AddArtefactParameters(command, id, version, agencyId);
                this.RetrieveArtefacts(sysIdArtefacts, command);
            }

            foreach (KeyValuePair<long, KeyFamilyBean> sysIdArt in sysIdArtefacts)
            {
                long sysId = sysIdArt.Key;
                KeyFamilyBean artefact = sysIdArt.Value;
                if (this.ReturnDetails)
                {
                    this.PopulateGroups(sysId, artefact);
                    this.FillComponents(artefact, sysId);
                }

                if (artefact.Names.Count == 0)
                {
                    artefact.Names.Add(new TextTypeBean(artefact.Id, "en"));
                }

                return artefact;
            }

            return null;
        }

        /// <summary>
        /// Set the list of dataflows that are allowed to show. Set to null to allow all.
        /// </summary>
        /// <param name="allowedDataflows">
        /// the list of dataflows that are allowed to show. Set to null to allow all. 
        /// </param>
        public void SetAllowedDataFlows(ICollection<DataflowRefBean> allowedDataflows)
        {
            this._allowedDataflows = allowedDataflows;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Build a string suitable for <see cref="CodelistRefBean.Alias"/> and <see cref="CodeRefBean.CodelistAliasRef"/>
        /// </summary>
        /// <param name="id">
        /// The Codelist ID 
        /// </param>
        /// <param name="agency">
        /// The Codelist Agency 
        /// </param>
        /// <param name="version">
        /// The Codelist version 
        /// </param>
        /// <returns>
        /// The build codelist ref alias. 
        /// </returns>
        private static string BuildCodelistRefAlias(string id, string agency, string version)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0}@{1}@{2}", id, agency, version).Replace(
                ".", string.Empty);
        }

        /// <summary>
        /// Create an SQL Query for an Artefact based entity
        /// </summary>
        /// <param name="table">
        /// The name of the table 
        /// </param>
        /// <param name="primaryKeyColumn">
        /// The name of the primary key column 
        /// </param>
        /// <returns>
        /// A string containing the SQL query 
        /// </returns>
        private static string CreateSqlQueryForArtefact(string table, string primaryKeyColumn)
        {
            var sqlCommand = new StringBuilder();
            sqlCommand.AppendFormat(
                "SELECT T.{0} as SYSID, A.ID,  A.AGENCY, A.VERSION, A.VALID_FROM, A.VALID_TO, A.IS_FINAL, LN.TEXT, LN.LANGUAGE, LN.TYPE ", 
                primaryKeyColumn);
            sqlCommand.AppendFormat(CultureInfo.InvariantCulture, "FROM {0} T, ARTEFACT A ", table);
            sqlCommand.Append(" LEFT OUTER JOIN LOCALISED_STRING LN ON LN.ART_ID = A.ART_ID  ");
            sqlCommand.AppendFormat(CultureInfo.InvariantCulture, "WHERE (T.{0} = A.ART_ID) ", primaryKeyColumn);
            return sqlCommand.ToString();
        }

        /// <summary>
        /// Fill parent items
        /// </summary>
        /// <param name="itemSchemeBean">
        /// The item scheme bean. 
        /// </param>
        /// <param name="handleItemChild">
        /// The handle item child. 
        /// </param>
        /// <param name="childItems">
        /// The child items. 
        /// </param>
        /// <param name="allItems">
        /// All items. 
        /// </param>
        /// <param name="orderedItems">
        /// The ordered items. 
        /// </param>
        /// <typeparam name="T">
        /// The <see cref="ItemBean"/> based type 
        /// </typeparam>
        private static void FillParentItems<T>(
            ItemSchemeBean itemSchemeBean, 
            HandleItemChildDelegate handleItemChild, 
            Dictionary<long, long> childItems, 
            Dictionary<long, ItemBean> allItems, 
            IEnumerable<KeyValuePair<long, ItemBean>> orderedItems) where T : ItemBean, new()
        {
            foreach (KeyValuePair<long, ItemBean> item in orderedItems)
            {
                long sysId = item.Key;
                var itemBean = (T)item.Value;
                handleItemChild(itemSchemeBean, allItems, childItems, sysId, itemBean);
            }
        }

        /// <summary>
        /// Get null, true or false from the specified field from the specified row of dataReader
        /// </summary>
        /// <param name="dataReader">
        /// The data reader to get the value from 
        /// </param>
        /// <param name="field">
        /// The name of the field 
        /// </param>
        /// <returns>
        /// Null if the field value at this row is null, "true" if is <see cref="bool"/> true and false otherwise 
        /// </returns>
        private static string GetTriState(IDataRecord dataReader, string field)
        {
            if (DataReaderHelper.GetString(dataReader, field) != null)
            {
                return DataReaderHelper.GetBoolean(dataReader, field) ? "true" : "false";
            }

            return null;
        }

        /// <summary>
        /// Handle code child. It will add code to items list and populate the parents
        /// </summary>
        /// <param name="itemSchemeBean">
        /// The parent <see cref="ItemSchemeBean"/> 
        /// </param>
        /// <param name="allItems">
        /// A map with the sys id (primary key) as key and the SDMX ItemBean as value 
        /// </param>
        /// <param name="childItems">
        /// A map with the sys id (primary key) of a child as key and it's parent sysid as value 
        /// </param>
        /// <param name="sysId">
        /// The current sysId 
        /// </param>
        /// <param name="item">
        /// The current item bean 
        /// </param>
        private static void HandleCodeItem(
            ItemSchemeBean itemSchemeBean, 
            Dictionary<long, ItemBean> allItems, 
            Dictionary<long, long> childItems, 
            long sysId, 
            ItemBean item)
        {
            long parentItemId;
            if (childItems.TryGetValue(sysId, out parentItemId))
            {
                ItemBean parent;
                if (allItems.TryGetValue(parentItemId, out parent))
                {
                    ((CodeBean)item).ParentCode = parent.Id;
                }
            }

            itemSchemeBean.AddItem(item);
        }

        /*
        /// <summary>
        /// Retrieve the common <see cref="VersionableArtefactBean"/> infomation from Mapping Store ARTEFACT table. This method does not retrieve the Names and Description
        /// </summary>
        /// <param name="sysIdArtefacts">A dictionary with key the primary key in Mapping Store</param>
        /// <param name="dbCommand">The DbCommand which will be used to retrieve the data</param>
        private void RetrieveVersionableArtefacts<T>(Dictionary<long, T> sysIdArtefacts, DbCommand dbCommand) where T : VersionableArtefactBean, new() {
            using (IDataReader dataReader = _mappingStoreDb.ExecuteReader(dbCommand)) {
                int sysIdIdx = dataReader.GetOrdinal("SYSID");
                int idIdx = dataReader.GetOrdinal("ID");
                int versionIdx = dataReader.GetOrdinal("VERSION");
                int validFromIdx = dataReader.GetOrdinal("VALID_FROM");
                int validToIdx = dataReader.GetOrdinal("VALID_TO");
                while (dataReader.Read()) {
                    T artefact = new T();
                    artefact.Id = DataReaderHelper.GetString(dataReader, idIdx); // "ID"
                    artefact.Version = DataReaderHelper.GetString(dataReader, versionIdx); // "VERSION"
                    if ("1.0".Equals(artefact.Version)) {
                        artefact.Version = null;
                    }
                    artefact.ValidFrom = DataReaderHelper.GetString(dataReader, validFromIdx);
                    artefact.ValidTo = DataReaderHelper.GetString(dataReader, validToIdx);
                    long sysId = DataReaderHelper.GetInt64(dataReader, sysIdIdx);
                    sysIdArtefacts.Add(sysId, artefact);
                }
            }
        }
*/

        /// <summary>
        /// Populate the common properties of an Item
        /// </summary>
        /// <param name="item">
        /// The item to populate 
        /// </param>
        /// <param name="dataReader">
        /// The IDataReader to read the values from 
        /// </param>
        /// <param name="idIndex">
        /// The field index of the ITEM.ID field 
        /// </param>
        private static void PopulateItem(IdentifiableArtefactBean item, IDataRecord dataReader, int idIndex)
        {
            // ReSharper restore SuggestBaseTypeForParameter
            item.Id = DataReaderHelper.GetString(dataReader, idIndex); // "ID"
        }

        /// <summary>
        /// Read the localised string from <paramref name="dataReader"/>
        /// </summary>
        /// <param name="item">
        /// The <see cref="INameableMutableObject"/> . 
        /// </param>
        /// <param name="typeIdx">
        /// The LOCALISED_STRING.TYPE ordinal 
        /// </param>
        /// <param name="txtIdx">
        /// The LOCALISED_STRING.TEXT ordinal 
        /// </param>
        /// <param name="langIdx">
        /// The LOCALISED_STRING.LANGUAGE ordinal 
        /// </param>
        /// <param name="dataReader">
        /// The MASTORE db <see cref="IDataReader"/> 
        /// </param>
        private static void ReadLocalisedString(INameableMutableObject item, int typeIdx, int txtIdx, int langIdx, IDataRecord dataReader)
        {
           
           var  value = DataReaderHelper.GetString(dataReader, txtIdx);
            var locale = DataReaderHelper.GetString(dataReader, langIdx);
            string type = DataReaderHelper.GetString(dataReader, typeIdx);

            switch (type)
            {
                case LocalisedStringType.Name:
                    item.AddName(locale, value);
                    break;
                case LocalisedStringType.Desc:
                    item.AddDescription(locale, value);
                    break;
            }
        }

        /// <summary>
        /// Add to the given DbCommand the parameters for any not empty id, version and agency
        /// </summary>
        /// <param name="command">
        /// The DbCommand to add the parameters to 
        /// </param>
        /// <param name="id">
        /// The ID or leave empty to act as wildcard 
        /// </param>
        /// <param name="version">
        /// The Version or leave empty to act as wildcard 
        /// </param>
        /// <param name="agencyId">
        /// The AgencyID or leave empty to act as wildcard 
        /// </param>
        private void AddArtefactParameters(DbCommand command, string id, string version, string agencyId)
        {
            if (!string.IsNullOrEmpty(id))
            {
                this._mappingStoreDb.AddInParameter(command, ParameterNameConstants.IdParameter, DbType.String, id);
            }

            if (!string.IsNullOrEmpty(version))
            {
                this._mappingStoreDb.AddInParameter(
                    command, ParameterNameConstants.VersionParameter, DbType.String, version);
            }

            if (!string.IsNullOrEmpty(agencyId))
            {
                this._mappingStoreDb.AddInParameter(
                    command, ParameterNameConstants.AgencyParameter, DbType.String, agencyId);
            }
        }

        /// <summary>
        /// Create a <see cref="DbCommand"/> for an artefact with the given table, primaryKeyColumn and id,version and agency. For the id, version and agency parameters, empty or null is a wildcard.
        /// </summary>
        /// <param name="table">
        /// The name of the <see cref="_sqlQueryCollection"/> key 
        /// </param>
        /// <param name="id">
        /// The ID or leave empty to act as wildcard 
        /// </param>
        /// <param name="version">
        /// The Version or leave empty to act as wildcard 
        /// </param>
        /// <param name="agencyId">
        /// The AgencyID or leave empty to act as wildcard 
        /// </param>
        /// <returns>
        /// A DbCommand from the <see cref="_mappingStoreDb"/> for the given artefact 
        /// </returns>
        private DbCommand CreateCommandForArtefact(SqlQuery table, string id, string version, string agencyId)
        {
            var sqlCommand = new StringBuilder();
            this.CreateArtefactWhereClause(table, id, version, agencyId, sqlCommand);

            string orderBy;
            if (this._sqlOrderByCollection.TryGetValue(table, out orderBy))
            {
                sqlCommand.Append(orderBy);
            }

            return this._mappingStoreDb.GetSqlStringCommand(sqlCommand.ToString());
        }

        /// <summary>
        /// Create the WHERE clause from the specified <paramref name="id"/>, <paramref name="agencyId"/> and <paramref name="version"/> and write it to <paramref name="sqlCommand"/> 
        /// </summary>
        /// <param name="table">The name of the <see cref="_sqlQueryCollection"/> key </param>
        /// <param name="id">
        /// The ID or leave empty to act as wildcard 
        /// </param>
        /// <param name="version">
        /// The Version or leave empty to act as wildcard 
        /// </param>
        /// <param name="agencyId">
        /// The AgencyID or leave empty to act as wildcard 
        /// </param>
        /// <param name="sqlCommand">The output string buffer</param>
        private void CreateArtefactWhereClause(
            SqlQuery table, string id, string version, string agencyId, StringBuilder sqlCommand)
        {
            sqlCommand.Append(this._sqlQueryCollection[table]);
            if (!string.IsNullOrEmpty(id))
            {
                sqlCommand.AppendFormat(
                    "AND A.ID = {0} ", this._mappingStoreDb.BuildParameterName(ParameterNameConstants.IdParameter));
            }

            if (!string.IsNullOrEmpty(version))
            {
                sqlCommand.AppendFormat(
                    "AND A.VERSION = {0} ", this._mappingStoreDb.BuildParameterName(ParameterNameConstants.VersionParameter));
            }

            if (!string.IsNullOrEmpty(agencyId))
            {
                sqlCommand.AppendFormat(
                    "AND A.AGENCY = {0} ", this._mappingStoreDb.BuildParameterName(ParameterNameConstants.AgencyParameter));
            }
        }

        /// <summary>
        /// Create a <see cref="DbCommand"/> for an artefact with the given table, primaryKeyColumn and id,version and agency. For the id, version and agency parameters, empty or null is a wildcard.
        /// </summary>
        /// <param name="table">
        /// The name of the <see cref="_sqlQueryCollection"/> key 
        /// </param>
        /// <param name="id">
        /// The ID or leave empty to act as wildcard 
        /// </param>
        /// <param name="version">
        /// The Version or leave empty to act as wildcard 
        /// </param>
        /// <param name="agencyId">
        /// The AgencyID or leave empty to act as wildcard 
        /// </param>
        /// <param name="securityHelper">
        /// The <see cref="SecurityHelper"/> instance that will be used to add additional filters to 
        /// </param>
        /// <returns>
        /// A DbCommand from the <see cref="_mappingStoreDb"/> for the given artefact 
        /// </returns>
        private DbCommand CreateCommandForDataflow(
            SqlQuery table, string id, string version, string agencyId, SecurityHelper securityHelper)
        {
            var sqlCommand = new StringBuilder();
            this.CreateArtefactWhereClause(table, id, version, agencyId, sqlCommand);

            securityHelper.IdField = "A.ID";
            securityHelper.AgencyField = "A.AGENCY";
            securityHelper.VersionField = "A.VERSION";
            securityHelper.AddWhereClauses(sqlCommand, id);
            sqlCommand.Append(" ORDER BY A.ID, A.VERSION, A.AGENCY");

            return this._mappingStoreDb.GetSqlStringCommand(sqlCommand.ToString());
        }

        /// <summary>
        /// Create a <see cref="DbCommand"/> for an artefact with the given table, primaryKeyColumn and id,version and agency. For the id, version and agency parameters, empty or null is a wildcard.
        /// </summary>
        /// <param name="table">
        /// The name of the <see cref="_sqlQueryCollection"/> key 
        /// </param>
        /// <param name="id">
        /// The ID or leave empty to act as wildcard 
        /// </param>
        /// <param name="version">
        /// The Version or leave empty to act as wildcard 
        /// </param>
        /// <param name="agencyId">
        /// The AgencyID or leave empty to act as wildcard 
        /// </param>
        /// <param name="securityHelper">
        /// The <see cref="SecurityHelper"/> instance that will be used to add additional filters to 
        /// </param>
        /// <returns>
        /// A DbCommand from the <see cref="_mappingStoreDb"/> for the given artefact 
        /// </returns>
        private DbCommand CreateCommandForGetDsdByDataflow(
            SqlQuery table, string id, string version, string agencyId, SecurityHelper securityHelper)
        {
            var sqlCommand = new StringBuilder();
            sqlCommand.Append(this._sqlQueryCollection[table]);
            if (!string.IsNullOrEmpty(id))
            {
                sqlCommand.AppendFormat(
                    "AND D.ID = {0} ", this._mappingStoreDb.BuildParameterName(ParameterNameConstants.IdParameter));
            }

            if (!string.IsNullOrEmpty(version))
            {
                sqlCommand.AppendFormat(
                    "AND D.VERSION = {0} ", 
                    this._mappingStoreDb.BuildParameterName(ParameterNameConstants.VersionParameter));
            }

            if (!string.IsNullOrEmpty(agencyId))
            {
                sqlCommand.AppendFormat(
                    "AND D.AGENCY = {0} ", 
                    this._mappingStoreDb.BuildParameterName(ParameterNameConstants.AgencyParameter));
            }

            securityHelper.IdField = "D.ID";
            securityHelper.AgencyField = "D.AGENCY";
            securityHelper.VersionField = "D.VERSION";
            securityHelper.AddWhereClauses(sqlCommand, id);

            // Use DSD id, version and agency for order by
            sqlCommand.Append(" ORDER BY A.ID, A.VERSION, A.AGENCY");

            return this._mappingStoreDb.GetSqlStringCommand(sqlCommand.ToString());
        }

        /// <summary>
        /// Create a <see cref="DbCommand"/> for an item with the given table, primaryKeyColumn and foreign key column For the id, version and agency parameters, empty or null is a wildcard.
        /// </summary>
        /// <param name="table">
        /// The name of the <see cref="_sqlQueryCollection"/> key 
        /// </param>
        /// <param name="parentSysId">
        /// The parent ItemScheme primary key in Mapping Store 
        /// </param>
        /// <returns>
        /// A DbCommand from the <see cref="_mappingStoreDb"/> for the given item 
        /// </returns>
        private DbCommand CreateCommandForItem(SqlQuery table, long parentSysId)
        {
            var sqlCommand = new StringBuilder(this._sqlQueryCollection[table]);

            string orderBy;
            if (this._sqlOrderByCollection.TryGetValue(table, out orderBy))
            {
                sqlCommand.Append(orderBy);
            }

            DbCommand command = this._mappingStoreDb.GetSqlStringCommand(sqlCommand.ToString());
            this._mappingStoreDb.AddInParameter(command, ParameterNameConstants.IdParameter, DbType.Int64, parentSysId);
            return command;
        }

        /// <summary>
        /// Create an SQL Query for an Item based entity
        /// </summary>
        /// <param name="table">
        /// The name of the table 
        /// </param>
        /// <param name="primaryKeyColumn">
        /// The name of the primary key column 
        /// </param>
        /// <param name="foreignKeyColumn">
        /// The name of the foreign key column to the parent ItemScheme 
        /// </param>
        /// <returns>
        /// A string containing the sql query 
        /// </returns>
        private string CreateSqlQueryForItem(string table, string primaryKeyColumn, string foreignKeyColumn)
        {
            return this.CreateSqlQueryForItem(table, primaryKeyColumn, foreignKeyColumn, null);
        }

        /// <summary>
        /// Create an SQL Query for an Item based entity
        /// </summary>
        /// <param name="table">
        /// The name of the table 
        /// </param>
        /// <param name="primaryKeyColumn">
        /// The name of the primary key column 
        /// </param>
        /// <param name="foreignKeyColumn">
        /// The name of the foreign key column to the parent ItemScheme 
        /// </param>
        /// <param name="parentColumn">
        /// The parent column 
        /// </param>
        /// <returns>
        /// A string containing the sql query 
        /// </returns>
        private string CreateSqlQueryForItem(
            string table, string primaryKeyColumn, string foreignKeyColumn, string parentColumn)
        {
            string paramId = this._mappingStoreDb.BuildParameterName(ParameterNameConstants.IdParameter);

            var sqlCommand = new StringBuilder();
            sqlCommand.AppendFormat(CultureInfo.InvariantCulture, "SELECT T.{0} as SYSID, I.ID ,LN.TEXT, LN.LANGUAGE, LN.TYPE ", primaryKeyColumn);
            if (!string.IsNullOrEmpty(parentColumn))
            {
                sqlCommand.AppendFormat(CultureInfo.InvariantCulture, ", T.{0} as PARENT ", parentColumn);
            }

            sqlCommand.AppendFormat(CultureInfo.InvariantCulture, "FROM {0} T INNER JOIN ITEM I ON T.{1} = I.ITEM_ID", table, primaryKeyColumn);
            sqlCommand.Append(" LEFT OUTER JOIN LOCALISED_STRING LN ON LN.ITEM_ID = I.ITEM_ID ");
            sqlCommand.Append("WHERE ");
            sqlCommand.AppendFormat(CultureInfo.InvariantCulture, "T.{0} = {1}", foreignKeyColumn, paramId);
            return sqlCommand.ToString();
        }

        /// <summary>
        /// Fill the given attribute with the Attachment Groups
        /// </summary>
        /// <param name="attribute">
        /// The attribute that needs to be populated 
        /// </param>
        /// <param name="compId">
        /// The primary key of the attribute in Mapping Store 
        /// </param>
        /// <remarks>
        /// TODO merge with Component query
        /// </remarks>
        private void FillAttachmentGroups(AttributeBean attribute, long compId)
        {
            using (
                DbCommand command =
                    this._mappingStoreDb.GetSqlStringCommand(this._sqlQueryCollection[SqlQuery.AttachmentGroups]))
            {
                this._mappingStoreDb.AddInParameter(command, ParameterNameConstants.IdParameter, DbType.Int64, compId);
                using (IDataReader dataReader = this._mappingStoreDb.ExecuteReader(command))
                {
                    while (dataReader.Read())
                    {
                        attribute.AddAttachmentGroup(DataReaderHelper.GetString(dataReader, "ID"));
                    }
                }
            }
        }

        /// <summary>
        /// Get the Categories
        /// </summary>
        /// <param name="itemSchemeBean">
        /// The parent <see cref="ItemSchemeBean"/> 
        /// </param>
        /// <param name="parentSysId">
        /// The parent ItemScheme primary key in Mapping Store 
        /// </param>
        private void FillCategories(ItemSchemeBean itemSchemeBean, long parentSysId)
        {
            this.FillItemWithParent<CategoryBean>(
                itemSchemeBean, parentSysId, SqlQuery.Category, this.HandleCategoryItem);
        }

        /// <summary>
        /// Retrieve and populate the <see cref="HierarchyBean.CodeRefs"/> for the HIERARCHY with specified Primary KEY
        /// </summary>
        /// <param name="artefact">
        /// The <see cref="HierarchyBean"/> instance to populate 
        /// </param>
        /// <param name="hid">
        /// The Hierarchy Mapping store Primary KEY 
        /// </param>
        private void FillCodeRef(HierarchyBean artefact, long hid)
        {
            var allItems = new Dictionary<long, CodeRefBean>();
            var childItems = new Dictionary<long, long>();
            using (
                DbCommand command = this._mappingStoreDb.GetSqlStringCommand(this._sqlQueryCollection[SqlQuery.HclCode]))
            {
                this._mappingStoreDb.AddInParameter(command, ParameterNameConstants.IdParameter, DbType.Int64, hid);
                using (IDataReader dataReader = this._mappingStoreDb.ExecuteReader(command))
                {
                    int sysIdIdx = dataReader.GetOrdinal("SYSID");
                    int idIdx = dataReader.GetOrdinal("CODE_ID");
                    int parentIdx = dataReader.GetOrdinal("PARENT");
                    int nodeAliasIdIdx = dataReader.GetOrdinal("NodeAliasID");
                    int versionIdx = dataReader.GetOrdinal("VERSION");
                    int levelRefIdx = dataReader.GetOrdinal("LEVEL_REF");
                    int clidIdx = dataReader.GetOrdinal("CLID");
                    int clversionIdx = dataReader.GetOrdinal("CLVERSION");
                    int clagencyIdx = dataReader.GetOrdinal("CLAGENCY");
                    int validFromIdx = dataReader.GetOrdinal("VALID_FROM");
                    int validToIdx = dataReader.GetOrdinal("VALID_TO");
                    while (dataReader.Read())
                    {
                        var codeRef = new CodeRefBean
                            {
                                CodelistAliasRef =
                                    BuildCodelistRefAlias(
                                        DataReaderHelper.GetString(dataReader, clidIdx),
                                        DataReaderHelper.GetString(dataReader, clagencyIdx),
                                        DataReaderHelper.GetString(dataReader, clversionIdx)),
                                Id = DataReaderHelper.GetString(dataReader, idIdx),
                                NodeAliasID = DataReaderHelper.GetString(dataReader, nodeAliasIdIdx),
                                Version = DataReaderHelper.GetString(dataReader, versionIdx)
                            };
                        if ("1.0".Equals(codeRef.Version))
                        {
                            codeRef.Version = null;
                        }

                        codeRef.LevelRef = DataReaderHelper.GetString(dataReader, levelRefIdx);
                        codeRef.ValidFrom = DataReaderHelper.GetString(dataReader, validFromIdx);
                        codeRef.ValidTo = DataReaderHelper.GetString(dataReader, validToIdx);
                        long sysId = DataReaderHelper.GetInt64(dataReader, sysIdIdx);
                        long parentItemId = DataReaderHelper.GetInt64(dataReader, parentIdx);
                        if (parentItemId > long.MinValue)
                        {
                            childItems.Add(sysId, parentItemId);
                        }

                        allItems.Add(sysId, codeRef);
                    }
                }
            }

            foreach (KeyValuePair<long, CodeRefBean> item in allItems)
            {
                long sysId = item.Key;
                CodeRefBean codeRef = item.Value;
                long parentItemId;
                if (childItems.TryGetValue(sysId, out parentItemId))
                {
                    // has parent
                    CodeRefBean parent = allItems[parentItemId];
                    parent.AddCodeRef(codeRef);
                }
                else
                {
                    // add only root elements
                    artefact.AddCodeRef(codeRef);
                }
            }
        }

        /// <summary>
        /// Get the Codes
        /// </summary>
        /// <param name="itemScheme">
        /// The parent <see cref="ItemSchemeBean"/> 
        /// </param>
        /// <param name="parentSysId">
        /// The parent ItemScheme primary key in Mapping Store 
        /// </param>
        private void FillCodes(ItemSchemeBean itemScheme, long parentSysId)
        {
            this.FillItemWithParent<CodeBean>(itemScheme, parentSysId, SqlQuery.DsdCode, HandleCodeItem);
        }

        /// <summary>
        /// Get the Codes
        /// </summary>
        /// <param name="itemScheme">
        ///   The parent <see cref="ItemSchemeBean"/> 
        /// </param>
        /// <param name="parentSysId">
        ///   The parent ItemScheme primary key in Mapping Store 
        /// </param>
        /// <param name="dataflowRef">
        ///   The dataflow Ref. 
        /// </param>
        /// <param name="conceptId">
        ///   The concept Id. 
        /// </param>
        /// <param name="isTranscoded"> Set to true if component is transcoded; otherwise false </param>
        private void FillCodes(ItemSchemeBean itemScheme, long parentSysId, RefBean dataflowRef, string conceptId, bool isTranscoded)
        {
            var allItems = new Dictionary<long, ItemBean>();
            var orderedItems = new List<KeyValuePair<long, ItemBean>>();
            var childItems = new Dictionary<long, long>();

            using (
                DbCommand command =
                    this.CreateCommandForItem(
                        isTranscoded ? SqlQuery.TranscodedCodes : SqlQuery.LocalCodes, parentSysId))
            {
                this.SetupTranscodedCodeParameters(dataflowRef, conceptId, command);
                this.ReadItems<CodeBean>(allItems, orderedItems, command, childItems);
            }

            FillParentItems<CodeBean>(itemScheme, HandleCodeItem, childItems, allItems, orderedItems);
        }

        /// <summary>
        /// Get the Codes
        /// </summary>
        /// <param name="itemSchemeBean">
        /// The parent <see cref="ItemSchemeBean"/> 
        /// </param>
        /// <param name="parentSysId">
        /// The parent ItemScheme primary key in Mapping Store 
        /// </param>
        /// <param name="subset">
        /// The list of items to retrieve 
        /// </param>
        private void FillCodes(ItemSchemeBean itemSchemeBean, long parentSysId, ICollection<string> subset) 
        {
            var allItems = new Dictionary<long, ItemBean>();
            var orderedItems = new List<KeyValuePair<long, ItemBean>>();
            var childItems = new Dictionary<long, long>();
            var sql = new StringBuilder();
            sql.Append(this._sqlQueryCollection[SqlQuery.DsdCode]);
            sql.Append(" AND I.ID IN (");
            int position = sql.Length;
            int maxParameters = Math.Min(this.MaxSqlParameters, subset.Count);
            var parameters = new DbParameter[maxParameters];

            var stack = new Stack<string>(subset);

            using (DbConnection connection = this._mappingStoreDb.CreateConnection())
            {
                connection.Open();
                using (DbCommand command = connection.CreateCommand())
                {
                    var codelistParameter = command.CreateParameter();
                    codelistParameter.DbType = DbType.Int64;
                    codelistParameter.ParameterName = ParameterNameConstants.IdParameter;
                    codelistParameter.Value = parentSysId;
                    
                    for (int i = 0; i < parameters.Length; i++)
                    {
                        var dbParameter = command.CreateParameter();
                        dbParameter.DbType = DbType.String;
                        dbParameter.ParameterName = string.Format(
                            CultureInfo.InvariantCulture, "{0}{1}", ParameterNameConstants.CodeParameterName, i);
                        parameters[i] = dbParameter;
                    }

                    while (stack.Count > 0)
                    {
                        sql.Length = position;

                        maxParameters = Math.Min(stack.Count, this.MaxSqlParameters);

                        for (int i = 0; i < maxParameters; i++)
                        {
                            sql.AppendFormat(
                                "{0},",
                                this._mappingStoreDb.BuildParameterName(ParameterNameConstants.CodeParameterName + i));
                        }

                        sql.Length--;
                        sql.Append(")");

                        command.Parameters.Clear();
                        command.CommandText = sql.ToString();
                        command.Parameters.Add(codelistParameter);

                        for (int i = 0; i < maxParameters; i++)
                        {
                            parameters[i].Value = stack.Pop();
                            command.Parameters.Add(parameters[i]);
                        }

                        this.ReadItems<CodeBean>(allItems, orderedItems, command, childItems);
                    }
                }
            }

            FillParentItems<CodeBean>(itemSchemeBean, HandleCodeItem, childItems, allItems, orderedItems);
        }

        /// <summary>
        /// Get the Codes
        /// </summary>
        /// <param name="itemSchemeBean">
        /// The parent <see cref="ItemSchemeBean"/> 
        /// </param>
        /// <param name="parentSysId">
        /// The parent ItemScheme primary key in Mapping Store 
        /// </param>
        /// <param name="subset">
        /// The list of items to retrieve 
        /// </param>
        private void FillCodesHash(ItemSchemeBean itemSchemeBean, long parentSysId, IList<string> subset)
        {
            var allItems = new Dictionary<long, ItemBean>();
            var orderedItems = new List<KeyValuePair<long, ItemBean>>();
            var childItems = new Dictionary<long, long>();

            // TODO convert to Set<> in .NET 3.5
            var subsetSet = new Dictionary<string, object>(StringComparer.Ordinal);
            for (int i = 0; i < subset.Count; i++)
            {
                subsetSet.Add(subset[i], null);
            }

            using (DbCommand command = this.CreateCommandForItem(SqlQuery.DsdCode, parentSysId))
            {
                using (IDataReader dataReader = this._mappingStoreDb.ExecuteReader(command))
                {
                    int sysIdIdx = dataReader.GetOrdinal("SYSID");
                    int idIdx = dataReader.GetOrdinal("ID");
                    int parentIdx = dataReader.GetOrdinal("PARENT");
                    int txtIdx = dataReader.GetOrdinal("TEXT");
                    int langIdx = dataReader.GetOrdinal("LANGUAGE");
                    int typeIdx = dataReader.GetOrdinal("TYPE");
                    CodeBean item = null;
                    long lastSysId = long.MinValue;
                    while (dataReader.Read())
                    {
                        string id = DataReaderHelper.GetString(dataReader, idIdx);
                        if (subsetSet.ContainsKey(id))
                        {
                            long sysId = DataReaderHelper.GetInt64(dataReader, sysIdIdx);
                            if (item == null || sysId != lastSysId)
                            {
                                lastSysId = sysId;
                                item = new CodeBean { Id = id };

                                orderedItems.Add(new KeyValuePair<long, ItemBean>(sysId, item));
                                allItems.Add(sysId, item);
                                long parentItemId = DataReaderHelper.GetInt64(dataReader, parentIdx);
                                if (parentItemId > long.MinValue)
                                {
                                    childItems.Add(sysId, parentItemId);
                                }
                            }

                            ReadLocalisedString(item, typeIdx, txtIdx, langIdx, dataReader);
                        }
                    }
                }
            }

            FillParentItems<CodeBean>(itemSchemeBean, HandleCodeItem, childItems, allItems, orderedItems);
        }

        /// <summary>
        /// The fill component properties.
        /// </summary>
        /// <param name="sysIdAttributes">
        /// The sys id attributes. 
        /// </param>
        /// <param name="command">
        /// The db command. 
        /// </param>
        /// <param name="parent">
        /// The parent. 
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// Invalid DSD component type
        /// </exception>
        private void FillComponentProperties(
            IDictionary<long, AttributeBean> sysIdAttributes, DbCommand command, KeyFamilyBean parent)
        {
            using (IDataReader dataReader = this._mappingStoreDb.ExecuteReader(command))
            {
                while (dataReader.Read())
                {
                    string type = DataReaderHelper.GetString(dataReader, "TYPE");
                    SdmxComponentType componentType;
                    if (!MappingUtils.TryParseEnum(type, out componentType))
                    {
                        componentType = SdmxComponentType.None;
                    }

                    ComponentBean component;
                    switch (componentType)
                    {
                        case SdmxComponentType.Dimension:
                            var dimension = new DimensionBean
                                {
                                    IsFrequencyDimension = GetTriState(dataReader, "IS_FREQ_DIM"),
                                    IsMeasureDimension = GetTriState(dataReader, "IS_MEASURE_DIM")
                                };
                            component = dimension;
                            parent.AddDimension(dimension);
                            break;
                        case SdmxComponentType.Attribute:
                            {
                                var attribute = new AttributeBean
                                    {
                                        AttachmentLevel = DataReaderHelper.GetString(dataReader, "ATT_ASS_LEVEL"),
                                        AssignmentStatus = DataReaderHelper.GetString(dataReader, "ATT_STATUS"),
                                        IsTimeFormat =
                                            DataReaderHelper.GetBoolean(dataReader, "ATT_IS_TIME_FORMAT")
                                                ? "true"
                                                : "false"
                                    };
                                if (string.Equals(attribute.AttachmentLevel, AttachmentLevelConstants.Group))
                                {
                                    long sysId = DataReaderHelper.GetInt64(dataReader, "COMP_ID");
                                    sysIdAttributes.Add(sysId, attribute);
                                }

                                component = attribute;
                                parent.AddAttribute(attribute);
                            }

                            break;
                        case SdmxComponentType.TimeDimension:
                            var timeDimension = new TimeDimensionBean();
                            component = timeDimension;
                            parent.TimeDimension = timeDimension;
                            break;
                        case SdmxComponentType.PrimaryMeasure:
                            var primaryMeasure = new PrimaryMeasureBean();
                            component = primaryMeasure;
                            parent.PrimaryMeasure = primaryMeasure;
                            break;
                        case SdmxComponentType.CrossSectionalMeasure:
                            {
                                var crossSectionalMeasureBean = new CrossSectionalMeasureBean
                                    { Code = DataReaderHelper.GetString(dataReader, "XS_MEASURE_CODE") };
                                foreach (DimensionBean dim in parent.Dimensions)
                                {
                                    if ("true".Equals(dim.IsMeasureDimension))
                                    {
                                        crossSectionalMeasureBean.MeasureDimension = dim.ConceptRef;
                                    }
                                }

                                component = crossSectionalMeasureBean;
                                parent.AddCrossSectionalMeasure(crossSectionalMeasureBean);
                            }

                            break;
                        default:
                            throw new InvalidOperationException(
                                string.Format(
                                    CultureInfo.InvariantCulture, 
                                    "Invalid DSD Component type.  Mapping Store Database,  COMPONENT.TYPE = '{0}'", 
                                    type));
                    }

                    component.Codelist = DataReaderHelper.GetString(dataReader, "CODELIST_ID");
                    if (component.Codelist != null)
                    {
                        component.CodelistAgency = DataReaderHelper.GetString(dataReader, "CODELIST_AGENCY");
                        component.CodelistVersion = DataReaderHelper.GetString(dataReader, "CODELIST_VERSION");
                    }

                    // TODO : Add support for TextFormat when Mapping Store supports them.
                    /*else {
                                TextFormatTypeBean textFormat = new TextFormatTypeBean();
                                textFormat.TextType = "String";
                                component.TextFormat= textFormat;
                            }*/
                    component.ConceptRef = DataReaderHelper.GetString(dataReader, "CONCEPTREF");
                    component.ConceptSchemeRef = DataReaderHelper.GetString(dataReader, "CONCEPTSCHEME_ID");
                    component.ConceptSchemeVersion = DataReaderHelper.GetString(dataReader, "CONCEPT_VERSION");
                    component.ConceptSchemeAgency = DataReaderHelper.GetString(dataReader, "CONCEPT_AGENCY");
                    component.CrossSectionalAttachDataSet = GetTriState(dataReader, "XS_ATTLEVEL_DS");
                    component.CrossSectionalAttachGroup = GetTriState(dataReader, "XS_ATTLEVEL_GROUP");
                    component.CrossSectionalAttachSection = GetTriState(dataReader, "XS_ATTLEVEL_SECTION");
                    component.CrossSectionalAttachObservation = GetTriState(dataReader, "XS_ATTLEVEL_OBS");
                }
            }
        }

        /// <summary>
        /// Fill the components of a KeyFamilyBean object
        /// </summary>
        /// <param name="parent">
        /// The KeyFamilyBean to populate 
        /// </param>
        /// <param name="parentSysId">
        /// The DSD.DSD_ID PrimaryKey 
        /// </param>
        private void FillComponents(KeyFamilyBean parent, long parentSysId)
        {
            var sysIdAttributes = new Dictionary<long, AttributeBean>();

            using (
                DbCommand command =
                    this._mappingStoreDb.GetSqlStringCommand(this._sqlQueryCollection[SqlQuery.Component]))
            {
                this._mappingStoreDb.AddInParameter(
                    command, ParameterNameConstants.IdParameter, DbType.Int64, parentSysId);

                this.FillComponentProperties(sysIdAttributes, command, parent);
            }

            foreach (KeyValuePair<long, AttributeBean> attr in sysIdAttributes)
            {
                this.FillAttachmentGroups(attr.Value, attr.Key);

                // TODO add support for Attachment Measure when Mapping Store supports it
            }
        }

        /// <summary>
        /// Fill with Concepts
        /// </summary>
        /// <param name="itemSchemeBean">
        /// The parent <see cref="ItemSchemeBean"/> 
        /// </param>
        /// <param name="parentSysId">
        /// The parent ItemScheme primary key in Mapping Store 
        /// </param>
        private void FillConcepts(ItemSchemeBean itemSchemeBean, long parentSysId)
        {
            using (DbCommand command = this.CreateCommandForItem(SqlQuery.Concept, parentSysId))
            {
                using (IDataReader dataReader = this._mappingStoreDb.ExecuteReader(command))
                {
                    int sysIdIdx = dataReader.GetOrdinal("SYSID");
                    int idIdx = dataReader.GetOrdinal("ID");
                    int txtIdx = dataReader.GetOrdinal("TEXT");
                    int langIdx = dataReader.GetOrdinal("LANGUAGE");
                    int typeIdx = dataReader.GetOrdinal("TYPE");
                    long lastSysId = long.MinValue;
                    ConceptBean item = null;
                    while (dataReader.Read())
                    {
                        long sysId = DataReaderHelper.GetInt64(dataReader, sysIdIdx);
                        if (item == null || sysId != lastSysId)
                        {
                            lastSysId = sysId;
                            item = new ConceptBean();
                            PopulateItem(item, dataReader, idIdx);
                            itemSchemeBean.AddItem(item);
                        }

                        ReadLocalisedString(item, typeIdx, txtIdx, langIdx, dataReader);
                    }
                }
            }
        }

        /// <summary>
        /// Retrieve and populate the <see cref="ItemSchemeBean.Items"/> for the HCL with specified Primary KEY
        /// </summary>
        /// <param name="hierarchicalCodelistBean">
        /// The <see cref="ItemSchemeBean"/> to populate 
        /// </param>
        /// <param name="sysId">
        /// The HCL Mapping store Primary KEY 
        /// </param>
        private void FillHierarchy(HierarchicalCodelistBean hierarchicalCodelistBean, long sysId)
        {
            // ReSharper restore SuggestBaseTypeForParameter
            var sysIdArtefacts = new Dictionary<long, HierarchyBean>();
            using (
                DbCommand command =
                    this._mappingStoreDb.GetSqlStringCommand(this._sqlQueryCollection[SqlQuery.Hierarchy]))
            {
                this._mappingStoreDb.AddInParameter(command, ParameterNameConstants.IdParameter, DbType.Int64, sysId);

                using (IDataReader dataReader = this._mappingStoreDb.ExecuteReader(command))
                {
                    int sysIdIdx = dataReader.GetOrdinal("SYSID");
                    int idIdx = dataReader.GetOrdinal("ID");
                    int versionIdx = dataReader.GetOrdinal("VERSION");
                    int validFromIdx = dataReader.GetOrdinal("VALID_FROM");
                    int validToIdx = dataReader.GetOrdinal("VALID_TO");
                    int isFinalIdx = dataReader.GetOrdinal("IS_FINAL");
                    int txtIdx = dataReader.GetOrdinal("TEXT");
                    int langIdx = dataReader.GetOrdinal("LANGUAGE");
                    int typeIdx = dataReader.GetOrdinal("TYPE");
                    long lastSysId = long.MinValue;
                    HierarchyBean artefact = null;
                    while (dataReader.Read())
                    {
                        long hierarchySysId = DataReaderHelper.GetInt64(dataReader, sysIdIdx);
                        if (artefact == null || hierarchySysId != lastSysId)
                        {
                            lastSysId = hierarchySysId;

                            artefact = new HierarchyBean
                                {
                                    Id = DataReaderHelper.GetString(dataReader, idIdx),
                                    Version = DataReaderHelper.GetString(dataReader, versionIdx)
                                };

                            if ("1.0".Equals(artefact.Version))
                            {
                                artefact.Version = null;
                            }

                            artefact.ValidFrom = DataReaderHelper.GetString(dataReader, validFromIdx);
                            artefact.ValidTo = DataReaderHelper.GetString(dataReader, validToIdx);
                            artefact.IsFinal = DataReaderHelper.GetBoolean(dataReader, isFinalIdx);

                            sysIdArtefacts.Add(hierarchySysId, artefact);
                        }

                        ReadLocalisedString(artefact, typeIdx, txtIdx, langIdx, dataReader);
                    }
                }
            }

            foreach (KeyValuePair<long, HierarchyBean> sysIdArtefact in sysIdArtefacts)
            {
                long hid = sysIdArtefact.Key;
                HierarchyBean artefact = sysIdArtefact.Value;
                
                this.FillLevel(artefact, hid);
                this.FillCodeRef(artefact, hid);
                hierarchicalCodelistBean.AddItem(artefact);
            }
        }

        /// <summary>
        /// Fill the specified <paramref name="itemSchemeBean"/> with parent items.
        /// </summary>
        /// <typeparam name="T">
        /// The <see cref="ItemBean"/> based type 
        /// </typeparam>
        /// <param name="itemSchemeBean">
        /// The parent <see cref="ItemSchemeBean"/> 
        /// </param>
        /// <param name="parentSysId">
        /// The parent ItemScheme primary key in Mapping Store 
        /// </param>
        /// <param name="table">
        /// The SQL query to use from <see cref="_sqlQueryCollection"/> 
        /// </param>
        /// <param name="handleItemChild">
        /// The delegate method to execute for each Item 
        /// </param>
        private void FillItemWithParent<T>(
            ItemSchemeBean itemSchemeBean, long parentSysId, SqlQuery table, HandleItemChildDelegate handleItemChild)
            where T : ItemBean, new()
        {
            var allItems = new Dictionary<long, ItemBean>();
            var orderedItems = new List<KeyValuePair<long, ItemBean>>();
            var childItems = new Dictionary<long, long>();

            using (DbCommand command = this.CreateCommandForItem(table, parentSysId))
            {
                this.ReadItems<T>(allItems, orderedItems, command, childItems);
            }

            FillParentItems<T>(itemSchemeBean, handleItemChild, childItems, allItems, orderedItems);
        }

        /// <summary>
        /// Retrieve and populate the <see cref="HierarchyBean.Levels"/> for the HIERARCHY with specified Primary KEY
        /// </summary>
        /// <param name="hierarchy">
        /// the <see cref="HierarchyBean"/> to populate 
        /// </param>
        /// <param name="sysId">
        /// The HIERARCHY Mapping store Primary KEY 
        /// </param>
        private void FillLevel(HierarchyBean hierarchy, long sysId)
        {
            var sysIdArtefacts = new Dictionary<long, LevelBean>();

            // holds the next level id to level id map. It contains all but the first level (with order == 1)
            var orderChain = new Dictionary<long, long>();

            // the last level in the chain
            long firstLevel = 0;

            using (
                DbCommand command = this._mappingStoreDb.GetSqlStringCommand(this._sqlQueryCollection[SqlQuery.Level]))
            {
                this._mappingStoreDb.AddInParameter(command, ParameterNameConstants.IdParameter, DbType.Int64, sysId);
                using (IDataReader dataReader = this._mappingStoreDb.ExecuteReader(command))
                {
                    int sysIdIdx = dataReader.GetOrdinal("SYSID");
                    int idIdx = dataReader.GetOrdinal("ID");
                    int parentIdx = dataReader.GetOrdinal("PARENT");
                    int txtIdx = dataReader.GetOrdinal("TEXT");
                    int langIdx = dataReader.GetOrdinal("LANGUAGE");
                    int typeIdx = dataReader.GetOrdinal("TYPE");
                    long lastSysId = long.MinValue;
                    LevelBean artefact = null;
                    while (dataReader.Read())
                    {
                        long levelId = DataReaderHelper.GetInt64(dataReader, sysIdIdx);
                        if (artefact == null || levelId != lastSysId)
                        {
                            lastSysId = levelId;

                            artefact = new LevelBean { Id = DataReaderHelper.GetString(dataReader, idIdx) };

                            long nextLevelId = DataReaderHelper.GetInt64(dataReader, parentIdx);

                            // TODO CodingType when MSDB supports it
                            if (nextLevelId > long.MinValue)
                            {
                                orderChain[nextLevelId] = levelId;
                            }
                            else
                            {
                                firstLevel = levelId;
                            }

                            sysIdArtefacts.Add(levelId, artefact);
                        }

                        ReadLocalisedString(artefact, typeIdx, txtIdx, langIdx, dataReader);
                    }
                }
            }

            // the order counter
            int order = 1;
            while (order <= sysIdArtefacts.Count)
            {
                long current = firstLevel;
                LevelBean artefact = sysIdArtefacts[current];
                artefact.Order = order.ToString(NumberFormatInfo.InvariantInfo);

                hierarchy.AddLevel(artefact);
                order++;
                orderChain.TryGetValue(current, out firstLevel);
            }
        }

        /// <summary>
        /// Get the CodelistRef(s) for the given HCL sys id.
        /// </summary>
        /// <param name="sysId">
        /// The HCL primary key value in Mapping Store 
        /// </param>
        /// <param name="codelistRefs">
        /// The collection of <see cref="CodelistRefBean"/> to add the codelist references 
        /// </param>
        private void GetCodelistRefs(long sysId, ICollection<CodelistRefBean> codelistRefs)
        {
            using (
                DbCommand command =
                    this._mappingStoreDb.GetSqlStringCommand(this._sqlQueryCollection[SqlQuery.HclCodelistRef]))
            {
                this._mappingStoreDb.AddInParameter(command, ParameterNameConstants.IdParameter, DbType.Int64, sysId);
                this.RetrieveRef(codelistRefs, command);
            }

            foreach (CodelistRefBean clr in codelistRefs)
            {
                clr.Alias = BuildCodelistRefAlias(clr.Id, clr.AgencyID, clr.Version);
            }
        }

        /// <summary>
        /// Retrieve ItemScheme information from Mapping Store that matches the id, version and agencyID. If any of those are left empty or null they will be consindered a wildcard.
        /// </summary>
        /// <typeparam name="T">
        /// The <see cref="ItemSchemeBean"/> based type 
        /// </typeparam>
        /// <param name="id">
        /// The ID or leave empty to act as wildcard 
        /// </param>
        /// <param name="version">
        /// The Version or leave empty to act as wildcard 
        /// </param>
        /// <param name="agencyId">
        /// The AgencyID or leave empty to act as wildcard 
        /// </param>
        /// <param name="table">
        /// The name of the <see cref="_sqlQueryCollection"/> key 
        /// </param>
        /// <param name="fillItems">
        /// The method to run in order to retrieve and fill the ItemScheme with items 
        /// </param>
        /// <returns>
        /// A list of the matched ItemScheme 
        /// </returns>
        private Collection<T> GetItemScheme<T>(
            string id, string version, string agencyId, SqlQuery table, FillItemsDelegate fillItems)
            where T : ItemSchemeBean, new()
        {
            var ret = new Collection<T>();

            // This dictionary is used to retrieve Name & Description
            var sysIdArtefacts = new List<KeyValuePair<long, T>>();
            using (DbCommand command = this.CreateCommandForArtefact(table, id, version, agencyId))
            {
                this.AddArtefactParameters(command, id, version, agencyId);
                this.RetrieveArtefacts(sysIdArtefacts, command);
            }

            foreach (KeyValuePair<long, T> sysIdArt in sysIdArtefacts)
            {
                long sysId = sysIdArt.Key;
                T artefact = sysIdArt.Value;

                if (this.ReturnDetails)
                {
                    fillItems(artefact, sysId);
                }

                if (artefact.Names.Count == 0)
                {
                    artefact.Names.Add(new TextTypeBean(artefact.Id, "en"));
                }

                ret.Add(artefact);
            }

            return ret;
        }

        /// <summary>
        /// Get KeyFamilyRef for the given dataflow
        /// </summary>
        /// <param name="dataflowId">
        /// The dataflow primary key value in Mapping Store 
        /// </param>
        /// <returns>
        /// A KeyFamilyRef object 
        /// </returns>
        private IStructureReference GetKeyFamilyRef(long dataflowId)
        {
            var list = new List<IStructureReference>();

            using (
                DbCommand command =
                    this._mappingStoreDb.GetSqlStringCommand(this._sqlQueryCollection[SqlQuery.KeyFamilyRef]))
            {
                this._mappingStoreDb.AddInParameter(
                    command, ParameterNameConstants.IdParameter, DbType.Int64, dataflowId);
                this.RetrieveRef(list, command);
            }

            return list.Count > 0 ? list[0] : null;
        }

        /// <summary>
        /// Handle category child. It will build the category tree and add the category roots to items list.
        /// </summary>
        /// <param name="itemSchemeBean">
        /// The parent <see cref="ItemSchemeBean"/> 
        /// </param>
        /// <param name="allItems">
        /// A map with the sys id (primary key) as key and the SDMX ItemBean as value 
        /// </param>
        /// <param name="childItems">
        /// A map with the sys id (primary key) of a child as key and it's parent sysid as value 
        /// </param>
        /// <param name="sysId">
        /// The current sysId 
        /// </param>
        /// <param name="item">
        /// The current item bean 
        /// </param>
        private void HandleCategoryItem(
            ItemSchemeBean itemSchemeBean, 
            Dictionary<long, ItemBean> allItems, 
            Dictionary<long, long> childItems, 
            long sysId, 
            ItemBean item)
        {
            long parentItemId;
            var category = (CategoryBean)item;
            if (category.Names.Count == 0)
            {
                category.Names.Add(new TextTypeBean(category.Id, "en"));
            }

            if (childItems.TryGetValue(sysId, out parentItemId))
            {
                // has parent
                var parent = (CategoryBean)allItems[parentItemId];

                parent.Category.Add(category);
                category.ParentId = parent.Id;
            }
            else
            {
                // add only root elements
                itemSchemeBean.AddItem(item);
            }

            this.PopulateDataflowRef(sysId, category.DataflowRef);
        }

        /// <summary>
        /// Initialize and populate the <see cref="_sqlQueryCollection"/>
        /// </summary>
        private void InitializeSqlQueries()
        {
            this._sqlQueryCollection.Clear();

            string paramId = this._mappingStoreDb.BuildParameterName(ParameterNameConstants.IdParameter);

            var sqlCommand = new StringBuilder();

            // Category Ref (From dataflows)
            sqlCommand.Append("SELECT I.ID as CATEGORY_ID, A.ID as CATEGORYSCHEME_ID, A.VERSION, A.AGENCY ");
            sqlCommand.Append("FROM CATEGORY C , ITEM I, ARTEFACT A, DATAFLOW_CATEGORY DC ");
            sqlCommand.Append("WHERE C.CAT_ID = I.ITEM_ID ");
            sqlCommand.Append("AND C.CAT_ID = DC.CAT_ID ");
            sqlCommand.Append("AND C.CAT_SCH_ID = A.ART_ID ");
            sqlCommand.AppendFormat(CultureInfo.InvariantCulture, "AND DC.DF_ID = {0} ", paramId);
            sqlCommand.Append(" ORDER BY DC.DC_ORDER ASC, C.CAT_ID ASC ");
            this._sqlQueryCollection.Add(SqlQuery.CategoryRef, sqlCommand.ToString());
            sqlCommand.Length = 0;

            // KeyFamily Ref (From dataflows)
            sqlCommand.Append("SELECT DSD.DSD_ID, ART.ID, ART.VERSION, ART.AGENCY ");
            sqlCommand.Append("FROM DSD, DATAFLOW DF, ARTEFACT ART ");
            sqlCommand.Append("WHERE DF.DSD_ID = DSD.DSD_ID ");
            sqlCommand.Append("AND DSD.DSD_ID = ART.ART_ID ");
            sqlCommand.AppendFormat(CultureInfo.InvariantCulture, "AND DF.DF_ID = {0} ", paramId);
            this._sqlQueryCollection.Add(SqlQuery.KeyFamilyRef, sqlCommand.ToString());
            sqlCommand.Length = 0;

            // Dataflow Ref (From categories)
            sqlCommand.Append("SELECT A.ID, A.VERSION, A.AGENCY ");
            sqlCommand.Append("FROM ARTEFACT A, DATAFLOW_CATEGORY DC, DATAFLOW T, MAPPING_SET MSET ");
            sqlCommand.Append("WHERE DC.DF_ID = A.ART_ID ");
            sqlCommand.AppendFormat(CultureInfo.InvariantCulture, "AND DC.CAT_ID = {0} ", paramId);
            sqlCommand.Append(" AND MSET.MAP_SET_ID = T.MAP_SET_ID ");
            sqlCommand.Append("AND T.DF_ID = A.ART_ID ");

            // check if there 1-N (local - sdmx ) mapping without transcoding
            // sqlCommand.Append("AND MSET.MAP_SET_ID not in ( select MAP_SET_ID from (  select  cm.MAP_SET_ID, count(*) as c from com_col_mapping_column l inner join component_mapping cm on l.MAP_ID = cm.MAP_ID inner join com_col_mapping_component s on s.MAP_ID = cm.MAP_ID  where l.MAP_ID not in (select MAP_ID from transcoding) group by cm.MAP_SET_ID,cm.MAP_ID ) t where c > 1) ");
            this._sqlQueryCollection.Add(SqlQuery.DataflowRef, sqlCommand.ToString());
            sqlCommand.Length = 0;
            this._sqlOrderByCollection.Add(SqlQuery.DataflowRef, " ORDER BY DC.DC_ORDER ASC, T.DF_ID ASC");

            ////// LOCALISED_STRING for Artefacts
            ////sqlCommand.Append("SELECT TEXT, LANGUAGE, TYPE ");
            ////sqlCommand.Append("FROM LOCALISED_STRING");
            ////sqlCommand.AppendFormat(CultureInfo.InvariantCulture, " WHERE  ART_ID = {0} ", paramId);
            ////this._sqlQueryCollection.Add(SqlQuery.ArtefactText, sqlCommand.ToString());
            ////sqlCommand.Length = 0;

            ////// LOCALISED_STRING for Items
            ////sqlCommand.Append("SELECT TEXT, LANGUAGE, TYPE ");
            ////sqlCommand.Append("FROM LOCALISED_STRING");
            ////sqlCommand.AppendFormat(CultureInfo.InvariantCulture, " WHERE  ITEM_ID = {0} ", paramId);
            ////this._sqlQueryCollection.Add(SqlQuery.ItemText, sqlCommand.ToString());
            ////sqlCommand.Length = 0;

            // Attribute attachment groups
            sqlCommand.Append("SELECT GR.ID ");
            sqlCommand.Append("FROM COMPONENT COMP  ");
            sqlCommand.Append("INNER JOIN ATT_GROUP AG ON COMP.COMP_ID = AG.COMP_ID ");
            sqlCommand.Append("INNER JOIN DSD_GROUP GR ON AG.GR_ID = GR.GR_ID ");
            sqlCommand.AppendFormat(CultureInfo.InvariantCulture, "WHERE COMP.COMP_ID = {0} ", paramId);
            this._sqlQueryCollection.Add(SqlQuery.AttachmentGroups, sqlCommand.ToString());
            sqlCommand.Length = 0;

            // Component
            sqlCommand.Append(
                "SELECT COMP.COMP_ID, COMP.TYPE, " + "I.ID as CONCEPTREF, "
                + "CS.ID as CONCEPTSCHEME_ID, CS.VERSION as CONCEPT_VERSION, CS.AGENCY as CONCEPT_AGENCY, "
                + "CL.ID as CODELIST_ID, CL.VERSION as CODELIST_VERSION, CL.AGENCY as CODELIST_AGENCY,  ");
            sqlCommand.Append("COMP.IS_FREQ_DIM, COMP.IS_MEASURE_DIM, COMP.ATT_ASS_LEVEL, COMP.ATT_STATUS, ");
            sqlCommand.Append("COMP.ATT_IS_TIME_FORMAT, COMP.XS_ATTLEVEL_DS, COMP.XS_ATTLEVEL_GROUP, ");
            sqlCommand.Append("COMP.XS_ATTLEVEL_SECTION, COMP.XS_ATTLEVEL_OBS, COMP.XS_MEASURE_CODE ");
            sqlCommand.Append("FROM DSD INNER JOIN COMPONENT COMP ON DSD.DSD_ID = COMP.DSD_ID ");
            sqlCommand.Append("INNER JOIN CONCEPT C ON COMP.CON_ID = C.CON_ID ");
            sqlCommand.Append("INNER JOIN ITEM I ON C.CON_ID = I.ITEM_ID ");
            sqlCommand.Append("INNER JOIN ARTEFACT CS ON C.CON_SCH_ID = CS.ART_ID ");
            sqlCommand.Append("LEFT OUTER JOIN ARTEFACT CL ON COMP.CL_ID = CL.ART_ID ");
            sqlCommand.AppendFormat(CultureInfo.InvariantCulture, "WHERE DSD.DSD_ID = {0} ", paramId);

            // make sure that they are returned in the order they were inserted (proper order)
            sqlCommand.Append("ORDER BY COMP.COMP_ID ");
            this._sqlQueryCollection.Add(SqlQuery.Component, sqlCommand.ToString());
            sqlCommand.Length = 0;

            // Transcoded codes
            string dataflowVersion = this._mappingStoreDb.BuildParameterName(ParameterNameConstants.VersionParameter);
            string dataflowAgency = this._mappingStoreDb.BuildParameterName(ParameterNameConstants.AgencyParameter);
            string dataflowId = this._mappingStoreDb.BuildParameterName(ParameterNameConstants.DataflowIdParameter);
            string conceptId = this._mappingStoreDb.BuildParameterName(ParameterNameConstants.ConceptIdParameter);
            sqlCommand.Append("SELECT ");
            sqlCommand.Append("  DSD_CODE.LCD_ID AS SYSID, ");
            sqlCommand.Append("  ITEM.ID, ");
            sqlCommand.Append("  LOCALISED_STRING.TEXT, ");
            sqlCommand.Append("  LOCALISED_STRING.LANGUAGE, ");
            sqlCommand.Append("  LOCALISED_STRING.TYPE, ");
            sqlCommand.Append("  DSD_CODE.PARENT_CODE_ID AS PARENT ");
            sqlCommand.Append("FROM ");
            sqlCommand.Append("  TRANSCODING_RULE ");
            sqlCommand.Append("INNER JOIN TRANSCODING_RULE_DSD_CODE ");
            sqlCommand.Append("ON ");
            sqlCommand.Append("  TRANSCODING_RULE.TR_RULE_ID = TRANSCODING_RULE_DSD_CODE.TR_RULE_ID ");
            sqlCommand.Append("INNER JOIN TRANSCODING ");
            sqlCommand.Append("ON ");
            sqlCommand.Append("  TRANSCODING_RULE.TR_ID = TRANSCODING.TR_ID ");
            sqlCommand.Append("INNER JOIN DSD_CODE ");
            sqlCommand.Append("ON ");
            sqlCommand.Append("  TRANSCODING_RULE_DSD_CODE.CD_ID = DSD_CODE.LCD_ID ");
            sqlCommand.Append("INNER JOIN ITEM ");
            sqlCommand.Append("ON ");
            sqlCommand.Append("  DSD_CODE.LCD_ID = ITEM.ITEM_ID ");
            sqlCommand.Append("INNER JOIN LOCALISED_STRING ");
            sqlCommand.Append("ON ");
            sqlCommand.Append("  ITEM.ITEM_ID = LOCALISED_STRING.ITEM_ID ");
            sqlCommand.Append("INNER JOIN COMPONENT_MAPPING ");
            sqlCommand.Append("ON ");
            sqlCommand.Append("  TRANSCODING.MAP_ID = COMPONENT_MAPPING.MAP_ID ");
            sqlCommand.Append("INNER JOIN COM_COL_MAPPING_COMPONENT ");
            sqlCommand.Append("ON ");
            sqlCommand.Append("  COMPONENT_MAPPING.MAP_ID = COM_COL_MAPPING_COMPONENT.MAP_ID ");
            sqlCommand.Append("INNER JOIN MAPPING_SET ");
            sqlCommand.Append("ON ");
            sqlCommand.Append("  COMPONENT_MAPPING.MAP_SET_ID = MAPPING_SET.MAP_SET_ID ");
            sqlCommand.Append("INNER JOIN COMPONENT ");
            sqlCommand.Append("ON ");
            sqlCommand.Append("  COM_COL_MAPPING_COMPONENT.COMP_ID = COMPONENT.COMP_ID ");
            sqlCommand.Append("INNER JOIN DATAFLOW ");
            sqlCommand.Append("ON ");
            sqlCommand.Append("  MAPPING_SET.MAP_SET_ID = DATAFLOW.MAP_SET_ID ");
            sqlCommand.Append("INNER JOIN ARTEFACT ");
            sqlCommand.Append("ON ");
            sqlCommand.Append("  DATAFLOW.DF_ID = ARTEFACT.ART_ID ");
            sqlCommand.Append("INNER JOIN ITEM CONCEPT ");
            sqlCommand.Append("ON ");
            sqlCommand.Append("  COMPONENT.CON_ID = CONCEPT.ITEM_ID ");
            sqlCommand.Append("WHERE ");
            sqlCommand.Append("  ( ");
            sqlCommand.AppendFormat(CultureInfo.InvariantCulture, "    ARTEFACT.ID = {0} ", dataflowId);
            sqlCommand.Append("  ) ");
            sqlCommand.Append("AND ");
            sqlCommand.Append("  ( ");
            sqlCommand.AppendFormat(CultureInfo.InvariantCulture, "    ARTEFACT.VERSION = {0} ", dataflowVersion);
            sqlCommand.Append("  ) ");
            sqlCommand.Append("AND ");
            sqlCommand.Append("  ( ");
            sqlCommand.AppendFormat(CultureInfo.InvariantCulture, "    ARTEFACT.AGENCY = {0} ", dataflowAgency);
            sqlCommand.Append("  ) ");
            sqlCommand.Append("AND ");
            sqlCommand.Append("  ( ");
            sqlCommand.AppendFormat(CultureInfo.InvariantCulture, "    CONCEPT.ID = {0} ", conceptId);
            sqlCommand.Append("  ) ");
            sqlCommand.AppendFormat(CultureInfo.InvariantCulture, "AND DSD_CODE.CL_ID = {0}", paramId);
            this._sqlQueryCollection.Add(SqlQuery.TranscodedCodes, sqlCommand.ToString());
            this._sqlOrderByCollection.Add(SqlQuery.TranscodedCodes, " ORDER BY DSD_CODE.LCD_ID");
            sqlCommand.Length = 0;

            // local codes
            sqlCommand.Append("SELECT I.ITEM_ID AS SYSID,I.ID, LOCALISED_STRING.TEXT, LOCALISED_STRING.LANGUAGE, LOCALISED_STRING.TYPE, T.PARENT_CODE_ID AS PARENT ");
            sqlCommand.Append("from ");
            sqlCommand.Append("	DSD_CODE T INNER JOIN");
            sqlCommand.Append("	ITEM I ON T.LCD_ID = I.ITEM_ID INNER JOIN ");
            sqlCommand.Append("	LOCALISED_STRING ON LOCALISED_STRING.ITEM_ID = I.ITEM_ID");
            sqlCommand.AppendFormat(CultureInfo.InvariantCulture, " WHERE T.CL_ID = {0} and I.ID IN (", paramId);
            sqlCommand.Append("	select LCI.ID ");
            sqlCommand.Append("	from ");
            sqlCommand.Append("	LOCAL_CODE LC INNER JOIN ");
            sqlCommand.Append("	ITEM LCI ON LC.LCD_ID = LCI.ITEM_ID INNER JOIN");
            sqlCommand.Append("	COM_COL_MAPPING_COLUMN DCM ON DCM.COL_ID = LC.COLUMN_ID INNER JOIN");
            sqlCommand.Append("	COMPONENT_MAPPING CM ON CM.MAP_ID = DCM.MAP_ID INNER JOIN");
            sqlCommand.Append("	DATAFLOW D ON D.MAP_SET_ID = CM.MAP_SET_ID INNER JOIN");
            sqlCommand.Append("	ARTEFACT A ON A.ART_ID = D.DF_ID INNER JOIN");
            sqlCommand.Append("	COM_COL_MAPPING_COMPONENT CCM ON CCM.MAP_ID =CM.MAP_ID INNER JOIN");
            sqlCommand.Append("	COMPONENT C ON CCM.COMP_ID = C.COMP_ID INNER JOIN");
            sqlCommand.Append("	ITEM CI ON CI.ITEM_ID = C.CON_ID");
            sqlCommand.AppendFormat(CultureInfo.InvariantCulture, "	WHERE A.ID = {0} and A.AGENCY = {1} and A.VERSION = {2}  and CI.ID = {3}", dataflowId, dataflowAgency, dataflowVersion, conceptId);
            sqlCommand.Append(")");

            this._sqlQueryCollection.Add(SqlQuery.LocalCodes, sqlCommand.ToString());
            this._sqlOrderByCollection.Add(SqlQuery.LocalCodes, " ORDER BY T.LCD_ID");
            sqlCommand.Length = 0;

            /*
            // MAPPED_COMPONENT
            string dataflowVersion = this._mappingStoreDb.BuildParameterName(ParameterNameConstants.VersionParameter);
            string dataflowAgency = this._mappingStoreDb.BuildParameterName(ParameterNameConstants.AgencyParameter);
            sqlCommand.Append(
                "SELECT COMP.COMP_ID, COMP.TYPE, " + "I.ID as CONCEPTREF, "
                + "CS.ID as CONCEPTSCHEME_ID, CS.VERSION as CONCEPT_VERSION, CS.AGENCY as CONCEPT_AGENCY, "
                + "CL.ID as CODELIST_ID, CL.VERSION as CODELIST_VERSION, CL.AGENCY as CODELIST_AGENCY,  ");
            sqlCommand.Append("COMP.IS_FREQ_DIM, COMP.IS_MEASURE_DIM, COMP.ATT_ASS_LEVEL, COMP.ATT_STATUS, ");
            sqlCommand.Append("COMP.ATT_IS_TIME_FORMAT, COMP.XS_ATTLEVEL_DS, COMP.XS_ATTLEVEL_GROUP, ");
            sqlCommand.Append("COMP.XS_ATTLEVEL_SECTION, COMP.XS_ATTLEVEL_OBS, COMP.XS_MEASURE_CODE ");
            sqlCommand.Append("FROM COMPONENT COMP ");
            sqlCommand.Append("INNER JOIN CONCEPT C ON COMP.CON_ID = C.CON_ID ");
            sqlCommand.Append("INNER JOIN ITEM I ON C.CON_ID = I.ITEM_ID ");
            sqlCommand.Append("INNER JOIN ARTEFACT CS ON C.CON_SCH_ID = CS.ART_ID ");
            sqlCommand.Append("INNER JOIN DATAFLOW D ON D.DSD_ID = COMP.DSD_ID ");
            sqlCommand.Append("INNER JOIN ARTEFACT DA ON DA.ART_ID = D.DF_ID ");
            sqlCommand.Append("LEFT OUTER JOIN ARTEFACT CL ON COMP.CL_ID = CL.ART_ID ");
            sqlCommand.AppendFormat("WHERE DA.ID = {0} ", paramId);
            sqlCommand.AppendFormat("AND DA.VERSION = {0} ", dataflowVersion);
            sqlCommand.AppendFormat("AND DA.AGENCY = {0} ", dataflowAgency);
            sqlCommand.Append(" and ");
            sqlCommand.Append("(  ");
            sqlCommand.Append("COMP.ATT_STATUS != 'Conditional' or COMP.COMP_ID in  ");
            sqlCommand.Append("( ");
            sqlCommand.Append("select COMP_ID from COMPONENT_MAPPING CM  ");
            sqlCommand.Append("inner join COM_COL_MAPPING_COMPONENT CMC ON CM.MAP_ID = CMC.MAP_ID  ");
            sqlCommand.Append("inner join DATAFLOW D ON D.MAP_SET_ID = CM.MAP_SET_ID  ");
            sqlCommand.Append("inner join ARTEFACT DA ON DA.ART_ID = D.DF_ID ");
            sqlCommand.AppendFormat(
                "where DA.ID = {0} and DA.VERSION = {1} and DA.AGENCY = {2} ", paramId, dataflowVersion, dataflowAgency);
            sqlCommand.Append(") ");
            sqlCommand.Append(") ");

            // make sure that they are returned in the order they were inserted (proper order)
            sqlCommand.Append("ORDER BY COMP.COMP_ID ");
            this._sqlQueryCollection.Add(SqlQuery.MAPPED_COMPONENT, sqlCommand.ToString());
            sqlCommand.Length = 0;
            */

            // DSD_GROUP
            sqlCommand.Append("SELECT G.GR_ID AS GR_ID, G.ID AS GROUP_ID, I.ID as DIMENSION_REF ");
            sqlCommand.Append("FROM DSD D, DSD_GROUP G, DIM_GROUP DG, COMPONENT C, ITEM I ");
            sqlCommand.AppendFormat(
                "WHERE D.DSD_ID = G.DSD_ID AND G.GR_ID = DG.GR_ID AND DG.COMP_ID = C.COMP_ID AND C.CON_ID = I.ITEM_ID AND D.DSD_ID = {0} ", 
                paramId);
            sqlCommand.Append("ORDER BY G.GR_ID");
            this._sqlQueryCollection.Add(SqlQuery.DsdGroup, sqlCommand.ToString());
            sqlCommand.Length = 0;

            // CATEGORY
            // sqlCommand.Append("SELECT T.CAT_ID as SYSID, I.ID, T.PARENT_CAT_ID ");
            // sqlCommand.Append("FROM CATEGORY T, ITEM I ");
            // sqlCommand.Append("WHERE T.CAT_ID = I.ITEM_ID ");
            // sqlCommand.AppendFormat("AND T.CAT_SCH_ID = {0}",paramId);
            this._sqlQueryCollection.Add(
                SqlQuery.Category, this.CreateSqlQueryForItem("CATEGORY", "CAT_ID", "CAT_SCH_ID", "PARENT_CAT_ID"));
            this._sqlOrderByCollection.Add(SqlQuery.Category, " ORDER BY T.CORDER ASC, T.CAT_ID ASC ");

            // CONCEPT
            this._sqlQueryCollection.Add(
                SqlQuery.Concept, this.CreateSqlQueryForItem("CONCEPT", "CON_ID", "CON_SCH_ID"));
            this._sqlOrderByCollection.Add(SqlQuery.Concept, " ORDER BY T.CON_ID");

            // DSD_CODE
            this._sqlQueryCollection.Add(
                SqlQuery.DsdCode, this.CreateSqlQueryForItem("DSD_CODE", "LCD_ID", "CL_ID", "PARENT_CODE_ID"));
            this._sqlOrderByCollection.Add(SqlQuery.DsdCode, " ORDER BY T.LCD_ID");

            // CONCEPT_SCHEME
            this._sqlQueryCollection.Add(
                SqlQuery.ConceptScheme, CreateSqlQueryForArtefact("CONCEPT_SCHEME", "CON_SCH_ID"));

            // CATEGORY_SCHEME
            this._sqlQueryCollection.Add(
                SqlQuery.CategoryScheme, CreateSqlQueryForArtefact("CATEGORY_SCHEME", "CAT_SCH_ID"));
            this._sqlOrderByCollection.Add(SqlQuery.CategoryScheme, " ORDER BY T.CS_ORDER ASC, T.CAT_SCH_ID ASC");

            // DATAFLOW
            this._sqlQueryCollection.Add(SqlQuery.Dataflow, CreateSqlQueryForArtefact("DATAFLOW", "DF_ID"));

            // DSD
            this._sqlQueryCollection.Add(SqlQuery.Dsd, CreateSqlQueryForArtefact("DSD", "DSD_ID"));

            sqlCommand.Append("SELECT T.DSD_ID as SYSID, A.ID,  A.AGENCY, A.VERSION, A.VALID_FROM, A.VALID_TO, A.IS_FINAL, LN.TEXT, LN.LANGUAGE, LN.TYPE ");
            sqlCommand.Append(" FROM DSD T INNER JOIN ARTEFACT A ON T.DSD_ID = A.ART_ID INNER JOIN  DATAFLOW DF ON T.DSD_ID = DF.DSD_ID LEFT OUTER JOIN LOCALISED_STRING LN ON LN.ART_ID = A.ART_ID, ARTEFACT D ");
            sqlCommand.Append(" WHERE (D.ART_ID = DF.DF_ID) ");
            this._sqlQueryCollection.Add(SqlQuery.DsdByDataflow, sqlCommand.ToString());
            sqlCommand.Length = 0;

            // CODELIST
            this._sqlQueryCollection.Add(SqlQuery.CodeList, CreateSqlQueryForArtefact("CODELIST", "CL_ID"));
            sqlCommand.Length = 0;

            // DATAFLOW_PUBLISHED
            // TODO add isPublished flag to DATAFLOW table
            sqlCommand.Append(
                "SELECT T.DF_ID AS SYSID, A.ID, A.AGENCY, A.VERSION, A.VALID_FROM, A.VALID_TO, A.IS_FINAL, LN.TEXT, LN.LANGUAGE, LN.TYPE ");
            sqlCommand.Append("FROM DATAFLOW T INNER JOIN MAPPING_SET MSET ON MSET.MAP_SET_ID = T.MAP_SET_ID INNER JOIN ARTEFACT A ON T.DF_ID = A.ART_ID ");
            sqlCommand.Append(" LEFT OUTER JOIN LOCALISED_STRING LN ON LN.ART_ID = A.ART_ID ");
            sqlCommand.Append("WHERE ");
           
            // check if there 1-N (local - sdmx ) mapping without transcoding
            sqlCommand.Append(
                " MSET.MAP_SET_ID not in ( select MAP_SET_ID from (  select  cm.MAP_SET_ID, count(*) as c from com_col_mapping_column l inner join component_mapping cm on l.MAP_ID = cm.MAP_ID inner join com_col_mapping_component s on s.MAP_ID = cm.MAP_ID  where l.MAP_ID not in (select MAP_ID from transcoding) group by cm.MAP_SET_ID,cm.MAP_ID ) t where c > 1) ");

            // check if non-measure dimensions are mapped
            sqlCommand.Append("and (select count(c.COMP_ID) as error from component c, dataflow d where  ");
            sqlCommand.Append("         ((c.type like '%Dimension' and c.IS_MEASURE_DIM is null) or (c.type = 'Attribute' and c.ATT_STATUS='Mandatory'))");
            sqlCommand.Append("         and c.dsd_id = d.dsd_id and d.df_id = T.DF_ID and");
            sqlCommand.Append("        c.COMP_ID not in (select COMP_ID from component_mapping cm inner join com_col_mapping_component l on cm.MAP_ID=l.MAP_ID inner join dataflow d on cm.MAP_SET_ID = d.MAP_SET_ID where d.DF_ID = T.DF_ID) ) =0");

            // check if measure dimension/PM are unmapped or if xs measures exist and xs measure are unmapped
            sqlCommand.Append(" and (");
            sqlCommand.Append("    ( (select count(c.COMP_ID) as error from component c, dataflow d where  ");
            sqlCommand.Append("         ((c.type like '%Dimension' and c.IS_MEASURE_DIM =1) or (c.type = 'PrimaryMeasure'))");
            sqlCommand.Append("         and c.dsd_id = d.dsd_id and d.df_id = T.DF_ID and");
            sqlCommand.Append("        c.COMP_ID not in (select COMP_ID from component_mapping cm inner join com_col_mapping_component l on cm.MAP_ID=l.MAP_ID inner join dataflow d on cm.MAP_SET_ID = d.MAP_SET_ID where d.DF_ID = T.DF_ID)) =0 )   ");
            sqlCommand.Append(" or ");
            sqlCommand.Append("        (((select count(c.COMP_ID) as error from component c, dataflow d where  ");
            sqlCommand.Append("         (c.type = 'CrossSectionalMeasure')");
            sqlCommand.Append("         and c.dsd_id = d.dsd_id and d.df_id = T.DF_ID and");
            sqlCommand.Append("        c.COMP_ID not in (select COMP_ID from component_mapping cm inner join com_col_mapping_component l on cm.MAP_ID=l.MAP_ID inner join dataflow d on cm.MAP_SET_ID = d.MAP_SET_ID where d.DF_ID = T.DF_ID)) = 0)");
            sqlCommand.Append(" and ");
            sqlCommand.Append("        (select count(c.COMP_ID) as hasXS from component c, dataflow d where  (c.type = 'CrossSectionalMeasure')and c.dsd_id = d.dsd_id and d.df_id = T.DF_ID)> 0)) ");

            this._sqlQueryCollection.Add(SqlQuery.DataflowPublished, sqlCommand.ToString());
            sqlCommand.Length = 0;
/*
            // CHECK_MANDATORY
            // Check if all non-measure dimensions and mandatory attributes are mapped
            sqlCommand.Append("select count(c.COMP_ID) as error from component c, dataflow d where  ");
            sqlCommand.Append(
                " ((c.type like '%Dimension' and c.IS_MEASURE_DIM is null) or (c.type = 'Attribute' and c.ATT_STATUS='Mandatory'))");
            sqlCommand.AppendFormat(CultureInfo.InvariantCulture, " and c.dsd_id = d.dsd_id and d.df_id = {0} and ", paramId);
            sqlCommand.AppendFormat(
                "c.COMP_ID not in (select COMP_ID from component_mapping cm inner join com_col_mapping_component l on cm.MAP_ID=l.MAP_ID inner join dataflow d on cm.MAP_SET_ID = d.MAP_SET_ID where d.DF_ID = {0})  ", 
                paramId);
            this._sqlQueryCollection.Add(SqlQuery.CheckMandatory, sqlCommand.ToString());
            sqlCommand.Length = 0;

            // CHECK_PK
            // Check if measure dimension and pm are mapped
            sqlCommand.Append("select count(c.COMP_ID) as error from component c, dataflow d where  ");
            sqlCommand.Append(" ((c.type like '%Dimension' and c.IS_MEASURE_DIM =1) or (c.type = 'PrimaryMeasure'))");
            sqlCommand.AppendFormat(CultureInfo.InvariantCulture, " and c.dsd_id = d.dsd_id and d.df_id = {0} and ", paramId);
            sqlCommand.AppendFormat(
                "c.COMP_ID not in (select COMP_ID from component_mapping cm inner join com_col_mapping_component l on cm.MAP_ID=l.MAP_ID inner join dataflow d on cm.MAP_SET_ID = d.MAP_SET_ID where d.DF_ID = {0})  ", 
                paramId);
            this._sqlQueryCollection.Add(SqlQuery.CheckPk, sqlCommand.ToString());
            sqlCommand.Length = 0;

            // CHECK_XS
            // Check if XS measures are mapped
            sqlCommand.Append("select count(c.COMP_ID) as error from component c, dataflow d where  ");
            sqlCommand.Append(" (c.type = 'CrossSectionalMeasure')");
            sqlCommand.AppendFormat(CultureInfo.InvariantCulture, " and c.dsd_id = d.dsd_id and d.df_id = {0} and ", paramId);
            sqlCommand.AppendFormat(
                "c.COMP_ID not in (select COMP_ID from component_mapping cm inner join com_col_mapping_component l on cm.MAP_ID=l.MAP_ID inner join dataflow d on cm.MAP_SET_ID = d.MAP_SET_ID where d.DF_ID = {0})  ", 
                paramId);
            this._sqlQueryCollection.Add(SqlQuery.CheckXS, sqlCommand.ToString());
            sqlCommand.Length = 0;

            // HAS_XS
            // Check if XS exist
            sqlCommand.Append("select count(c.COMP_ID) as hasXS from component c, dataflow d where  ");
            sqlCommand.Append(" (c.type = 'CrossSectionalMeasure')");
            sqlCommand.AppendFormat(CultureInfo.InvariantCulture, " and c.dsd_id = d.dsd_id and d.df_id = {0} ", paramId);
            this._sqlQueryCollection.Add(SqlQuery.HasXS, sqlCommand.ToString());
            sqlCommand.Length = 0;
            */

            // Hierarchical codelists
            // HCL
            this._sqlQueryCollection.Add(SqlQuery.Hcl, CreateSqlQueryForArtefact("HCL", "HCL_ID"));
            sqlCommand.Length = 0;

            // HIERARCHY
            sqlCommand.Append(
                "SELECT T.H_ID as SYSID, A.ID,  A.AGENCY, A.VERSION, A.VALID_FROM, A.VALID_TO,A.IS_FINAL, LN.TEXT, LN.LANGUAGE, LN.TYPE ");
            sqlCommand.Append("FROM HIERARCHY T, ARTEFACT A ");
            sqlCommand.Append(" LEFT OUTER JOIN LOCALISED_STRING LN ON LN.ART_ID = A.ART_ID ");
            sqlCommand.AppendFormat(CultureInfo.InvariantCulture, "WHERE T.H_ID = A.ART_ID AND T.HCL_ID ={0} ", paramId);
            this._sqlQueryCollection.Add(SqlQuery.Hierarchy, sqlCommand.ToString());
            sqlCommand.Length = 0;

            // CODELIST REF
            sqlCommand.Append("SELECT  distinct A.ID, A.AGENCY, A.VERSION ");
            sqlCommand.Append(
                "FROM HCL_CODE T INNER JOIN DSD_CODE C ON T.LCD_ID = C.LCD_ID INNER JOIN ARTEFACT A ON C.CL_ID = A.ART_ID INNER JOIN HIERARCHY H ON T.H_ID = H.H_ID ");
            sqlCommand.AppendFormat(CultureInfo.InvariantCulture, "WHERE  H.HCL_ID ={0} ", paramId);
            this._sqlQueryCollection.Add(SqlQuery.HclCodelistRef, sqlCommand.ToString());
            sqlCommand.Length = 0;

            // LEVEL
            sqlCommand.Append("SELECT T.LEVEL_ID as SYSID, A.ID,  A.AGENCY, A.VERSION, T.PARENT_LEVEL_ID AS PARENT, LN.TEXT, LN.LANGUAGE, LN.TYPE ");
            sqlCommand.Append("FROM HLEVEL T, ARTEFACT A ");
            sqlCommand.Append(" LEFT OUTER JOIN LOCALISED_STRING LN ON LN.ART_ID = A.ART_ID ");
            sqlCommand.AppendFormat(CultureInfo.InvariantCulture, "WHERE T.LEVEL_ID = A.ART_ID AND T.H_ID ={0} ", paramId);
            this._sqlQueryCollection.Add(SqlQuery.Level, sqlCommand.ToString());
            sqlCommand.Length = 0;

            // CODE REF (HCL_CODE)
            sqlCommand.Append(
                "SELECT T.HCODE_ID as SYSID, A.ID as NodeAliasID, A.VERSION, T.PARENT_HCODE_ID AS PARENT, I.ID as CODE_ID, AL.ID as LEVEL_REF, CL.ID as CLID, CL.VERSION as CLVERSION, CL.AGENCY as CLAGENCY, A.VALID_FROM, A.VALID_TO ");
            sqlCommand.Append("FROM HCL_CODE T ").Append(" INNER JOIN ARTEFACT A ON T.HCODE_ID = A.ART_ID").Append(
                " INNER JOIN DSD_CODE DC ON DC.LCD_ID = T.LCD_ID ").Append(
                    " INNER JOIN ITEM I ON I.ITEM_ID = DC.LCD_ID ").Append(
                        " INNER JOIN ARTEFACT CL ON DC.CL_ID = CL.ART_ID ").Append(
                            " LEFT OUTER JOIN ARTEFACT AL ON AL.ART_ID = T.LEVEL_ID ");
            sqlCommand.AppendFormat(CultureInfo.InvariantCulture, "WHERE  T.H_ID ={0} ", paramId);
            this._sqlQueryCollection.Add(SqlQuery.HclCode, sqlCommand.ToString());
            sqlCommand.Length = 0;
        }

/*
        /// <summary>
        /// Checks if a mapping set of a dataflow is complete
        /// </summary>
        /// <param name="dataflowId">
        /// the MADB DATAFLOW.DF_ID to check 
        /// </param>
        /// <returns>
        /// true if it is complete otherwise false 
        /// </returns>
        private bool IsCompleteMapping(long dataflowId)
        {
            bool ret;
            using (
                DbCommand command =
                    this._mappingStoreDb.GetSqlStringCommand(this._sqlQueryCollection[SqlQuery.CheckMandatory]))
            {
                this._mappingStoreDb.AddInParameter(
                    command, ParameterNameConstants.IdParameter, DbType.Int64, dataflowId);
                long unmapped = Convert.ToInt64(
                    this._mappingStoreDb.ExecuteScalar(command), CultureInfo.InvariantCulture);
                ret = unmapped == 0;

                if (ret)
                {
                    command.CommandText = this._sqlQueryCollection[SqlQuery.CheckPk];
                    long notMappedPk = Convert.ToInt64(
                        this._mappingStoreDb.ExecuteScalar(command), CultureInfo.InvariantCulture);
                    command.CommandText = this._sqlQueryCollection[SqlQuery.CheckXS];
                    long notMappedXs = Convert.ToInt64(
                        this._mappingStoreDb.ExecuteScalar(command), CultureInfo.InvariantCulture);
                    command.CommandText = this._sqlQueryCollection[SqlQuery.HasXS];
                    long hasXs = Convert.ToInt64(
                        this._mappingStoreDb.ExecuteScalar(command), CultureInfo.InvariantCulture);
                    ret = (notMappedPk == 0 && (hasXs == 0 || notMappedXs != 0))
                          || (notMappedXs == 0 && hasXs > 0 && notMappedPk != 0);
                }
            }

            return ret;
        }
*/

        /// <summary>
        /// Retrieved the list of the categories referenced by the given dataflow
        /// </summary>
        /// <param name="dataflowId">
        /// The dataflow primary key value in Mapping Store 
        /// </param>
        /// <param name="artefact">
        /// The <see cref="DataflowBean"/> object to populate it's <see cref="DataflowBean.CategoryRefs"/> 
        /// </param>
        private void PopulateCategoryRefs(long dataflowId, DataflowBean artefact)
        {
            using (
                DbCommand command =
                    this._mappingStoreDb.GetSqlStringCommand(this._sqlQueryCollection[SqlQuery.CategoryRef]))
            {
                this._mappingStoreDb.AddInParameter(
                    command, ParameterNameConstants.IdParameter, DbType.Int64, dataflowId);
                using (IDataReader dataReader = this._mappingStoreDb.ExecuteReader(command))
                {
                    while (dataReader.Read())
                    {
                        var csh = new CategoryRefBean
                            {
                                CategorySchemeID = DataReaderHelper.GetString(dataReader, "CATEGORYSCHEME_ID"),
                                CategorySchemeVersion = DataReaderHelper.GetString(dataReader, "VERSION"),
                                CategorySchemeAgencyID = DataReaderHelper.GetString(dataReader, "AGENCY"),
                                CategoryID =
                                    new CategoryIDBean { ID = DataReaderHelper.GetString(dataReader, "CATEGORY_ID") }
                            };

                        // TODO handle nested CategoryID
                        artefact.CategoryRefs.Add(csh);
                    }
                }
            }
        }

        /// <summary>
        /// Populate the DataflowRef for the given Category
        /// </summary>
        /// <param name="categoryId">
        /// The Category primary key value in Mapping Store 
        /// </param>
        /// <param name="dataflowRef">
        /// The collection of <see cref="DataflowRefBean"/> to add the dataflow references 
        /// </param>
        private void PopulateDataflowRef(long categoryId, ICollection<DataflowRefBean> dataflowRef)
        {
            var sqlCommand = new StringBuilder(this._sqlQueryCollection[SqlQuery.DataflowRef]);
            var securityHelper = new SecurityHelper(this._allowedDataflows, this._mappingStoreDb)
                { IdField = "A.ID", AgencyField = "A.AGENCY", VersionField = "A.VERSION" };
            securityHelper.AddWhereClauses(sqlCommand, null);
            if (securityHelper.ShouldCancel)
            {
                return;
            }

            sqlCommand.Append(this._sqlOrderByCollection[SqlQuery.DataflowRef]);
            using (DbCommand command = this._mappingStoreDb.GetSqlStringCommand(sqlCommand.ToString()))
            {
                this._mappingStoreDb.AddInParameter(
                    command, ParameterNameConstants.IdParameter, DbType.Int64, categoryId);
                securityHelper.AddParameters(command);
                this.RetrieveRef(dataflowRef, command);
            }
        }

        /// <summary>
        /// Retrieve the Groups from mapping store and populate <paramref name="artefact"/>
        /// </summary>
        /// <param name="parentSysId">
        /// The keyfamily primary key in the Mapping Store Database 
        /// </param>
        /// <param name="artefact">
        /// The <see cref="KeyFamilyBean"/> to add the groups 
        /// </param>
        private void PopulateGroups(long parentSysId, KeyFamilyBean artefact)
        {
            using (
                DbCommand command = this._mappingStoreDb.GetSqlStringCommand(
                    this._sqlQueryCollection[SqlQuery.DsdGroup]))
            {
                this._mappingStoreDb.AddInParameter(
                    command, ParameterNameConstants.IdParameter, DbType.Int64, parentSysId);
                using (IDataReader dataReader = this._mappingStoreDb.ExecuteReader(command))
                {
                    long prevGroupId = -1;
                    GroupBean group = null;
                    while (dataReader.Read())
                    {
                        long currGroupId = DataReaderHelper.GetInt64(dataReader, "GR_ID");
                        if (group == null || currGroupId != prevGroupId)
                        {
                            group = new GroupBean { Id = DataReaderHelper.GetString(dataReader, "GROUP_ID") };
                            artefact.AddGroup(group);
                            prevGroupId = currGroupId;
                        }

                        group.DimensionRefs.Add(DataReaderHelper.GetString(dataReader, "DIMENSION_REF"));
                    }
                }
            }
        }
    
        /// <summary>
        /// Read all items with parent item
        /// </summary>
        /// <param name="allItems">
        /// The all items. 
        /// </param>
        /// <param name="orderedItems">
        /// The ordered items. 
        /// </param>
        /// <param name="command">
        /// The command. 
        /// </param>
        /// <param name="childItems">
        /// The child items. 
        /// </param>
        /// <typeparam name="T">
        /// The <see cref="ItemBean"/> type 
        /// </typeparam>
        private void ReadItems<T>(
            IDictionary<long, ItemBean> allItems, 
            ICollection<KeyValuePair<long, ItemBean>> orderedItems, 
            DbCommand command, 
            IDictionary<long, long> childItems) where T : ItemBean, new()
        {
            using (IDataReader dataReader = this._mappingStoreDb.ExecuteReader(command))
            {
                int sysIdIdx = dataReader.GetOrdinal("SYSID");
                int idIdx = dataReader.GetOrdinal("ID");
                int parentIdx = dataReader.GetOrdinal("PARENT");
                int txtIdx = dataReader.GetOrdinal("TEXT");
                int langIdx = dataReader.GetOrdinal("LANGUAGE");
                int typeIdx = dataReader.GetOrdinal("TYPE");
                T item = null;
                long lastSysId = long.MinValue;
                while (dataReader.Read())
                {
                    long sysId = DataReaderHelper.GetInt64(dataReader, sysIdIdx);
                    if (item == null || sysId != lastSysId)
                    {
                        lastSysId = sysId;
                        item = new T();
                        PopulateItem(item, dataReader, idIdx);

                        orderedItems.Add(new KeyValuePair<long, ItemBean>(sysId, item));
                        allItems.Add(sysId, item);
                        long parentItemId = DataReaderHelper.GetInt64(dataReader, parentIdx);
                        if (parentItemId > long.MinValue)
                        {
                            childItems.Add(sysId, parentItemId);
                        }
                    }

                    ReadLocalisedString(item, typeIdx, txtIdx, langIdx, dataReader);
                }
            }
        }

        /// <summary>
        /// Retrieve the common <see cref="MaintainableArtefactBean"/> infomation from Mapping Store ARTEFACT table. This method does not retrieve the Names and Description
        /// </summary>
        /// <typeparam name="T">
        /// The <see cref="MaintainableArtefactBean"/> based type 
        /// </typeparam>
        /// <param name="sysIdArtefacts">
        /// A dictionary with key the primary key in Mapping Store 
        /// </param>
        /// <param name="command">
        /// The DbCommand which will be used to retrieve the data 
        /// </param>
        private void RetrieveArtefacts<T>(ICollection<KeyValuePair<long, T>> sysIdArtefacts, DbCommand command)
            where T : MaintainableArtefactBean, new()
        {
            using (IDataReader dataReader = this._mappingStoreDb.ExecuteReader(command))
            {
                int sysIdIdx = dataReader.GetOrdinal("SYSID");
                int idIdx = dataReader.GetOrdinal("ID");
                int versionIdx = dataReader.GetOrdinal("VERSION");
                int agencyIdx = dataReader.GetOrdinal("AGENCY");
                int validFromIdx = dataReader.GetOrdinal("VALID_FROM");
                int validToIdx = dataReader.GetOrdinal("VALID_TO");
                int isFinalIdx = dataReader.GetOrdinal("IS_FINAL");
                int txtIdx = dataReader.GetOrdinal("TEXT");
                int langIdx = dataReader.GetOrdinal("LANGUAGE");
                int typeIdx = dataReader.GetOrdinal("TYPE");
                long lastSysId = long.MinValue;
                T artefact = null;
                while (dataReader.Read())
                {
                    long sysId = DataReaderHelper.GetInt64(dataReader, sysIdIdx);
                    if (artefact == null || sysId != lastSysId)
                    {
                        lastSysId = sysId;
                        artefact = new T
                            {
                                Id = DataReaderHelper.GetString(dataReader, idIdx),
                                AgencyId = DataReaderHelper.GetString(dataReader, agencyIdx),
                                Version = DataReaderHelper.GetString(dataReader, versionIdx),
                                ValidFrom = DataReaderHelper.GetString(dataReader, validFromIdx),
                                ValidTo = DataReaderHelper.GetString(dataReader, validToIdx),
                                IsFinal = DataReaderHelper.GetBoolean(dataReader, isFinalIdx)
                            };

                        sysIdArtefacts.Add(new KeyValuePair<long, T>(sysId, artefact));
                    }

                    ReadLocalisedString(artefact, typeIdx, txtIdx, langIdx, dataReader);
                }
            }
        }

        /// <summary>
        /// Generic method for retrieving <see cref="RefBean"/> based objects
        /// </summary>
        /// <typeparam name="T">
        /// The <see cref="RefBean"/> based class. Should implement a parameter less constructor. 
        /// </typeparam>
        /// <param name="outList">
        /// The output list 
        /// </param>
        /// <param name="command">
        /// The current <see cref="DbCommand"/> 
        /// </param>
        private void RetrieveRef<T>(ICollection<T> outList, DbCommand command) where T : RefBean, new()
        {
            using (IDataReader dataReader = this._mappingStoreDb.ExecuteReader(command))
            {
                int idField = dataReader.GetOrdinal("ID");
                int agencyField = dataReader.GetOrdinal("AGENCY");
                int versionField = dataReader.GetOrdinal("VERSION");
                while (dataReader.Read())
                {
                    var item = new T
                        {
                            Id = DataReaderHelper.GetString(dataReader, idField), 
                            Version = DataReaderHelper.GetString(dataReader, versionField), 
                            AgencyID = DataReaderHelper.GetString(dataReader, agencyField)
                        };
                    outList.Add(item);
                }
            }
        }

        /// <summary>
        /// Add the parameters for <see cref="SqlQuery.TranscodedCodes"/> to the specified <paramref name="command"/> using the values from <paramref name="dataflowRef"/> and <paramref name="conceptId"/>
        /// </summary>
        /// <param name="dataflowRef">
        /// The dataflow ref. 
        /// </param>
        /// <param name="conceptId">
        /// The concept id. 
        /// </param>
        /// <param name="command">
        /// The command. 
        /// </param>
        private void SetupTranscodedCodeParameters(RefBean dataflowRef, string conceptId, DbCommand command)
        {
            this._mappingStoreDb.AddInParameter(
                command, ParameterNameConstants.DataflowIdParameter, DbType.String, dataflowRef.Id);
            this._mappingStoreDb.AddInParameter(
                command, ParameterNameConstants.AgencyParameter, DbType.String, dataflowRef.AgencyID);
            this._mappingStoreDb.AddInParameter(
                command, ParameterNameConstants.VersionParameter, DbType.String, dataflowRef.Version);
            this._mappingStoreDb.AddInParameter(
                command, ParameterNameConstants.ConceptIdParameter, DbType.String, conceptId);
        }

        #endregion
    }

    // end StructureAccess
}