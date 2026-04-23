using global::Io.Sdmx.Core.Sdmx.Api.Engine.Structure;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using SdmxCoreTests.Format.Json.Engine.Structure.Writer.Generic;
using SdmxCoreTests.TestInstances;

namespace Test.Io.Sdmx.Format.Json.Engine.Structure.Writer.Generic
{
    public abstract class AbstractTestWritingJsonValueList : AbstractWriterTests
    {

        public AbstractTestWritingJsonValueList(string format, IStructureWriterEngine writer) : base(SdmxStructureEnumType.ValueList, format, writer)
        {
        }

        [Test]
        public void TestSymbols()
        {
            AssertWriter(TestValueListInstances.GetSymbols());
        }

        [Test]
        public void TestComplexValueList()
        {
            AssertWriter(TestValueListInstances.GetComplexSymbols());
        }
    }

}