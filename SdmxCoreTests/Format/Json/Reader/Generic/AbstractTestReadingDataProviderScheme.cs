using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using SdmxCore.Io.Sdmx.Parsers;
using SdmxCoreTests.TestInstances;

namespace SdmxCoreTests.Format.Json.Reader.Generic
{
    public abstract class AbstractTestReadingDataProviderScheme : AbstractReaderTests
    {

        public AbstractTestReadingDataProviderScheme(string format, IJsonStructureReaderManager writer) 
            : base(SdmxStructureEnumType.DataProviderScheme, format, writer)
        {
        }

        [Test]
        public void TestSimpleScheme()
        {
            AssertReader(TestDataProviderSchemeInstances.GetDPScheme());
        }

        [Test]
        public void TestContactDetails()
        {
            AssertReader(TestDataProviderSchemeInstances.GetSubScheme("IMF"));
        }

        [Test]
        public void TestMultipleSchemes()
        {
            AssertReader(TestDataProviderSchemeInstances.GetSubScheme("IMF"), TestDataProviderSchemeInstances.GetSubScheme("IMF.SUB"));
        }

    }

}