using System.IO;
using System.Linq;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Metadata;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
using Org.Sdmxsource.Sdmx.Util.Extension;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.Metadata;

namespace SdmxObjectsTests
{
    [TestFixture]
    internal class ReportedAttributeSuperObjectTests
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
        private IMetadataReport report;
        private IReportStructure reportStructure;

        public ReportedAttributeSuperObject CreateSUT()
        {
            return new ReportedAttributeSuperObject(reportStructure.MetadataAttributes.FirstOrDefault(),report.ReportedAttributes.FirstOrDefault(), retMan);
        }

        public class When_constructing_a_ReportedAttributeSuperObject : ReportedAttributeSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_construct_object()
            {
                CreateSUT();
            }
        }
    }
}