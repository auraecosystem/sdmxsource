// -----------------------------------------------------------------------
// <copyright file="TestMappingStoreRetrievalManager.cs" company="Eurostat">
//   Date Created : 2013-02-18
//   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
// 
//   Licensed under the European Union Public License (EUPL) version 1.1. 
//   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// -----------------------------------------------------------------------

namespace MappingStoreRetrieval.Tests
{
    using System;
    using System.Configuration;
    using System.Linq;

    using Estat.Sri.MappingStoreRetrieval.Manager;

    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Mutable;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    /// <summary>
    /// Test unit for <see cref="MappingStoreRetrievalManager"/>
    /// </summary>
    [TestFixture]
    public class TestMappingStoreRetrievalManager
    {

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
            var css = ConfigurationManager.ConnectionStrings[name];
            ISdmxMutableObjectRetrievalManager api = new MappingStoreRetrievalManager(StructureQueryDetail.Full, css, null);
            foreach (var structureType in SdmxStructureType.Values)
            {
                if (structureType.IsMaintainable)
                {
                    IStructureReference query = new StructureReferenceImpl(new MaintainableRefObjectImpl(), structureType);
                    switch (structureType.EnumType)
                    {
                            case SdmxStructureEnumType.Categorisation:
                            case SdmxStructureEnumType.CategoryScheme:
                            case SdmxStructureEnumType.CodeList:
                            case SdmxStructureEnumType.ConceptScheme:
                            case SdmxStructureEnumType.Dataflow:
                            case SdmxStructureEnumType.Dsd:
                            case SdmxStructureEnumType.HierarchicalCodelist:
                            {
                                var maintainables = api.GetMutableMaintainables(query);
                                Assert.IsNotEmpty(maintainables, structureType.ToString());
                                Assert.IsTrue(maintainables.All(o => o.StructureType.EnumType == structureType.EnumType),structureType.ToString());
                                IMutableObjects objects = new MutableObjectsImpl(maintainables.Where(o => !string.Equals("MA", o.AgencyId)));
                                var immutableObjects = objects.ImmutableObjects;
                                Assert.IsNotNull(immutableObjects, structureType.ToString());
                            }

                            break;
                            case SdmxStructureEnumType.ProvisionAgreement:
                            case SdmxStructureEnumType.Registration:
                            case SdmxStructureEnumType.Subscription:
                            case SdmxStructureEnumType.ContentConstraint:
                            case SdmxStructureEnumType.AttachmentConstraint:
                            Assert.Throws(typeof(Org.Sdmxsource.Sdmx.Api.Exception.UnsupportedException), () => api.GetMutableMaintainables(query), structureType.ToString());
                            break;
                        default:
                            Assert.Throws(typeof(NotImplementedException), () => api.GetMutableMaintainables(query), structureType.ToString());
                            break;
                    }
                }
            }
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
        public void TestGetMutableMaintainable(string name)
        {
            var css = ConfigurationManager.ConnectionStrings [name];
            ISdmxMutableObjectRetrievalManager api = new MappingStoreRetrievalManager(StructureQueryDetail.Full, css, null);
            foreach (var structureType in SdmxStructureType.Values)
            {
                if (structureType.IsMaintainable)
                {
                    IStructureReference query = new StructureReferenceImpl(new MaintainableRefObjectImpl(), structureType);
                    switch (structureType.EnumType)
                    {
                        case SdmxStructureEnumType.Categorisation:
                            {
                                query = new StructureReferenceImpl(null, null, null, SdmxStructureEnumType.Dataflow);
                                var list = api.GetMutableMaintainables(query);
                                Assert.IsNotEmpty(list);
                                var first = list.First(o => !o.AgencyId.Equals("MA"));
                                query = new StructureReferenceImpl(first.AgencyId, first.Id, null, structureType);
                                var maintainables = api.GetMutableMaintainable(query);
                                Assert.IsNotNull(maintainables, structureType.ToString());
                                Assert.IsTrue(maintainables.StructureType.EnumType == structureType.EnumType, structureType.ToString());
                                var immutableObjects = maintainables.ImmutableInstance;
                                Assert.IsNotNull(immutableObjects, structureType.ToString());
                            }
                            break;
                        case SdmxStructureEnumType.CategoryScheme:
                        case SdmxStructureEnumType.CodeList:
                        case SdmxStructureEnumType.ConceptScheme:
                        case SdmxStructureEnumType.Dataflow:
                        case SdmxStructureEnumType.Dsd:
                        case SdmxStructureEnumType.HierarchicalCodelist:
                            {
                                var list = api.GetMutableMaintainables(query);
                                Assert.IsNotEmpty(list);
                                var first = list.First(o => !o.AgencyId.Equals("MA"));
                                query = new StructureReferenceImpl(first.AgencyId, first.Id, null, structureType);
                                var maintainables = api.GetMutableMaintainable(query);
                                Assert.IsNotNull(maintainables, structureType.ToString());
                                Assert.IsTrue(maintainables.StructureType.EnumType == structureType.EnumType, structureType.ToString());
                                var immutableObjects = maintainables.ImmutableInstance;
                                Assert.IsNotNull(immutableObjects, structureType.ToString());
                            }

                            break;
                        case SdmxStructureEnumType.ProvisionAgreement:
                        case SdmxStructureEnumType.Registration:
                        case SdmxStructureEnumType.Subscription:
                        case SdmxStructureEnumType.ContentConstraint:
                        case SdmxStructureEnumType.AttachmentConstraint:
                            Assert.Throws(typeof(Org.Sdmxsource.Sdmx.Api.Exception.UnsupportedException), () => api.GetMutableMaintainable(query), structureType.ToString());
                            break;
                        default:
                            Assert.Throws(typeof(NotImplementedException), () => api.GetMutableMaintainable(query), structureType.ToString());
                            break;
                    }
                }
            }
        }
    }
}