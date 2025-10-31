using System.IO;
using System.Linq;
using CsvHelper;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Format;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model;
using Org.Sdmxsource.Sdmx.Structureparser.Manager;
using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
using Org.Sdmxsource.Util;
using Org.Sdmxsource.Util.Io;
using Org.Sdmxsource.XmlHelper;

namespace SdmxStructureParserTests
{
    public class TestFinalCodelistv21
    {
        /// <summary>
        /// 
        /// </summary>
        [TestCase("tests/v21/Structure/cl_no_final_1_3.xml")]
        [TestCase("tests/v21/Structure/cl_no_final_2.3.0.xml")]
        public void ShouldRemainNonFinal(string testFile)
        {
            var dataLocation = new FileReadableDataLocation(testFile);
            StructureParsingManager structureParsingManager = new StructureParsingManager();
            var sdmxObjects = structureParsingManager.ParseStructures(dataLocation).GetStructureObjects(false);
            Assert.That(sdmxObjects.Codelists.All(codelist => !codelist.IsFinal.IsTrue));
        }


        [TestCase("tests/v21/Structure/PROD_M_non_final_dsd.xml")]
        public void ReferencesWithoutDraftsIn21(string testFile)
        {
            HeaderScope.WriteUrn = true;
             var dataLocation = new FileReadableDataLocation(testFile);
            StructureParsingManager structureParsingManager = new StructureParsingManager();
            var sdmxObjects = structureParsingManager.ParseStructures(dataLocation).GetStructureObjects(false);

            StructureWriterManager structureWriterManager = new StructureWriterManager();
            FileInfo output = new FileInfo("referencesWithoutDraftsIn21-3.0.0.xml");
            using (var outputStream = output.Create())
            {
                IStructureFormat outputFormat = new SdmxStructureFormat(StructureOutputFormat.GetFromEnum(StructureOutputFormatEnumType.SdmxV21StructureDocument));
                structureWriterManager.WriteStructures(sdmxObjects, outputFormat, outputStream);
                outputStream.Flush();
            }

            using var reader = output.OpenText();
            string fileInMemory = reader.ReadToEnd();
            Assert.False(fileInMemory.Contains("-draft"));
        }
    }
}