using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.DataParser.Engine;
using Org.Sdmxsource.Sdmx.DataParser.Factory;
using Org.Sdmxsource.Sdmx.DataParser.Manager;
using Org.Sdmxsource.Sdmx.DataParser.Transform;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data;
using Org.Sdmxsource.Sdmx.Structureparser.Builder.SuperObjects;
using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
using Org.Sdmxsource.Translator;
using Org.Sdmxsource.Util.Io;

namespace SdmxDataParserTests
{
    [TestFixture]
    public class DataTransformToCSV
    {
        private StructureParsingManager _structureParsingManager = new StructureParsingManager();
        

        [Test]
        public void ShouldTransformToCsv20ForDsdWithMultipleMeasures()
        {
            ISdmxObjects sdmxBeans = null;
            using (
                var readable =
                    new FileReadableDataLocation("tests/v30/SSTSCONS_PROD_M_TUTORIAL-3.0.0.xml"))
            {
                var structureWorkspace = _structureParsingManager.ParseStructures(readable);
                sdmxBeans = structureWorkspace.GetStructureObjects(false);
            }
            var dsd = sdmxBeans.DataStructures.First();
            var dataParseManager = new DataParseManager(new DataReaderManager(), new DataReaderWriterTransform(dsd,true),
                new DataWriterManager(new SdmxCsvDataWriterFactory()), new StructureParsingManager(),
                new WriteableDataLocationFactory());

            var sdmxObjectRetrievalManager = new InMemoryRetrievalManager(sdmxBeans);
            var superObjects = new SuperObjectsBuilder().Build(sdmxBeans, null, sdmxObjectRetrievalManager);
            ITranslator translator =
                new PreferedLanguageTranslator(
                    new List<CultureInfo>
                    {
                        CultureInfo.GetCultureInfo("en")
                    },
                    superObjects.AllMaintainables.SelectMany(o => o.Names.Keys).ToList(),
                    CultureInfo.GetCultureInfo("en"));

            var requestedComponentIds = new List<string>();

            foreach (var dim in dsd.Components)
            {
                requestedComponentIds.Add(dim.Id);
            }

            var csvDataFormat =
            new SdmxCsvDataFormat(new InMemorySdmxSuperObjectRetrievalManager(superObjects),
            new SdmxCsvOptionsWithDelimiter(Encoding.UTF8, requestedComponentIds, false, false, false, ","),
                translator, DataType.GetFromEnum(DataEnumType.CsvV20));
            var fileReadableDataLocation = new FileReadableDataLocation("tests/Data/V30/SSTSCONS_PROD_M_TUTORIAL+3.0.0+ESTAT_data.xml");
            var file = Path.GetTempFileName();
            using (var stream = File.Create(file))
            {
                dataParseManager.PerformTransform(fileReadableDataLocation, stream, csvDataFormat,
                    dsd, sdmxBeans.Dataflows.First());
                IReportedDateEngine reportedDateEngine = new ReportedDateEngine();
                var sdmxDataReaderFactory = new SdmxDataReaderFactory(new DataInformationManager(new FixedConceptEngine(), reportedDateEngine), null);
                using (var dataReaderEngine = sdmxDataReaderFactory.GetDataReaderEngine(new FileReadableDataLocation(file), sdmxBeans.DataStructures.First(), null))
                {
                    Assert.NotNull(dataReaderEngine);
                    Assert.IsTrue(dataReaderEngine.MoveNextDataset());
                    bool found = false;

                    while (dataReaderEngine.MoveNextKeyable())
                    {
                        if (dataReaderEngine.CurrentKey.Series)
                        {
                            while (dataReaderEngine.MoveNextObservation())
                            {
                                if (!string.IsNullOrEmpty(dataReaderEngine.CurrentObservation.ObservationValue))
                                {
                                    Assert.AreEqual(dataReaderEngine.CurrentObservation.GetMeasure("MEASURE1").Code, "1.1");
                                    Assert.AreEqual(dataReaderEngine.CurrentObservation.GetMeasure("MEASURE2").Code, "1.1");
                                    var measureValue = dataReaderEngine.CurrentObservation.GetMeasure("MEASURE_ARRAY");
                                    var measureString = measureValue.ComplexNodeValues.Select(x => x.Code).Aggregate((x, y) => x + ";" + y);
                                    Assert.AreEqual(measureString, "58;77");
                                    found = true;
                                    break;
                                }
                            }
                        }

                        if (found)
                            break;
                    }
                }
            }

        }

