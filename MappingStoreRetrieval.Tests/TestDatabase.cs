// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TestDatabase.cs" company="Eurostat">
//   Date Created : 2013-02-08
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The test database.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MappingStoreRetrieval.Tests
{
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Globalization;

    using Estat.Sri.MappingStoreRetrieval.Manager;

    using NUnit.Framework;

    /// <summary>
    /// The test database.
    /// </summary>
    [TestFixture]
    public class TestDatabase
    {
        #region Public Methods and Operators

        /// <summary>
        /// Test unit for <see cref="Database.BuildParameterName"/>
        /// </summary>
        /// <param name="name">
        /// The name.
        /// </param>
        /// <param name="expectedResult">
        /// The expected Result.
        /// </param>
        [TestCase("sqlserver", "@id")]
        [TestCase("odp", ":id")]
        [TestCase("msoracle", ":id")]
        [TestCase("mysql", "?id")]
        public void TestBuildParameterName(string name, string expectedResult)
        {
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings[name];
            var database = new Database(css);
            Assert.AreEqual(expectedResult, database.BuildParameterName("id"));
        }

        /// <summary>
        /// Test unit for <see cref="Database.CreateCommand"/>
        /// </summary>
        /// <param name="name">
        /// The name.
        /// </param>
        [TestCase("sqlserver")]
        [TestCase("odp")]
        [TestCase("msoracle")]
        [TestCase("mysql")]
        public void TestCreateCommand(string name)
        {
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings[name];
            var database = new Database(css);
            for (int i = 0; i < 1000; i++)
            {
                using (DbCommand dbCommand = database.CreateCommand(CommandType.Text, "select * from artefact"))
                {
                    Assert.NotNull(dbCommand);
                }
            }
        }

        /// <summary>
        /// Test unit for <see cref="Database.ExecuteReader(System.Data.Common.DbConnection,System.Data.Common.DbCommand)"/>
        /// </summary>
        /// <param name="name">
        /// The name.
        /// </param>
        [TestCase("sqlserver")]
        [TestCase("odp")]
        [TestCase("msoracle")]
        [TestCase("mysql")]
        public void TestExecuteReader(string name)
        {
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings[name];
            var database = new Database(css);
            using (DbCommand dbCommand = database.CreateCommand(CommandType.Text, "select * from artefact"))
            {
                using (IDataReader executeReader = database.ExecuteReader(dbCommand))
                {
                    Assert.True(executeReader.Read());
                }
            }
        }

        /// <summary>
        /// Test unit for <see cref="Database.GetSqlStringCommandParam"/>
        /// </summary>
        /// <param name="name">
        /// The name.
        /// </param>
        [TestCase("sqlserver")]
        [TestCase("odp")]
        [TestCase("msoracle")]
        [TestCase("mysql")]
        public void TestGetSqlStringCommandParam(string name)
        {
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings[name];
            var database = new Database(css);
            DbParameter agency = database.CreateInParameter("p1", DbType.String, "MA");
            DbParameter version = database.CreateInParameter("p2", DbType.String, "1.0");
            string query = string.Format(
                CultureInfo.InvariantCulture, "select * from artefact where version = {0} and agency = {1}", database.BuildParameterName("p2"), database.BuildParameterName("p1"));

            using (DbCommand dbCommand = database.GetSqlStringCommandParam(query, agency, version))
            {
                using (IDataReader executeReader = database.ExecuteReader(dbCommand))
                {
                    Assert.True(executeReader.Read());
                }
            }

            DbParameter agencya = database.CreateInParameter("p1", DbType.String, "MA");
            DbParameter versiona = database.CreateInParameter("p2", DbType.String, "1.0");
            using (DbCommand dbCommand = database.GetSqlStringCommandParam(query, versiona, agencya))
            {
                using (IDataReader executeReader = database.ExecuteReader(dbCommand))
                {
                    Assert.True(executeReader.Read());
                }
            }
        }

        #endregion
    }
}