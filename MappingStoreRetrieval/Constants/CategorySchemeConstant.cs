// -----------------------------------------------------------------------
// <copyright file="CategorySchemeConstant.cs" company="Eurostat">
//   Date Created : 2013-02-12
//   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
// 
//   Licensed under the European Union Public License (EUPL) version 1.1. 
//   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// -----------------------------------------------------------------------
namespace Estat.Sri.MappingStoreRetrieval.Constants
{
    using Estat.Sri.MappingStoreRetrieval.Model;

    /// <summary>
    /// The category scheme and category tables constant.
    /// </summary>
    internal static class CategorySchemeConstant
    {
        /// <summary>
        /// Gets the item order by (Category).
        /// </summary>
        public const string ItemOrderBy = " ORDER BY T.CORDER ASC, T.CAT_ID ASC ";

        /// <summary>
        /// Gets the order by for Category Scheme table
        /// </summary>
        public const string OrderBy = "  ORDER BY T.CS_ORDER ASC, T.CAT_SCH_ID ASC";

        /// <summary>
        /// Gets the SQL Query format/template for retrieving the dataflow reference from a category id. Use with <see cref="string.Format(string,object)"/> and one parameter the <see cref="ParameterNameConstants.IdParameter"/>
        /// </summary>
        public const string DataflowRefQueryFormat =
            "SELECT A.ID, A.VERSION, A.AGENCY FROM ARTEFACT A, DATAFLOW_CATEGORY DC, DATAFLOW T, MAPPING_SET MSET WHERE DC.DF_ID = A.ART_ID AND DC.CAT_ID = {0}  AND MSET.MAP_SET_ID = T.MAP_SET_ID AND T.DF_ID = A.ART_ID ";

        /// <summary>
        /// Gets the SQL Query format/template for retrieving the dataflow reference, with <b>PRODUCTION</b> bit set to 1, from a category id. Use with <see cref="string.Format(string,object)"/> and one parameter the <see cref="ParameterNameConstants.IdParameter"/>
        /// </summary>
        public const string DataflowRefQueryFormatProduction =
            "SELECT A.ID, A.VERSION, A.AGENCY FROM ARTEFACT A, DATAFLOW_CATEGORY DC, DATAFLOW T WHERE DC.DF_ID = A.ART_ID AND DC.CAT_ID = {0} AND T.DF_ID = A.ART_ID " + DataflowConstant.ProductionWhereClause;

        /// <summary>
        /// The dataflow reference order by.
        /// </summary>
        public const string DataflowRefOrderBy = " ORDER BY DC.DC_ORDER ASC, T.DF_ID ASC";

        /// <summary>
        /// The _table info.
        /// </summary>
        private static readonly TableInfo _tableInfo = new TableInfo { Table = "CATEGORY_SCHEME", PrimaryKey = "CAT_SCH_ID" };

        /// <summary>
        /// The item table info. i.e. for table CATEGORY
        /// </summary>
        private static readonly ItemTableInfo _itemTableInfo = new ItemTableInfo { Table = "CATEGORY", PrimaryKey = "CAT_ID", ForeignKey = "CAT_SCH_ID", ParentItem = "PARENT_CAT_ID" };

        /// <summary>
        /// Gets the table info.
        /// </summary>
        public static TableInfo TableInfo
        {
            get
            {
                return _tableInfo;
            }
        }

        /// <summary>
        /// Gets the item table info. i.e. for table CATEGORY
        /// </summary>
        public static ItemTableInfo ItemTableInfo
        {
            get
            {
                return _itemTableInfo;
            }
        }
    }
}