        [Test]
        public void ShouldTransformToCsv20ForDsd30WithoutMultipleMeasures()
        {
            ISdmxObjects sdmxBeans = null;
            using (
                var readable =
                    new FileReadableDataLocation("tests/v30/ESTAT_STS_2.0.xml"))
            {
                var structureWorkspace = _structureParsingManager.ParseStructures(readable);
                sdmxBeans = structureWorkspace.GetStructureObjects(false);
            }
            var dsd = sdmxBeans.DataStructures.First();
            var dataParseManager = new DataParseManager(new DataReaderManager(), new DataReaderWriterTransform(dsd, true),
                new DataWriterManager(new SdmxCsvDataWriterFactory()), new StructureParsingManager(),
                new WriteableDataLocationFactory());

            var sdmxObjectRetrievalManager = new InMemoryRetrievalManager(sdmxBeans);
            var superObjects = new SuperObjectsBuilder().Build(sdmxBeans, null, sdmxObjectRetrievalManager);
            ITranslator translator =
                new PreferedLanguageTranslator(
                    new List<CultureInfo>
                    {
                        CultureInfo.GetCultureInfo("en")
                    },
                    superObjects.AllMaintainables.SelectMany(o => o.Names.Keys).ToList(),
                    CultureInfo.GetCultureInfo("en"));

            var requestedComponentIds = new List<string>();

            foreach (var dim in dsd.Components)
            {
                requestedComponentIds.Add(dim.Id);
            }

            var csvDataFormat =
            new SdmxCsvDataFormat(new InMemorySdmxSuperObjectRetrievalManager(superObjects),
            new SdmxCsvOptionsWithDelimiter(Encoding.UTF8, requestedComponentIds, false, false, false, ","),
                translator, DataType.GetFromEnum(DataEnumType.CsvV20));
            var fileReadableDataLocation = new FileReadableDataLocation("tests/Data/V30/SSTSCONS_PROD_M_TUTORIAL+2.0+ESTAT_data.xml");

            var file = Path.GetTempFileName();
            using (var stream = File.Create(file))
            {
                dataParseManager.PerformTransform(fileReadableDataLocation, stream, csvDataFormat,
                    dsd, sdmxBeans.Dataflows.First());
                IReportedDateEngine reportedDateEngine = new ReportedDateEngine();
                var sdmxDataReaderFactory = new SdmxDataReaderFactory(new DataInformationManager(new FixedConceptEngine(), reportedDateEngine), null);
                using (var dataReaderEngine = sdmxDataReaderFactory.GetDataReaderEngine(new FileReadableDataLocation(file), sdmxBeans.DataStructures.First(), null))
                {
                    Assert.NotNull(dataReaderEngine);
                    Assert.IsTrue(dataReaderEngine.MoveNextDataset());
                    bool found = false;

                    while (dataReaderEngine.MoveNextKeyable())
                    {
                        if (dataReaderEngine.CurrentKey.Series)
                        {
                            while (dataReaderEngine.MoveNextObservation())
                            {
                                if (!string.IsNullOrEmpty(dataReaderEngine.CurrentObservation.ObservationValue))
                                {
                                    // we reached the first obs value
                                    Assert.AreEqual("1.1", dataReaderEngine.CurrentObservation.ObservationValue);
                                    Assert.AreEqual("2005-01", dataReaderEngine.CurrentObservation.ObsTime);
                                    found = true;
                                    break;
                                }
                            }
                        }

                        if (found)
                            break;
                    }
                }
            }

        }


        [Test]
        public void ShouldTransformToCsv20ForDsdPriorTo30()
        {
            ISdmxObjects sdmxBeans = null;
            using (
                var readable =
                    new FileReadableDataLocation("tests/v21/ESTAT_STS_22_with_dependencies.xml"))
            {
                var structureWorkspace = _structureParsingManager.ParseStructures(readable);
                sdmxBeans = structureWorkspace.GetStructureObjects(false);
            }
            var dsd = sdmxBeans.DataStructures.First();
            var dataParseManager = new DataParseManager(new DataReaderManager(), new DataReaderWriterTransform(dsd, true),
                new DataWriterManager(new SdmxCsvDataWriterFactory()), new StructureParsingManager(),
                new WriteableDataLocationFactory());

            var sdmxObjectRetrievalManager = new InMemoryRetrievalManager(sdmxBeans);
            var superObjects = new SuperObjectsBuilder().Build(sdmxBeans, null, sdmxObjectRetrievalManager);
            ITranslator translator =
                new PreferedLanguageTranslator(
                    new List<CultureInfo>
                    {
                        CultureInfo.GetCultureInfo("en")
                    },
                    superObjects.AllMaintainables.SelectMany(o => o.Names.Keys).ToList(),
                    CultureInfo.GetCultureInfo("en"));

            var requestedComponentIds = new List<string>();

            foreach (var dim in dsd.Components)
            {
                requestedComponentIds.Add(dim.Id);
            }

            var csvDataFormat =
            new SdmxCsvDataFormat(new InMemorySdmxSuperObjectRetrievalManager(superObjects),
            new SdmxCsvOptionsWithDelimiter(Encoding.UTF8, requestedComponentIds, false, false, false, ","),
                translator, DataType.GetFromEnum(DataEnumType.CsvV20));
            var fileReadableDataLocation = new FileReadableDataLocation("tests/Data/ESTAT+STSCONS_UPDATE_FROM_DDB+1.0_data.xml");

            var file = Path.GetTempFileName();
            using (var stream = File.Create(file))
            {
                dataParseManager.PerformTransform(fileReadableDataLocation, stream, csvDataFormat,
                    dsd, sdmxBeans.Dataflows.First(x=>x.Id == "STSCONS_UPDATE_FROM_DDB"));
                IReportedDateEngine reportedDateEngine = new ReportedDateEngine();
                var sdmxDataReaderFactory = new SdmxDataReaderFactory(new DataInformationManager(new FixedConceptEngine(), reportedDateEngine), null);
                using (var dataReaderEngine = sdmxDataReaderFactory.GetDataReaderEngine(new FileReadableDataLocation(file), sdmxBeans.DataStructures.First(), null))
                {
                    Assert.NotNull(dataReaderEngine);
                    Assert.IsTrue(dataReaderEngine.MoveNextDataset());
                    bool found = false;

                    while (dataReaderEngine.MoveNextKeyable())
                    {
                        if (dataReaderEngine.CurrentKey.Series)
                        {
                            while (dataReaderEngine.MoveNextObservation())
                            {
                                if (!string.IsNullOrEmpty(dataReaderEngine.CurrentObservation.ObservationValue))
                                {
                                    // we reached the first obs value
                                    Assert.AreEqual("1.51", dataReaderEngine.CurrentObservation.ObservationValue);
                                    Assert.AreEqual("2006", dataReaderEngine.CurrentObservation.ObsTime);
                                    found = true;
                                    break;
                                }
                            }
                        }

                        if (found)
                            break;
                    }
                }
            }

        }
    }
}
