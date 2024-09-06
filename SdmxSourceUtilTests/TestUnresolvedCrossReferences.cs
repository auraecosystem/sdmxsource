using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Io.Sdmx.Utils.Sdmx.Xs;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.Api.Model;
using Org.Sdmxsource.Sdmx.Api.Util;
using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
using Org.Sdmxsource.Util.Io;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

namespace SdmxSourceUtilTests
{
    [TestFixture]
    public class TestUnresolvedCrossReferences
    {
        [TestCase("tests/v20/ESTAT+DEMOGRAPHY+2.1.xml", 1)]
        [TestCase("tests/v20/ESTAT+STS+2.0.xml", 0)]
        public void TestWithFiles(string file, int expectedUnresolved)
        {
            IStructureParsingManager parsingManager = new StructureParsingManager(Org.Sdmxsource.Sdmx.Api.Constants.SdmxSchemaEnumType.VersionTwo);
            ISdmxObjects structures;
            using (IReadableDataLocation fileReadableDataLocation = new FileReadableDataLocation(file))
            {
                IStructureWorkspace structureWorkspace = parsingManager.ParseStructures(fileReadableDataLocation);
                Assert.NotNull(structureWorkspace);
                structures = structureWorkspace.GetStructureObjects(false);
                var unresolved = structures.UnresolvedCrossReferences;
                Assert.AreEqual(unresolved.Count, expectedUnresolved);
            }
        }

        [Test]
        public void TestAfterRemoval()
        {
            var file = "tests/v20/ESTAT+STS+2.0.xml";
            IStructureParsingManager parsingManager = new StructureParsingManager(Org.Sdmxsource.Sdmx.Api.Constants.SdmxSchemaEnumType.VersionTwo);
            ISdmxObjects structures;
            using (IReadableDataLocation fileReadableDataLocation = new FileReadableDataLocation(file))
            {
                IStructureWorkspace structureWorkspace = parsingManager.ParseStructures(fileReadableDataLocation);
                Assert.NotNull(structureWorkspace);
                structures = structureWorkspace.GetStructureObjects(false);
                var codelist = structures.Codelists.First();
                structures.RemoveCodelist(structures.Codelists.First());
                var unresolved = structures.UnresolvedCrossReferences;

                Assert.IsTrue(unresolved.Contains(codelist.AsReference));
            }
        }


        [Test]
        public void TestAfterAdding()
        {
            var file = "tests/v20/ESTAT+STS+2.0.xml";
            IStructureParsingManager parsingManager = new StructureParsingManager(Org.Sdmxsource.Sdmx.Api.Constants.SdmxSchemaEnumType.VersionTwo);
            ISdmxObjects structures;
            using (IReadableDataLocation fileReadableDataLocation = new FileReadableDataLocation(file))
            {
                IStructureWorkspace structureWorkspace = parsingManager.ParseStructures(fileReadableDataLocation);
                Assert.NotNull(structureWorkspace);
                structures = structureWorkspace.GetStructureObjects(false);

                structures.AddDataStructure(BuildDataStructure());

                var unresolved = structures.UnresolvedCrossReferences;
                //the 2 codelist and 1 concept scheme that we created for the DSD
                Assert.AreEqual(unresolved.Count,3);
            }
        }


        [Test]
        public void TestParentAfterAdding()
        {
            var file = "tests/v20/ESTAT+STS+2.0.xml";
            IStructureParsingManager parsingManager = new StructureParsingManager(Org.Sdmxsource.Sdmx.Api.Constants.SdmxSchemaEnumType.VersionTwo);
            ISdmxObjects structures;
            using (IReadableDataLocation fileReadableDataLocation = new FileReadableDataLocation(file))
            {
                IStructureWorkspace structureWorkspace = parsingManager.ParseStructures(fileReadableDataLocation);
                Assert.NotNull(structureWorkspace);
                structures = structureWorkspace.GetStructureObjects(false);

                structures.AddDataStructure(BuildDataStructure());

                var unresolved = structures.ParentsWithUnresolvedCrossReferences;
                //the DSD with missing references
                Assert.AreEqual(unresolved.Count, 1);
            }
        }

        public IDataStructureObject BuildDataStructure()
        {
            IDataStructureMutableObject dsd = new DataStructureMutableCore();
            dsd.AgencyId = "SDMXSOURCE";
            dsd.Id = "WDI";
            dsd.AddName("en", "World Development Indicators");

            dsd.AddDimension(CreateConceptReference("COUNTRY"), CreateCodelistReference("CL_COUNTRY"));
            dsd.AddDimension(CreateConceptReference("INDICATOR"), CreateCodelistReference("CL_INDICATOR"));
            IDimensionMutableObject timeDim = dsd.AddDimension(CreateConceptReference("TIME"), null);
            timeDim.TimeDimension = true;
            dsd.AddPrimaryMeasure(CreateConceptReference("OBS_VALUE"));

            return dsd.ImmutableInstance;
        }

        /// </returns>
        private static IStructureReference CreateCodelistReference(string id)
        {
            return new StructureReferenceImpl("SDMXSOURCE", id, "1.0", SdmxStructureEnumType.CodeList);
        }

        /// <summary>
        /// The create concept reference.
        /// </summary>
        /// <param name="id">
        /// The id.
        /// </param>
        /// <returns>
        /// The <see cref="IStructureReference"/>.
        /// </returns>
        private static IStructureReference CreateConceptReference(string id)
        {
            return new StructureReferenceImpl("SDMXSOURCE", "CONCEPTS", "1.0", SdmxStructureEnumType.Concept, id);
        }

    }
}
