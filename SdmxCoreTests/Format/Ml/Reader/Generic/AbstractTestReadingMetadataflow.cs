namespace SdmxCoreTests.Format.Ml.Reader.Generic
{    
    using Io.Sdmx.Format.Ml.Api.Engine;
    using NUnit.Framework;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using SdmxCoreTests.TestInstances;

    public abstract class AbstractTestReadingMetadataflow : AbstractReaderTests
    {
        public AbstractTestReadingMetadataflow(SdmxSchema version, IStaxStructureReaderEngine writer) 
            : base(SdmxStructureEnumType.MetadataFlow, version, writer)
        {
        }

        [Test]
        public void TestSingleAbsoluteTargetOfType()
        {
            AssertReader(TestMetadataflowInstances.SingleAbsoluteTargetOfType(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dataflow)));
        }

        [Test]
        public void TestSingleWildcardTargetOfType()
        {
            AssertReader(TestMetadataflowInstances.SingleWildcardTargetOfType(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Code)));
        }

        [Test]
        public void TestMultipleTargets()
        {
            AssertReader(TestMetadataflowInstances.MultipleTargets());
        }

    }

}