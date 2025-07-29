using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
using Org.Sdmxsource.Sdmx.Api.Model;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.Api.Util;
using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
using Org.Sdmxsource.Util.Io;

namespace SdmxStructureParserTests
{
    [TestFixture]
    public class TestStructureSdmxStandard
    {
        /// <summary>
        /// Tests the get mutable instance.
        /// </summary>
        /// <param name="file">The file.</param>
        [TestCase("VersionTwoPointOne","tests/v21/demography.xml")]
        [TestCase("VersionTwoPointOne","tests/v21/structures.xml")]
        [TestCase("VersionTwoPointOne", "tests/v21/Structure/CN_SimpleDataSource.xml")]
        [TestCase("VersionThree", "tests/v30/ESTAT_STS_2.0.xml")]
        [TestCase("VersionThree", "tests/v30/test-sdmxv3.0.0-measures-array-ESTAT+STS+2.0-DF-DSD-full.xml")]
        [TestCase("VersionTwo", "tests/v20/na_main+1.6.xml")]
        [TestCase("VersionTwo", "tests/v20/demo_xs_dsd.xml")]
        [TestCase("JsonV20", "tests/v30/TestHierarchy.json")]
        [TestCase("JsonV20", "tests/v30/TestSubAgencyReference.json")]
        [TestCase("Json", "tests/v21/structurejson10.json")]
        public void TestShouldSetCorrectSdmxStandardOnTheObjectsBasedOnTheFileVersion(string version,string file)
        {
            var type = (SdmxSchemaEnumType)Enum.Parse(typeof(SdmxSchemaEnumType), version);
            IStructureParsingManager parsingManager = new StructureParsingManager();
            ISdmxObjects structureBeans;
            using (IReadableDataLocation fileReadableDataLocation = new FileReadableDataLocation(file))
            {
                IStructureWorkspace structureWorkspace = parsingManager.ParseStructures(fileReadableDataLocation);
                Assert.NotNull(structureWorkspace);
                structureBeans = structureWorkspace.GetStructureObjects(false);
                Assert.NotNull(structureBeans);
            }

            var mutableObjects = structureBeans.MutableObjects;
            var sdmxschema = SdmxSchema.GetFromEnum(type);
            foreach(var structure in structureBeans.GetAllMaintainables())
            {
                Assert.AreEqual(structure.SdmxVersion, sdmxschema.SdmxStandard);
            }
        }
    }
}
