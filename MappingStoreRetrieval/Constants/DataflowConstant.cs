// -----------------------------------------------------------------------
// <copyright file="DataflowConstant.cs" company="Eurostat">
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
    /// The Dataflow table constant.
    /// </summary>
    internal static class DataflowConstant
    {
        /// <summary>
        /// Gets the SQL Query format/template for retrieving the category references from a dataflow id. Use with <see cref="string.Format(string,object)"/> and one parameter the <see cref="ParameterNameConstants.IdParameter"/>
        /// </summary>
        public const string CategoryRefQueryFormat =
            "SELECT I.ID as CATEGORY_ID, A.ID as CATEGORYSCHEME_ID, A.VERSION, A.AGENCY FROM CATEGORY C , ITEM I, ARTEFACT A, DATAFLOW_CATEGORY DC WHERE C.CAT_ID = I.ITEM_ID AND C.CAT_ID = DC.CAT_ID AND C.CAT_SCH_ID = A.ART_ID AND DC.DF_ID = {0}  ORDER BY DC.DC_ORDER ASC, C.CAT_ID ASC ";

        /// <summary>
        /// Gets the SQL Query format/template for retrieving the key family reference from a dataflow id. Use with <see cref="string.Format(string,object)"/> and one parameter the <see cref="ParameterNameConstants.IdParameter"/>
        /// </summary>
        public const string KeyFamilyRefQueryFormat =
            "SELECT DSD.DSD_ID, ART.ID, ART.VERSION, ART.AGENCY FROM DSD, DATAFLOW DF, ARTEFACT ART WHERE DF.DSD_ID = DSD.DSD_ID AND DSD.DSD_ID = ART.ART_ID AND DF.DF_ID = {0} ";

        /// <summary>
        /// Gets the PRODUCTION clause
        /// </summary>
        public const string ProductionWhereClause = " T.PRODUCTION = 1";

        /// <summary>
        /// Gets the PRODUCTION clause
        /// </summary>
        public const string ProductionWhereLatestClause = " AND T2.PRODUCTION = 1";

        /// <summary>
        /// The _table info.
        /// </summary>
        private static readonly TableInfo _tableInfo = new TableInfo { Table = "DATAFLOW", PrimaryKey = "DF_ID" };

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
    }
}