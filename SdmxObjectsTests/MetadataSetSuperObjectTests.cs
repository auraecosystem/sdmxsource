using System.IO;
using System.Linq;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Metadata;
using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
using Org.Sdmxsource.Sdmx.Util.Extension;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Metadata;

namespace SdmxObjectsTests
{
    [TestFixture]
    internal class MetadataSetSuperObjectTests
    {
        [SetUp]
        public virtual void SetUp()
        {
            var sdmxObjects = new FileInfo("../../StructureReferences/MetadataStructures.xml").GetSdmxObjects(new StructureParsingManager());
            retMan = new InMemoryRetrievalManager(sdmxObjects);
        }

        private IdentifiableRetrievalManagerCore retMan;

        public MetadataSetSuperObject CreateSUT()
        {
            return new MetadataSetSuperObject(Utils.Metadata.MetadataSet.FirstOrDefault(), retMan);
        }

        public class When_constructing_a_MetadataSuperObject : MetadataSetSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_construct_object()
            {
                CreateSUT();
            }
        }
    }
}