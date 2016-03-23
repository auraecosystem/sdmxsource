using System.IO;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
using Org.Sdmxsource.Sdmx.Util.Extension;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.Metadata;

namespace SdmxObjectsTests
{
    [TestFixture]
    internal class MetadataSuperObjectTests
    {
        [SetUp]
        public virtual void SetUp()
        {
            var sdmxObjects = new FileInfo("../../StructureReferences/MetadataStructures.xml").GetSdmxObjects(new StructureParsingManager());
            retMan = new InMemoryRetrievalManager(sdmxObjects);
        }

        private IdentifiableRetrievalManagerCore retMan;

        public MetadataSuperObject CreateSUT()
        {
            return new MetadataSuperObject(Utils.Metadata, retMan);
        }

        public class When_constructing_a_MetadataSuperObject : MetadataSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_construct_object()
            {
                CreateSUT();
            }
        }
    }
}