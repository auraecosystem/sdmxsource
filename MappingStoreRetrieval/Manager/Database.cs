// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Database.cs" company="Eurostat">
//   Date Created : 2013-02-07
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The database.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.MappingStoreRetrieval.Manager
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Globalization;

    using Estat.Sri.MappingStoreRetrieval.Config;

    using log4net;

    /// <summary>
    ///     The database.
    /// </summary>
    public class Database
    {
        #region Static Fields

        /// <summary>
        /// The log.
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(Database));

        /// <summary>
        ///     The database setting collection.
        /// </summary>
        private static readonly DatabaseSettingCollection _databaseSettingCollection = new DatabaseSettingCollection();

        /// <summary>
        ///     The parameter markers per provider.
        /// </summary>
        /// <remarks>
        ///     <c>System.Data.SqlClient</c> is hardcoded because of a bug in <c>System.Data.SqlClient</c>
        /// </remarks>
        private static readonly ConcurrentDictionary<string, string> _parameterMarkersPerProvider =
            new ConcurrentDictionary<string, string>(StringComparer.Ordinal);

        #endregion

        #region Fields

        /// <summary>
        ///     The mapping store connection string settings.
        /// </summary>
        private readonly ConnectionStringSettings _connectionStringSettings;

        /// <summary>
        ///     The factory to create connections.
        /// </summary>
        private readonly DbProviderFactory _factory;

        /// <summary>
        ///     The parameter marker format.
        /// </summary>
        private string _parameterMarkerFormat;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="Database"/> class.
        /// </summary>
        /// <param name="connectionStringSettings">
        /// The mapping store connection string settings.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="connectionStringSettings"/> is null
        /// </exception>
        public Database(ConnectionStringSettings connectionStringSettings)
        {
            if (connectionStringSettings == null)
            {
                throw new ArgumentNullException("connectionStringSettings");
            }

            this._connectionStringSettings = connectionStringSettings;

            string provider = connectionStringSettings.ProviderName;
            this._factory = DbProviderFactories.GetFactory(provider);
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Create and add an input <see cref="DbParameter"/> to the specified <paramref name="command"/>
        /// </summary>
        /// <param name="command">
        /// The command.
        /// </param>
        /// <param name="name">
        /// The parameter name.
        /// </param>
        /// <param name="dbType">
        /// The parameter type.
        /// </param>
        /// <param name="value">
        /// The parameter value.
        /// </param>
        public void AddInParameter(DbCommand command, string name, DbType dbType, object value)
        {
            DbParameter dbParameter = this.CreateInParameter(name, dbType);
            if (dbParameter != null)
            {
                dbParameter.Value = value;
                command.Parameters.Add(dbParameter);
            }
        }

        /// <summary>
        /// Build the parameter name using the DB vendor specific format.
        /// </summary>
        /// <param name="name">
        /// The name.
        /// </param>
        /// <returns>
        /// The parameter name using the DB vendor specific format.
        /// </returns>
        public string BuildParameterName(string name)
        {
            this.RetrieveMarkerFormat();

            return string.Format(CultureInfo.InvariantCulture, this._parameterMarkerFormat, name);
        }

        /// <summary>
        /// Create command of <paramref name="commandType"/> with the specified <paramref name="commandText"/>
        /// </summary>
        /// <param name="commandType">
        /// The command type.
        /// </param>
        /// <param name="commandText">
        /// The command text.
        /// </param>
        /// <returns>
        /// The <see cref="DbCommand"/>.
        /// </returns>
        public DbCommand CreateCommand(CommandType commandType, string commandText)
        {
            DbCommand cmd = null;
            try
            {
                cmd = this._factory.CreateCommand();
                if (cmd != null)
                {
                    cmd.CommandType = commandType;
                    cmd.CommandText = commandText;

                    this.SetupProviderSpecific(cmd);
                }
            }
            catch
            {
                if (cmd != null)
                {
                    cmd.Dispose();
                }

                throw;
            }

            return cmd;
        }

        /// <summary>
        ///     Creates connection for the database
        /// </summary>
        /// <returns>
        ///     The <see cref="DbConnection" />.
        /// </returns>
        public DbConnection CreateConnection()
        {
            DbConnection connection = null;
            try
            {
                connection = this._factory.CreateConnection();
                if (connection != null)
                {
                    connection.ConnectionString = this._connectionStringSettings.ConnectionString;
                }
            }
            catch (Exception e)
            {
                if (connection != null)
                {
                    connection.Dispose();
                }

                _log.Error("While CreateConnection", e);

                throw;
            }

            return connection;
        }

        /// <summary>
        /// Create an input <see cref="DbParameter"/> and return it
        /// </summary>
        /// <param name="name">
        /// The parameter name.
        /// </param>
        /// <param name="dbType">
        /// The parameter type.
        /// </param>
        /// <returns>
        /// The <see cref="DbParameter"/>.
        /// </returns>
        public DbParameter CreateInParameter(string name, DbType dbType)
        {
            DbParameter dbParameter = this._factory.CreateParameter();
            if (dbParameter != null)
            {
                dbParameter.DbType = dbType;
                dbParameter.Direction = ParameterDirection.Input;
                dbParameter.ParameterName = this.BuildParameterName(name);
            }

            return dbParameter;
        }

        /// <summary>
        /// Create a <see cref="DbParameter"/> and return it
        /// </summary>
        /// <param name="name">
        /// The name.
        /// </param>
        /// <param name="dbType">
        /// The DB type of the parameter.
        /// </param>
        /// <param name="value">
        /// The value.
        /// </param>
        /// <returns>
        /// The <see cref="DbParameter"/>.
        /// </returns>
        public DbParameter CreateInParameter(string name, DbType dbType, object value)
        {
            DbParameter parameter = this.CreateInParameter(name, dbType);
            parameter.Value = value;

            return parameter;
        }

        /// <summary>
        /// Return an <see cref="IDataReader"/>. It will open the <paramref name="connection"/> if it is closed.
        /// </summary>
        /// <param name="connection">
        /// The connection.
        /// </param>
        /// <param name="command">
        /// The command.
        /// </param>
        /// <returns>
        /// The <see cref="IDataReader"/>.
        /// </returns>
        public static IDataReader ExecuteReader(DbConnection connection, DbCommand command)
        {
            if ((connection.State & ConnectionState.Open) != ConnectionState.Open)
            {
                connection.Open();
            }

            command.Connection = connection;
            return command.ExecuteReader(CommandBehavior.Default);
        }

        /// <summary>
        /// Return an <see cref="IDataReader"/>.
        /// </summary>
        /// <param name="command">
        /// The command.
        /// </param>
        /// <returns>
        /// The <see cref="IDataReader"/>.
        /// </returns>
        public IDataReader ExecuteReader(DbCommand command)
        {
            DbConnection connection = null;
            try
            {
                connection = this.CreateConnection();
                connection.Open();
                command.Connection = connection;
            }
            catch (Exception e)
            {
                if (connection != null)
                {
                    connection.Dispose();
                }

                _log.Error("While ExecuteReader", e);

                throw;
            }

            return command.ExecuteReader(CommandBehavior.CloseConnection);
        }

        /// <summary>
        /// Returns a <see cref="DbCommand"/> with <see cref="CommandType.Text"/>
        /// </summary>
        /// <param name="query">
        /// The query.
        /// </param>
        /// <returns>
        /// The <see cref="DbCommand"/>.
        /// </returns>
        public DbCommand GetSqlStringCommand(string query)
        {
            return this.CreateCommand(CommandType.Text, query);
        }

        /// <summary>
        /// Returns a <see cref="DbCommand"/> with <see cref="CommandType.Text"/>
        /// </summary>
        /// <param name="query">
        /// The query.
        /// </param>
        /// <param name="parameters">
        /// The parameters
        /// </param>
        /// <returns>
        /// The <see cref="DbCommand"/>.
        /// </returns>
        public DbCommand GetSqlStringCommand(string query, IList<DbParameter> parameters)
        {
            DbCommand cmd = null;
            try
            {
                cmd = this.CreateCommand(CommandType.Text, query);
                if (parameters != null)
                {
                    foreach (DbParameter dbParameter in parameters)
                    {
                        cmd.Parameters.Add(dbParameter);
                    }
                }
            }
            catch (Exception e)
            {
                if (cmd != null)
                {
                    cmd.Dispose();
                }

                _log.Error("While ExecuteReader", e);

                throw;
            }

            return cmd;
        }

        /// <summary>
        /// Returns a <see cref="DbCommand"/> with <see cref="CommandType.Text"/>
        /// </summary>
        /// <param name="query">
        /// The query.
        /// </param>
        /// <param name="parameters">
        /// The parameters
        /// </param>
        /// <returns>
        /// The <see cref="DbCommand"/>.
        /// </returns>
        public DbCommand GetSqlStringCommandParam(string query, params DbParameter[] parameters)
        {
            return this.GetSqlStringCommand(query, parameters);
        }

        #endregion

        #region Methods

        /// <summary>
        ///     Retrieve the parameter marker format and set <see cref="_parameterMarkerFormat" />
        /// </summary>
        private void RetrieveMarkerFormat()
        {
            // put a value in this._parameterMarkerFormat
            // 1. see if we have it cached in this instance.
            if (this._parameterMarkerFormat == null)
            {
                string providerName = this._connectionStringSettings.ProviderName;

                // 2. if not, then see if we have it cached in the static provider <-> parameter mark format dictionary
                if (!_parameterMarkersPerProvider.TryGetValue(providerName, out this._parameterMarkerFormat))
                {
                    // 3. if not, then if we have it configured 
                    DatabaseSetting databaseSetting = _databaseSettingCollection[providerName];
                    if (databaseSetting != null && !string.IsNullOrWhiteSpace(databaseSetting.ParameterMarkerFormat))
                    {
                        this._parameterMarkerFormat = databaseSetting.ParameterMarkerFormat;

                        _log.DebugFormat("Got from configuration the parameter marker format '{0}' for provider '{1}'", this._parameterMarkerFormat, providerName);
                    }
                    else
                    {
                        // 4. if not, then try to get it from GetSchema(). SqlClient has a bug here.
                        using (DbConnection connection = this.CreateConnection())
                        {
                            connection.Open();
                            DataTable dataTable = connection.GetSchema(DbMetaDataCollectionNames.DataSourceInformation);
                            this._parameterMarkerFormat = dataTable.Rows[0][DbMetaDataColumnNames.ParameterMarkerFormat].ToString();
                            _log.DebugFormat("Got from GetSchema the parameter marker format '{0}' for provider '{1}'", this._parameterMarkerFormat, providerName);
                        }
                    }

                    _parameterMarkersPerProvider.TryAdd(providerName, this._parameterMarkerFormat);
                }
            }
        }

        /// <summary>
        /// Setup provider specific configuration.
        /// </summary>
        /// <param name="cmd">
        /// The <see cref="DbCommand"/> to setup.
        /// </param>
        private void SetupProviderSpecific(DbCommand cmd)
        {
            // Oracle ODP.NET driver by default expects parameters in a specific order
            switch (this._connectionStringSettings.ProviderName)
            {
                case MappingStoreDefaultConstants.OracleProviderOdp:
                    // NOTE this is cached. The slow reflection part occurs only once.
                    var dynamicCmd = (dynamic)cmd;
                    dynamicCmd.BindByName = true;

                    break;
            }
        }

        #endregion
    }
}