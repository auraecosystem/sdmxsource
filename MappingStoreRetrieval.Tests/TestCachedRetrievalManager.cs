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
            ISdmxMutableObjectRetrievalManager oapi = new MappingStoreRetrievalManager(StructureQueryDetail.Full, css, null);
            ISdmxMutableObjectRetrievalManager api = new CachedRetrievalManager(null, oapi);
            ValidateGetMutableMaintainable(api, structureEnumType);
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
            ISdmxMutableObjectRetrievalManager oapi = new MappingStoreRetrievalManager(StructureQueryDetail.Full, css, null);
            ISdmxMutableObjectRetrievalManager api = new CachedRetrievalManager(null, oapi);
            ValidateGetMutableMaintableResolve(api, structureEnumType);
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
            ISdmxMutableObjectRetrievalManager oapi = new MappingStoreRetrievalManager(StructureQueryDetail.AllStubs, css, null);
            ISdmxMutableObjectRetrievalManager api = new CachedRetrievalManager(null, oapi);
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

        public void TestGetMutableMaintainables(string name, SdmxStructureEnumType structureEnumType)
        {
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings[name];
            ISdmxMutableObjectRetrievalManager oapi = new MappingStoreRetrievalManager(StructureQueryDetail.Full, css, null);
            ISdmxMutableObjectRetrievalManager api = new CachedRetrievalManager(null, oapi);
            ValidateGetMaintainables(api, structureEnumType);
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
            ISdmxMutableObjectRetrievalManager oapi = new MappingStoreRetrievalManager(StructureQueryDetail.Full, css, null);
            ISdmxMutableObjectRetrievalManager api = new CachedRetrievalManager(null, oapi);
            Burn(api, structureEnumType);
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
            ISdmxMutableObjectRetrievalManager oapi = new MappingStoreRetrievalManager(StructureQueryDetail.AllStubs, css, null);
            ISdmxMutableObjectRetrievalManager api = new CachedRetrievalManager(null, oapi);
            ValidateGetMaintainablesStub(api, structureEnumType);
        }

        #endregion
    }
}