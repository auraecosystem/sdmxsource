// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TestCrossReferenceResolverMutableEngine.cs" company="Eurostat">
//   Date Created : 2013-03-05
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   Test unit for <see cref="CrossReferenceResolverMutableEngine" />
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MappingStoreRetrieval.Tests
{
    using System.Collections.Generic;
    using System.Configuration;
    using System.Linq;

    using Estat.Sri.MappingStoreRetrieval.Engine;
    using Estat.Sri.MappingStoreRetrieval.Manager;
    using Estat.Sri.MappingStoreRetrieval.Model;

    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Mutable;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    /// <summary>
    ///     Test unit for <see cref="CrossReferenceResolverMutableEngine" />
    /// </summary>
    [TestFixture]
    public class TestCrossReferenceResolverMutableEngine
    {
        #region Public Methods and Operators

        /// <summary>
        /// Test unit for
        ///     <see cref="CrossReferenceResolverMutableEngine.ResolveReferences(Org.Sdmxsource.Sdmx.Api.Model.Mutable.IMutableObjects,int,Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Mutable.ISdmxMutableObjectRetrievalManager)"/>
        /// </summary>
        /// <param name="name">
        /// The name.
        /// </param>
        [TestCase("sqlserver")]
        [TestCase("odp")]
        [TestCase("msoracle")]
        [TestCase("mysql")]
        public void TestResolveReferences(string name)
        {
            ICrossReferenceResolverMutableEngine crossReferenceResolver = new CrossReferenceResolverMutableEngine();
            ConnectionStringSettings css = ConfigurationManager.ConnectionStrings[name];
            ISdmxMutableObjectRetrievalManager api = new MappingStoreRetrievalManager(StructureQueryDetail.Full, css, null);
            ISdmxMutableObjectRetrievalManager caching = new CachedRetrievalManager(new IMaintainableMutableObject[0], api);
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
                                ISet<IMaintainableMutableObject> maintainableMutableObjects = api.GetMutableMaintainables(query);
                                IMutableObjects objects = new MutableObjectsImpl(maintainableMutableObjects);
                                MaintainableDictionary<IMaintainableMutableObject> maintainableDictionary = crossReferenceResolver.ResolveReferences(objects, 1, caching);
                                Validate(maintainableDictionary);
                            }

                            break;
                    }
                }
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The validate.
        /// </summary>
        /// <param name="maintainables">
        /// The set of maintainable and it's referenced set of maintainable artefacts  .
        /// </param>
        private static void Validate(IEnumerable<KeyValuePair<IMaintainableMutableObject, ISet<IMaintainableMutableObject>>> maintainables)
        {
            foreach (KeyValuePair<IMaintainableMutableObject, ISet<IMaintainableMutableObject>> maintainable in maintainables)
            {
                switch (maintainable.Key.StructureType.EnumType)
                {
                    case SdmxStructureEnumType.CategoryScheme:
                        break;
                    case SdmxStructureEnumType.Categorisation:
                        {
                            var categorisation = maintainable.Key as ICategorisationMutableObject;
                            Assert.NotNull(categorisation);

                            // DF
                            StructureReferenceImpl[] dataflow =
                                (from m in maintainable.Value
                                 where m.StructureType.EnumType == SdmxStructureEnumType.Dataflow
                                 select new StructureReferenceImpl(m.AgencyId, m.Id, m.Version, m.StructureType)).ToArray();
                            Assert.AreEqual(1, dataflow.Length);
                            CollectionAssert.Contains(dataflow, categorisation.StructureReference);

                            // Category Scheme
                            MaintainableRefObjectImpl[] categoryScheme =
                                (from m in maintainable.Value where m.StructureType.EnumType == SdmxStructureEnumType.Dataflow select new MaintainableRefObjectImpl(m.AgencyId, m.Id, m.Version))
                                    .ToArray();
                            Assert.AreEqual(1, categoryScheme.Length);
                            CollectionAssert.Contains(categoryScheme, categorisation.StructureReference.MaintainableReference);
                        }

                        break;
                    case SdmxStructureEnumType.CodeList:
                        break;
                    case SdmxStructureEnumType.ConceptScheme:
                        break;
                    case SdmxStructureEnumType.Dataflow:
                        {
                            var dataflow = maintainable.Key as IDataflowMutableObject;
                            Assert.NotNull(dataflow);

                            // DSD
                            Assert.AreEqual(1, maintainable.Value.Count);
                            IMaintainableMutableObject dsd = maintainable.Value.First();
                            Assert.AreEqual(SdmxStructureEnumType.Dsd, dsd.StructureType.EnumType);
                            Assert.IsTrue(dataflow.DataStructureRef.MaintainableReference.Equals(new MaintainableRefObjectImpl(dsd.AgencyId, dsd.Id, dsd.Version)));
                        }

                        break;
                    case SdmxStructureEnumType.Dsd:
                        {
                            var dsd = maintainable.Key as IDataStructureMutableObject;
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
                            IEnumerable<StructureReferenceImpl> gotCodelists = from mutableObject in maintainable.Value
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
                            IEnumerable<MaintainableRefObjectImpl> gotConceptSchemes = from mutableObject in maintainable.Value
                                                                                       where mutableObject.StructureType.EnumType == SdmxStructureEnumType.ConceptScheme
                                                                                       select new MaintainableRefObjectImpl(mutableObject.AgencyId, mutableObject.Id, mutableObject.Version);

                            CollectionAssert.AreEquivalent(conceptsUsed.Distinct(), gotConceptSchemes.Distinct());
                        }

                        break;
                    case SdmxStructureEnumType.HierarchicalCodelist:
                        {
                            var hcl = maintainable.Key as IHierarchicalCodelistMutableObject;
                            Assert.NotNull(hcl);

                            // CL
                            IEnumerable<IStructureReference> codelistsUsed = (from cl in hcl.CodelistRef select cl.CodelistReference).Distinct();

                            IEnumerable<StructureReferenceImpl> gotCodelists = (from mutableObject in maintainable.Value
                                                                                where mutableObject.StructureType.EnumType == SdmxStructureEnumType.CodeList
                                                                                select
                                                                                    new StructureReferenceImpl(
                                                                                    mutableObject.AgencyId, mutableObject.Id, mutableObject.Version, mutableObject.StructureType)).Distinct();

                            CollectionAssert.AreEquivalent(codelistsUsed, gotCodelists);
                        }

                        break;
                }
            }
        }

        #endregion
    }
}