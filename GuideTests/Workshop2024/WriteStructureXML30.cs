using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GuideTests.Chapter1;
using GuideTests.Chapter2;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Format;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model;
using Org.Sdmxsource.Sdmx.Structureparser.Manager;
using Org.Sdmxsource.Sdmx.Util.Objects.Container;

namespace GuideTests.Workshop2024
{
    [TestFixture]
    public class WriteStructureXML30
    {
        private StructuresCreator _creator;

        public WriteStructureXML30()
        {
            _creator = new StructuresCreator();
            Directory.SetCurrentDirectory(TestContext.CurrentContext.TestDirectory);
        }

        /// <summary>
        /// Test unit for <see cref="ReadingStructures.ReadStructures"/> 
        /// </summary>
        [Test]
        public void TestWritingStructures()
        {
            // create the IStructureFormat from a standard Sdmx StructureOutputFormat
            StructureOutputFormat format = StructureOutputFormat.GetFromEnum(StructureOutputFormatEnumType.SdmxV3StructureDocument);
            IStructureFormat outputFormat = new SdmxStructureFormat(format);


            // create the output file
            using (var outputStream = new FileStream("structures.xml", FileMode.Create))
            {
                ISdmxObjects sdmxObjects = new SdmxObjectsImpl();
                IDataStructureObject dsd = _creator.BuildDataStructure();
                sdmxObjects.AddDataStructure(dsd);
                sdmxObjects.AddDataflow(_creator.BuildDataflow("DF_WDI", "World Development Indicators", dsd));
                var structureManager = new StructureWriterManager();
                structureManager.WriteStructures(sdmxObjects, outputFormat, outputStream);
            }
        }



    }
}
