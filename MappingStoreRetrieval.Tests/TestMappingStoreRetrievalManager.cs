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
        [TestCase("sqlserver", SdmxStructureEnumType.CodeList)]
        [TestCase("sqlserver", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dataflow)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dsd)]
        [TestCase("sqlserver", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("sqlserver", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("sqlserver", SdmxStructureEnumType.Categorisation)]
        [TestCase("odp", SdmxStructureEnumType.CodeList)]
        [TestCase("odp", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("odp", SdmxStructureEnumType.Dataflow)]
        [TestCase("odp", SdmxStructureEnumType.Dsd)]
        [TestCase("odp", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("odp", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("odp", SdmxStructureEnumType.Categorisation)]
        [TestCase("msoracle", SdmxStructureEnumType.CodeList)]
        [TestCase("msoracle", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("msoracle", SdmxStructureEnumType.Dataflow)]
        [TestCase("msoracle", SdmxStructureEnumType.Dsd)]
        [TestCase("msoracle", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("msoracle", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("msoracle", SdmxStructureEnumType.Categorisation)]
        [TestCase("mysql", SdmxStructureEnumType.CodeList)]
        [TestCase("mysql", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("mysql", SdmxStructureEnumType.Dataflow)]
        [TestCase("mysql", SdmxStructureEnumType.Dsd)]
        [TestCase("mysql", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("mysql", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("mysql", SdmxStructureEnumType.Categorisation)]
        public void TestGetMutableMaintainable(string name, SdmxStructureEnumType structureEnumType)
        {
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings[name];
            ISdmxMutableObjectRetrievalManager api = new MappingStoreRetrievalManager(StructureQueryDetail.Full, css, null);
            ValidateGetMutableMaintainable(api, structureEnumType);
        }

        /// <summary>
        /// Test unit for <see cref="MappingStoreRetrievalManager.GetMutableMaintainables"/>
        /// </summary>
        /// <param name="name">
        /// The name.
        /// </param>
        [TestCase("sqlserver", SdmxStructureEnumType.CodeList)]
        [TestCase("sqlserver", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dataflow)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dsd)]
        [TestCase("sqlserver", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("sqlserver", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("sqlserver", SdmxStructureEnumType.Categorisation)]
        [TestCase("odp", SdmxStructureEnumType.CodeList)]
        [TestCase("odp", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("odp", SdmxStructureEnumType.Dataflow)]
        [TestCase("odp", SdmxStructureEnumType.Dsd)]
        [TestCase("odp", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("odp", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("odp", SdmxStructureEnumType.Categorisation)]
        [TestCase("msoracle", SdmxStructureEnumType.CodeList)]
        [TestCase("msoracle", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("msoracle", SdmxStructureEnumType.Dataflow)]
        [TestCase("msoracle", SdmxStructureEnumType.Dsd)]
        [TestCase("msoracle", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("msoracle", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("msoracle", SdmxStructureEnumType.Categorisation)]
        [TestCase("mysql", SdmxStructureEnumType.CodeList)]
        [TestCase("mysql", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("mysql", SdmxStructureEnumType.Dataflow)]
        [TestCase("mysql", SdmxStructureEnumType.Dsd)]
        [TestCase("mysql", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("mysql", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("mysql", SdmxStructureEnumType.Categorisation)]
        public void TestGetMutableMaintainableStub(string name, SdmxStructureEnumType structureEnumType)
        {
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings[name];
            ISdmxMutableObjectRetrievalManager api = new MappingStoreRetrievalManager(StructureQueryDetail.AllStubs, css, null);
            ValidateGetMutableMaintainableStub(api, structureEnumType);
        }

        /// <summary>
        /// Test unit for <see cref="MappingStoreRetrievalManager.GetMutableMaintainables"/>
        /// </summary>
        /// <param name="name">
        /// The name.
        /// </param>
        [TestCase("sqlserver", SdmxStructureEnumType.CodeList)]
        [TestCase("sqlserver", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dataflow)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dsd)]
        [TestCase("sqlserver", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("sqlserver", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("sqlserver", SdmxStructureEnumType.Categorisation)]
        [TestCase("odp", SdmxStructureEnumType.CodeList)]
        [TestCase("odp", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("odp", SdmxStructureEnumType.Dataflow)]
        [TestCase("odp", SdmxStructureEnumType.Dsd)]
        [TestCase("odp", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("odp", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("odp", SdmxStructureEnumType.Categorisation)]
        [TestCase("msoracle", SdmxStructureEnumType.CodeList)]
        [TestCase("msoracle", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("msoracle", SdmxStructureEnumType.Dataflow)]
        [TestCase("msoracle", SdmxStructureEnumType.Dsd)]
        [TestCase("msoracle", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("msoracle", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("msoracle", SdmxStructureEnumType.Categorisation)]
        [TestCase("mysql", SdmxStructureEnumType.CodeList)]
        [TestCase("mysql", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("mysql", SdmxStructureEnumType.Dataflow)]
        [TestCase("mysql", SdmxStructureEnumType.Dsd)]
        [TestCase("mysql", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("mysql", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("mysql", SdmxStructureEnumType.Categorisation)]
        [Ignore("For profiling only. Warning they might take a lot of time to complete.")]
        public void TestGetMutableMaintainablesBurn(string name, SdmxStructureEnumType structureEnumType)
        {
             ConnectionStringSettings css = ConfigurationManager.ConnectionStrings[name];
            ISdmxMutableObjectRetrievalManager api = new MappingStoreRetrievalManager(StructureQueryDetail.Full, css, null);
         
            Burn(api, structureEnumType);
        }

        /// <summary>
        /// Test unit for <see cref="MappingStoreRetrievalManager.GetMutableMaintainables"/>
        /// </summary>
        /// <param name="name">
        /// The name.
        /// </param>
        /// <param name="structureEnumType">
        /// The structure type.
        /// </param>
        [TestCase("sqlserver", SdmxStructureEnumType.CodeList)]
        [TestCase("sqlserver", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dataflow)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dsd)]
        [TestCase("sqlserver", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("sqlserver", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("sqlserver", SdmxStructureEnumType.Categorisation)]
        [TestCase("odp", SdmxStructureEnumType.CodeList)]
        [TestCase("odp", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("odp", SdmxStructureEnumType.Dataflow)]
        [TestCase("odp", SdmxStructureEnumType.Dsd)]
        [TestCase("odp", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("odp", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("odp", SdmxStructureEnumType.Categorisation)]
        [TestCase("msoracle", SdmxStructureEnumType.CodeList)]
        [TestCase("msoracle", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("msoracle", SdmxStructureEnumType.Dataflow)]
        [TestCase("msoracle", SdmxStructureEnumType.Dsd)]
        [TestCase("msoracle", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("msoracle", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("msoracle", SdmxStructureEnumType.Categorisation)]
        [TestCase("mysql", SdmxStructureEnumType.CodeList)]
        [TestCase("mysql", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("mysql", SdmxStructureEnumType.Dataflow)]
        [TestCase("mysql", SdmxStructureEnumType.Dsd)]
        [TestCase("mysql", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("mysql", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("mysql", SdmxStructureEnumType.Categorisation)]
        public void TestGetMutableMaintainables(string name, SdmxStructureEnumType structureEnumType)
        {
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings[name];
            ISdmxMutableObjectRetrievalManager api = new MappingStoreRetrievalManager(StructureQueryDetail.Full, css, null);
            ValidateGetMaintainables(api, structureEnumType);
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
        [TestCase("sqlserver", SdmxStructureEnumType.CodeList)]
        [TestCase("sqlserver", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dataflow)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dsd)]
        [TestCase("sqlserver", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("sqlserver", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("sqlserver", SdmxStructureEnumType.Categorisation)]
        [TestCase("odp", SdmxStructureEnumType.CodeList)]
        [TestCase("odp", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("odp", SdmxStructureEnumType.Dataflow)]
        [TestCase("odp", SdmxStructureEnumType.Dsd)]
        [TestCase("odp", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("odp", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("odp", SdmxStructureEnumType.Categorisation)]
        [TestCase("msoracle", SdmxStructureEnumType.CodeList)]
        [TestCase("msoracle", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("msoracle", SdmxStructureEnumType.Dataflow)]
        [TestCase("msoracle", SdmxStructureEnumType.Dsd)]
        [TestCase("msoracle", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("msoracle", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("msoracle", SdmxStructureEnumType.Categorisation)]
        [TestCase("mysql", SdmxStructureEnumType.CodeList)]
        [TestCase("mysql", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("mysql", SdmxStructureEnumType.Dataflow)]
        [TestCase("mysql", SdmxStructureEnumType.Dsd)]
        [TestCase("mysql", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("mysql", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("mysql", SdmxStructureEnumType.Categorisation)]
        public void TestGetMutableMaintainableWithReferences(string name, SdmxStructureEnumType structureEnumType)
        {
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings [name];
            ISdmxMutableObjectRetrievalManager api = new MappingStoreRetrievalManager(StructureQueryDetail.Full, css, null);
            ValidateGetMutableMaintableResolve(api, structureEnumType);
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
        [TestCase("sqlserver", SdmxStructureEnumType.CodeList)]
        [TestCase("sqlserver", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dataflow)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dsd)]
        [TestCase("sqlserver", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("sqlserver", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("sqlserver", SdmxStructureEnumType.Categorisation)]
        [TestCase("odp", SdmxStructureEnumType.CodeList)]
        [TestCase("odp", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("odp", SdmxStructureEnumType.Dataflow)]
        [TestCase("odp", SdmxStructureEnumType.Dsd)]
        [TestCase("odp", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("odp", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("odp", SdmxStructureEnumType.Categorisation)]
        [TestCase("msoracle", SdmxStructureEnumType.CodeList)]
        [TestCase("msoracle", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("msoracle", SdmxStructureEnumType.Dataflow)]
        [TestCase("msoracle", SdmxStructureEnumType.Dsd)]
        [TestCase("msoracle", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("msoracle", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("msoracle", SdmxStructureEnumType.Categorisation)]
        [TestCase("mysql", SdmxStructureEnumType.CodeList)]
        [TestCase("mysql", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("mysql", SdmxStructureEnumType.Dataflow)]
        [TestCase("mysql", SdmxStructureEnumType.Dsd)]
        [TestCase("mysql", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("mysql", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("mysql", SdmxStructureEnumType.Categorisation)]
        public void TestGetMutableMaintainablesStub(string name, SdmxStructureEnumType structureEnumType)
        {
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings[name];
            ISdmxMutableObjectRetrievalManager api = new MappingStoreRetrievalManager(StructureQueryDetail.AllStubs, css, null);
            ValidateGetMaintainablesStub(api, structureEnumType);
        }

        #endregion
    }
}