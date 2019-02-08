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
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.DataParser.Engine;
    using Org.Sdmxsource.Sdmx.DataParser.Factory;
    using Org.Sdmxsource.Sdmx.DataParser.Manager;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.SuperObjects;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
    using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
    using Org.Sdmxsource.Translator;
    using Org.Sdmxsource.Util.Io;

    using DataType = Org.Sdmxsource.Sdmx.Api.Constants.DataType;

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
        [TestCase("tests/v21/264D_264_SALDI2_ATTRIBUTE_TEST.xml", "tests/Data/test_264D_264_SALDI2_2-generic_output.series.xml", DatasetStructureReference.AllDimensions)]
        [TestCase("tests/v21/264D_264_SALDI2_ATTRIBUTE_TEST.xml", "tests/Data/test_264D_264_SALDI2_2-generic_output.series.xml", null)]
        public void TestJsonV10DataWriterEngine(string dsdFile, string dataFile, string dimensionAtObservation)
        {
            DataType dataType = DataType.GetFromEnum(DataEnumType.Json10);
            ISdmxObjects sdmxObjects = GetSdmxObjects(dsdFile);
            IDataStructureObject dsd = sdmxObjects.DataStructures.First();

            var dataWriterManager = new DataWriterManager(new SdmxJsonDataWriterFactory());

            var fileName = dataFile.Replace(".xml",".json");
            if (dimensionAtObservation == DatasetStructureReference.AllDimensions)
            {
                fileName = fileName.Replace(".series.", ".flat.");
            }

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
            IReadableDataLocationFactory factory = new ReadableDataLocationFactory();

            using (var sourceData = factory.GetReadableDataLocation(new FileInfo(dataFile)))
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

                            if (string.IsNullOrEmpty(dimensionAtObservation))
                            {
                                dimensionAtObservation = dataReaderEngine.Header.Structures.First().DimensionAtObservation;
                            }

                            IDatasetStructureReference dsRef = new DatasetStructureReferenceCore("Test", dsd.AsReference, null, null, dimensionAtObservation); //"TIME_PERIOD"
                            IDatasetHeader datasetHeader = new DatasetHeaderCore("DS12345", DatasetActionEnumType.Information, dsRef);

                            dataWriter.StartDataset(null, dsd, datasetHeader, null);

                            //--
                            if (dataReaderEngine.MoveNextDataset())
                            {
                                foreach (var att in dataReaderEngine.DatasetAttributes)
                                {
                                    dataWriter.WriteAttributeValue(att.Concept, att.Code);
                                }

                                dataWriter.StartSeries();

                                while (dataReaderEngine.MoveNextKeyable())
                                {
                                    IKeyable currentKey = dataReaderEngine.CurrentKey;
                                    
                                    if (currentKey.Series)
                                    {
                                        foreach (var kv in currentKey.Key)
                                        {
                                            dataWriter.WriteSeriesKeyValue(kv.Concept, kv.Code);
                                        }

                                        foreach (var att in currentKey.Attributes)
                                        {
                                            dataWriter.WriteAttributeValue(att.Concept, att.Code);
                                        }

                                        while (dataReaderEngine.MoveNextObservation())
                                        {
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

            JObject result = JObject.Parse(File.ReadAllText(fileName), new JsonLoadSettings() { LineInfoHandling = LineInfoHandling.Ignore });

            VerifyJsonResult(result);

            // Common checks
            VerifyJObject("\"Information\"", result, "data.dataSets[0].action");

            VerifyJObject("\"Households Economic Conditions and Disparities - Consumer confidence\"", result, "data.structure.name.en");

            VerifyJObject("{\"id\":\"COLLECTION\",\"name\":{\"en\":\"Collection\"},\"roles\":[\"COLLECTION\"],\"relationship\":{\"none\":{}},\"values\":[{\"id\":\"B\",\"order\":1,\"name\":{\"en\":\"Beginning of period\"}}]}",
                result, "data.structure.attributes.dataSet[0]");

            VerifyJObject("{\"id\":\"COMMENT\",\"name\":{\"en\":\"Comment\"},\"roles\":[\"COMMENT\"],\"relationship\":{\"primaryMeasure\":\"OBS_VALUE\"},\"values\":[{\"id\":\"This is a sample comment - 10101010\",\"name\":{\"en\":\"This is a sample comment - 10101010\"}},{\"id\":\"This is a sample comment - 2018-Q1\",\"name\":{\"en\":\"This is a sample comment - 2018-Q1\"}}]}",
                result, "data.structure.attributes.observation[0]");

            // Format specific checks
            if (dimensionAtObservation == DatasetStructureReference.AllDimensions)
            {
                VerifyJObject("{\"id\":\"FREQ\",\"name\":{\"en\":\"Frequency\"},\"keyPosition\":0,\"roles\":[\"FREQ\"],\"values\":[{\"id\":\"A\",\"order\":0,\"name\":{\"en\":\"annual\"},\"annotations\":[0]},{\"id\":\"Q\",\"order\":6,\"name\":{\"en\":\"quarterly\"},\"annotations\":[1]}]}",
                result, "data.structure.dimensions.observation[0]");

                VerifyJObject("{\"id\":\"TITLE\",\"name\":{\"en\":\"Title\"},\"roles\":[\"TITLE\"],\"relationship\":{\"dimensions\":[\"FREQ\",\"ADJUSTMENT\"]},\"values\":[{\"id\":\"This is a sample TITLE\",\"name\":{\"en\":\"This is a sample TITLE\"}}]}",
                    result, "data.structure.attributes.observation[8]");

                VerifyJObject("\"A\"", result, "data.structure.dimensions.observation[0].values[0].id");

                VerifyJObject("{\"en\":\"2002\"}", result, "data.structure.dimensions.observation[9].values[0].name");
            }
            else
            {
                VerifyJObject("{\"id\":\"TIME_PERIOD\",\"name\":{\"en\":\"Time period\"},\"keyPosition\":9,\"roles\":[\"TIME_PERIOD\"],\"values\":[{\"start\":\"2002-01-01T00:00:00\",\"end\":\"2002-12-31T23:59:59\",\"id\":\"2002\",\"name\":{\"en\":\"2002\"}},{\"start\":\"2002-07-01T00:00:00\",\"end\":\"2002-09-30T00:00:00\",\"id\":\"2002-Q3\",\"name\":{\"en\":\"2002-Q3\"}},{\"start\":\"2012-01-01T00:00:00\",\"end\":\"2012-12-31T23:59:59\",\"id\":\"2012\",\"name\":{\"en\":\"2012\"}},{\"start\":\"2017-01-01T00:00:00\",\"end\":\"2017-12-31T23:59:59\",\"id\":\"2017\",\"name\":{\"en\":\"2017\"}},{\"start\":\"2018-01-01T00:00:00\",\"end\":\"2018-12-31T23:59:59\",\"id\":\"2018\",\"name\":{\"en\":\"2018\"}},{\"start\":\"2018-01-01T00:00:00\",\"end\":\"2018-03-31T00:00:00\",\"id\":\"2018-Q1\",\"name\":{\"en\":\"2018-Q1\"}}]}",
                result, "data.structure.dimensions.observation[0]");

                VerifyJObject("{\"id\":\"TITLE\",\"name\":{\"en\":\"Title\"},\"roles\":[\"TITLE\"],\"relationship\":{\"dimensions\":[\"FREQ\",\"ADJUSTMENT\"]},\"values\":[{\"id\":\"This is a sample TITLE\",\"name\":{\"en\":\"This is a sample TITLE\"}}]}",
                    result, "data.structure.attributes.series[0]");

                VerifyJObject("\"2002\"", result, "data.structure.dimensions.observation[0].values[0].id");

                VerifyJObject("{\"en\":\"2002\"}", result, "data.structure.dimensions.observation[0].values[0].name");
            }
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
            Assert.IsNotNull(jObject.SelectToken("meta.id"));
            Assert.IsNotNull(jObject.SelectToken("meta.schema"));
            Assert.IsNotNull(jObject.SelectToken("meta.prepared").Value<DateTime>());
            Assert.AreEqual(false, jObject.SelectToken("meta.test").Value<bool>());

            VerifyJObject("\"ESTAT\"", jObject, "meta.sender.id");
        }

        private static void VerifyJObject(string expected, JObject jObject, string path)
        {
            Assert.IsNotNull(jObject.SelectToken(path));
            Assert.AreEqual(expected, jObject.SelectToken(path).ToString(Newtonsoft.Json.Formatting.None));
        }

        #endregion
    }
}