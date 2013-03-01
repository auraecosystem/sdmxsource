// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ItemCommandBuilder.cs" company="Eurostat">
//   Date Created : 2013-02-11
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The item command builder.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.MappingStoreRetrieval.Builder
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.Common;
    using System.Text;

    using Estat.Sri.MappingStoreRetrieval.Constants;
    using Estat.Sri.MappingStoreRetrieval.Helper;
    using Estat.Sri.MappingStoreRetrieval.Manager;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    /// <summary>
    /// The item command builder.
    /// </summary>
    internal class CategorisationCommandBuilder : ArtefactCommandBuilder
    {
        #region Fields

        /// <summary>
        /// The table alias.
        /// </summary>
        private readonly string _tableAlias;

        /// <summary>
        ///     The set of allowed dataflows
        /// </summary>
        private readonly ICollection<IMaintainableRefObject> _allowedDataflows;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CategorisationCommandBuilder"/> class.
        /// </summary>
        /// <param name="mappingStoreDb">
        /// The mapping store DB.
        /// </param>
        /// <param name="tableAlias">
        /// The maintainable table alias.
        /// </param>
        /// <param name="allowedDataflows">
        /// The allowed Dataflows. (Optional defaults to null)
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="mappingStoreDb"/> is null
        /// </exception>
        public CategorisationCommandBuilder(Database mappingStoreDb, string tableAlias, ICollection<IMaintainableRefObject> allowedDataflows = null)
            : base(mappingStoreDb)
        {
            this._tableAlias = tableAlias;
            this._allowedDataflows = allowedDataflows;
        }

        #endregion

        #region Public Methods and Operators

        #endregion

        /// <summary>
        /// Create the WHERE clause from the <paramref name="maintainableRef"/>  and write it to <paramref name="sqlCommand"/>
        /// </summary>
        /// <param name="maintainableRef">
        ///     The maintainable Ref.
        /// </param>
        /// <param name="database">
        ///     The database.
        /// </param>
        /// <param name="sqlCommand">
        ///     The output string buffer
        /// </param>
        /// <param name="whereState">the current state of the WHERE clause in <paramref name="sqlCommand"/></param>
        /// <returns>
        /// The list of <see cref="DbParameter"/>
        /// </returns>
        protected override IList<DbParameter> CreateArtefactWhereClause(IMaintainableRefObject maintainableRef, Database database, StringBuilder sqlCommand, WhereState whereState)
        {
            var parameters = new List<DbParameter>();
            maintainableRef = maintainableRef ?? new MaintainableRefObjectImpl();

            if (maintainableRef.HasMaintainableId())
            {
                SqlHelper.AddWhereClause(sqlCommand, whereState, " {1}.ID = {0} ", database.BuildParameterName(ParameterNameConstants.IdParameter), this._tableAlias);
                whereState = WhereState.And;
                parameters.Add(database.CreateInParameter(ParameterNameConstants.IdParameter, DbType.String, maintainableRef.MaintainableId));
            }

            if (maintainableRef.HasVersion())
            {
                SqlHelper.AddWhereClause(sqlCommand, whereState, " {1}.VERSION = {0} ", database.BuildParameterName(ParameterNameConstants.VersionParameter), this._tableAlias);
                whereState = WhereState.And;
                parameters.Add(database.CreateInParameter(ParameterNameConstants.VersionParameter, DbType.String, maintainableRef.AgencyId));
            }

            if (maintainableRef.HasAgencyId())
            {
                SqlHelper.AddWhereClause(sqlCommand, whereState, " {1}.AGENCY = {0} ", database.BuildParameterName(ParameterNameConstants.AgencyParameter), this._tableAlias);
                whereState = WhereState.And;
                parameters.Add(database.CreateInParameter(ParameterNameConstants.AgencyParameter, DbType.String, maintainableRef.AgencyId));
            }

            return SecurityHelper.AddWhereClauses(maintainableRef, database, sqlCommand, parameters, this._allowedDataflows, whereState); 
        }
    }
}