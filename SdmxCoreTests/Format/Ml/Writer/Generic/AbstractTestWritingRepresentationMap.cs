using Io.Sdmx.Core.Sdmx.Api.Engine.Structure;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using SdmxCoreTests.TestInstances;

namespace SdmxCoreTests.Format.Ml.Writer.Generic
{
    public abstract class AbstractTestWritingRepresentationMap : AbstractStaxWriterTest
    {

        public AbstractTestWritingRepresentationMap(SdmxSchema version, IStructureWriterEngine writer)
                : base(SdmxStructureEnumType.RepresentationMapV30, version, writer)
        {
        }

        [Test]
        public void Test1to1MappingNoEnumerationRef()
        {
            AssertWriter(TestRepresentationMapInstances.Get1To1Mapping(null));
        }

        [Test]       
        public void Test1to1MappingValuelistRef()
        {
            AssertWriter(TestRepresentationMapInstances.Get1To1Mapping(false));
        }

        [Test]
        public void Test1to1MappingCodelistRef()
        {
            AssertWriter(TestRepresentationMapInstances.Get1To1Mapping(true));
        }

        [Test]
        public void TestMultiSourceMappingRef()
        {
            AssertWriter(TestRepresentationMapInstances.GetMultiSourceMapping());
        }

        [Test]
        public void TestMultiTargetMapping()
        {
            AssertWriter(TestRepresentationMapInstances.GetMultiTargetMapping());
        }

        [Test]
        public void TestRegEx()
        {
            AssertWriter(TestRepresentationMapInstances.GetRegEx());
        }

        [Test]
        public void TestSubstringWithRegex()
        {
            AssertWriter(TestRepresentationMapInstances.GetSubstringWithRegex());
        }

        [Test]       
        public void TestMappingWithValidity()
        {
            AssertWriter(TestRepresentationMapInstances.GetMappingWithValidity());
        }
    }

}