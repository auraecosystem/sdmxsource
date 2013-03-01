// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CodeListConstant.cs" company="Eurostat">
//   Date Created : 2013-02-12
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The code list and DSD_CODE tables constant.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.MappingStoreRetrieval.Constants
{
    using Estat.Sri.MappingStoreRetrieval.Builder;
    using Estat.Sri.MappingStoreRetrieval.Model;

    /// <summary>
    ///     The code list and DSD_CODE tables constant.
    /// </summary>
    internal static class CodeListConstant
    {
        #region Constants

        /// <summary>
        ///     Gets the item order by.
        /// </summary>
        public const string ItemOrderBy = " ORDER BY T.LCD_ID";

        /// <summary>
        ///     The referencing from HCL. P table the "parent" and A is the referenced <see cref="ArtefactParentsSqlBuilder.SqlQueryFormat"/>
        /// </summary>
        public const string ReferencingFromHcl =
            " INNER JOIN HCL ON HCL.HCL_ID = P.ART_ID INNER JOIN HIERARCHY h ON h.HCL_ID = HCL.HCL_ID INNER JOIN HCL_CODE hc ON hc.H_ID = h.H_ID INNER JOIN DSD_CODE dc ON dc.LCD_ID = hc.LCD_ID INNER JOIN ARTEFACT A ON dc.CL_ID = A.ART_ID";

        /// <summary>
        ///     The referencing from DSD.P table the "parent" and A is the referenced <see cref="ArtefactParentsSqlBuilder.SqlQueryFormat"/>
        /// </summary>
        public const string ReferencingFromDsd =
            " INNER JOIN COMPONENT C ON C.DSD_ID = P.ART_ID INNER JOIN ARTEFACT A ON C.CL_ID = A.ART_ID";

        #endregion

        #region Static Fields

        /// <summary>
        ///     The item table info. i.e. for table DSD_CODE
        /// </summary>
        private static readonly ItemTableInfo _itemTableInfo = new ItemTableInfo { Table = "DSD_CODE", PrimaryKey = "LCD_ID", ForeignKey = "CL_ID", ParentItem = "PARENT_CODE_ID" };

        /// <summary>
        ///     The _table info.
        /// </summary>
        private static readonly TableInfo _tableInfo = new TableInfo { Table = "CODELIST", PrimaryKey = "CL_ID" };
        
        #endregion

        #region Public Properties

        /// <summary>
        ///     Gets the item table info. i.e. for table DSD_CODE
        /// </summary>
        public static ItemTableInfo ItemTableInfo
        {
            get
            {
                return _itemTableInfo;
            }
        }

        /// <summary>
        ///     Gets the table info.
        /// </summary>
        public static TableInfo TableInfo
        {
            get
            {
                return _tableInfo;
            }
        }

        #endregion
    }
}