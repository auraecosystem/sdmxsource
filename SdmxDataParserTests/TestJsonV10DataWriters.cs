// -----------------------------------------------------------------------
// <copyright file="TestDataWriters.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxDataParserTests.
//     SdmxDataParserTests is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxDataParserTests is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxDataParserTests.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace SdmxDataParserTests
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Text;

    using Newtonsoft.Json.Linq;
    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.DataParser.Engine;
    using Org.Sdmxsource.Sdmx.DataParser.Factory;
    using Org.Sdmxsource.Sdmx.DataParser.Manager;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.SuperObjects;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
    using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Translator;
    using Org.Sdmxsource.Util.Io;
    using Org.Sdmxsource.Util.Extensions;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;

    /// <summary>
    ///     Test unit for SDMX Data Writers
    /// </summary>
    [TestFixture]
    public class TestJsonV10DataWriters
    {
        #region Public Methods and Operators

        /// <summary>
        /// 
        /// </summary>
        [TestCase("tests/v21/264D_264_SALDI+2.1.xml", "tests/Data/264D_264_SALDI_generic.xml")]
        [TestCase("tests/v21/264D_264_SALDI2_ATTRIBUTE_TEST.xml", "tests/Data/test_264D_264_SALDI2_2-generic_output.xml")]
        [TestCase("tests/v21/264D_264_SALDI2_ATTRIBUTE_TEST.xml", "tests/Data/test_264D_264_SALDI2_2-generic_output.flat.xml")]
        [TestCase("tests/v21/264D_264_SALDI2_ATTRIBUTE_TEST.xml", "tests/Data/test_264D_264_SALDI2_2-generic_output.series.xml")]
        public void TestJsonV10DataWriterEngine(string dsdFile, string dataFile)
        {
            DataType dataType = DataType.GetFromEnum(DataEnumType.Json10);
            ISdmxObjects sdmxObjects = GetSdmxObjects(dsdFile);
            IDataStructureObject dsd = sdmxObjects.DataStructures.First();

            var dataWriterManager = new DataWriterManager(new SdmxJsonDataWriterFactory());
            var fileName = dataFile.Replace(".xml",".json");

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

            var sdmxDataReaderFactory = new SdmxDataReaderFactory(new DataInformationManager(new FixedConceptEngine(), new ReportedDateEngine()), null);
            IReadableDataLocationFactory _factory = new ReadableDataLocationFactory();
            int seriesCount = 0, observationCount = 0;

            using (var sourceData = _factory.GetReadableDataLocation(new FileInfo(dataFile)))
            {
                using (var dataReaderEngine = sdmxDataReaderFactory.GetDataReaderEngine(sourceData, dsd, null))
                {
                    using (Stream writer = File.Create(fileName))
                    {
                        using (IDataWriterEngine dataWriter = dataWriterManager.GetDataWriterEngine(
                            new SdmxJsonDataFormat(new InMemorySdmxSuperObjectRetrievalManager(new SuperObjectsBuilder(), sdmxObjects),
                                dataType,
                                Encoding.UTF8,
                                preferedLanguageTranslator),
                            writer))
                        {
                            dataWriter.WriteHeader(dataReaderEngine.Header);

                            IDatasetStructureReference dsRef = new DatasetStructureReferenceCore("Test", dsd.AsReference, null, null, dataReaderEngine.Header.Structures.First().DimensionAtObservation); //"TIME_PERIOD"
                            IDatasetHeader datasetHeader = new DatasetHeaderCore("DS12345", DatasetActionEnumType.Information, dsRef);

                            dataWriter.StartDataset(null, dsd, datasetHeader, null);

                            //--
                            if (dataReaderEngine.MoveNextDataset())
                            {
                                dataWriter.StartSeries();

                                while (dataReaderEngine.MoveNextKeyable())
                                {
                                    IKeyable currentKey = dataReaderEngine.CurrentKey;
                                    
                                    if (currentKey.Series)
                                    {
                                        seriesCount++;

                                        foreach (var kv in currentKey.Key)
                                        {
                                            dataWriter.WriteSeriesKeyValue(kv.Concept, kv.Code);
                                        }

                                        while (dataReaderEngine.MoveNextObservation())
                                        {
                                            observationCount++;
                                            IObservation currentObservation = dataReaderEngine.CurrentObservation;
                                            
                                            dataWriter.WriteObservation(DimensionObject.TimeDimensionFixedId, currentObservation.ObsTime, currentObservation.ObservationValue);

                                            foreach (var att in currentObservation.Attributes)
                                            {
                                                dataWriter.WriteAttributeValue(att.Concept, att.Code);
                                            }
                                        }
                                    }

                                }
                            }

                            dataWriter.Close();
                        }
                    }
                }
            }

            //Todo: TESTS!!!
            //JObject result = JObject.Parse(File.ReadAllText(fileName), new JsonLoadSettings() { LineInfoHandling = LineInfoHandling.Ignore });

            //VerifyJsonResult(result);

            //VerifyJObject("\"Information\"", result, "data.dataSets[0].action");
            //VerifyJObject("[1,null,0]", result, "data.dataSets[0].observations.0:0:0");
            //VerifyJObject("[2,null,0]", result, "data.dataSets[0].observations.0:0:1");
            //VerifyJObject("[3,0,0]", result, "data.dataSets[0].observations.0:0:2");

            //VerifyJObject("\"Dataset general public avec Flag\"", result, "data.structure.name.fr");
            //VerifyJObject("\"FR description\"", result, "data.structure.description.fr");
            //VerifyJObject("{\"id\":\"LOCATION\",\"name\":\"Pays\",\"keyPosition\":0,\"role\":null,\"values\":[{\"id\":\"FRA\",\"name\":\"France\"}]}",
            //    result, "data.structure.dimensions.observation[0]");
            //VerifyJObject("{\"id\":\"SUBJECT\",\"name\":\"Sujet\",\"keyPosition\":1,\"role\":null,\"values\":[{\"id\":\"SUB1\",\"name\":\"Sujet 1\"}]}",
            //    result, "data.structure.dimensions.observation[1]");
            //VerifyJObject("{\"id\":\"TIME_PERIOD\",\"name\":\"Temps\",\"keyPosition\":2,\"role\":\"time\",\"values\":[{\"start\":\"2000-01-01T00:00:00\",\"end\":\"2000-12-31T23:59:59\",\"id\":\"2000\",\"name\":\"2000\"},{\"start\":\"2001-01-01T00:00:00\",\"end\":\"2001-12-31T23:59:59\",\"id\":\"2001\",\"name\":\"2001\"},{\"start\":\"2002-01-01T00:00:00\",\"end\":\"2002-12-31T23:59:59\",\"id\":\"2002\",\"name\":\"2002\"}]}",
            //    result, "data.structure.dimensions.observation[2]");
            //VerifyJObject("{\"id\":\"CURRENCY\",\"name\":\"Devise\",\"role\":null,\"values\":[{\"id\":\"EUR\",\"name\":\"Euro\"}]}",
            //    result, "data.structure.attributes.dataSet[0]");
            //VerifyJObject("{\"id\":\"OBS_STATUS\",\"name\":\"Observation Status\",\"role\":null,\"values\":[{\"id\":\"E\",\"name\":\"Estimated value\"}]}",
            //    result, "data.structure.attributes.observation[0]");
            //VerifyJObject("{\"id\":\"TIME_FORMAT\",\"name\":\"Time Format\",\"role\":null,\"values\":[{\"id\":\"P1Y\",\"name\":\"Annual\"}]}",
            //    result, "data.structure.attributes.observation[1]");
        }

        [Test]
        public void TestFlatWithoutTimeJsonV10DataWriterEngine()
        {
            DataType dataType = DataType.GetFromEnum(DataEnumType.Json10);
            ISdmxObjects sdmxObjects = GetSdmxObjects("tests/v20/GENERAL_DATASET_WITH_FLAG_WITHOUT_TIME.xml");
            IDataStructureObject dataStructureObject = sdmxObjects.DataStructures.First();
            var dataWriterManager = new DataWriterManager(new SdmxJsonDataWriterFactory());
            var fileName = "testFlatWithoutTimeV10.json";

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

            using (Stream writer = File.Create(fileName))
            {
                using (IDataWriterEngine dataWriter = dataWriterManager.GetDataWriterEngine(
                    new SdmxJsonDataFormat(new InMemorySdmxSuperObjectRetrievalManager(new SuperObjectsBuilder(), sdmxObjects),
                        dataType,
                        Encoding.UTF8,
                        preferedLanguageTranslator),
                    writer))
                {
                    dataWriter.WriteHeader(sdmxObjects.Header);

                    IDatasetStructureReference dsRef = new DatasetStructureReferenceCore("Test", dataStructureObject.AsReference, null, null, DatasetStructureReference.AllDimensions);
                    IDatasetHeader datasetHeader = new DatasetHeaderCore("DS12345", DatasetActionEnumType.Information, dsRef);
                    dataWriter.StartDataset(null, dataStructureObject, datasetHeader);

                    dataWriter.StartSeries();

                    dataWriter.WriteSeriesKeyValue("LOCATION", "FRA");
                    dataWriter.WriteSeriesKeyValue("SUBJECT", "SUB1");
                    dataWriter.WriteObservation("LOCATION", "FRA", "1");

                    dataWriter.WriteSeriesKeyValue("LOCATION", "FRA");
                    dataWriter.WriteSeriesKeyValue("SUBJECT", "SUB2");
                    dataWriter.WriteObservation("LOCATION", "FRA", "2");

                    dataWriter.Close();
                }
            }

            JObject result = JObject.Parse(File.ReadAllText(fileName), new JsonLoadSettings() { LineInfoHandling = LineInfoHandling.Ignore });

            VerifyJsonResult(result);

            VerifyJObject("\"Information\"", result, "dataSets[0].action");
            VerifyJObject("[1,null]", result, "dataSets[0].observations.0:0");
            VerifyJObject("[2,null]", result, "dataSets[0].observations.0:1");

            VerifyJObject("\"Dataset general public avec Flag\"", result, "structure.name");
            VerifyJObject("\"FR description\"", result, "structure.description");
            VerifyJObject("{\"id\":\"LOCATION\",\"name\":\"Pays\",\"keyPosition\":0,\"role\":null,\"values\":[{\"id\":\"FRA\",\"name\":\"France\"}]}",
                result, "structure.dimensions.observation[0]");
            VerifyJObject("{\"id\":\"SUBJECT\",\"name\":\"Sujet\",\"keyPosition\":1,\"role\":null,\"values\":[{\"id\":\"SUB1\",\"name\":\"Sujet 1\"},{\"id\":\"SUB2\",\"name\":\"Sujet 2\"}]}",
                result, "structure.dimensions.observation[1]");
            VerifyJObject("{\"id\":\"CURRENCY\",\"name\":\"Devise\",\"role\":null,\"values\":[]}",
                result, "structure.attributes.dataSet[0]");
            VerifyJObject("{\"id\":\"OBS_STATUS\",\"name\":\"Observation Status\",\"role\":null,\"values\":[]}",
                result, "structure.attributes.observation[0]");
        }

        [Test]
        public void TestSeriesJsonV10DataWriterEngine()
        {
            DataType dataType = DataType.GetFromEnum(DataEnumType.Json10);
            ISdmxObjects sdmxObjects = GetSdmxObjects("tests/v20/GENERAL_DATASET_WITH_FLAG.xml");
            var dataWriterManager = new DataWriterManager(new SdmxJsonDataWriterFactory());
            var fileName = "testSeriesV10.json";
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

            using (Stream writer = File.Create(fileName))
            {
                using (IDataWriterEngine dataWriter = dataWriterManager.GetDataWriterEngine(
                    new SdmxJsonDataFormat(new InMemorySdmxSuperObjectRetrievalManager(new SuperObjectsBuilder(), sdmxObjects),
                        dataType,
                        Encoding.UTF8,
                        preferedLanguageTranslator),
                    writer))
                {
                    dataWriter.WriteHeader(sdmxObjects.Header);

                    dataWriter.StartDataset(null, sdmxObjects.DataStructures.First(), null);
                    dataWriter.WriteAttributeValue("CURRENCY", "EUR");

                    dataWriter.StartSeries();
                    dataWriter.WriteAttributeValue("TIME_FORMAT", "P1Y");
                    dataWriter.WriteSeriesKeyValue("LOCATION", "FRA");
                    dataWriter.WriteSeriesKeyValue("SUBJECT", "SUB1");
                    dataWriter.WriteObservation("2000", "1");
                    dataWriter.WriteObservation("2001", "2");

                    dataWriter.StartSeries();
                    dataWriter.WriteSeriesKeyValue("LOCATION", "FRA");
                    dataWriter.WriteSeriesKeyValue("SUBJECT", "SUB2");
                    dataWriter.WriteObservation("2000", "3");
                    dataWriter.WriteObservation("2001", "4");
                    dataWriter.WriteAttributeValue("OBS_STATUS", "E");

                    dataWriter.Close();
                }
            }

            JObject result = JObject.Parse(File.ReadAllText(fileName), new JsonLoadSettings() { LineInfoHandling = LineInfoHandling.Ignore });

            VerifyJsonResult(result);

            VerifyJObject("\"Information\"", result, "dataSets[0].action");
            VerifyJObject("0", result, "dataSets[0].series.0:0.attributes[0]");
            VerifyJObject("1", result, "dataSets[0].series.0:0.observations.0[0]");
            VerifyJObject("2", result, "dataSets[0].series.0:0.observations.1[0]");
            VerifyJObject("null", result, "dataSets[0].series.0:1.attributes[0]");
            VerifyJObject("3", result, "dataSets[0].series.0:1.observations.0[0]");
            VerifyJObject("4", result, "dataSets[0].series.0:1.observations.1[0]");
            VerifyJObject("0", result, "dataSets[0].series.0:1.observations.1[1]");

            VerifyJObject("\"Dataset general public avec Flag\"", result, "structure.name");
            VerifyJObject("\"FR description\"", result, "structure.description");
            VerifyJObject("{\"id\":\"LOCATION\",\"name\":\"Pays\",\"keyPosition\":0,\"role\":null,\"values\":[{\"id\":\"FRA\",\"name\":\"France\"}]}",
                result, "structure.dimensions.series[0]");
            VerifyJObject("{\"id\":\"SUBJECT\",\"name\":\"Sujet\",\"keyPosition\":1,\"role\":null,\"values\":[{\"id\":\"SUB1\",\"name\":\"Sujet 1\"},{\"id\":\"SUB2\",\"name\":\"Sujet 2\"}]}",
                result, "structure.dimensions.series[1]");
            VerifyJObject("{\"id\":\"TIME_PERIOD\",\"name\":\"Temps\",\"keyPosition\":2,\"role\":\"time\",\"values\":[{\"start\":\"2000-01-01T00:00:00\",\"end\":\"2000-12-31T23:59:59\",\"id\":\"2000\",\"name\":\"2000\"},{\"start\":\"2001-01-01T00:00:00\",\"end\":\"2001-12-31T23:59:59\",\"id\":\"2001\",\"name\":\"2001\"}]}",
                result, "structure.dimensions.observation[0]");
            VerifyJObject("{\"id\":\"CURRENCY\",\"name\":\"Devise\",\"role\":null,\"values\":[{\"id\":\"EUR\",\"name\":\"Euro\"}]}",
                result, "structure.attributes.dataSet[0]");
            VerifyJObject("{\"id\":\"OBS_STATUS\",\"name\":\"Observation Status\",\"role\":null,\"values\":[{\"id\":\"E\",\"name\":\"Estimated value\"}]}",
                result, "structure.attributes.observation[0]");
            VerifyJObject("{\"id\":\"TIME_FORMAT\",\"name\":\"Time Format\",\"role\":null,\"values\":[{\"id\":\"P1Y\",\"name\":\"Annual\"}]}",
                result, "structure.attributes.series[0]");
        }

        [Test]
        public void TestSeriesJsonV10DataWriterEngineMisplacedAttributes()
        {
            DataType dataType = DataType.GetFromEnum(DataEnumType.Json10);
            ISdmxObjects sdmxObjects = GetSdmxObjects("tests/v20/GENERAL_DATASET_WITH_FLAG.xml");
            var dataWriterManager = new DataWriterManager(new SdmxJsonDataWriterFactory());
            var fileName = "MisplacedAttributeTestSeriesV10.json";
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

            using (Stream writer = File.Create(fileName))
            {
                using (
                    IDataWriterEngine dataWriter =
                        dataWriterManager.GetDataWriterEngine(
                            new SdmxJsonDataFormat(new InMemorySdmxSuperObjectRetrievalManager(new SuperObjectsBuilder(), sdmxObjects),
                                dataType,
                                Encoding.UTF8,
                                preferedLanguageTranslator),
                            writer))
                {
                    dataWriter.WriteHeader(sdmxObjects.Header);

                    dataWriter.StartDataset(null, sdmxObjects.DataStructures.First(), null);

                    dataWriter.WriteAttributeValue("CURRENCY", "EUR");
                    dataWriter.WriteAttributeValue("TIME_FORMAT", "P1M");
                    dataWriter.WriteAttributeValue("OBS_STATUS", "B");

                    dataWriter.StartSeries();

                    dataWriter.WriteAttributeValue("CURRENCY", "USD");
                    dataWriter.WriteAttributeValue("TIME_FORMAT", "P1Y");
                    dataWriter.WriteAttributeValue("OBS_STATUS", "C");

                    dataWriter.WriteSeriesKeyValue("LOCATION", "FRA");
                    dataWriter.WriteSeriesKeyValue("SUBJECT", "SUB1");

                    dataWriter.WriteObservation("2000", "1");

                    dataWriter.WriteObservation("2001", "2");

                    dataWriter.WriteAttributeValue("CURRENCY", "HUF");
                    dataWriter.WriteAttributeValue("TIME_FORMAT", "P3M");
                    dataWriter.WriteAttributeValue("OBS_STATUS", "E");

                    dataWriter.StartSeries();

                    dataWriter.WriteAttributeValue("CURRENCY", "USD");
                    dataWriter.WriteAttributeValue("TIME_FORMAT", "P1Y");
                    dataWriter.WriteAttributeValue("OBS_STATUS", "C");

                    dataWriter.WriteSeriesKeyValue("LOCATION", "FRA");
                    dataWriter.WriteSeriesKeyValue("SUBJECT", "SUB2");
                    dataWriter.WriteObservation("2000", "3");

                    dataWriter.WriteAttributeValue("CURRENCY", "HUF");
                    dataWriter.WriteAttributeValue("TIME_FORMAT", "P3M");
                    dataWriter.WriteAttributeValue("OBS_STATUS", "D");

                    dataWriter.WriteObservation("2001", "4");

                    dataWriter.WriteAttributeValue("CURRENCY", "HUF");
                    dataWriter.WriteAttributeValue("TIME_FORMAT", "P6M");
                    dataWriter.WriteAttributeValue("OBS_STATUS", "E");

                    dataWriter.Close();
                }
            }

            JObject result = JObject.Parse(File.ReadAllText(fileName), new JsonLoadSettings() {LineInfoHandling = LineInfoHandling.Ignore});

            VerifyJsonResult(result);

            VerifyJObject("\"Information\"", result, "dataSets[0].action");

            VerifyJObject("1", result, "dataSets[0].series.0:0.attributes[0]");
            VerifyJObject("1", result, "dataSets[0].series.0:0.observations.0[0]");
            VerifyJObject("1", result, "dataSets[0].series.0:0.observations.0[1]");
            VerifyJObject("2", result, "dataSets[0].series.0:0.observations.1[0]");
            VerifyJObject("2", result, "dataSets[0].series.0:0.observations.1[1]");

            VerifyJObject("1", result, "dataSets[0].series.0:1.attributes[0]");
            VerifyJObject("3", result, "dataSets[0].series.0:1.observations.0[0]");
            VerifyJObject("3", result, "dataSets[0].series.0:1.observations.0[1]");
            VerifyJObject("4", result, "dataSets[0].series.0:1.observations.1[0]");
            VerifyJObject("2", result, "dataSets[0].series.0:1.observations.1[1]");

            VerifyJObject("\"Dataset general public avec Flag\"", result, "structure.name");
            VerifyJObject("\"FR description\"", result, "structure.description");
            VerifyJObject("{\"id\":\"LOCATION\",\"name\":\"Pays\",\"keyPosition\":0,\"role\":null,\"values\":[{\"id\":\"FRA\",\"name\":\"France\"}]}",
                result, "structure.dimensions.series[0]");
            VerifyJObject("{\"id\":\"SUBJECT\",\"name\":\"Sujet\",\"keyPosition\":1,\"role\":null,\"values\":[{\"id\":\"SUB1\",\"name\":\"Sujet 1\"},{\"id\":\"SUB2\",\"name\":\"Sujet 2\"}]}",
                result, "structure.dimensions.series[1]");
            VerifyJObject("{\"id\":\"TIME_PERIOD\",\"name\":\"Temps\",\"keyPosition\":2,\"role\":\"time\",\"values\":[{\"start\":\"2000-01-01T00:00:00\",\"end\":\"2000-12-31T23:59:59\",\"id\":\"2000\",\"name\":\"2000\"},{\"start\":\"2001-01-01T00:00:00\",\"end\":\"2001-12-31T23:59:59\",\"id\":\"2001\",\"name\":\"2001\"}]}",
                result, "structure.dimensions.observation[0]");
            VerifyJObject("{\"id\":\"CURRENCY\",\"name\":\"Devise\",\"role\":null,\"values\":[{\"id\":\"EUR\",\"name\":\"Euro\"},{\"id\":\"USD\",\"name\":\"Dollar\"},{\"id\":\"HUF\",\"name\":\"Forint\"}]}",
                result, "structure.attributes.dataSet[0]");
            VerifyJObject("{\"id\":\"OBS_STATUS\",\"name\":\"Observation Status\",\"role\":null,\"values\":[{\"id\":\"B\",\"name\":\"Break\"},{\"id\":\"C\",\"name\":\"Non-publishable and confidential value\"},{\"id\":\"E\",\"name\":\"Estimated value\"},{\"id\":\"D\",\"name\":\"Difference in methodology\"}]}",
                result, "structure.attributes.observation[0]");
            VerifyJObject("{\"id\":\"TIME_FORMAT\",\"name\":\"Time Format\",\"role\":null,\"values\":[{\"id\":\"P1M\",\"name\":\"Monthly\"},{\"id\":\"P1Y\",\"name\":\"Annual\"},{\"id\":\"P3M\",\"name\":\"Quarterly\"},{\"id\":\"P6M\",\"name\":\"Half-yearly\"}]}",
                result, "structure.attributes.series[0]");
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the SDMX objects.
        /// </summary>
        /// <returns>The <see cref="ISdmxObjects"/>.</returns>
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

        private static void VerifyJsonResult(JObject jObject)
        {
            VerifyJObject("\"TEST\"", jObject, "meta.id");
            Assert.IsNotNull(jObject.SelectToken("meta.prepared").Value<DateTime>());
            Assert.AreEqual(false, jObject.SelectToken("meta.test").Value<bool>());
            VerifyJObject("\"OECD\"", jObject, "meta.sender.id");
            VerifyJObject("\"Organisation de coopération et de développement économiques\"", jObject, "meta.sender.name");
        }

        private static void VerifyJObject(string expected, JObject jObject, string path)
        {
            Assert.IsNotNull(jObject.SelectToken(path));
            Assert.AreEqual(expected, jObject.SelectToken(path).ToString(Newtonsoft.Json.Formatting.None));
        }

        #endregion
    }
}