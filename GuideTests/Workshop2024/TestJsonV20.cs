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

using Newtonsoft.Json;
using Org.Sdmx.Resources.SdmxMl.Schemas.V10.Common;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.Util.Date;
using Org.Sdmxsource.Sdmx.Util.Objects.Container;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

namespace GuideTests.Workshop2024
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;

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
    public class TestJsonV20
    {
        [TestCase("TestFiles/DSD30.xml", "Json20.json", DatasetStructureReference.AllDimensions)]
        [TestCase("TestFiles/DSD30.xml", "Json20.json", null)]
        public void TestWithDSD30(string dsdFile, string dataFile, string dimensionAtObservation)
        {
            var dataType = DataType.GetFromEnum(DataEnumType.Json20);
            var sdmxObjects = GetSdmxObjects(dsdFile);
            var dsd = sdmxObjects.DataStructures.First();

            var fileName = dataFile.Replace(".xml", ".json");
            if (dimensionAtObservation == DatasetStructureReference.AllDimensions)
            {
                fileName = fileName.Replace(".series.", ".flat.");
            }

            var preferedLanguageTranslator = new BestMatchLanguageTranslator(
                new List<CultureInfo>() { CultureInfo.GetCultureInfo("it-IT"), CultureInfo.GetCultureInfo("fr"), CultureInfo.GetCultureInfo("en-US") },
                sdmxObjects,
                CultureInfo.GetCultureInfo("en"));

            var sdmxJsonFormat = new SdmxJsonDataFormat(
                new InMemorySdmxSuperObjectRetrievalManager(new SuperObjectsBuilder(), sdmxObjects),
                dataType,
                preferedLanguageTranslator,
                new InMemoryRetrievalManager(sdmxObjects)
            );

            var dataStructure = sdmxObjects.DataStructures.FirstOrDefault();
            var dataflow = sdmxObjects.Dataflows.FirstOrDefault();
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

            var obsConfValues = new List<IComplexNodeValue>
            {
                new ComplexNodeValue(typeof(string), "N"),
                new ComplexNodeValue(typeof(string), "C"),
                new ComplexNodeValue(typeof(string), "R")
            };

            var obsConfKeyValue = new KeyValueImpl("OBS_CONF", obsConfValues);
            var sdmxDataReaderFactory = new SdmxDataReaderFactory(new DataInformationManager(new FixedConceptEngine(), new ReportedDateEngine()), null);
            var factory = new ReadableDataLocationFactory();
            var dataWriterManager = new DataWriterManager(new SdmxJsonDataWriterFactory()
            {
                UseHierarchicalCodelists = true
            });

            using (Stream writer = File.Create(fileName))
            using (IDataWriterEngine dataWriter = dataWriterManager.GetDataWriterEngine(sdmxJsonFormat, writer))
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
                dataWriter.WriteComplexAttributeValue(obsConfKeyValue);

                dataWriter.WriteObservation("2000-M03");
                dataWriter.WriteMeasureValue("MEASURE_2", "13.456");
                dataWriter.WriteComplexMeasureValue(obsKeyValue2);
                dataWriter.WriteComplexAttributeValue(obsConfKeyValue);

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
                dataWriter.WriteComplexMeasureValue(obsKeyValue1);
                dataWriter.WriteComplexAttributeValue(obsConfKeyValue);

                // start observation
                dataWriter.WriteObservation("2005-M03");
                // write measure 2
                dataWriter.WriteMeasureValue("MEASURE_2", "13.456");
                // write measure 1
                dataWriter.WriteComplexMeasureValue(obsKeyValue2);
                dataWriter.WriteComplexAttributeValue(obsConfKeyValue);
            }

            JObject result = JObject.Parse(File.ReadAllText(fileName), new JsonLoadSettings() { LineInfoHandling = LineInfoHandling.Ignore });

            VerifyJsonResult(result);
        }

        private static IHeader GetHeader(IDataStructureObject dataStructureObject)
        {
            IList<IDatasetStructureReference> structures = new List<IDatasetStructureReference> { new DatasetStructureReferenceCore(dataStructureObject.AsReference) };
            IList<IParty> receiver = new List<IParty> { new PartyCore(new List<ITextTypeWrapper>(), "ZZ9", new List<IContact>(), null) };
            var sender = new PartyCore(new List<ITextTypeWrapper> { new TextTypeWrapperImpl("en", "TEST SENDER", null) }, "ESTAT", null, null);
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

        private static void VerifyJsonResult(JObject jObject)
        {
            Assert.IsNotNull(jObject.SelectToken("meta.id"));
            Assert.IsNotNull(jObject.SelectToken("meta.schema"));
            Assert.IsNotNull(jObject.SelectToken("meta.prepared").Value<DateTime>());
            Assert.AreEqual(true, jObject.SelectToken("meta.test").Value<bool>());

            VerifyJObject("\"ESTAT\"", jObject, "meta.sender.id");
        }

        private static void VerifyJObject(string expected, JObject jObject, string path)
        {
            Assert.IsNotNull(jObject.SelectToken(path));
            Assert.AreEqual(expected, jObject.SelectToken(path).ToString(Formatting.None));
        }
    }
}