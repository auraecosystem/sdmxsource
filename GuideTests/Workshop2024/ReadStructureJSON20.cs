using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Factory;
using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.Api.Model;
using Org.Sdmxsource.Sdmx.Api.Util;
using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
using Org.Sdmxsource.Util.Io;
using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
using SdmxCore.Io.Sdmx.Parsers;

namespace GuideTests.Workshop2024
{
    [TestFixture]
    public class ReadStructureJSON20
    {
        private readonly IStructureParsingManager _structureParsingManager;

        private readonly IReadableDataLocationFactory _dataLocationFactory;

        public ReadStructureJSON20()
        {
            _structureParsingManager = new StructureParsingManager();
            _dataLocationFactory = new ReadableDataLocationFactory();
        }

        public void ReadStructures(FileInfo structureFile)
        {
            IStructureWorkspace workspace;
            using (IReadableDataLocation rdl = _dataLocationFactory.GetReadableDataLocation(structureFile))
            {
                workspace = _structureParsingManager.ParseStructures(rdl);
            }

            ISdmxObjects sdmxObjects = workspace.GetStructureObjects(false);
        }

        [Test]
        public void TestReadingStructures()
        {
            var fileInfo = new FileInfo("TestFiles/structures.json");
            IReadableDataLocation rdl = new ReadableDataLocationTmp(fileInfo);
            ISdmxObjects sdmxBeans = SdmxJsonStructureReaderManagerV2.Instance.ReadJson(rdl, new InMemoryRetrievalManager());
            Assert.IsNotNull(sdmxBeans);
            Assert.AreEqual(sdmxBeans.GetAllMaintainables().Count(), 2);
        }
    }
}
