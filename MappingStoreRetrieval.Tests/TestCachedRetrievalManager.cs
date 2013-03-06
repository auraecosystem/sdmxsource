// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TestCachedRetrievalManager.cs" company="Eurostat">
//   Date Created : 2013-03-05
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   Test unit for <see cref="CachedRetrievalManager" />
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MappingStoreRetrieval.Tests
{
    using System.Configuration;

    using Estat.Sri.MappingStoreRetrieval.Manager;

    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Mutable;

    /// <summary>
    ///     Test unit for <see cref="CachedRetrievalManager" />
    /// </summary>
    [TestFixture]
    public class TestCachedRetrievalManager : TestRetrievalManagerBase
    {
        #region Public Methods and Operators

        /// <summary>
        /// Test unit for <see cref="MappingStoreRetrievalManager.GetMutableMaintainables"/>
        /// </summary>
        /// <param name="name">
        /// The name.
        /// </param>
        [TestCase("sqlserver")]
        [TestCase("odp")]
        [TestCase("msoracle")]
        [TestCase("mysql")]
        public void TestGetMutableMaintainable(string name)
        {
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings[name];
            ISdmxMutableObjectRetrievalManager oapi = new MappingStoreRetrievalManager(StructureQueryDetail.Full, css, null);
            ISdmxMutableObjectRetrievalManager api = new CachedRetrievalManager(null, oapi);
            ValidateGetMutableMaintainable(api);
        }
        /// <summary>
        /// Test unit for <see cref="MappingStoreRetrievalManager.GetMutableMaintainableWithReferences"/> with no allowed dataflows
        /// </summary>
        /// <param name="name">
        /// The name.
        /// </param>
        [TestCase("sqlserver")]
        [TestCase("odp")]
        [TestCase("msoracle")]
        [TestCase("mysql")]
        public void TestGetMutableMaintainableWithReferences(string name)
        {
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings [name];
            ISdmxMutableObjectRetrievalManager oapi = new MappingStoreRetrievalManager(StructureQueryDetail.AllStubs, css, null);
            ISdmxMutableObjectRetrievalManager api = new CachedRetrievalManager(null, oapi);
            ValidateGetMutableMaintableResolve(api);
        }
        /// <summary>
        /// Test unit for <see cref="MappingStoreRetrievalManager.GetMutableMaintainables"/>
        /// </summary>
        /// <param name="name">
        /// The name.
        /// </param>
        [TestCase("sqlserver")]
        [TestCase("odp")]
        [TestCase("msoracle")]
        [TestCase("mysql")]
        public void TestGetMutableMaintainableStub(string name)
        {
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings[name];
            ISdmxMutableObjectRetrievalManager oapi = new MappingStoreRetrievalManager(StructureQueryDetail.AllStubs, css, null);
            ISdmxMutableObjectRetrievalManager api = new CachedRetrievalManager(null, oapi);
            ValidateGetMutableMaintainableStub(api);
        }

        /// <summary>
        /// Test unit for <see cref="MappingStoreRetrievalManager.GetMutableMaintainables"/>
        /// </summary>
        /// <param name="name">
        /// The name.
        /// </param>
        [TestCase("sqlserver")]
        [TestCase("odp")]
        [TestCase("msoracle")]
        [TestCase("mysql")]
        public void TestGetMutableMaintainables(string name)
        {
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings[name];
            ISdmxMutableObjectRetrievalManager oapi = new MappingStoreRetrievalManager(StructureQueryDetail.Full, css, null);
            ISdmxMutableObjectRetrievalManager api = new CachedRetrievalManager(null, oapi);
            ValidateGetMaintainables(api);
        }

        /// <summary>
        /// Test unit for <see cref="MappingStoreRetrievalManager.GetMutableMaintainables"/>
        /// </summary>
        /// <param name="name">
        /// The name.
        /// </param>
        [TestCase("sqlserver")]
        [TestCase("odp")]
        [TestCase("msoracle")]
        [TestCase("mysql")]
        [Ignore("For profiling only. Warning they might take a lot of time to complete.")]
        public void TestGetMutableMaintainablesBurn(string name)
        {
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings[name];
            ISdmxMutableObjectRetrievalManager oapi = new MappingStoreRetrievalManager(StructureQueryDetail.Full, css, null);
            ISdmxMutableObjectRetrievalManager api = new CachedRetrievalManager(null, oapi);
            Burn(api);
        }

        /// <summary>
        /// Test unit for <see cref="MappingStoreRetrievalManager.GetMutableMaintainables"/>
        /// </summary>
        /// <param name="name">
        /// The name.
        /// </param>
        [TestCase("sqlserver")]
        [TestCase("odp")]
        [TestCase("msoracle")]
        [TestCase("mysql")]
        public void TestGetMutableMaintainablesStub(string name)
        {
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings[name];
            ISdmxMutableObjectRetrievalManager oapi = new MappingStoreRetrievalManager(StructureQueryDetail.AllStubs, css, null);
            ISdmxMutableObjectRetrievalManager api = new CachedRetrievalManager(null, oapi);
            ValidateGetMaintainablesStub(api);
        }

        #endregion
    }
}