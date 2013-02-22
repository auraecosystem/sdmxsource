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
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Linq;

    using Estat.Sri.MappingStoreRetrieval.Manager;

    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Mutable;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    /// <summary>
    ///     Test unit for <see cref="MappingStoreRetrievalManager" />
    /// </summary>
    [TestFixture]
    public class TestMappingStoreRetrievalManager
    {
        /// <summary>
        /// The dummy url.
        /// </summary>
        private const string DummyUrl = "http://dummy/url";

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
            foreach (SdmxStructureType structureType in SdmxStructureType.Values)
            {
                if (structureType.IsMaintainable)
                {
                    IStructureReference query = new StructureReferenceImpl(new MaintainableRefObjectImpl(), structureType);
                    switch (structureType.EnumType)
                    {
                        case SdmxStructureEnumType.Categorisation:
                            {
                                query = new StructureReferenceImpl(null, null, null, SdmxStructureEnumType.Dataflow);
                                ISet<IMaintainableMutableObject> list = api.GetMutableMaintainables(query);
                                Assert.IsNotEmpty(list);
                                IMaintainableMutableObject first = list.First(o => !o.AgencyId.Equals("MA"));
                                query = new StructureReferenceImpl(first.AgencyId, first.Id, null, structureType);
                                IMaintainableMutableObject maintainables = api.GetMutableMaintainable(query);
                                Assert.IsNotNull(maintainables, structureType.ToString());
                                Assert.IsTrue(maintainables.StructureType.EnumType == structureType.EnumType, structureType.ToString());
                                IMaintainableObject immutableObjects = maintainables.ImmutableInstance;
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
                                ISet<IMaintainableMutableObject> list = api.GetMutableMaintainables(query);
                                Assert.IsNotEmpty(list, structureType.ToString());
                                IMaintainableMutableObject first = list.First(o => !o.AgencyId.Equals("MA"));
                                query = new StructureReferenceImpl(first.AgencyId, first.Id, null, structureType);
                                IMaintainableMutableObject maintainables = api.GetMutableMaintainable(query);
                                Assert.IsNotNull(maintainables, structureType.ToString());
                                Assert.IsTrue(maintainables.StructureType.EnumType == structureType.EnumType, structureType.ToString());
                                IMaintainableObject immutableInstance = maintainables.ImmutableInstance;
                                Assert.IsNotNull(immutableInstance, structureType.ToString());
                                var immutableObjects = new SdmxObjectsImpl();
                                immutableObjects.AddIdentifiable(immutableInstance);
                                foreach (ICategorySchemeObject cs in immutableObjects.CategorySchemes)
                                {
                                    Assert.IsNotEmpty(cs.Items, structureType.ToString());
                                }

                                foreach (ICodelistObject cs in immutableObjects.Codelists)
                                {
                                    Assert.IsNotEmpty(cs.Items, structureType.ToString());
                                }

                                foreach (IConceptSchemeObject cs in immutableObjects.ConceptSchemes)
                                {
                                    Assert.IsNotEmpty(cs.Items, structureType.ToString());
                                }

                                foreach (IDataflowObject cs in immutableObjects.Dataflows)
                                {
                                    Assert.IsNotNull(cs.DataStructureRef, structureType.ToString());
                                }

                                foreach (IDataStructureObject cs in immutableObjects.DataStructures)
                                {
                                    Assert.IsNotEmpty(cs.DimensionList.Dimensions, structureType.ToString());
                                }

                                foreach (IHierarchicalCodelistObject cs in immutableObjects.HierarchicalCodelists)
                                {
                                    Assert.IsNotEmpty(cs.Hierarchies, structureType.ToString());
                                    Assert.IsNotEmpty(cs.CodelistRef, structureType.ToString());
                                }
                            }

                            break;
                        case SdmxStructureEnumType.ProvisionAgreement:
                        case SdmxStructureEnumType.Registration:
                        case SdmxStructureEnumType.Subscription:
                        case SdmxStructureEnumType.ContentConstraint:
                        case SdmxStructureEnumType.AttachmentConstraint:
                            Assert.Throws(typeof(UnsupportedException), () => api.GetMutableMaintainable(query), structureType.ToString());
                            break;
                        default:
                            Assert.Throws(typeof(NotImplementedException), () => api.GetMutableMaintainable(query), structureType.ToString());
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
        public void TestGetMutableMaintainableStub(string name)
        {
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings[name];
            ISdmxMutableObjectRetrievalManager api = new MappingStoreRetrievalManager(StructureQueryDetail.AllStubs, css, null);
            foreach (SdmxStructureType structureType in SdmxStructureType.Values)
            {
                if (structureType.IsMaintainable)
                {
                    IStructureReference query = new StructureReferenceImpl(new MaintainableRefObjectImpl(), structureType);
                    switch (structureType.EnumType)
                    {
                        case SdmxStructureEnumType.Categorisation:

                            ////    {
                            ////        query = new StructureReferenceImpl(null, null, null, SdmxStructureEnumType.Dataflow);
                            ////        var list = api.GetMutableMaintainables(query);
                            ////        Assert.IsNotEmpty(list);
                            ////        var first = list.First(o => !o.AgencyId.Equals("MA"));
                            ////        query = new StructureReferenceImpl(first.AgencyId, first.Id, null, structureType);
                            ////        var maintainables = api.GetMutableMaintainable(query);
                            ////        Assert.IsNotNull(maintainables, structureType.ToString());
                            ////        Assert.IsTrue(maintainables.StructureType.EnumType == structureType.EnumType, structureType.ToString());
                            ////        var immutableObjects = maintainables.ImmutableInstance;
                            ////        Assert.IsNotNull(immutableObjects, structureType.ToString());
                            ////    }
                            break;
                        case SdmxStructureEnumType.CategoryScheme:
                        case SdmxStructureEnumType.CodeList:
                        case SdmxStructureEnumType.ConceptScheme:
                        case SdmxStructureEnumType.Dataflow:
                        case SdmxStructureEnumType.Dsd:
                        case SdmxStructureEnumType.HierarchicalCodelist:
                            {
                                ISet<IMaintainableMutableObject> list = api.GetMutableMaintainables(query);
                                Assert.IsNotEmpty(list, structureType.ToString());
                                IMaintainableMutableObject first = list.First(o => !o.AgencyId.Equals("MA"));
                                query = new StructureReferenceImpl(first.AgencyId, first.Id, null, structureType);
                                IMaintainableMutableObject maintainables = api.GetMutableMaintainable(query);
                                maintainables.StructureURL = new Uri(DummyUrl);
                                Assert.IsNotNull(maintainables, structureType.ToString());
                                Assert.IsTrue(maintainables.StructureType.EnumType == structureType.EnumType, structureType.ToString());
                                IMaintainableObject immutableInstance = maintainables.ImmutableInstance;
                                Assert.IsNotNull(immutableInstance, structureType.ToString());
                                var immutableObjects = new SdmxObjectsImpl();
                                immutableObjects.AddIdentifiable(immutableInstance);
                                foreach (ICategorySchemeObject cs in immutableObjects.CategorySchemes)
                                {
                                    Assert.IsEmpty(cs.Items);
                                }

                                foreach (ICodelistObject cs in immutableObjects.Codelists)
                                {
                                    Assert.IsEmpty(cs.Items);
                                }

                                foreach (IConceptSchemeObject cs in immutableObjects.ConceptSchemes)
                                {
                                    Assert.IsEmpty(cs.Items);
                                }

                                foreach (IDataflowObject cs in immutableObjects.Dataflows)
                                {
                                    Assert.IsNull(cs.DataStructureRef);
                                }

                                foreach (IDataStructureObject cs in immutableObjects.DataStructures)
                                {
                                    Assert.IsNull(cs.DimensionList);
                                    Assert.IsNull(cs.AttribtueList);
                                    Assert.IsNull(cs.MeasureList);
                                }

                                foreach (IHierarchicalCodelistObject cs in immutableObjects.HierarchicalCodelists)
                                {
                                    Assert.IsEmpty(cs.Hierarchies);
                                    Assert.IsEmpty(cs.CodelistRef);
                                }
                            }

                            break;
                        case SdmxStructureEnumType.ProvisionAgreement:
                        case SdmxStructureEnumType.Registration:
                        case SdmxStructureEnumType.Subscription:
                        case SdmxStructureEnumType.ContentConstraint:
                        case SdmxStructureEnumType.AttachmentConstraint:
                            Assert.Throws(typeof(UnsupportedException), () => api.GetMutableMaintainable(query), structureType.ToString());
                            break;
                        default:
                            Assert.Throws(typeof(NotImplementedException), () => api.GetMutableMaintainable(query), structureType.ToString());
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
        [Ignore("For profiling only. Warning they might take a lot of time to complete.")]
        public void TestGetMutableMaintainablesBurn(string name)
        {
             ConnectionStringSettings css = ConfigurationManager.ConnectionStrings[name];
            ISdmxMutableObjectRetrievalManager api = new MappingStoreRetrievalManager(StructureQueryDetail.Full, css, null);
         
            foreach (SdmxStructureType structureType in SdmxStructureType.Values)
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
                            for (int i = 0; i < 100; i++)
                            {
                                ISet<IMaintainableMutableObject> maintainables = api.GetMutableMaintainables(query);
                                Assert.IsNotEmpty(maintainables, structureType.ToString());
                            }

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
        public void TestGetMutableMaintainables(string name)
        {
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings[name];
            ISdmxMutableObjectRetrievalManager api = new MappingStoreRetrievalManager(StructureQueryDetail.Full, css, null);
            foreach (SdmxStructureType structureType in SdmxStructureType.Values)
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
                                ISet<IMaintainableMutableObject> maintainables = api.GetMutableMaintainables(query);
                                Assert.IsNotEmpty(maintainables, structureType.ToString());
                                Assert.IsTrue(maintainables.All(o => o.StructureType.EnumType == structureType.EnumType), structureType.ToString());
                                IMutableObjects objects = new MutableObjectsImpl(maintainables.Where(o => !string.Equals("MA", o.AgencyId)));
                                ISdmxObjects immutableObjects = objects.ImmutableObjects;
                                Assert.IsNotNull(immutableObjects, structureType.ToString());
                                foreach (ICategorySchemeObject cs in immutableObjects.CategorySchemes)
                                {
                                    Assert.IsNotEmpty(cs.Items, structureType.ToString());
                                }

                                foreach (ICodelistObject cs in immutableObjects.Codelists)
                                {
                                    Assert.IsNotEmpty(cs.Items, structureType.ToString());
                                }

                                foreach (IConceptSchemeObject cs in immutableObjects.ConceptSchemes)
                                {
                                    Assert.IsNotEmpty(cs.Items, structureType.ToString());
                                }

                                foreach (IDataflowObject cs in immutableObjects.Dataflows)
                                {
                                    Assert.IsNotNull(cs.DataStructureRef, structureType.ToString());
                                }

                                foreach (IDataStructureObject cs in immutableObjects.DataStructures)
                                {
                                    Assert.IsNotEmpty(cs.DimensionList.Dimensions, structureType.ToString());
                                }

                                foreach (IHierarchicalCodelistObject cs in immutableObjects.HierarchicalCodelists)
                                {
                                    Assert.IsNotEmpty(cs.Hierarchies, structureType.ToString());
                                    Assert.IsNotEmpty(cs.CodelistRef, structureType.ToString());
                                }
                            }

                            break;
                        case SdmxStructureEnumType.ProvisionAgreement:
                        case SdmxStructureEnumType.Registration:
                        case SdmxStructureEnumType.Subscription:
                        case SdmxStructureEnumType.ContentConstraint:
                        case SdmxStructureEnumType.AttachmentConstraint:
                            Assert.Throws(typeof(UnsupportedException), () => api.GetMutableMaintainables(query), structureType.ToString());
                            break;
                        default:
                            Assert.Throws(typeof(NotImplementedException), () => api.GetMutableMaintainables(query), structureType.ToString());
                            break;
                    }
                }
            }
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
            foreach (SdmxStructureType structureType in SdmxStructureType.Values)
            {
                if (structureType.IsMaintainable)
                {
                    IStructureReference query = new StructureReferenceImpl(new MaintainableRefObjectImpl(), structureType);
                    switch (structureType.EnumType)
                    {
                        case SdmxStructureEnumType.Categorisation:
                            break;
                        case SdmxStructureEnumType.CategoryScheme:
                        case SdmxStructureEnumType.CodeList:
                        case SdmxStructureEnumType.ConceptScheme:
                        case SdmxStructureEnumType.Dataflow:
                        case SdmxStructureEnumType.Dsd:
                        case SdmxStructureEnumType.HierarchicalCodelist:
                            {
                                ISet<IMaintainableMutableObject> maintainables = api.GetMutableMaintainables(query);
                                Assert.IsNotEmpty(maintainables, structureType.ToString());
                                Assert.IsTrue(maintainables.All(o => o.StructureType.EnumType == structureType.EnumType), structureType.ToString());
                                IMutableObjects objects = new MutableObjectsImpl();
                                foreach (var source in maintainables.Where(o => !string.Equals("MA", o.AgencyId)))
                                {
                                   source.StructureURL = new Uri(DummyUrl);
                                   objects.AddIdentifiable(source);
                                }

                                ISdmxObjects immutableObjects = objects.ImmutableObjects;
                                Assert.IsNotNull(immutableObjects, structureType.ToString());
                                foreach (ICategorySchemeObject cs in immutableObjects.CategorySchemes)
                                {
                                    Assert.IsEmpty(cs.Items);
                                }

                                foreach (ICodelistObject cs in immutableObjects.Codelists)
                                {
                                    Assert.IsEmpty(cs.Items);
                                }

                                foreach (IConceptSchemeObject cs in immutableObjects.ConceptSchemes)
                                {
                                    Assert.IsEmpty(cs.Items);
                                }

                                foreach (IDataflowObject cs in immutableObjects.Dataflows)
                                {
                                    Assert.IsNull(cs.DataStructureRef);
                                }

                                foreach (IDataStructureObject cs in immutableObjects.DataStructures)
                                {
                                    Assert.IsNull(cs.DimensionList);
                                    Assert.IsNull(cs.AttribtueList);
                                    Assert.IsNull(cs.MeasureList);
                                }

                                foreach (IHierarchicalCodelistObject cs in immutableObjects.HierarchicalCodelists)
                                {
                                    Assert.IsEmpty(cs.Hierarchies);
                                    Assert.IsEmpty(cs.CodelistRef);
                                }
                            }

                            break;
                        case SdmxStructureEnumType.ProvisionAgreement:
                        case SdmxStructureEnumType.Registration:
                        case SdmxStructureEnumType.Subscription:
                        case SdmxStructureEnumType.ContentConstraint:
                        case SdmxStructureEnumType.AttachmentConstraint:
                            Assert.Throws(typeof(UnsupportedException), () => api.GetMutableMaintainables(query), structureType.ToString());
                            break;
                        default:
                            Assert.Throws(typeof(NotImplementedException), () => api.GetMutableMaintainables(query), structureType.ToString());
                            break;
                    }
                }
            }
        }

        #endregion
    }
}