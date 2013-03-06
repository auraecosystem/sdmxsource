// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TestRetrievalManagerBase.cs" company="Eurostat">
//   Date Created : 2013-03-06
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The test retrieval manager base.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MappingStoreRetrieval.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Mutable;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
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
    /// The test retrieval manager base.
    /// </summary>
    public class TestRetrievalManagerBase
    {
        #region Constants

        /// <summary>
        ///     The dummy URL.
        /// </summary>
        private const string DummyUrl = "http://dummy/url";

        #endregion

        #region Methods

        /// <summary>
        /// Makes multiple requests to help benchmarking or profiling
        /// </summary>
        /// <param name="api">
        /// The <see cref="ISdmxMutableObjectRetrievalManager"/> implementation to test.
        /// </param>
        protected static void Burn(ISdmxMutableObjectRetrievalManager api)
        {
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
        /// The validate get mutable maintainables .
        /// </summary>
        /// <param name="api">
        /// The <see cref="ISdmxMutableObjectRetrievalManager"/> implementation to test.
        /// </param>
        protected static void ValidateGetMaintainables(ISdmxMutableObjectRetrievalManager api)
        {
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
        /// The validate get mutable maintainables stub.
        /// </summary>
        /// <param name="api">
        /// The <see cref="ISdmxMutableObjectRetrievalManager"/> implementation to test.
        /// </param>
        protected static void ValidateGetMaintainablesStub(ISdmxMutableObjectRetrievalManager api)
        {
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
                                foreach (IMaintainableMutableObject source in maintainables.Where(o => !string.Equals("MA", o.AgencyId)))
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

        /// <summary>
        /// Validate the <see cref="ISdmxMutableObjectRetrievalManager.GetMutableMaintainableWithReferences"/>
        /// </summary>
        /// <param name="api">
        /// The <see cref="ISdmxMutableObjectRetrievalManager"/> to test
        /// </param>
        protected static void ValidateGetMutableMaintableResolve(ISdmxMutableObjectRetrievalManager api)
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
                                ISet<IMaintainableMutableObject> list = api.GetMutableMaintainableWithReferences(query);
                                Assert.IsNotEmpty(list);
                                var categorisation = (from m in list where (m.StructureType.EnumType == SdmxStructureEnumType.Categorisation) select m).First() as ICategorisationMutableObject;
                                Assert.NotNull(categorisation);

                                // DF
                                StructureReferenceImpl [] dataflow =
                                    (from m in list
                                     where m.StructureType.EnumType == SdmxStructureEnumType.Dataflow
                                     select new StructureReferenceImpl(m.AgencyId, m.Id, m.Version, m.StructureType)).ToArray();
                                Assert.AreEqual(1, dataflow.Length);
                                CollectionAssert.Contains(dataflow, categorisation.StructureReference);

                                // Category Scheme
                                MaintainableRefObjectImpl [] categoryScheme =
                                    (from m in list where m.StructureType.EnumType == SdmxStructureEnumType.Dataflow select new MaintainableRefObjectImpl(m.AgencyId, m.Id, m.Version))
                                        .ToArray();
                                Assert.AreEqual(1, categoryScheme.Length);
                                CollectionAssert.Contains(categoryScheme, categorisation.StructureReference.MaintainableReference);
                            }

                            break;
                        case SdmxStructureEnumType.CategoryScheme:
                        case SdmxStructureEnumType.CodeList:
                        case SdmxStructureEnumType.ConceptScheme:
                            {
                                ISet<IMaintainableMutableObject> list = api.GetMutableMaintainableWithReferences(query);
                                Assert.AreEqual(1, list.Count);
                            }

                            break;
                        case SdmxStructureEnumType.Dataflow:
                            {
                                ISet<IMaintainableMutableObject> list = api.GetMutableMaintainableWithReferences(query);
                                var dataflow = (from m in list where (m.StructureType.EnumType == SdmxStructureEnumType.Dataflow) select m).First() as IDataflowMutableObject;
                                Assert.NotNull(dataflow);

                                // DSD
                                var dsds = (from m in list where m.StructureType.EnumType == SdmxStructureEnumType.Dsd select m).Distinct().ToArray();
                                Assert.AreEqual(1, dsds.Length);
                                IMaintainableMutableObject dsd = dsds[0];
                                Assert.AreEqual(SdmxStructureEnumType.Dsd, dsd.StructureType.EnumType);
                                Assert.IsTrue(dataflow.DataStructureRef.MaintainableReference.Equals(new MaintainableRefObjectImpl(dsd.AgencyId, dsd.Id, dsd.Version)));
                            }
                            break;
                        case SdmxStructureEnumType.Dsd:
                            {
                                ISet<IMaintainableMutableObject> list = api.GetMutableMaintainableWithReferences(query);
                                var dsd = (from m in list where (m.StructureType.EnumType == SdmxStructureEnumType.Dsd) select m).First() as IDataStructureMutableObject;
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
                                                         && componentMutableObject.Representation.Representation.MaintainableStructureEnumType.EnumType
                                                         == SdmxStructureEnumType.CodeList
                                                    select componentMutableObject.Representation.Representation;
                                IEnumerable<StructureReferenceImpl> gotCodelists = from mutableObject in list
                                                                                   where mutableObject.StructureType.EnumType == SdmxStructureEnumType.CodeList
                                                                                   select
                                                                                       new StructureReferenceImpl(
                                                                                       mutableObject.AgencyId, mutableObject.Id, mutableObject.Version, mutableObject.StructureType);
                                var codelistUsedSet = new HashSet<IStructureReference>(codelistsUsed);
                                var cross = dsd as ICrossSectionalDataStructureMutableObject;
                                if (cross != null)
                                {
                                    codelistUsedSet.UnionWith(cross.MeasureDimensionCodelistMapping.Values);
                                }

                                CollectionAssert.AreEquivalent(codelistUsedSet, gotCodelists.Distinct());

                                // Concept Scheme
                                IEnumerable<IMaintainableRefObject> conceptsUsed = from c in components select c.ConceptRef.MaintainableReference;
                                IEnumerable<MaintainableRefObjectImpl> gotConceptSchemes = from mutableObject in list
                                                                                           where mutableObject.StructureType.EnumType == SdmxStructureEnumType.ConceptScheme
                                                                                           select new MaintainableRefObjectImpl(mutableObject.AgencyId, mutableObject.Id, mutableObject.Version);

                                CollectionAssert.AreEquivalent(conceptsUsed.Distinct(), gotConceptSchemes.Distinct());
                            }

                            break;
                        case SdmxStructureEnumType.HierarchicalCodelist:
                            {
                                ISet<IMaintainableMutableObject> list = api.GetMutableMaintainables(query);
                                {
                                    var hcl = (from m in list where (m.StructureType.EnumType == SdmxStructureEnumType.HierarchicalCodelist) select m).First() as IHierarchicalCodelistMutableObject;
                                    Assert.NotNull(hcl);

                                    // CL
                                    IEnumerable<IStructureReference> codelistsUsed = (from cl in hcl.CodelistRef select cl.CodelistReference).Distinct();

                                    IEnumerable<StructureReferenceImpl> gotCodelists = (from mutableObject in list
                                                                                        where mutableObject.StructureType.EnumType == SdmxStructureEnumType.CodeList
                                                                                        select
                                                                                            new StructureReferenceImpl(
                                                                                            mutableObject.AgencyId, mutableObject.Id, mutableObject.Version, mutableObject.StructureType)).Distinct();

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

        /// <summary>
        /// The validate get mutable maintainable.
        /// </summary>
        /// <param name="api">
        /// The <see cref="ISdmxMutableObjectRetrievalManager"/> implementation to test.
        /// </param>
        protected static void ValidateGetMutableMaintainable(ISdmxMutableObjectRetrievalManager api)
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
        /// The validate get mutable maintainable.
        /// </summary>
        /// <param name="api">
        /// The <see cref="ISdmxMutableObjectRetrievalManager"/> implementation to test.
        /// </param>
        protected static void ValidateGetMutableMaintainableStub(ISdmxMutableObjectRetrievalManager api)
        {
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

        #endregion
    }
}