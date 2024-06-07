using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Engine;
using Org.Sdmxsource.Sdmx.Api.Factory;
using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
using Org.Sdmxsource.Sdmx.Api.Model.Data;
using Org.Sdmxsource.Sdmx.Api.Model.Header;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.Api.Model;
using Org.Sdmxsource.Sdmx.DataParser.Manager;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
using Org.Sdmxsource.Util.Io;
using Org.Sdmxsource.Sdmx.DataParser.Factory;
using Org.Sdmxsource.Sdmx.Structureparser.Builder.SuperObjects;
using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
using Org.Sdmxsource.Translator;
using System.Globalization;
using Estat.Sri.SdmxParseBase.Engine;

namespace GuideTests.Workshop2024
{
    [TestFixture]
    public class TestWriteCSV20
    {
        private static string STRUCTURE_FILES_DIRECTORY = "tests/v30/samples/";
        private string V30_DSD_MULTIPLE_MEASURES = "tests/v30/datastructure-3.0.xml";

        private static string V30_MULTI_MEASURE_COMPLEX_XL = "TestFiles/DSD30.xml";
        private readonly IReadableDataLocationFactory _dataLocationFactory = new ReadableDataLocationFactory();

        private static ISdmxObjects GetSdmxObjects(string fileName)
        {
            ISdmxObjects objects;
            var file = new FileInfo(fileName);
            IStructureParsingManager manager = new StructureParsingManager(SdmxSchemaEnumType.Null);
            using (var readable = new FileReadableDataLocation(file))
            {
                IStructureWorkspace structureWorkspace = manager.ParseStructures(readable);
                objects = structureWorkspace.GetStructureObjects(false);
            }

            return objects;
        }

        private static IHeader GetHeader(IDataStructureObject dataStructureObject)
        {
            IList<IDatasetStructureReference> structures = new List<IDatasetStructureReference> { new DatasetStructureReferenceCore(dataStructureObject.AsReference) };
            IList<IParty> receiver = new List<IParty> { new PartyCore(new List<ITextTypeWrapper>(), "ZZ9", new List<IContact>(), null) };
            var sender = new PartyCore(new List<ITextTypeWrapper> { new TextTypeWrapperImpl("en", "TEST SENDER", null) }, "ZZ1", null, null);
            IHeader header = new HeaderImpl(
                null,
                structures,
                null,
                DatasetAction.GetFromEnum(DatasetActionEnumType.Information),
                "TEST_DATAFLOW",
                "DATASET_ID",
                null,
                DateTime.Now,
                DateTime.Now,
                null,
                null,
                new List<ITextTypeWrapper> { new TextTypeWrapperImpl("en", "test header name", null) },
                new List<ITextTypeWrapper> { new TextTypeWrapperImpl("en", "source 1", null) },
                receiver,
                sender,
                true);
            return header;
        }



        private IDataWriterEngine GetCsvWriter(ISdmxObjects structureObjects, Stream writer)
        {
            var reportedComponents = new List<string>()
            {
                "ADJUSTMENT","STS_INDICATOR","DATASET_ATTRIBUTE","FREQ", "REF_AREA", "MEASURE_1","MEASURE_2","OBS_VALUE",
                "STS_ACTIVITY","STS_INSTITUTION","STS_BASE_YEAR","DECIMALS","COMPILATION","TIME_FORMAT","AVAILABILITY","TIME_PERIOD"
            };

            var dataType = DataType.GetFromEnum(DataEnumType.CsvV20);
            var csvOptions = new SdmxCsvOptions(null, reportedComponents, true) { CsvLabels = CsvLabels.GetFromEnum(CsvLabelsEnumType.Id) };
            var preferedLanguageTranslator = new PreferedLanguageTranslator(
                new List<CultureInfo>()
                {
                    CultureInfo.GetCultureInfo("it"),
                    CultureInfo.GetCultureInfo("fr"),
                    CultureInfo.GetCultureInfo("en")
                },
                new List<CultureInfo>()
                {
                    CultureInfo.GetCultureInfo("fr"),
                    CultureInfo.GetCultureInfo("en")
                },
                CultureInfo.GetCultureInfo("en"));
            var csvFormat = new SdmxCsvDataFormat(
                           new InMemorySdmxSuperObjectRetrievalManager(new SuperObjectsBuilder(), structureObjects)
                           , csvOptions
                           , preferedLanguageTranslator
                           , dataType
                           , new InMemoryRetrievalManager(structureObjects));
            return new DataWriterManager(new SdmxCsvDataWriterFactory()).GetDataWriterEngine(csvFormat, writer);
        }

