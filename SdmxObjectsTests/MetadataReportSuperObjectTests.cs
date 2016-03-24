using System.IO;
using System.Linq;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Metadata;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
using Org.Sdmxsource.Sdmx.Util.Extension;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Metadata;

namespace SdmxObjectsTests
{
    [TestFixture]
    internal class MetadataReportSuperObjectTests
    {
        [SetUp]
        public virtual void SetUp()
        {
            var sdmxObjects = new FileInfo("../../StructureReferences/MetadataStructures.xml").GetSdmxObjects(new StructureParsingManager());
            retMan = new InMemoryRetrievalManager(sdmxObjects);
            report = Utils.Metadata.MetadataSet.FirstOrDefault().Reports.FirstOrDefault();
            reportStructure = sdmxObjects.MetadataStructures.FirstOrDefault().ReportStructures.FirstOrDefault();
        }

        private IdentifiableRetrievalManagerCore retMan;
        private IReportStructure reportStructure;
        private IMetadataReport report;

        public MetadataReportSuperObject CreateSUT()
        {
            return new MetadataReportSuperObject(reportStructure,report, retMan);
        }

        public class When_constructing_a_MetadataReportSuperObject : MetadataReportSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_construct_object()
            {
                CreateSUT();
            }
        }
    }
}