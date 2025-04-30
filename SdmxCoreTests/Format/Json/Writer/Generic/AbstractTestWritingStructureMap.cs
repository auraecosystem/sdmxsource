namespace Test.Io.Sdmx.Format.Json.Engine.Structure.Writer.Generic
{
    using global::Io.Sdmx.Core.Sdmx.Api.Engine.Structure;
    using NUnit.Framework;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using SdmxCoreTests.Format.Json.Engine.Structure.Writer.Generic;
    using SdmxCoreTests.TestInstances;

    public abstract class AbstractTestWritingStructureMap : AbstractWriterTests
    {

        public AbstractTestWritingStructureMap(string format, IStructureWriterEngine writer) : base(SdmxStructureEnumType.StructureMapV30, format, writer)
        {
        }

        [Test]
        public void TestMultiTargetCoded()
        {
            AssertWriter(TestStructureMapInstances.GetMultiTargetMapping("MAP", true));
        }

        [Test]
        public void TestMultiTargetNonCoded()
        {
            AssertWriter(TestStructureMapInstances.GetMultiTargetMapping("MAP", false));
        }

        [Test]
        public void TestOne2Many()
        {
            AssertWriter(TestStructureMapInstances.GetOne2ManySeriesCodeMap("MAP", false));
        }

        [Test]
        public void TestSingleComponentMap()
        {
            AssertWriter(TestStructureMapInstances.GetSingleCompoentMap("MAP", true));
        }

        [Test]
        public void TestMultiTargetNoRepMap()
        {
            AssertWriter(TestStructureMapInstances.GetMultiTargetMapping("MAP", false));
        }

        [Test]
        public void TestMultiTargetWithRepMap()
        {
            AssertWriter(TestStructureMapInstances.GetMultiTargetMapping("MAP", true));
        }

        [Test]
        public void TestFixedValueMap()
        {
            AssertWriter(TestStructureMapInstances.GetFixedValueMap("MAP"));
        }

        [Test]
        public void TestTimPatternMapping()
        {
            AssertWriter(TestStructureMapInstances.GetTimPatternMapping("MAP"));
        }

        [Test]
        public void TestEpochMapOutputFreqDim()
        {
            AssertWriter(TestStructureMapInstances.GetEpochMapOutputFreqDim("MAP"));
        }

        [Test]
        public void TestEpochMapOutputFreqId()
        {
            AssertWriter(TestStructureMapInstances.GetEpochMapOutputFreqId("MAP"));
        }
    }

}