        [Test]
        public void WriteSubFieldSeparator()
        {
            string mode = "writeSubFieldSeparator.csv";
            var structureObjects = GetSdmxObjects(V30_MULTI_MEASURE_COMPLEX_XL);
            var dataStructure = structureObjects.DataStructures.FirstOrDefault();
            var dataflow = structureObjects.Dataflows.FirstOrDefault();
            var datasetHeaderBean = new DatasetHeaderCore("SOME_DATASET_ID", DatasetAction.GetFromEnum(DatasetActionEnumType.Information), new DatasetStructureReferenceCore(dataStructure.AsReference)); var startTime = new DateTime(2005, 1, 1);


            List<IComplexNodeValue> complexNodes1 = new List<IComplexNodeValue>();

            ComplexNodeValue node1 = new ComplexNodeValue(typeof(string), "2.3", null);
            ComplexNodeValue node11 = new ComplexNodeValue(typeof(string), "NaN", null);
            complexNodes1.Add(node1);
            complexNodes1.Add(node11);
            var obsKeyValue1 = new KeyValueImpl("MEASURE_1", complexNodes1);

            using (Stream writer = File.Create(mode))
            using (IDataWriterEngine dataWriter = GetCsvWriter(structureObjects, writer))
            {
                var header = GetHeader(dataStructure);
                dataWriter.WriteHeader(header);
                dataWriter.StartDataset(dataflow, dataStructure, datasetHeaderBean);

                dataWriter.StartSeries();
                dataWriter.WriteSeriesKeyValue("FREQ", "M");
                dataWriter.WriteSeriesKeyValue("REF_AREA", "GR");
                dataWriter.WriteSeriesKeyValue("ADJUSTMENT", "N");
                dataWriter.WriteSeriesKeyValue("STS_INDICATOR", "PROD");
                dataWriter.WriteSeriesKeyValue("STS_ACTIVITY", "NS0030");
                dataWriter.WriteSeriesKeyValue("STS_INSTITUTION", "1");
                dataWriter.WriteSeriesKeyValue("STS_BASE_YEAR", "2000");
                dataWriter.WriteAttributeValue("TIME_FORMAT", "P1Y");
                dataWriter.WriteComplexAttributeValue(KeyValueImpl.BuildComplex("AVAILABILITY", "A", "B", "C"));

                dataWriter.WriteObservation("1999-M01");
                dataWriter.WriteMeasureValue("MEASURE_2", "123.456");
                dataWriter.WriteComplexMeasureValue(obsKeyValue1);
                writer.Flush();
            }

            var lines = File.ReadLines(mode).ToArray();
            Assert.AreEqual(2, lines.Length);
            Assert.That(lines[0].StartsWith("STRUCTURE[|];"), lines[0]);
            Assert.That(lines[0].Contains(";AVAILABILITY[];"), lines[0]);
            Assert.That(lines[0].Contains(";MEASURE_1[];"), lines[0]);
            Assert.That(lines[1].Contains(";A|B|C;"), lines[1]);
            Assert.That(lines[1].Contains(";2.3|NaN;"), lines[1]);

        }
        [Test]
        public void WriteMultipleMeasures()
        {

            // WRITE XML
            string mode = "multipleMeasures.csv";
            var structureObjects = GetSdmxObjects(V30_MULTI_MEASURE_COMPLEX_XL);
            var dataStructure = structureObjects.DataStructures.FirstOrDefault();
            var dataflow = structureObjects.Dataflows.FirstOrDefault();
            var datasetHeaderBean = new DatasetHeaderCore("SOME_DATASET_ID", DatasetAction.GetFromEnum(DatasetActionEnumType.Information), new DatasetStructureReferenceCore(dataStructure.AsReference)); var startTime = new DateTime(2005, 1, 1);


            List<IComplexNodeValue> complexNodes1 = new List<IComplexNodeValue>();

            ComplexNodeValue node1 = new ComplexNodeValue(typeof(string), "2.3", null);
            ComplexNodeValue node11 = new ComplexNodeValue(typeof(string), "NaN", null);
            complexNodes1.Add(node1);
            complexNodes1.Add(node11);
            var obsKeyValue1 = new KeyValueImpl("MEASURE_1", complexNodes1);

            List<IComplexNodeValue> complexNodes2 = new List<IComplexNodeValue>();

            ComplexNodeValue node2 = new ComplexNodeValue(typeof(string), "30000", null);
            ComplexNodeValue node22 = new ComplexNodeValue(typeof(string), "INF", null);
            complexNodes2.Add(node2);
            complexNodes2.Add(node22);



            var obsKeyValue2 = new KeyValueImpl("MEASURE_1", complexNodes2);

           

            using (Stream writer = File.Create(mode))
            using (IDataWriterEngine dataWriter = GetCsvWriter(structureObjects, writer))
            {

                var header = GetHeader(dataStructure);
                dataWriter.WriteHeader(header);
                dataWriter.StartDataset(dataflow, dataStructure, datasetHeaderBean);

                dataWriter.WriteComplexAttributeValue(KeyValueImpl.BuildComplex("DATASET_ATTRIBUTE", "1", "2", "3", "4"));

                dataWriter.StartGroup("Sibling");
                dataWriter.WriteGroupKeyValue("REF_AREA", "GR");
                dataWriter.WriteGroupKeyValue("ADJUSTMENT", "N");
                dataWriter.WriteGroupKeyValue("STS_INDICATOR", "PROD");
                dataWriter.WriteGroupKeyValue("STS_ACTIVITY", "NS0030");
                dataWriter.WriteGroupKeyValue("STS_INSTITUTION", "1");
                dataWriter.WriteGroupKeyValue("STS_BASE_YEAR", "2000");
                dataWriter.WriteAttributeValue("DECIMALS", "3");
                dataWriter.WriteComplexAttributeValue(KeyValueImpl.BuildComplex("COMPILATION", "Max Occurs=2", "1.1.2"));

                dataWriter.StartSeries();
                dataWriter.WriteSeriesKeyValue("FREQ", "M");
                dataWriter.WriteSeriesKeyValue("REF_AREA", "GR");
                dataWriter.WriteSeriesKeyValue("ADJUSTMENT", "N");
                dataWriter.WriteSeriesKeyValue("STS_INDICATOR", "PROD");
                dataWriter.WriteSeriesKeyValue("STS_ACTIVITY", "NS0030");
                dataWriter.WriteSeriesKeyValue("STS_INSTITUTION", "1");
                dataWriter.WriteSeriesKeyValue("STS_BASE_YEAR", "2000");
                dataWriter.WriteAttributeValue("TIME_FORMAT", "P1Y");
                dataWriter.WriteComplexAttributeValue(KeyValueImpl.BuildComplex("AVAILABILITY", "A", "B", "C"));

                dataWriter.WriteObservation("1999-M01");
                dataWriter.WriteMeasureValue("MEASURE_2", "123.456");
                dataWriter.WriteComplexMeasureValue(obsKeyValue1);

                dataWriter.WriteObservation("2000-M03");
                dataWriter.WriteMeasureValue("MEASURE_2", "13.456");
                dataWriter.WriteComplexMeasureValue(obsKeyValue2);

                dataWriter.StartSeries();
                dataWriter.WriteSeriesKeyValue("FREQ", "M");
                dataWriter.WriteSeriesKeyValue("REF_AREA", "IT");
                dataWriter.WriteSeriesKeyValue("ADJUSTMENT", "N");
                dataWriter.WriteSeriesKeyValue("STS_INDICATOR", "PROD");
                dataWriter.WriteSeriesKeyValue("STS_ACTIVITY", "NS0030");
                dataWriter.WriteSeriesKeyValue("STS_INSTITUTION", "1");
                dataWriter.WriteSeriesKeyValue("STS_BASE_YEAR", "2000");
                dataWriter.WriteAttributeValue("TIME_FORMAT", "P1Y");

                // start observation
                dataWriter.WriteObservation("2002-M01");

                // write measure 2
                dataWriter.WriteMeasureValue("MEASURE_2", "123.456");
                // write measure 1
                dataWriter.WriteMeasureValue("MEASURE_1", "34.567");


            }
        }
    }
}
