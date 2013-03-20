// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TestMutableStructureSearchManager.cs" company="Eurostat">
//   Date Created : 2013-03-08
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   Test unit for <see cref="MutableStructureSearchManager" />
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MappingStoreRetrieval.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Globalization;
    using System.Linq;

    using Estat.Sri.MappingStoreRetrieval.Builder;
    using Estat.Sri.MappingStoreRetrieval.Manager;

    using Org.Sdmxsource.Sdmx.Util.Objects.Mutable;

    using log4net;

    using Moq;

    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Mutable;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    /// <summary>
    ///     Test unit for <see cref="MutableStructureSearchManager" />
    /// </summary>
    [TestFixture]
    public class TestMutableStructureSearchManager
    {
        #region Static Fields

        /// <summary>
        /// The _log.
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(TestMutableStructureSearchManager));

        /// <summary>
        ///     The _from mutable.
        /// </summary>
        private static readonly StructureReferenceFromMutableBuilder _fromMutable = new StructureReferenceFromMutableBuilder();

        /// <summary>
        ///     The _reference set builder.
        /// </summary>
        private static readonly ICrossReferenceSetBuilder _referenceSetBuilder = new CrossReferenceChildBuilder();

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Test unit for <see cref="MutableStructureSearchManager.GetLatest"/>
        /// </summary>
        /// <param name="name">
        /// The name.
        /// </param>
        /// <param name="structureEnumType">The structure type</param>
        [TestCase("sqlserver", SdmxStructureEnumType.CodeList)]
        [TestCase("sqlserver", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dataflow)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dsd)]
        [TestCase("sqlserver", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("sqlserver", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("odp", SdmxStructureEnumType.CodeList)]
        [TestCase("odp", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("odp", SdmxStructureEnumType.Dataflow)]
        [TestCase("odp", SdmxStructureEnumType.Dsd)]
        [TestCase("odp", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("odp", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("msoracle", SdmxStructureEnumType.CodeList)]
        [TestCase("msoracle", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("msoracle", SdmxStructureEnumType.Dataflow)]
        [TestCase("msoracle", SdmxStructureEnumType.Dsd)]
        [TestCase("msoracle", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("msoracle", SdmxStructureEnumType.CategoryScheme)]
        [TestCase("mysql", SdmxStructureEnumType.CodeList)]
        [TestCase("mysql", SdmxStructureEnumType.ConceptScheme)]
        [TestCase("mysql", SdmxStructureEnumType.Dataflow)]
        [TestCase("mysql", SdmxStructureEnumType.Dsd)]
        [TestCase("mysql", SdmxStructureEnumType.HierarchicalCodelist)]
        [TestCase("mysql", SdmxStructureEnumType.CategoryScheme)]
        public void TestGetLatest(string name, SdmxStructureEnumType structureEnumType)
        {
            var structureType = SdmxStructureType.GetFromEnum(structureEnumType);
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings[name];
            ISdmxMutableObjectRetrievalManager fullRetrievalManager = new MappingStoreRetrievalManager(StructureQueryDetail.Full, css, null);
            ISdmxMutableObjectRetrievalManager stubRetrievalManager = new MappingStoreRetrievalManager(StructureQueryDetail.AllStubs, css, null);

            var crossReferenceRetrievalBuilder = new CrossReferenceRetrievalBuilder(css, null);
            var mutableSearchManager = new MutableStructureSearchManager(fullRetrievalManager, stubRetrievalManager, crossReferenceRetrievalBuilder);
            IStructureReference reference = new StructureReferenceImpl(new MaintainableRefObjectImpl(), structureType);
            switch (structureType.EnumType)
            {
                case SdmxStructureEnumType.CategoryScheme:
                case SdmxStructureEnumType.CodeList:
                case SdmxStructureEnumType.ConceptScheme:
                case SdmxStructureEnumType.Dataflow:
                case SdmxStructureEnumType.Dsd:
                case SdmxStructureEnumType.HierarchicalCodelist:
                    var list = fullRetrievalManager.GetMutableMaintainables(reference);
                    foreach (var maintainableMutableObject in list)
                    {
                        var mutableObject = mutableSearchManager.GetLatest(maintainableMutableObject);
                        Assert.IsNotNull(mutableObject, _fromMutable.Build(maintainableMutableObject).ToString());
                    }

                    break;
            }
        }

        /// <summary>
        /// Test unit for <see cref="MutableStructureSearchManager.GetMaintainables"/>
        /// </summary>
        /// <param name="name">
        /// The name.
        /// </param>
        /// <param name="structureEnumType">
        /// The structure ENUM Type.
        /// </param>
        /// <param name="detail">
        /// The detail.
        /// </param>
        /// <param name="refDetailEnum">
        /// The ref Detail ENUM.
        /// </param>
        [TestCase("sqlserver", SdmxStructureEnumType.CodeList, StructureQueryDetail.Full, StructureReferenceDetailEnumType.None)]
        [TestCase("sqlserver", SdmxStructureEnumType.CodeList, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Parents)]
        [TestCase("sqlserver", SdmxStructureEnumType.CodeList, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Children)]
        [TestCase("sqlserver", SdmxStructureEnumType.CodeList, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Specific)]
        [TestCase("sqlserver", SdmxStructureEnumType.CodeList, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("sqlserver", SdmxStructureEnumType.CodeList, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("sqlserver", SdmxStructureEnumType.CodeList, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("sqlserver", SdmxStructureEnumType.CodeList, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("sqlserver", SdmxStructureEnumType.CodeList, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("sqlserver", SdmxStructureEnumType.CodeList, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("sqlserver", SdmxStructureEnumType.CodeList, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("sqlserver", SdmxStructureEnumType.CodeList, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("sqlserver", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.None)]
        [TestCase("sqlserver", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Parents)]
        [TestCase("sqlserver", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Children)]
        [TestCase("sqlserver", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Specific)]
        [TestCase("sqlserver", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("sqlserver", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("sqlserver", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("sqlserver", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("sqlserver", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("sqlserver", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("sqlserver", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("sqlserver", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dataflow, StructureQueryDetail.Full, StructureReferenceDetailEnumType.None)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dataflow, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Parents)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dataflow, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Children)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dataflow, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Specific)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dataflow, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dataflow, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dataflow, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dataflow, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dataflow, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dataflow, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dataflow, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dataflow, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dsd, StructureQueryDetail.Full, StructureReferenceDetailEnumType.None)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dsd, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Parents)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dsd, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Children)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dsd, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Specific)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dsd, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dsd, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dsd, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dsd, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dsd, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dsd, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dsd, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("sqlserver", SdmxStructureEnumType.Dsd, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("sqlserver", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.Full, StructureReferenceDetailEnumType.None)]
        [TestCase("sqlserver", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Parents)]
        [TestCase("sqlserver", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Children)]
        [TestCase("sqlserver", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Specific)]
        [TestCase("sqlserver", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("sqlserver", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("sqlserver", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("sqlserver", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("sqlserver", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("sqlserver", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("sqlserver", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("sqlserver", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("sqlserver", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.None)]
        [TestCase("sqlserver", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Parents)]
        [TestCase("sqlserver", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Children)]
        [TestCase("sqlserver", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Specific)]
        [TestCase("sqlserver", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("sqlserver", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("sqlserver", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("sqlserver", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("sqlserver", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("sqlserver", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("sqlserver", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("sqlserver", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("odp", SdmxStructureEnumType.CodeList, StructureQueryDetail.Full, StructureReferenceDetailEnumType.None)]
        [TestCase("odp", SdmxStructureEnumType.CodeList, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Parents)]
        [TestCase("odp", SdmxStructureEnumType.CodeList, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Children)]
        [TestCase("odp", SdmxStructureEnumType.CodeList, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Specific)]
        [TestCase("odp", SdmxStructureEnumType.CodeList, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("odp", SdmxStructureEnumType.CodeList, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("odp", SdmxStructureEnumType.CodeList, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("odp", SdmxStructureEnumType.CodeList, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("odp", SdmxStructureEnumType.CodeList, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("odp", SdmxStructureEnumType.CodeList, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("odp", SdmxStructureEnumType.CodeList, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("odp", SdmxStructureEnumType.CodeList, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("odp", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.None)]
        [TestCase("odp", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Parents)]
        [TestCase("odp", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Children)]
        [TestCase("odp", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Specific)]
        [TestCase("odp", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("odp", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("odp", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("odp", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("odp", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("odp", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("odp", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("odp", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("odp", SdmxStructureEnumType.Dataflow, StructureQueryDetail.Full, StructureReferenceDetailEnumType.None)]
        [TestCase("odp", SdmxStructureEnumType.Dataflow, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Parents)]
        [TestCase("odp", SdmxStructureEnumType.Dataflow, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Children)]
        [TestCase("odp", SdmxStructureEnumType.Dataflow, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Specific)]
        [TestCase("odp", SdmxStructureEnumType.Dataflow, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("odp", SdmxStructureEnumType.Dataflow, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("odp", SdmxStructureEnumType.Dataflow, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("odp", SdmxStructureEnumType.Dataflow, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("odp", SdmxStructureEnumType.Dataflow, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("odp", SdmxStructureEnumType.Dataflow, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("odp", SdmxStructureEnumType.Dataflow, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("odp", SdmxStructureEnumType.Dataflow, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("odp", SdmxStructureEnumType.Dsd, StructureQueryDetail.Full, StructureReferenceDetailEnumType.None)]
        [TestCase("odp", SdmxStructureEnumType.Dsd, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Parents)]
        [TestCase("odp", SdmxStructureEnumType.Dsd, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Children)]
        [TestCase("odp", SdmxStructureEnumType.Dsd, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Specific)]
        [TestCase("odp", SdmxStructureEnumType.Dsd, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("odp", SdmxStructureEnumType.Dsd, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("odp", SdmxStructureEnumType.Dsd, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("odp", SdmxStructureEnumType.Dsd, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("odp", SdmxStructureEnumType.Dsd, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("odp", SdmxStructureEnumType.Dsd, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("odp", SdmxStructureEnumType.Dsd, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("odp", SdmxStructureEnumType.Dsd, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("odp", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.Full, StructureReferenceDetailEnumType.None)]
        [TestCase("odp", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Parents)]
        [TestCase("odp", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Children)]
        [TestCase("odp", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Specific)]
        [TestCase("odp", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("odp", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("odp", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("odp", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("odp", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("odp", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("odp", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("odp", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("odp", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.None)]
        [TestCase("odp", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Parents)]
        [TestCase("odp", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Children)]
        [TestCase("odp", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Specific)]
        [TestCase("odp", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("odp", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("odp", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("odp", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("odp", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("odp", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("odp", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("odp", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("msoracle", SdmxStructureEnumType.CodeList, StructureQueryDetail.Full, StructureReferenceDetailEnumType.None)]
        [TestCase("msoracle", SdmxStructureEnumType.CodeList, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Parents)]
        [TestCase("msoracle", SdmxStructureEnumType.CodeList, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Children)]
        [TestCase("msoracle", SdmxStructureEnumType.CodeList, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Specific)]
        [TestCase("msoracle", SdmxStructureEnumType.CodeList, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("msoracle", SdmxStructureEnumType.CodeList, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("msoracle", SdmxStructureEnumType.CodeList, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("msoracle", SdmxStructureEnumType.CodeList, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("msoracle", SdmxStructureEnumType.CodeList, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("msoracle", SdmxStructureEnumType.CodeList, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("msoracle", SdmxStructureEnumType.CodeList, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("msoracle", SdmxStructureEnumType.CodeList, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("msoracle", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.None)]
        [TestCase("msoracle", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Parents)]
        [TestCase("msoracle", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Children)]
        [TestCase("msoracle", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Specific)]
        [TestCase("msoracle", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("msoracle", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("msoracle", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("msoracle", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("msoracle", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("msoracle", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("msoracle", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("msoracle", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("msoracle", SdmxStructureEnumType.Dataflow, StructureQueryDetail.Full, StructureReferenceDetailEnumType.None)]
        [TestCase("msoracle", SdmxStructureEnumType.Dataflow, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Parents)]
        [TestCase("msoracle", SdmxStructureEnumType.Dataflow, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Children)]
        [TestCase("msoracle", SdmxStructureEnumType.Dataflow, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Specific)]
        [TestCase("msoracle", SdmxStructureEnumType.Dataflow, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("msoracle", SdmxStructureEnumType.Dataflow, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("msoracle", SdmxStructureEnumType.Dataflow, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("msoracle", SdmxStructureEnumType.Dataflow, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("msoracle", SdmxStructureEnumType.Dataflow, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("msoracle", SdmxStructureEnumType.Dataflow, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("msoracle", SdmxStructureEnumType.Dataflow, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("msoracle", SdmxStructureEnumType.Dataflow, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("msoracle", SdmxStructureEnumType.Dsd, StructureQueryDetail.Full, StructureReferenceDetailEnumType.None)]
        [TestCase("msoracle", SdmxStructureEnumType.Dsd, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Parents)]
        [TestCase("msoracle", SdmxStructureEnumType.Dsd, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Children)]
        [TestCase("msoracle", SdmxStructureEnumType.Dsd, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Specific)]
        [TestCase("msoracle", SdmxStructureEnumType.Dsd, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("msoracle", SdmxStructureEnumType.Dsd, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("msoracle", SdmxStructureEnumType.Dsd, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("msoracle", SdmxStructureEnumType.Dsd, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("msoracle", SdmxStructureEnumType.Dsd, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("msoracle", SdmxStructureEnumType.Dsd, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("msoracle", SdmxStructureEnumType.Dsd, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("msoracle", SdmxStructureEnumType.Dsd, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("msoracle", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.Full, StructureReferenceDetailEnumType.None)]
        [TestCase("msoracle", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Parents)]
        [TestCase("msoracle", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Children)]
        [TestCase("msoracle", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Specific)]
        [TestCase("msoracle", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("msoracle", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("msoracle", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("msoracle", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("msoracle", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("msoracle", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("msoracle", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("msoracle", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("msoracle", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.None)]
        [TestCase("msoracle", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Parents)]
        [TestCase("msoracle", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Children)]
        [TestCase("msoracle", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Specific)]
        [TestCase("msoracle", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("msoracle", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("msoracle", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("msoracle", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("msoracle", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("msoracle", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("msoracle", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("msoracle", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("mysql", SdmxStructureEnumType.CodeList, StructureQueryDetail.Full, StructureReferenceDetailEnumType.None)]
        [TestCase("mysql", SdmxStructureEnumType.CodeList, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Parents)]
        [TestCase("mysql", SdmxStructureEnumType.CodeList, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Children)]
        [TestCase("mysql", SdmxStructureEnumType.CodeList, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Specific)]
        [TestCase("mysql", SdmxStructureEnumType.CodeList, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("mysql", SdmxStructureEnumType.CodeList, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("mysql", SdmxStructureEnumType.CodeList, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("mysql", SdmxStructureEnumType.CodeList, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("mysql", SdmxStructureEnumType.CodeList, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("mysql", SdmxStructureEnumType.CodeList, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("mysql", SdmxStructureEnumType.CodeList, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("mysql", SdmxStructureEnumType.CodeList, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("mysql", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.None)]
        [TestCase("mysql", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Parents)]
        [TestCase("mysql", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Children)]
        [TestCase("mysql", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Specific)]
        [TestCase("mysql", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("mysql", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("mysql", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("mysql", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("mysql", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("mysql", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("mysql", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("mysql", SdmxStructureEnumType.ConceptScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("mysql", SdmxStructureEnumType.Dataflow, StructureQueryDetail.Full, StructureReferenceDetailEnumType.None)]
        [TestCase("mysql", SdmxStructureEnumType.Dataflow, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Parents)]
        [TestCase("mysql", SdmxStructureEnumType.Dataflow, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Children)]
        [TestCase("mysql", SdmxStructureEnumType.Dataflow, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Specific)]
        [TestCase("mysql", SdmxStructureEnumType.Dataflow, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("mysql", SdmxStructureEnumType.Dataflow, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("mysql", SdmxStructureEnumType.Dataflow, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("mysql", SdmxStructureEnumType.Dataflow, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("mysql", SdmxStructureEnumType.Dataflow, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("mysql", SdmxStructureEnumType.Dataflow, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("mysql", SdmxStructureEnumType.Dataflow, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("mysql", SdmxStructureEnumType.Dataflow, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("mysql", SdmxStructureEnumType.Dsd, StructureQueryDetail.Full, StructureReferenceDetailEnumType.None)]
        [TestCase("mysql", SdmxStructureEnumType.Dsd, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Parents)]
        [TestCase("mysql", SdmxStructureEnumType.Dsd, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Children)]
        [TestCase("mysql", SdmxStructureEnumType.Dsd, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Specific)]
        [TestCase("mysql", SdmxStructureEnumType.Dsd, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("mysql", SdmxStructureEnumType.Dsd, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("mysql", SdmxStructureEnumType.Dsd, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("mysql", SdmxStructureEnumType.Dsd, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("mysql", SdmxStructureEnumType.Dsd, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("mysql", SdmxStructureEnumType.Dsd, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("mysql", SdmxStructureEnumType.Dsd, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("mysql", SdmxStructureEnumType.Dsd, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("mysql", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.Full, StructureReferenceDetailEnumType.None)]
        [TestCase("mysql", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Parents)]
        [TestCase("mysql", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Children)]
        [TestCase("mysql", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Specific)]
        [TestCase("mysql", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("mysql", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("mysql", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("mysql", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("mysql", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("mysql", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("mysql", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("mysql", SdmxStructureEnumType.HierarchicalCodelist, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("mysql", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.None)]
        [TestCase("mysql", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Parents)]
        [TestCase("mysql", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Children)]
        [TestCase("mysql", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.Full, StructureReferenceDetailEnumType.Specific)]
        [TestCase("mysql", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("mysql", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("mysql", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("mysql", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.ReferencedStubs, StructureReferenceDetailEnumType.Specific)]
        [TestCase("mysql", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.None)]
        [TestCase("mysql", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Parents)]
        [TestCase("mysql", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Children)]
        [TestCase("mysql", SdmxStructureEnumType.CategoryScheme, StructureQueryDetail.AllStubs, StructureReferenceDetailEnumType.Specific)]
        public void TestGetMaintainables(string name, SdmxStructureEnumType structureEnumType, StructureQueryDetail detail, StructureReferenceDetailEnumType refDetailEnum)
        {
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings[name];
            ISdmxMutableObjectRetrievalManager fullRetrievalManager = new MappingStoreRetrievalManager(StructureQueryDetail.Full, css, null);
            ISdmxMutableObjectRetrievalManager stubRetrievalManager = new MappingStoreRetrievalManager(StructureQueryDetail.AllStubs, css, null);

            var crossReferenceRetrievalBuilder = new CrossReferenceRetrievalBuilder(css, null);
            var mutableSearchManager = new MutableStructureSearchManager(fullRetrievalManager, stubRetrievalManager, crossReferenceRetrievalBuilder);
            var refDetail = StructureReferenceDetail.GetFromEnum(refDetailEnum);
            var structureType = SdmxStructureType.GetFromEnum(structureEnumType);
            IStructureReference reference = new StructureReferenceImpl(new MaintainableRefObjectImpl(), structureType);
            switch (structureType.EnumType)
            {
                case SdmxStructureEnumType.CategoryScheme:
                case SdmxStructureEnumType.CodeList:
                case SdmxStructureEnumType.ConceptScheme:
                case SdmxStructureEnumType.Dataflow:
                case SdmxStructureEnumType.Dsd:
                case SdmxStructureEnumType.HierarchicalCodelist:
                    var list = fullRetrievalManager.GetMutableMaintainables(reference);
                    var queryMetadataMock = new Mock<IStructureQueryMetadata>();
                    queryMetadataMock.Setup(query => query.IsReturnLatest).Returns(false);
                    queryMetadataMock.Setup(query => query.SpecificStructureReference).Returns((SdmxStructureType)null);
                    queryMetadataMock.Setup(query => query.StructureReferenceDetail).Returns(refDetail);
                    queryMetadataMock.Setup(query => query.StructureQueryDetail).Returns(detail);

                    var mockQuery = new Mock<IStructureQuery>();
                    mockQuery.Setup(query => query.StructureReference).Returns(reference);
                    mockQuery.Setup(query => query.StructureQueryMetadata).Returns(() => queryMetadataMock.Object);
                    _log.DebugFormat(CultureInfo.InvariantCulture, "Structure type: {0}, Detail: {1}, Reference : {2}", structureType, detail, refDetail);
                    foreach (var maintainableMutableObject in list)
                    {
                        switch (refDetail.EnumType)
                        {
                            case StructureReferenceDetailEnumType.Null:
                                break;
                            case StructureReferenceDetailEnumType.None:
                                {
                                    var mutableObject = mutableSearchManager.GetMaintainables(mockQuery.Object);
                                    Assert.IsNotNull(mutableObject, _fromMutable.Build(maintainableMutableObject).ToString());
                                    Assert.IsNotEmpty(mutableObject.AllMaintinables, _fromMutable.Build(maintainableMutableObject).ToString());
                                    Assert.IsTrue(mutableObject.GetMaintinables(structureType).All(o => o.StructureType.EnumType == structureType.EnumType));
                                }

                                break;
                            case StructureReferenceDetailEnumType.Parents:
                                {
                                    var mutableObject = mutableSearchManager.GetMaintainables(mockQuery.Object);
                                    Assert.IsNotNull(mutableObject, _fromMutable.Build(maintainableMutableObject).ToString());
                                    Assert.IsNotEmpty(mutableObject.AllMaintinables, _fromMutable.Build(maintainableMutableObject).ToString());
                                    ValidateParents(mutableObject, structureType);
                                }

                                break;
                            case StructureReferenceDetailEnumType.ParentsSiblings:
                                break;
                            case StructureReferenceDetailEnumType.Children:
                                {
                                    var mutableObject = mutableSearchManager.GetMaintainables(mockQuery.Object);
                                    Assert.IsNotNull(mutableObject, _fromMutable.Build(maintainableMutableObject).ToString());
                                    Assert.IsNotEmpty(mutableObject.AllMaintinables, _fromMutable.Build(maintainableMutableObject).ToString());
                                    if (detail != StructureQueryDetail.AllStubs)
                                    {
                                        ValidateChildren(mutableObject, structureType);
                                    }
                                }

                                break;
                            case StructureReferenceDetailEnumType.Descendants:
                                break;
                            case StructureReferenceDetailEnumType.All:
                                break;
                            case StructureReferenceDetailEnumType.Specific:
                                {
                                    queryMetadataMock.Setup(query => query.StructureReferenceDetail).Returns(StructureReferenceDetail.GetFromEnum(StructureReferenceDetailEnumType.None));
                                    var mutableObject = mutableSearchManager.GetMaintainables(mockQuery.Object);
                                    queryMetadataMock.Setup(query => query.StructureReferenceDetail).Returns(refDetail);
                                    Assert.IsNotNull(mutableObject, _fromMutable.Build(maintainableMutableObject).ToString());
                                    Assert.IsNotEmpty(mutableObject.AllMaintinables, _fromMutable.Build(maintainableMutableObject).ToString());
                                    if (detail != StructureQueryDetail.AllStubs)
                                    {
                                        foreach (var source in (from m in mutableObject.GetMaintinables(structureType) from s in _referenceSetBuilder.Build(m) select s).Distinct())
                                        {
                                            queryMetadataMock.Setup(query => query.SpecificStructureReference).Returns(source.MaintainableStructureEnumType);
                                            var mutablesWithSpecific = mutableSearchManager.GetMaintainables(mockQuery.Object);
                                            Assert.IsNotEmpty(mutablesWithSpecific.AllMaintinables, _fromMutable.Build(maintainableMutableObject).ToString());
                                            Assert.IsTrue(mutablesWithSpecific.AllMaintinables.All(o => o.StructureType.Equals(source.MaintainableStructureEnumType) || o.StructureType.Equals(structureType)));
                                        }
                                    }
                                }

                                break;
                            default:
                                throw new ArgumentOutOfRangeException();
                        }
                    }

                    break;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Get component references.
        /// </summary>
        /// <param name="mutableObject">
        /// The mutable object.
        /// </param>
        /// <param name="structureType">
        /// The structure type.
        /// </param>
        /// <returns>
        /// The component reference
        /// </returns>
        private static IEnumerable<IStructureReference> GetComponentReferences(IMutableObjects mutableObject, BaseConstantType<SdmxStructureEnumType> structureType)
        {
            ISet<IStructureReference> structureReferences = new HashSet<IStructureReference>();
            foreach (var dsd in mutableObject.DataStructures)
            {
                structureReferences.UnionWith(_referenceSetBuilder.Build(dsd));
            }

            return (from m in structureReferences where m.MaintainableStructureEnumType.EnumType == structureType.EnumType select new StructureReferenceImpl(m.MaintainableReference, m.MaintainableStructureEnumType)).Distinct().ToArray();
        }

        /// <summary>
        /// The validate component references.
        /// </summary>
        /// <param name="mutableObject">
        /// The mutable object.
        /// </param>
        /// <param name="sdmxStructureType">
        /// The sdmx structure type.
        /// </param>
        private static void ValidateComponentReferences(IMutableObjects mutableObject, SdmxStructureType sdmxStructureType)
        {
            var expected = GetComponentReferences(mutableObject, sdmxStructureType);
            var got = (from o in mutableObject.GetMaintinables(sdmxStructureType) select _fromMutable.Build(o)).Distinct().ToArray();

            CollectionAssert.AreEquivalent(expected, got);
        }

        /// <summary>
        /// The validate parents.
        /// </summary>
        /// <param name="mutableObject">
        /// The mutable object.
        /// </param>
        /// <param name="structureType">
        /// The structure type.
        /// </param>
        private static void ValidateParents(IMutableObjects mutableObject, BaseConstantType<SdmxStructureEnumType> structureType)
        {
            switch (structureType.EnumType)
            {
                case SdmxStructureEnumType.Categorisation:
                    break;
                case SdmxStructureEnumType.CategoryScheme:
                    {
                        var referencedByParent =
                            (from m in mutableObject.Categorisations select new StructureReferenceImpl(m.CategoryReference.MaintainableReference, m.CategoryReference.MaintainableStructureEnumType))
                                .Distinct().ToArray();
                        var got = from o in mutableObject.CategorySchemes select _fromMutable.Build(o);
                        if (referencedByParent.Length > 0)
                        {
                            CollectionAssert.IsSubsetOf(referencedByParent, got);
                        }
                    }

                    break;
                case SdmxStructureEnumType.CodeList:
                    {
                        var referencedByParent = GetComponentReferences(mutableObject, structureType);
                        var got = (from o in mutableObject.Codelists select _fromMutable.Build(o)).Distinct().ToArray();

                        CollectionAssert.IsSubsetOf(referencedByParent, got);

                        var hclReferences =
                            (from m in mutableObject.HierarchicalCodelists from codelistRefMutableObject in m.CodelistRef select codelistRefMutableObject.CodelistReference).Distinct().ToArray();

                        CollectionAssert.IsSubsetOf(hclReferences, got);
                    }

                    break;
                case SdmxStructureEnumType.ConceptScheme:
                    {
                        var referencedByParent = GetComponentReferences(mutableObject, structureType);
                        var got = from o in mutableObject.ConceptSchemes select _fromMutable.Build(o);

                        CollectionAssert.IsSubsetOf(referencedByParent, got);
                    }

                    break;
                case SdmxStructureEnumType.Dataflow:
                    {
                        var referencedByParent = (from m in mutableObject.Categorisations select m.StructureReference).Distinct().ToArray();
                        var got = (from o in mutableObject.Dataflows select _fromMutable.Build(o)).Distinct().ToArray();

                        if (referencedByParent.Length > 0)
                        {
                            CollectionAssert.IsSubsetOf(referencedByParent, got);
                        }
                    }

                    break;
                case SdmxStructureEnumType.Dsd:
                    {
                        var referencedByParent = (from m in mutableObject.Dataflows select m.DataStructureRef).Distinct();
                        var got = from o in mutableObject.DataStructures select _fromMutable.Build(o);

                        CollectionAssert.IsSubsetOf(referencedByParent, got);
                    }

                    break;
                case SdmxStructureEnumType.HierarchicalCodelist:
                    break;
            }
        }

        /// <summary>
        /// The validate children.
        /// </summary>
        /// <param name="mutableObject">
        /// The mutable object.
        /// </param>
        /// <param name="structureType">
        /// The structure type.
        /// </param>
        private static void ValidateChildren(IMutableObjects mutableObject, BaseConstantType<SdmxStructureEnumType> structureType)
        {
            switch (structureType.EnumType)
            {
                case SdmxStructureEnumType.Categorisation:
                    {
                        var categorySchemeRefs =
                            (from m in mutableObject.Categorisations select new StructureReferenceImpl(m.CategoryReference.MaintainableReference, m.CategoryReference.MaintainableStructureEnumType))
                                .Distinct().ToArray();
                        var got = from o in mutableObject.CategorySchemes select _fromMutable.Build(o);

                        CollectionAssert.AreEquivalent(categorySchemeRefs, got);
                    }

                    {
                        var dataflows = (from m in mutableObject.Categorisations select m.StructureReference).Distinct();
                        var got = from o in mutableObject.Dataflows select _fromMutable.Build(o);

                        CollectionAssert.AreEquivalent(dataflows, got);
                    }

                    break;
                case SdmxStructureEnumType.CategoryScheme:

                    break;
                case SdmxStructureEnumType.CodeList:

                    break;
                case SdmxStructureEnumType.ConceptScheme:

                    break;
                case SdmxStructureEnumType.Dataflow:
                    {
                        var dataflows = (from m in mutableObject.Dataflows select m.DataStructureRef).Distinct();
                        var got = from o in mutableObject.DataStructures select _fromMutable.Build(o);

                        CollectionAssert.AreEquivalent(dataflows, got);
                    }

                    break;
                case SdmxStructureEnumType.Dsd:
                    {
                        var sdmxStructureType = SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ConceptScheme);
                        ValidateComponentReferences(mutableObject, sdmxStructureType);
                    }

                    {
                        var sdmxStructureType = SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CodeList);
                        ValidateComponentReferences(mutableObject, sdmxStructureType);
                    }

                    break;
                case SdmxStructureEnumType.HierarchicalCodelist:
                    {
                        var got = (from o in mutableObject.Codelists select _fromMutable.Build(o)).Distinct().ToArray();

                        var hclReferences =
                            (from m in mutableObject.HierarchicalCodelists from codelistRefMutableObject in m.CodelistRef select codelistRefMutableObject.CodelistReference).Distinct().ToArray();

                        CollectionAssert.IsSubsetOf(hclReferences, got);
                    }

                    break;
            }
        }

        #endregion
    }
}