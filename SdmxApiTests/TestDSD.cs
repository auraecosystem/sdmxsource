// -----------------------------------------------------------------------
// <copyright file="TestDimension.cs" company="Eurostat">
//   Date Created : 2014-07-10
//   Copyright (c) 2014 by the European   Commission, represented by Eurostat.   All rights reserved.
// 
//   Licensed under the European Union Public License (EUPL) version 1.1. 
//   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.SdmxSource.Sdmx.SdmxObjects
{
    using NUnit.Framework;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V10.structure;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    [TestFixture]
    public class TestDSD
    {
        [Test]
        public void TestFreqWithConceptRole()
        {
            IDimensionMutableObject dimension = new DimensionMutableCore();
            dimension.Id = "FREQ";
            dimension.ConceptRole.Add(new StructureReferenceImpl("TEST_AGENCY", "TEST_CONCEPTS", "1.0", SdmxStructureEnumType.Concept, "FREQ"));
            dimension.ConceptRef = new StructureReferenceImpl("TEST_AGENCY", "TEST_CONCEPTS", "1.0", SdmxStructureEnumType.Concept, "FREQ");
            var immutable = BuildDataStructureObject(dimension).ImmutableInstance;
            Assert.NotNull(immutable.FrequencyDimension);
        }

        [Test]
        public void TestFreqWithFreqConcept()
        {
            IDimensionMutableObject dimension = new DimensionMutableCore();
            dimension.ConceptRef = new StructureReferenceImpl("TEST_AGENCY", "TEST_CONCEPTS", "1.0", SdmxStructureEnumType.Concept, "FREQ");
            var immutable = BuildDataStructureObject(dimension).ImmutableInstance;
            Assert.NotNull(immutable.FrequencyDimension); 
        }

        [Test]
        public void TestFreqWithFreqId()
        {
            IDimensionMutableObject dimension = new DimensionMutableCore();
            dimension.Id = "FREQ";
            dimension.ConceptRef = new StructureReferenceImpl("TEST_AGENCY", "TEST_CONCEPTS", "1.0", SdmxStructureEnumType.Concept, "SOMETHING_ELSE");
            var immutable = BuildDataStructureObject(dimension).ImmutableInstance;
            Assert.NotNull(immutable.FrequencyDimension);
        }

        [Test]
        public void TestAddMeasureDimension()
        {
            IDimensionMutableObject dimension = new DimensionMutableCore();
            dimension.ConceptRef = new StructureReferenceImpl("TEST_AGENCY", "TEST_CONCEPTS", "1.0", SdmxStructureEnumType.Concept, "SOME_DIM");

            IDimensionMutableObject measureDimension = new DimensionMutableCore();
            measureDimension.ConceptRef = new StructureReferenceImpl("TEST_AGENCY", "TEST_CONCEPTS", "1.0", SdmxStructureEnumType.Concept, "SOME_MEASURE");
            measureDimension.MeasureDimension = true;
            measureDimension.Representation = new RepresentationMutableCore()
                                                  {
                                                      Representation =
                                                          new StructureReferenceImpl("TEST_AGENCY", "MEASURE_CONCEPTS", "1.2", SdmxStructureEnumType.ConceptScheme)
                                                  };
            var dsd = BuildDataStructureObject(dimension);
            dsd.AddDimension(measureDimension);

            IDataStructureObject dataStructureObject = dsd.ImmutableInstance;
            Assert.NotNull(dataStructureObject);
            Assert.IsNotEmpty(dataStructureObject.GetDimensions(SdmxStructureEnumType.MeasureDimension));
        }

        [Test]
        public void TestAddMeasureDimensionV20()
        {
            IDimensionMutableObject dimension = new DimensionMutableCore();
            dimension.ConceptRef = new StructureReferenceImpl("TEST_AGENCY", "TEST_CONCEPTS", "1.0", SdmxStructureEnumType.Concept, "SOME_DIM");

            IDimensionMutableObject measureDimension = new DimensionMutableCore();
            measureDimension.ConceptRef = new StructureReferenceImpl("TEST_AGENCY", "TEST_CONCEPTS", "1.0", SdmxStructureEnumType.Concept, "SOME_MEASURE");
            measureDimension.MeasureDimension = true;
            measureDimension.Representation = new RepresentationMutableCore()
            {
                Representation =
                    new StructureReferenceImpl("TEST_AGENCY", "MEASURE_CONCEPTS", "1.2", SdmxStructureEnumType.ConceptScheme)
            };
            IDataStructureMutableObject mutableObject = new DataStructureMutableCore() { Id = "TEST_DSD", AgencyId = "TEST", Version = "1.0" };
            mutableObject.AddName("en", "TEST_DSD");
            mutableObject.AddPrimaryMeasure(new StructureReferenceImpl("TEST_AGENCY", "TEST_CONCEPTS", "1.0", SdmxStructureEnumType.Concept, "OBS_VALUE"));
            mutableObject.AddDimension(dimension);
            mutableObject.AddDimension(measureDimension);

            IDataStructureObject dataStructureObject = mutableObject.ImmutableInstance;
            Assert.NotNull(dataStructureObject);
            Assert.IsNotEmpty(dataStructureObject.GetDimensions(SdmxStructureEnumType.MeasureDimension));
        }

        private static IDataStructureMutableObject BuildDataStructureObject(IDimensionMutableObject dimension)
        {
            IDataStructureMutableObject dsd = new DataStructureMutableCore() { Id = "TEST_DSD", AgencyId = "TEST", Version = "1.0" };
            dsd.AddName("en", "TEST_DSD");
            dsd.AddPrimaryMeasure(new StructureReferenceImpl("TEST_AGENCY", "TEST_CONCEPTS", "1.0", SdmxStructureEnumType.Concept, "OBS_VALUE"));
            dsd.AddDimension(dimension);

            return dsd;
        }
    }
}