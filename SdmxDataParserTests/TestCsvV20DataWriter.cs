using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Engine;
using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
using Org.Sdmxsource.Sdmx.Api.Model;
using Org.Sdmxsource.Sdmx.Api.Model.Header;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.DataParser.Factory;
using Org.Sdmxsource.Sdmx.DataParser.Manager;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Structureparser.Builder.SuperObjects;
using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
using Org.Sdmxsource.Sdmx.Util.Objects.Container;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using Org.Sdmxsource.Translator;
using Org.Sdmxsource.Util.Io;

namespace SdmxDataParserTests;

[TestFixture]
public class TestCsvV20DataWriter {
    [Test]
    public void ShouldSupportArrayAttributesAtSeries()
    {
        var sdmxObjects = GetSdmxObjects(Path.Combine("tests", "v30", "SSTSCONS_PROD_M_TUTORIAL-3.0.0.xml"));

        var objectRetrievalManager = new InMemoryRetrievalManager(sdmxObjects);
        // ESTAT+SSTSCONS_PROD_M_TUTORIAL+3.0.0
        var dataflow = objectRetrievalManager.GetMaintainableObject<IDataflowObject>(new MaintainableRefObjectImpl("ESTAT", "SSTSCONS_PROD_M_TUTORIAL", "3.0.0"));
        var dsd = objectRetrievalManager.GetMaintainableObject<IDataStructureObject>(dataflow.DataStructureRef);

        Assume.That(dataflow, Is.Not.Null);
        Assume.That(dsd, Is.Not.Null);
        // WRITE XML
        string mode = "tests/Data/ShouldSupportArrayAttributesAtSeries-timeperiod.csv";
        var preferedLanguageTranslator = new BestMatchLanguageTranslator(
             new List<CultureInfo>() { CultureInfo.GetCultureInfo("it-IT"), CultureInfo.GetCultureInfo("fr"), CultureInfo.GetCultureInfo("en-US") },
             sdmxObjects,
             CultureInfo.GetCultureInfo("en"));

        var dataType = DataType.GetFromEnum(DataEnumType.Json20);

        var sdmxJsonFormat = new SdmxCsvDataFormat(
            new InMemorySdmxSuperObjectRetrievalManager(new SuperObjectsBuilder(), sdmxObjects),
            new SdmxCsvOptions(requestedComponentIds: dsd.Components.Select(c => c.Id).ToList()),
            preferedLanguageTranslator,
            DataType.GetFromEnum(DataEnumType.CsvV20),
            new InMemoryRetrievalManager(sdmxObjects)
        );
        var datasetHeaderBean = new DatasetHeaderCore("SOME_DATASET_ID",
            DatasetAction.GetFromEnum(DatasetActionEnumType.Information),
            new DatasetStructureReferenceCore(dsd.AsReference));

        var dataWriterManager = new DataWriterManager(new SdmxCsvDataWriterFactory());
        using (Stream writer = File.Create(mode))
        using (IDataWriterEngine dataWriter = dataWriterManager.GetDataWriterEngine(sdmxJsonFormat, writer))
        {

            var header = GetHeader(dsd);
            dataWriter.WriteHeader(header);
            dataWriter.StartDataset(dataflow, dsd, datasetHeaderBean);

            dataWriter.StartGroup("Sibling");
            dataWriter.WriteGroupKeyValue("REF_AREA", "IT");
            dataWriter.WriteGroupKeyValue("ADJUSTMENT", "C");
            dataWriter.WriteGroupKeyValue("STS_INDICATOR", "TOVD");
            dataWriter.WriteGroupKeyValue("STS_ACTIVITY", "NS0040");
            dataWriter.WriteGroupKeyValue("STS_INSTITUTION", "1");
            dataWriter.WriteGroupKeyValue("STS_BASE_YEAR", "2000");
            dataWriter.WriteAttributeValue("DECIMALS", "2");
            dataWriter.WriteAttributeValue("TITLE_COMPL", "Elements of the full national etc.");
            dataWriter.WriteAttributeValue("UNIT_MULT", "0");

            dataWriter.StartGroup("Sibling");
            dataWriter.WriteGroupKeyValue("REF_AREA", "IT");
            dataWriter.WriteGroupKeyValue("ADJUSTMENT", "C");
            dataWriter.WriteGroupKeyValue("STS_INDICATOR", "TOVT");
            dataWriter.WriteGroupKeyValue("STS_ACTIVITY", "NS0040");
            dataWriter.WriteGroupKeyValue("STS_INSTITUTION", "1");
            dataWriter.WriteGroupKeyValue("STS_BASE_YEAR", "2000");
            dataWriter.WriteAttributeValue("DECIMALS", "2");
            dataWriter.WriteAttributeValue("TITLE_COMPL", "Elements of the full national etc.");
            dataWriter.WriteAttributeValue("UNIT_MULT", "0");

            dataWriter.StartGroup("Sibling");
            dataWriter.WriteGroupKeyValue("REF_AREA", "IT");
            dataWriter.WriteGroupKeyValue("ADJUSTMENT", "S");
            dataWriter.WriteGroupKeyValue("STS_INDICATOR", "PROD");
            dataWriter.WriteGroupKeyValue("STS_ACTIVITY", "NS0021");
            dataWriter.WriteGroupKeyValue("STS_INSTITUTION", "1");
            dataWriter.WriteGroupKeyValue("STS_BASE_YEAR", "2000");
            dataWriter.WriteAttributeValue("DECIMALS", "2");
            dataWriter.WriteAttributeValue("TITLE_COMPL", "Elements of the full national etc.");
            dataWriter.WriteAttributeValue("UNIT_MULT", "0");

            dataWriter.StartGroup("Sibling");
            dataWriter.WriteGroupKeyValue("REF_AREA", "IT");
            dataWriter.WriteGroupKeyValue("ADJUSTMENT", "W");
            dataWriter.WriteGroupKeyValue("STS_INDICATOR", "PROD");
            dataWriter.WriteGroupKeyValue("STS_ACTIVITY", "NS0020");
            dataWriter.WriteGroupKeyValue("STS_INSTITUTION", "1");
            dataWriter.WriteGroupKeyValue("STS_BASE_YEAR", "2000");
            dataWriter.WriteAttributeValue("DECIMALS", "2");
            dataWriter.WriteAttributeValue("TITLE_COMPL", "Elements of the full national etc.");
            dataWriter.WriteAttributeValue("UNIT_MULT", "0");

            dataWriter.StartGroup("Sibling");
            dataWriter.WriteGroupKeyValue("REF_AREA", "IT");
            dataWriter.WriteGroupKeyValue("ADJUSTMENT", "W");
            dataWriter.WriteGroupKeyValue("STS_INDICATOR", "TOVD");
            dataWriter.WriteGroupKeyValue("STS_ACTIVITY", "NS0050");
            dataWriter.WriteGroupKeyValue("STS_INSTITUTION", "1");
            dataWriter.WriteGroupKeyValue("STS_BASE_YEAR", "2000");
            dataWriter.WriteAttributeValue("DECIMALS", "2");
            dataWriter.WriteAttributeValue("TITLE_COMPL", "Elements of the full national etc.");
            dataWriter.WriteAttributeValue("UNIT_MULT", "0");

            dataWriter.StartGroup("Sibling");
            dataWriter.WriteGroupKeyValue("REF_AREA", "IT");
            dataWriter.WriteGroupKeyValue("ADJUSTMENT", "W");
            dataWriter.WriteGroupKeyValue("STS_INDICATOR", "TOVT");
            dataWriter.WriteGroupKeyValue("STS_ACTIVITY", "NS0030");
            dataWriter.WriteGroupKeyValue("STS_INSTITUTION", "1");
            dataWriter.WriteGroupKeyValue("STS_BASE_YEAR", "2000");
            dataWriter.WriteAttributeValue("DECIMALS", "2");
            dataWriter.WriteAttributeValue("TITLE_COMPL", "Elements of the full national etc.");
            dataWriter.WriteAttributeValue("UNIT_MULT", "0");

            dataWriter.StartSeries();
            dataWriter.WriteSeriesKeyValue("FREQ", "M");
            dataWriter.WriteSeriesKeyValue("REF_AREA", "IT");
            dataWriter.WriteSeriesKeyValue("ADJUSTMENT", "C");
            dataWriter.WriteSeriesKeyValue("STS_INDICATOR", "TOVD");
            dataWriter.WriteSeriesKeyValue("STS_ACTIVITY", "NS0040");
            dataWriter.WriteSeriesKeyValue("STS_INSTITUTION", "1");
            dataWriter.WriteSeriesKeyValue("STS_BASE_YEAR", "2000");
            dataWriter.WriteAttributeValue("AVAILABILITY", "A");
            dataWriter.WriteAttributeValue("BREAKS", "BREAK_1");
            dataWriter.WriteAttributeValue("COLLECTION", "A");
            dataWriter.WriteAttributeValue("TIME_FORMAT", "P1M");

            dataWriter.WriteComplexAttributeValue(KeyValueImpl.BuildWithArray("UNIT_INDEX_BASE", "IT"));

            dataWriter.WriteObservation("2005-01");
            dataWriter.WriteMeasureValue("MEASURE1", "1.1");
            dataWriter.WriteMeasureValue("MEASURE2", "2");
            dataWriter.WriteComplexMeasureValue(KeyValueImpl.BuildWithArray("MEASURE_ARRAY", "1.1", "2"));
            dataWriter.WriteAttributeValue("OBS_CONF", "F");
            dataWriter.WriteComplexAttributeValue(KeyValueImpl.BuildWithArray("OBS_STATUS", "F", "H", "L"));

            dataWriter.WriteObservation("2005-02");
            dataWriter.WriteMeasureValue("MEASURE1", "2.2");
            dataWriter.WriteMeasureValue("MEASURE2", "2");
            dataWriter.WriteComplexMeasureValue(KeyValueImpl.BuildWithArray("MEASURE_ARRAY", "2.2", "2"));
            dataWriter.WriteAttributeValue("OBS_CONF", "F");
            dataWriter.WriteComplexAttributeValue(KeyValueImpl.BuildWithArray("OBS_STATUS", "F", "H", "L"));
        }
        var expected = new Queue<string>(
            [
                "STRUCTURE[;],STRUCTURE_ID,ACTION,FREQ,REF_AREA,ADJUSTMENT,STS_INDICATOR,STS_ACTIVITY,STS_INSTITUTION,STS_BASE_YEAR,TIME_PERIOD,MEASURE1,MEASURE2,MEASURE_ARRAY[],OBS_COM[],OBS_CONF,OBS_PRE_BREAK,OBS_STATUS[],AVAILABILITY,BREAKS,COLLECTION,DOM_SER_IDS,TIME_FORMAT,UNIT_INDEX_BASE[],COMPILATION,COVERAGE,DECIMALS,NAT_TITLE,SOURCE_AGENCY,SOURCE_PUB,TITLE[],TITLE_COMPL,UNIT,UNIT_MULT",
                "DATAFLOW,ESTAT:SSTSCONS_PROD_M_TUTORIAL(3.0.0),I,,IT,C,TOVD,NS0040,1,2000,,,,,,,,,,,,,,,,,2,,,,,Elements of the full national etc.,,0",
                "DATAFLOW,ESTAT:SSTSCONS_PROD_M_TUTORIAL(3.0.0),I,,IT,C,TOVT,NS0040,1,2000,,,,,,,,,,,,,,,,,2,,,,,Elements of the full national etc.,,0",
                "DATAFLOW,ESTAT:SSTSCONS_PROD_M_TUTORIAL(3.0.0),I,,IT,S,PROD,NS0021,1,2000,,,,,,,,,,,,,,,,,2,,,,,Elements of the full national etc.,,0",
                "DATAFLOW,ESTAT:SSTSCONS_PROD_M_TUTORIAL(3.0.0),I,,IT,W,PROD,NS0020,1,2000,,,,,,,,,,,,,,,,,2,,,,,Elements of the full national etc.,,0",
                "DATAFLOW,ESTAT:SSTSCONS_PROD_M_TUTORIAL(3.0.0),I,,IT,W,TOVD,NS0050,1,2000,,,,,,,,,,,,,,,,,2,,,,,Elements of the full national etc.,,0",
                "DATAFLOW,ESTAT:SSTSCONS_PROD_M_TUTORIAL(3.0.0),I,,IT,W,TOVT,NS0030,1,2000,,,,,,,,,,,,,,,,,2,,,,,Elements of the full national etc.,,0",
                "DATAFLOW,ESTAT:SSTSCONS_PROD_M_TUTORIAL(3.0.0),I,M,IT,C,TOVD,NS0040,1,2000,2005-01,1.1,2,1.1;2,,F,,F;H;L,A,BREAK_1,A,,P1M,IT,,,2,,,,,Elements of the full national etc.,,0",
                "DATAFLOW,ESTAT:SSTSCONS_PROD_M_TUTORIAL(3.0.0),I,M,IT,C,TOVD,NS0040,1,2000,2005-02,2.2,2,2.2;2,,F,,F;H;L,A,BREAK_1,A,,P1M,IT,,,2,,,,,Elements of the full national etc.,,0",
            ]
        );

        using (var reader = File.OpenText(mode))
        {
            string line = null;
            while ((line = reader.ReadLine()) != null)
            {
                var expectedLine = expected.Dequeue();
                Assert.AreEqual(expectedLine, line);
            }
        }
        Assert.IsEmpty(expected);
    }
    /// <summary>
    /// Gets the SDMX objects.
    /// </summary>
    /// <returns>The <see cref="ISdmxObjects"/>.</returns>
    private static ISdmxObjects GetSdmxObjects(string path)
        {
            ISdmxObjects objects = new SdmxObjectsImpl();
            
            foreach (var filename in path.Split('|'))
            {
                IStructureParsingManager manager = new StructureParsingManager(SdmxSchemaEnumType.Null);
                using (var readable = new FileReadableDataLocation(new FileInfo(filename)))
                {
                    IStructureWorkspace structureWorkspace = manager.ParseStructures(readable);
                    objects.Merge(structureWorkspace.GetStructureObjects(false));
                }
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
}