using NUnit.Framework;
using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Metadata;

namespace SdmxObjectsTests
{
    [TestFixture]
    internal class MetadataSuperObjectTests
    {
        [SetUp]
        public virtual void SetUp()
        {
            retMan = new IdentifiableRetrievalManagerCore(null, new InMemoryRetrievalManager(Utils.Structures));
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