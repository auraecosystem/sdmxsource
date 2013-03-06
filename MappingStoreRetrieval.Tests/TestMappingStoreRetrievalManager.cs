// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TestMappingStoreRetrievalManager.cs" company="Eurostat">
//   Date Created : 2013-02-18
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   Test unit for <see cref="MappingStoreRetrievalManager" />
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MappingStoreRetrieval.Tests
{
    using System.Collections.Generic;
    using System.Configuration;
    using System.Linq;

    using Estat.Sri.MappingStoreRetrieval.Manager;

    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Mutable;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    /// <summary>
    ///     Test unit for <see cref="MappingStoreRetrievalManager" />
    /// </summary>
    [TestFixture]
    public class TestMappingStoreRetrievalManager : TestRetrievalManagerBase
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
            ISdmxMutableObjectRetrievalManager api = new MappingStoreRetrievalManager(StructureQueryDetail.Full, css, null);
            ValidateGetMutableMaintainable(api);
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
            ISdmxMutableObjectRetrievalManager api = new MappingStoreRetrievalManager(StructureQueryDetail.AllStubs, css, null);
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
        [Ignore("For profiling only. Warning they might take a lot of time to complete.")]
        public void TestGetMutableMaintainablesBurn(string name)
        {
             ConnectionStringSettings css = ConfigurationManager.ConnectionStrings[name];
            ISdmxMutableObjectRetrievalManager api = new MappingStoreRetrievalManager(StructureQueryDetail.Full, css, null);
         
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
        public void TestGetMutableMaintainables(string name)
        {
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings[name];
            ISdmxMutableObjectRetrievalManager api = new MappingStoreRetrievalManager(StructureQueryDetail.Full, css, null);
            ValidateGetMaintainables(api);
        }

        /// <summary>
        /// Test unit for <see cref="MappingStoreRetrievalManager.GetMutableDataflowObjects"/> with no allowed dataflows
        /// </summary>
        /// <param name="name">
        /// The name.
        /// </param>
        [TestCase("sqlserver")]
        [TestCase("odp")]
        [TestCase("msoracle")]
        [TestCase("mysql")]
        public void TestGetMutableDataflowAllowedDataflowsNoResults(string name)
        {
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings[name];
            ISdmxMutableObjectRetrievalManager api = new MappingStoreRetrievalManager(StructureQueryDetail.AllStubs, css, new List<IMaintainableRefObject>());
            var dataflowObjects = api.GetMutableDataflowObjects(new MaintainableRefObjectImpl());
            Assert.IsEmpty(dataflowObjects);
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
            ISdmxMutableObjectRetrievalManager api = new MappingStoreRetrievalManager(StructureQueryDetail.AllStubs, css, null);
            ValidateGetMutableMaintableResolve(api);
        }

        /// <summary>
        /// Test unit for <see cref="MappingStoreRetrievalManager.GetMutableDataflowObjects"/> with no allowed dataflows
        /// </summary>
        /// <param name="name">
        /// The name.
        /// </param>
        [TestCase("sqlserver")]
        [TestCase("odp")]
        [TestCase("msoracle")]
        [TestCase("mysql")]
        public void TestGetMutableDataflowAllowedDataflowsOneResult(string name)
        {
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings[name];
            ISdmxMutableObjectRetrievalManager api = new MappingStoreRetrievalManager(StructureQueryDetail.AllStubs, css, null);
            var mutableDataflowObjects = api.GetMutableDataflowObjects(new MaintainableRefObjectImpl());
            var first = mutableDataflowObjects.First();
            IMaintainableRefObject maintainableRef = new MaintainableRefObjectImpl(first.AgencyId, first.Id, first.Version);
            api = new MappingStoreRetrievalManager(StructureQueryDetail.AllStubs, css, new[] { maintainableRef });
            var dataflowObjects = api.GetMutableDataflowObjects(maintainableRef);
            Assert.IsNotEmpty(dataflowObjects);
            Assert.AreEqual(1, dataflowObjects.Count);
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
            ISdmxMutableObjectRetrievalManager api = new MappingStoreRetrievalManager(StructureQueryDetail.AllStubs, css, null);
            ValidateGetMaintainablesStub(api);
        }

        #endregion
    }
}