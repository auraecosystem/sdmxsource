using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MappingStoreRetrieval.Tests
{
    using System.Configuration;

    using Estat.Sri.MappingStoreRetrieval.Manager;

    using NUnit.Framework;

    [TestFixture]
    public class TestDatabase
    {
        [TestCase("Data Source=localhost;Initial Catalog=madb;User Id=mauser;Password=123", "System.Data.SqlClient", "@id")]
        [TestCase("Data Source=Data Source=localhost/xe;User ID=mauser;Password=123", "System.Data.OracleClient", ":id")]
        [TestCase("Data Source=Data Source=localhost/xe;User ID=mauser;Password=123", "Oracle.DataAccess.Client", ":id")]
        [TestCase("server=adis.xaxa;user id=mauser;password=123;database=madb", "MySql.Data.MySqlClient", "?id")]
        public void TestBuildParameterName(string connectionString, string provider, string expectedResult)
        {
            ConnectionStringSettings css = new ConnectionStringSettings("test", connectionString, provider);
            Database database = new Database(css);
            Assert.AreEqual(expectedResult, database.BuildParameterName("id"));
        }

    }
}
