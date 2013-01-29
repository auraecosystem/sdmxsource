using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SdmxApiTests
{
    using System.Diagnostics;

    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    /// <summary>
    /// Tests for Enumerations
    /// </summary>
    [TestFixture]
    public class TestEnumerations
    {
        [Test]
        public void TestBaseDataFormat()
        {
            var values = BaseDataFormat.Values;
            foreach (var baseDataFormat in values)
            {
                var s = baseDataFormat.ToString();
                Assert.NotNull(s);
                Trace.WriteLine(baseDataFormat + ":" + s);
                var rootNode = baseDataFormat.RootNode;
                Assert.IsTrue(rootNode == null || rootNode.Length > 0);
                Trace.WriteLine(baseDataFormat + ":" + rootNode);
            }
        }
  

        [Test]
        public void TestSdmxStructureDictType()
        {
            for (int i = 0; i < 1000000; i++)
            {
                SdmxStructureType x = SdmxStructureType.ParseClass("OrganisationMap");
                foreach (var sdmxStructureType in SdmxStructureType.Values)
                {
                    var parentStructureType = sdmxStructureType.ParentStructureType;

                    var v2Class = sdmxStructureType.V2Class;
                }
            }
        }

        [Test]
        public void TestSdmxStructureType()
        {
            for (int i = 0; i < 1000000; i++)
            {
                SdmxStructureType x = SdmxStructureType.ParseClass("OrganisationMap");
                foreach (var sdmxStructureType in SdmxStructureType.Values)
                {
                    var parentStructureType = sdmxStructureType.ParentStructureType;

                    var v2Class = sdmxStructureType.V2Class;
                }
            }
        }
    }
}
