// -----------------------------------------------------------------------
// <copyright file="TestICrossReferenceMutableRetrievalManager.cs" company="Eurostat">
//   Date Created : 2013-03-05
//   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
// 
//   Licensed under the European Union Public License (EUPL) version 1.1. 
//   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// -----------------------------------------------------------------------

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
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    /// <summary>
    /// Test unit for <see cref="ICrossReferenceMutableRetrievalManager"/>
    /// </summary>
    [TestFixture]
    public class TestICrossReferenceMutableRetrievalManager
    {
        /// <summary>
        /// Test unit for <see cref="ICrossReferenceMutableRetrievalManager.GetCrossReferencedStructures(Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.IStructureReference,Org.Sdmxsource.Sdmx.Api.Constants.SdmxStructureType[])"/> 
        /// </summary>
        /// <param name="name">
        /// The name.
        /// </param>
        [TestCase("sqlserver")]
        [TestCase("odp")]
        [TestCase("msoracle")]
        [TestCase("mysql")]
        public void TestGetCrossReferencedStructures(string name)
        {
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings [name];
            ISdmxMutableObjectRetrievalManager oapi = new MappingStoreRetrievalManager(StructureQueryDetail.Full, css, null);
            ISdmxMutableObjectRetrievalManager api = new CachedRetrievalManager(null, oapi);
            ICrossReferenceMutableRetrievalManager crossReferenceMutableRetrieval = new CrossReferenceRetrievalManager(api, css, null, StructureQueryDetail.Full);
            ValidateGetMutableMaintableResolve(api, crossReferenceMutableRetrieval); 
        }

        /// <summary>
        /// Test unit for <see cref="ICrossReferenceMutableRetrievalManager.GetCrossReferencingStructures(Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.IStructureReference,Org.Sdmxsource.Sdmx.Api.Constants.SdmxStructureType[])"/> 
        /// </summary>
        /// <param name="name">
        /// The name.
        /// </param>
        [TestCase("sqlserver")]
        [TestCase("odp")]
        [TestCase("msoracle")]
        [TestCase("mysql")]
        public void TestCrossReferencingStructures(string name)
        {
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings [name];
            ISdmxMutableObjectRetrievalManager oapi = new MappingStoreRetrievalManager(StructureQueryDetail.Full, css, null);
            ISdmxMutableObjectRetrievalManager api = new CachedRetrievalManager(null, oapi);
            ICrossReferenceMutableRetrievalManager crossReferenceMutableRetrieval = new CrossReferenceRetrievalManager(api, css, null, StructureQueryDetail.Full);
            ValidateReferencing(api, crossReferenceMutableRetrieval); 
        }

        private void ValidateReferencing(ISdmxMutableObjectRetrievalManager api, ICrossReferenceMutableRetrievalManager crossReference)
        {
            foreach (SdmxStructureType structureType in SdmxStructureType.Values)
            {
                if (structureType.IsMaintainable)
                {
                    IStructureReference query = new StructureReferenceImpl(new MaintainableRefObjectImpl(), structureType);
                    switch (structureType.EnumType)
                    {
                        case SdmxStructureEnumType.Categorisation:
                        case SdmxStructureEnumType.HierarchicalCodelist:
                            {
                                ISet<IMaintainableMutableObject> startList = api.GetMutableMaintainables(query);
                                Assert.IsNotEmpty(startList);
                                foreach (var mutableObject in startList)
                                {
                                    var list = crossReference.GetCrossReferencingStructures(mutableObject);
                                    Assert.IsEmpty(list);
                                }
                            }

                            break;
                        case SdmxStructureEnumType.CategoryScheme:
                        case SdmxStructureEnumType.Dataflow:

                            {
                                ISet<IMaintainableMutableObject> startList = api.GetMutableMaintainables(query);
                                Assert.IsNotEmpty(startList);
                                foreach (var mutableObject in startList)
                                {
                                    var list = crossReference.GetCrossReferencingStructures(mutableObject);

                                // categorisations
                                    CollectionAssert.AllItemsAreInstancesOfType(list, typeof(ICategorisationMutableObject));
                                }

                            }

                            break;
                        case SdmxStructureEnumType.CodeList:
                            {
                                ISet<IMaintainableMutableObject> startList = api.GetMutableMaintainables(query);
                                Assert.IsNotEmpty(startList);
                                foreach (var mutableObject in startList)
                                {
                                    var list = crossReference.GetCrossReferencingStructures(mutableObject);

                                    // DSD or HCL
                                    Assert.False(list.Any(o => o.StructureType.EnumType != SdmxStructureEnumType.Dsd && o.StructureType.EnumType != SdmxStructureEnumType.HierarchicalCodelist));
                                }
                                
                            }
                            break;
                        case SdmxStructureEnumType.ConceptScheme:
                            {
                                ISet<IMaintainableMutableObject> startList = api.GetMutableMaintainables(query);
                                Assert.IsNotEmpty(startList);
                                foreach (var mutableObject in startList)
                                {
                                    var list = crossReference.GetCrossReferencingStructures(mutableObject);

                                    // DSD
                                    CollectionAssert.AllItemsAreInstancesOfType(list, typeof(IDataStructureMutableObject));
                                }
                            }

                            break;
                       
                        case SdmxStructureEnumType.Dsd:
                            {
                                ISet<IMaintainableMutableObject> startList = api.GetMutableMaintainables(query);
                                Assert.IsNotEmpty(startList);
                                foreach (var mutableObject in startList)
                                {
                                    var list = crossReference.GetCrossReferencingStructures(mutableObject);

                                    // DSD
                                    CollectionAssert.AllItemsAreInstancesOfType(list, typeof(IDataflowMutableObject));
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
        /// Validate the <see cref="ISdmxMutableObjectRetrievalManager.GetMutableMaintainableWithReferences"/>
        /// </summary>
        /// <param name="api">
        /// The <see cref="ISdmxMutableObjectRetrievalManager"/> to test
        /// </param>
        /// <param name="crossReference">
        /// The cross Reference.
        /// </param>
        protected static void ValidateGetMutableMaintableResolve(ISdmxMutableObjectRetrievalManager api, ICrossReferenceMutableRetrievalManager crossReference)
        {
            foreach (SdmxStructureType structureType in SdmxStructureType.Values)
            {
                if (structureType.IsMaintainable)
                {
                    IStructureReference query = new StructureReferenceImpl(new MaintainableRefObjectImpl(), structureType);
                    switch (structureType.EnumType)
                    {
                        case SdmxStructureEnumType.Categorisation:
                            {
                                ISet<IMaintainableMutableObject> startList = api.GetMutableMaintainables(query);
                                Assert.IsNotEmpty(startList);
                                foreach (var mutableObject in startList)
                                {
                                    var list = crossReference.GetCrossReferencedStructures(mutableObject);

                                    var categorisation = mutableObject as ICategorisationMutableObject;
                                    Assert.NotNull(categorisation);

                                    // DF
                                    StructureReferenceImpl[] dataflow =
                                        (from m in list where m.StructureType.EnumType == SdmxStructureEnumType.Dataflow select new StructureReferenceImpl(m.AgencyId, m.Id, m.Version, m.StructureType))
                                            .ToArray();
                                    Assert.AreEqual(1, dataflow.Length);
                                    CollectionAssert.Contains(dataflow, categorisation.StructureReference);

                                    // Category Scheme
                                    MaintainableRefObjectImpl[] categoryScheme =
                                        (from m in list where m.StructureType.EnumType == SdmxStructureEnumType.Dataflow select new MaintainableRefObjectImpl(m.AgencyId, m.Id, m.Version)).ToArray();
                                    Assert.AreEqual(1, categoryScheme.Length);
                                    CollectionAssert.Contains(categoryScheme, categorisation.StructureReference.MaintainableReference);
                                }
                            }

                            break;
                        case SdmxStructureEnumType.CategoryScheme:
                        case SdmxStructureEnumType.CodeList:
                        case SdmxStructureEnumType.ConceptScheme:
                            {
                               ISet<IMaintainableMutableObject> startList = api.GetMutableMaintainables(query);
                                Assert.IsNotEmpty(startList);
                                foreach (var mutableObject in startList)
                                {
                                    var list = crossReference.GetCrossReferencedStructures(mutableObject);
                                    Assert.IsEmpty(list);
                                }

                            }

                            break;
                        case SdmxStructureEnumType.Dataflow:
                            {
                                ISet<IMaintainableMutableObject> startList = api.GetMutableMaintainables(query);
                                Assert.IsNotEmpty(startList);
                                foreach (var mutableObject in startList)
                                {
                                    var list = crossReference.GetCrossReferencedStructures(mutableObject);
                                    Assert.IsNotEmpty(list);
                                    var dataflow = mutableObject as IDataflowMutableObject;
                                    Assert.NotNull(dataflow);

                                    // DSD
                                    var dsds = (from m in list where m.StructureType.EnumType == SdmxStructureEnumType.Dsd select m).Distinct().ToArray();
                                    Assert.AreEqual(1, dsds.Length);
                                    IMaintainableMutableObject dsd = dsds [0];
                                    Assert.AreEqual(SdmxStructureEnumType.Dsd, dsd.StructureType.EnumType);
                                    Assert.IsTrue(dataflow.DataStructureRef.MaintainableReference.Equals(new MaintainableRefObjectImpl(dsd.AgencyId, dsd.Id, dsd.Version)));
                                }
                            }
                            break;
                        case SdmxStructureEnumType.Dsd:
                            {
                                ISet<IMaintainableMutableObject> startList = api.GetMutableMaintainables(query);
                                Assert.IsNotEmpty(startList);
                                foreach (var mutableObject in startList)
                                {
                                    var list = crossReference.GetCrossReferencedStructures(mutableObject);

                                    var dsd = mutableObject as IDataStructureMutableObject;
                                    Assert.NotNull(dsd);
                                    var components = new List<IComponentMutableObject>(dsd.Dimensions);
                                    if (dsd.AttributeList != null)
                                    {
                                        components.AddRange(dsd.AttributeList.Attributes);
                                    }

                                    components.Add(dsd.PrimaryMeasure);

                                    // CL
                                    var codelistsUsed = from componentMutableObject in components
                                                        where
                                                            componentMutableObject.Representation != null && componentMutableObject.Representation.Representation != null
                                                            && componentMutableObject.Representation.Representation.MaintainableStructureEnumType.EnumType == SdmxStructureEnumType.CodeList
                                                        select componentMutableObject.Representation.Representation;
                                    IEnumerable<StructureReferenceImpl> gotCodelists = from m in list
                                                                                       where m.StructureType.EnumType == SdmxStructureEnumType.CodeList
                                                                                       select
                                                                                           new StructureReferenceImpl(
                                                                                           m.AgencyId, m.Id, m.Version, m.StructureType);
                                    var codelistUsedSet = new HashSet<IStructureReference>(codelistsUsed);
                                    var cross = dsd as ICrossSectionalDataStructureMutableObject;
                                    if (cross != null)
                                    {
                                        codelistUsedSet.UnionWith(cross.MeasureDimensionCodelistMapping.Values);
                                    }

                                    CollectionAssert.AreEquivalent(codelistUsedSet, gotCodelists.Distinct());

                                    // Concept Scheme
                                    IEnumerable<IMaintainableRefObject> conceptsUsed = from c in components select c.ConceptRef.MaintainableReference;
                                    IEnumerable<MaintainableRefObjectImpl> gotConceptSchemes = from m in list
                                                                                               where m.StructureType.EnumType == SdmxStructureEnumType.ConceptScheme
                                                                                               select new MaintainableRefObjectImpl(m.AgencyId, m.Id, m.Version);

                                    CollectionAssert.AreEquivalent(conceptsUsed.Distinct(), gotConceptSchemes.Distinct());
                                }
                            }

                            break;
                        case SdmxStructureEnumType.HierarchicalCodelist:
                            {
                                ISet<IMaintainableMutableObject> startList = api.GetMutableMaintainables(query);
                                Assert.IsNotEmpty(startList);
                                foreach (var mutableObject in startList)
                                {

                                    var list = crossReference.GetCrossReferencedStructures(mutableObject);
                                    var hcl = mutableObject as IHierarchicalCodelistMutableObject;
                                    Assert.NotNull(hcl);

                                    // CL
                                    IEnumerable<IStructureReference> codelistsUsed = (from cl in hcl.CodelistRef select cl.CodelistReference).Distinct();

                                    IEnumerable<StructureReferenceImpl> gotCodelists = (from m in list
                                                                                        where m.StructureType.EnumType == SdmxStructureEnumType.CodeList
                                                                                        select
                                                                                            new StructureReferenceImpl(
                                                                                            m.AgencyId, m.Id, m.Version, m.StructureType)).Distinct();

                                    CollectionAssert.AreEquivalent(codelistsUsed, gotCodelists);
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
    }
}