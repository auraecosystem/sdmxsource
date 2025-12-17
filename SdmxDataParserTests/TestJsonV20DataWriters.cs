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

using Org.Sdmx.Resources.SdmxMl.Schemas.V10.Common;
using Org.Sdmxsource.Sdmx.Api.Model.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Diff;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.Util.Objects.Container;
using Org.Sdmxsource.Sdmx.Util.Sdmx;

namespace SdmxDataParserTests
{
    using System;
    using System.Collections.Generic;

    using System.Globalization;
    using System.IO;
    using System.Linq;

    using log4net.Config;
    using Newtonsoft.Json.Linq;

    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Engine;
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
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    using Org.Sdmxsource.Sdmx.Structureparser.Builder.SuperObjects;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
    using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
    using Org.Sdmxsource.Sdmx.Util.Date;

    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    using Org.Sdmxsource.Translator;
    using Org.Sdmxsource.Util.Io;

    using DataType = Org.Sdmxsource.Sdmx.Api.Constants.DataType;

    /// <summary>
    ///     Test unit for SDMX Data Writers
    /// </summary>
    [TestFixture]
    public class TestJsonV20DataWriters
    {
        [OneTimeSetUp]
        public static void Init() {
            BasicConfigurator.Configure();

        }

        [TestCase("tests/v21/264D_264_SALDI2_ATTRIBUTE_TEST.xml", "tests/Data/test_264D_264_SALDI2_2-generic_output.series.xml", DatasetStructureReference.AllDimensions)]
        [TestCase("tests/v21/264D_264_SALDI2_ATTRIBUTE_TEST.xml", "tests/Data/test_264D_264_SALDI2_2-generic_output.series.xml", null)]
        public void TestGroupAttributes(string dsdFile, string dataFile, string dimensionAtObservation)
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
                new List<CultureInfo>() {CultureInfo.GetCultureInfo("it-IT"), CultureInfo.GetCultureInfo("fr"), CultureInfo.GetCultureInfo("en-US")},
                sdmxObjects,
                CultureInfo.GetCultureInfo("en"));

            var sdmxJsonFormat = new SdmxJsonDataFormat(
                new InMemorySdmxSuperObjectRetrievalManager(new SuperObjectsBuilder(), sdmxObjects),
                dataType,
                preferedLanguageTranslator,
                new InMemoryRetrievalManager(sdmxObjects)
            );

            var sdmxDataReaderFactory = new SdmxDataReaderFactory(new DataInformationManager(new FixedConceptEngine(), new ReportedDateEngine()), null);
            var factory = new ReadableDataLocationFactory();
            var dataWriterManager = new DataWriterManager(new SdmxJsonDataWriterFactory()
            {
                UseHierarchicalCodelists = true
            });

            using (Stream writer = File.Create(fileName))
            using (IDataWriterEngine dataWriter = dataWriterManager.GetDataWriterEngine(sdmxJsonFormat, writer))
            {
                // write the same dataset twice to test support of multiple structures in json ver 2.0
                for (var i = 0; i < 2; i++)
                {
                    using (var sourceData = factory.GetReadableDataLocation(new FileInfo(dataFile)))
                    using (var dataReaderEngine = sdmxDataReaderFactory.GetDataReaderEngine(sourceData, dsd, null))
                    {
                        if (i == 0)
                        {
                            dataWriter.WriteHeader(dataReaderEngine.Header);
                        }

                        if (string.IsNullOrEmpty(dimensionAtObservation))
                        {
                            dimensionAtObservation = dataReaderEngine.Header.Structures.First().DimensionAtObservation;
                        }

                        var dsRef = new DatasetStructureReferenceCore("Test", dsd.AsReference, null, null, dimensionAtObservation); //"TIME_PERIOD"
                        var datasetHeader = new DatasetHeaderCore("DS12345", DatasetActionEnumType.Information, dsRef);

                        dataWriter.StartDataset(null, dsd, datasetHeader, null);

                        // emulate DR, first do the dataset attributes, the groups and then the series

                        Assume.That(dataReaderEngine.MoveNextDataset());
                        CopyDatasetAndGroupAttribures(dataWriter, dataReaderEngine, (format, result) => {});
                        dataReaderEngine.Reset();
                        // second pass of input file
                        Assume.That(dataReaderEngine.MoveNextDataset());
                        //--

                        while (dataReaderEngine.MoveNextKeyable())
                        {
                            var currentKey = dataReaderEngine.CurrentKey;

                            if (!currentKey.Series)
                            {
                                // only series in 2nd pass
                                continue;
                            }

                            dataWriter.StartSeries(currentKey.Annotations.ToArray());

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
            }

            JObject result = JObject.Parse(File.ReadAllText(fileName), new JsonLoadSettings() {LineInfoHandling = LineInfoHandling.Ignore});

            VerifyJsonResult(result);
        }

        private static void CopyDatasetAndGroupAttribures(IDataWriterEngine dataWriter, IDataReaderEngine dataReaderEngine, Action<string, string> recordToken)
        {
            int datasetAttributeIndex = 0;
            foreach (var att in dataReaderEngine.DatasetAttributes)
            {
                // dataset attributes have one value in this test
                recordToken($"data.dataSets[{"{0}"}].attributes[{datasetAttributeIndex}]", "0");
                recordToken($"data.structures[0].attributes.dataSet[{datasetAttributeIndex}].id", att.Concept);
                recordToken($"data.structures[0].attributes.dataSet[{datasetAttributeIndex}].values[0].id", att.Code);
                dataWriter.WriteAttributeValue(att.Concept, att.Code);
                datasetAttributeIndex++;
            }

            while (dataReaderEngine.MoveNextKeyable())
            {
                var currentKey = dataReaderEngine.CurrentKey;
                if (currentKey.Series)
                {
                    continue;
                }
                var arr = new List<IAnnotation>()
                            {
                                new AnnotationObjectCore(
                                    new AnnotationType()
                                    {
                                        AnnotationTitle = "Test",
                                        AnnotationText = new List<Org.Sdmx.Resources.SdmxMl.Schemas.V10.Common.TextType>()
                                        {
                                            new Org.Sdmx.Resources.SdmxMl.Schemas.V10.Common.TextType() {lang = "en", TypedValue = "some value here"}
                                        },
                                        AnnotationType1 = "Some"
                                    },
                                    currentKey.DataStructure)
                            };

                dataWriter.StartGroup(currentKey.GroupName, arr.ToArray()); //currentKey.Annotations.ToArray()
                foreach (var kv in currentKey.Key)
                {
                    dataWriter.WriteGroupKeyValue(kv.Concept, kv.Code);
                }

                int groupAttr = 0;
                foreach (var att in currentKey.Attributes)
                {
                    dataWriter.WriteAttributeValue(att.Concept, att.Code);

                    recordToken($"data.structures[0].attributes.dimensionGroup[{groupAttr}].id", att.Concept);
                    groupAttr++;
                }
            }
        }


        [TestCase("tests/v21/264D_264_SALDI2_ATTRIBUTE_TEST.xml", "tests/Data/test_264D_264_SALDI2_2-generic_output.series.xml", DatasetStructureReference.AllDimensions)]
        [TestCase("tests/v21/264D_264_SALDI2_ATTRIBUTE_TEST.xml", "tests/Data/test_264D_264_SALDI2_2-generic_output.series.xml", null)]
        [TestCase("tests/v21/SPC,DF_DIGITAL_DEVELOPMENT,1.0.xml", "tests/Data/SPC,DF_DIGITAL_DEVELOPMENT,1.0-data.csv", DatasetStructureReference.AllDimensions)]
        [TestCase("tests/v21/SPC,DF_DIGITAL_DEVELOPMENT,1.0.xml", "tests/Data/SPC,DF_DIGITAL_DEVELOPMENT,1.0-data.csv", null)]
        public void TestSdmx300Methods(string dsdFile, string dataFile, string dimensionAtObservation)
        {
            var dataType = DataType.GetFromEnum(DataEnumType.Json20);
            var sdmxObjects = GetSdmxObjects(dsdFile);
            var dsd = new UnorderedDataStructureObject(sdmxObjects.DataStructures.First());

            var fileName = $"tests/Data/{dsd.AgencyId},{dsd.Id},{dsd.Version}-v3-{(dimensionAtObservation == DatasetStructureReference.AllDimensions ? "flat" : "series")}.json";

            var preferedLanguageTranslator = new BestMatchLanguageTranslator(
                new List<CultureInfo>() {CultureInfo.GetCultureInfo("it-IT"), CultureInfo.GetCultureInfo("fr"), CultureInfo.GetCultureInfo("en-US")},
                sdmxObjects,
                CultureInfo.GetCultureInfo("en"));

            var sdmxJsonFormat = new SdmxJsonDataFormat(
                new InMemorySdmxSuperObjectRetrievalManager(new SuperObjectsBuilder(), sdmxObjects),
                dataType,
                preferedLanguageTranslator,
                new InMemoryRetrievalManager(sdmxObjects)
            );

            var sdmxDataReaderFactory = new SdmxDataReaderFactory(new DataInformationManager(new FixedConceptEngine(), new ReportedDateEngine()), null);
            var factory = new ReadableDataLocationFactory();
            var dataWriterManager = new DataWriterManager(new SdmxJsonDataWriterFactory()
            {
                UseHierarchicalCodelists = true
            });

            IList<KeyValuePair<string, string>> tokens = new List<KeyValuePair<string, string>>();
            using (Stream writer = File.Create(fileName))
            using (IDataWriterEngine dataWriter = dataWriterManager.GetDataWriterEngine(sdmxJsonFormat, writer))
            {
                // write the same dataset twice to test support of multiple structures in json ver 2.0
                for (var i = 0; i < 2; i++)
                {
                    using (var sourceData = factory.GetReadableDataLocation(new FileInfo(dataFile)))
                    using (var dataReaderEngine = sdmxDataReaderFactory.GetDataReaderEngine(sourceData, dsd, null))
                    {
                        if (i == 0)
                        {
                            dataWriter.WriteHeader(dataReaderEngine.Header);
                        }

                        if (string.IsNullOrEmpty(dimensionAtObservation))
                        {
                            dimensionAtObservation = dataReaderEngine?.Header?.Structures.First().DimensionAtObservation;
                        }

                        var dsRef = new DatasetStructureReferenceCore("Test", dsd.AsReference, null, null, dimensionAtObservation);
                        var datasetHeader = new DatasetHeaderCore("DS12345", DatasetActionEnumType.Information, dsRef);

                        dataWriter.StartDataset(null, dsd, datasetHeader, null);

                        Assume.That(dataReaderEngine.MoveNextDataset());
                        CopyDatasetAndGroupAttribures(dataWriter, dataReaderEngine,
                            (format, expectedValue) => tokens.Add(new KeyValuePair<string, string>(string.Format(format, i), expectedValue)));
                        dataReaderEngine.Reset();
                        // second pass of input file
                        Assume.That(dataReaderEngine.MoveNextDataset());

                        while (dataReaderEngine.MoveNextKeyable())
                        {
                            var currentKey = dataReaderEngine.CurrentKey;

                            if (currentKey.Series)
                            {
                                dataWriter.StartSeries(currentKey.Annotations.ToArray());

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
                                    
                                    dataWriter.WriteObservation(currentObservation.CrossSectionalValue?.Code ?? currentObservation.ObsTime);
                                    
                                    if (currentObservation.GetMeasures().Count > 0) 
                                    {
                                        foreach (var measures in currentObservation.GetMeasures())
                                        {
                                            dataWriter.WriteMeasureValue(measures.Concept, measures.Code);
                                        }
                                    }
                                    else
                                    {
                                        dataWriter.WriteMeasureValue(currentObservation.SeriesKey.DataStructure.PrimaryMeasure.Id, currentObservation.ObservationValue);

                                    }

                                    foreach (var att in currentObservation.Attributes)
                                    {
                                        dataWriter.WriteAttributeValue(att.Concept, att.Code);
                                    }
                                }
                            }
                        }
                    }
                }
            }

            JObject result = JObject.Parse(File.ReadAllText(fileName), new JsonLoadSettings() {LineInfoHandling = LineInfoHandling.Ignore});


            foreach(var tokenCheck in tokens) 
            {
                var token = result.SelectToken(tokenCheck.Key);
                Assert.That(token, Is.Not.Null, tokenCheck.Key);
                var found = Convert.ToString(Convert.ToString(token.Value<object>()), CultureInfo.InvariantCulture);
                Assert.That(found, Is.EqualTo(tokenCheck.Value), "{0} != {1}", found, tokenCheck.Value);
            }

            var dsdHasObsAttributes = dsd.Attributes.Any(a => a.AttachmentLevel == AttributeAttachmentLevel.Observation);
            var dsdHasSeriesAttributes = dsd.Attributes.Any(a => a.AttachmentLevel != AttributeAttachmentLevel.Observation && a.AttachmentLevel == AttributeAttachmentLevel.DataSet);

            var seriesAttr = result.SelectToken("data.structures[0].attributes.series");
            var obsAttr = result.SelectToken("data.structures[0].attributes.observation");
            var seriesAtDataset = result.SelectToken("data.dataSets[0].series");
            var obsAtDataset = result.SelectToken("data.dataSets[0].observations");

            if (string.Equals(dimensionAtObservation, DatasetStructureReference.AllDimensions, StringComparison.OrdinalIgnoreCase))
            {
                Assert.That(seriesAtDataset, Is.Null);
                Assert.That(obsAtDataset.HasValues, Is.True);
                Assert.AreEqual(obsAttr.HasValues, dsdHasObsAttributes);
                Assert.That(seriesAttr.HasValues, Is.False);
            }
            else 
            {
                Assert.That(seriesAtDataset.HasValues, Is.True);
                Assert.That(obsAtDataset, Is.Null);
                Assert.AreEqual(obsAttr.HasValues, dsdHasObsAttributes);
                Assert.AreEqual(seriesAttr.HasValues, dsdHasSeriesAttributes);
            }
            VerifyJsonResult(result);
        }

        [TestCase("tests/v21/264D_264_SALDI2_ATTRIBUTE_TEST.xml", "tests/Data/test_264D_264_SALDI2_2-generic_output.series.xml", DatasetStructureReference.AllDimensions)]
        [TestCase("tests/v21/264D_264_SALDI2_ATTRIBUTE_TEST.xml", "tests/Data/test_264D_264_SALDI2_2-generic_output.series.xml", null)]
        [TestCase("tests/v21/SPC,DF_DIGITAL_DEVELOPMENT,1.0.xml", "tests/Data/SPC,DF_DIGITAL_DEVELOPMENT,1.0-data.csv", DatasetStructureReference.AllDimensions)]
        [TestCase("tests/v21/SPC,DF_DIGITAL_DEVELOPMENT,1.0.xml", "tests/Data/SPC,DF_DIGITAL_DEVELOPMENT,1.0-data.csv", null)]
        public void TestSdmx200Methods(string dsdFile, string dataFile, string dimensionAtObservation)
        {
            var dataType = DataType.GetFromEnum(DataEnumType.Json20);
            var sdmxObjects = GetSdmxObjects(dsdFile);
            var dsd = new UnorderedDataStructureObject(sdmxObjects.DataStructures.First());

            var fileName = $"tests/Data/{dsd.AgencyId},{dsd.Id},{dsd.Version}-v2-{(dimensionAtObservation == DatasetStructureReference.AllDimensions ? "flat" : "series")}.json";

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

            var sdmxDataReaderFactory = new SdmxDataReaderFactory(new DataInformationManager(new FixedConceptEngine(), new ReportedDateEngine()), null);
            var factory = new ReadableDataLocationFactory();
            var dataWriterManager = new DataWriterManager(new SdmxJsonDataWriterFactory()
            {
                UseHierarchicalCodelists = true
            });

            var effectiveDimensionAtObservation = DimensionAtObservationHelper.BuildEffectiveDimensionAtObservation(dimensionAtObservation, dsd, dsd.TimeDimension != null);

            IList<KeyValuePair<string, string>> tokens = new List<KeyValuePair<string, string>>();
            using (Stream writer = File.Create(fileName))
            using (IDataWriterEngine dataWriter = dataWriterManager.GetDataWriterEngine(sdmxJsonFormat, writer))
            {
                // write the same dataset twice to test support of multiple structures in json ver 2.0
                for (var i = 0; i < 2; i++)
                {
                    using (var sourceData = factory.GetReadableDataLocation(new FileInfo(dataFile)))
                    using (var dataReaderEngine = sdmxDataReaderFactory.GetDataReaderEngine(sourceData, dsd, null))
                    {
                        if (i == 0)
                        {
                            dataWriter.WriteHeader(dataReaderEngine.Header);
                        }

                        if (string.IsNullOrEmpty(dimensionAtObservation))
                        {
                            dimensionAtObservation = dataReaderEngine?.Header?.Structures.First().DimensionAtObservation;
                        }

                        var dsRef = new DatasetStructureReferenceCore("Test", dsd.AsReference, null, null, dimensionAtObservation);
                        var datasetHeader = new DatasetHeaderCore("DS12345", DatasetActionEnumType.Information, dsRef);

                        dataWriter.StartDataset(null, dsd, datasetHeader, null);

                        Assume.That(dataReaderEngine.MoveNextDataset());
                        CopyDatasetAndGroupAttribures(dataWriter, dataReaderEngine,
                            (format, expectedValue) => tokens.Add(new KeyValuePair<string, string>(string.Format(format, i), expectedValue)));
                        dataReaderEngine.Reset();
                        // second pass of input file
                        Assume.That(dataReaderEngine.MoveNextDataset());

                        while (dataReaderEngine.MoveNextKeyable())
                        {
                            var currentKey = dataReaderEngine.CurrentKey;

                            if (currentKey.Series)
                            {
                                dataWriter.StartSeries(currentKey.Annotations.ToArray());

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

                                    if (dimensionAtObservation == DatasetStructureReference.AllDimensions)
                                    {
                                        dataWriter.WriteObservation(effectiveDimensionAtObservation, currentObservation.ObsTime, currentObservation.ObservationValue);
                                    }
                                    else
                                    {
                                        dataWriter.WriteObservation(currentObservation.ObsTime, currentObservation.ObservationValue);
                                    }

                                    foreach (var att in currentObservation.Attributes)
                                    {
                                        dataWriter.WriteAttributeValue(att.Concept, att.Code);
                                    }
                                }
                            }
                        }
                    }
                }
            }

            JObject result = JObject.Parse(File.ReadAllText(fileName), new JsonLoadSettings() { LineInfoHandling = LineInfoHandling.Ignore });


            foreach (var tokenCheck in tokens)
            {
                var token = result.SelectToken(tokenCheck.Key);
                Assert.That(token, Is.Not.Null, tokenCheck.Key);
                var found = Convert.ToString(Convert.ToString(token.Value<object>()), CultureInfo.InvariantCulture);
                Assert.That(found, Is.EqualTo(tokenCheck.Value), "{0} != {1}", found, tokenCheck.Value);
            }

            var dsdHasObsAttributes = dsd.Attributes.Any(a => a.AttachmentLevel == AttributeAttachmentLevel.Observation);
            var dsdHasSeriesAttributes = dsd.Attributes.Any(a => a.AttachmentLevel != AttributeAttachmentLevel.Observation && a.AttachmentLevel == AttributeAttachmentLevel.DataSet);

            var seriesAttr = result.SelectToken("data.structures[0].attributes.series");
            var obsAttr = result.SelectToken("data.structures[0].attributes.observation");
            var seriesAtDataset = result.SelectToken("data.dataSets[0].series");
            var obsAtDataset = result.SelectToken("data.dataSets[0].observations");

            if (string.Equals(dimensionAtObservation, DatasetStructureReference.AllDimensions, StringComparison.OrdinalIgnoreCase))
            {
                Assert.That(seriesAtDataset, Is.Null);
                Assert.That(obsAtDataset.HasValues, Is.True);
                Assert.AreEqual(obsAttr.HasValues, dsdHasObsAttributes);
                Assert.That(seriesAttr.HasValues, Is.False);
            }
            else
            {
                Assert.That(seriesAtDataset.HasValues, Is.True);
                Assert.That(obsAtDataset, Is.Null);
                Assert.AreEqual(obsAttr.HasValues, dsdHasObsAttributes);
                Assert.AreEqual(seriesAttr.HasValues, dsdHasSeriesAttributes);
            }

            VerifyJsonResult(result);
        }


        [TestCase("tests/v21/CsvV2.xml", "tests/CsvV2.json")]
        public void TestMetaAttributes(string sdmxStructureFile, string outputFile)
        {
            var dataType = DataType.GetFromEnum(DataEnumType.Json20);
            var sdmxObjects = GetSdmxObjects(sdmxStructureFile);
            var dsd = sdmxObjects.DataStructures.First();

            var preferedLanguageTranslator = new BestMatchLanguageTranslator(
                new List<CultureInfo>() { CultureInfo.GetCultureInfo("it-IT"), CultureInfo.GetCultureInfo("fr"), CultureInfo.GetCultureInfo("en-US") },
                sdmxObjects,
                CultureInfo.GetCultureInfo("en"));

            var sdmxObjectRetriever = new InMemoryRetrievalManager(sdmxObjects);

            var sdmxJsonFormat = new SdmxJsonDataFormat(
                new InMemorySdmxSuperObjectRetrievalManager(new SuperObjectsBuilder(), sdmxObjects),
                dataType,
                preferedLanguageTranslator,
                sdmxObjectRetriever
            );

            using (Stream writer = File.Create(outputFile))
            using (IDataWriterEngine dataWriter = new DataWriterManager(new SdmxJsonDataWriterFactory()).GetDataWriterEngine(sdmxJsonFormat, writer))
            {
                var dsRef = new DatasetStructureReferenceCore("Test", dsd.AsReference, null, null, "TIME_PERIOD");
                var datasetHeader = new DatasetHeaderCore("DS12345", DatasetActionEnumType.Information, dsRef);

                dataWriter.StartDataset(null, dsd, datasetHeader, null);

                // metadata -------------------------------------------

                var jsonValue = "en:\"<a href=\\\"mailto:STAT.Contact@oecd.org\\\">Balazs.Test@oecd.org</a>\",fr: \"<a href=\\\"mailto:STAT.Contact@oecd.org\\\">STAT.Contact@oecd.org</a>\"";

                dataWriter.StartGroup("meta-wildcard");
                dataWriter.WriteAttributeValue("STRING_MULTILANG_TYPE", jsonValue);

                dataWriter.StartGroup("meta-partial");
                dataWriter.WriteGroupKeyValue("FREQ", "M");
                dataWriter.WriteAttributeValue("STRING_MULTILANG_TYPE", jsonValue);

                dataWriter.StartGroup("meta-partial");
                dataWriter.WriteGroupKeyValue("FREQ", "A");
                dataWriter.WriteGroupKeyValue("SERIES", "SI_POV_EMP1");
                dataWriter.WriteGroupKeyValue("REF_AREA", "234");
                dataWriter.WriteAttributeValue("STRING_MULTILANG_TYPE", jsonValue);

                dataWriter.StartGroup("meta-full-key");
                dataWriter.WriteGroupKeyValue("FREQ", "M");
                dataWriter.WriteGroupKeyValue("REPORTING_TYPE", "N");
                dataWriter.WriteGroupKeyValue("SERIES", "SI_POV_DAY1");
                dataWriter.WriteGroupKeyValue("REF_AREA", "233");
                dataWriter.WriteGroupKeyValue("SEX", "M");
                dataWriter.WriteAttributeValue("STRING_MULTILANG_TYPE", jsonValue);
                dataWriter.WriteAttributeValue("CONTACT.CONTACT_NAME", "John Doe");
                dataWriter.WriteAttributeValue("CONTACT.CONTACT_EMAIL", "john.doe@hotmail.com");
                dataWriter.WriteAttributeValue("CONTACT.CONTACT_PHONE", "(1)2334-114-444");

                // data ---------------------------------------

                dataWriter.StartSeries();
                dataWriter.WriteSeriesKeyValue("FREQ", "A");
                dataWriter.WriteSeriesKeyValue("REPORTING_TYPE", "N");
                dataWriter.WriteSeriesKeyValue("SERIES", "SI_POV_DAY1");
                dataWriter.WriteSeriesKeyValue("REF_AREA", "233");
                dataWriter.WriteSeriesKeyValue("SEX", "M");

                dataWriter.WriteObservation("TIME_PERIOD", "2022", "1");
                dataWriter.WriteAttributeValue("OBS_STATUS", "Z");
                dataWriter.WriteAttributeValue("UNIT_MULT", "5");
                dataWriter.WriteAttributeValue("UNIT_MEASURE", "IX");
                dataWriter.WriteAttributeValue("NATURE", "E");
                dataWriter.WriteAttributeValue("COMMENT_OBS", "Some comment here");

                dataWriter.WriteObservation("TIME_PERIOD", "2023", "2");
                dataWriter.WriteObservation("TIME_PERIOD", "2024", "3");
                dataWriter.WriteObservation("TIME_PERIOD", "2025", "4");

            }
        }

        [TestCase("tests/v21/TEST,HCL_TEST,1.0.xml|tests/v21/TEST,DF_AREA,1.0.xml", "DF_AREA_LOCALISED_HIERARCHY", true, 5)]
        [TestCase("tests/v21/TEST,HCL_TEST,1.0.xml|tests/v21/TEST,DF_AREA,1.0.xml", "DF_AREA_LOCALISED_HIERARCHY", false, 1)]
        public void TestHierarchicalCodelist(string pathToStructures, string dfId, bool useHcl, int expectedCodeCount)
        {
            var sdmxObjects = GetSdmxObjects(pathToStructures);

            var objectRetrievalManager = new InMemoryRetrievalManager(sdmxObjects);
            var dataflow = sdmxObjects.Dataflows.First(x => x.Id == dfId);
            var dsd = objectRetrievalManager.GetMaintainableObject<IDataStructureObject>(dataflow.DataStructureRef);

            Assert.IsNotNull(dataflow);
            Assert.IsNotNull(dsd);

            // -----------------------

            var preferedLanguageTranslator = new BestMatchLanguageTranslator(
                new List<CultureInfo>() { CultureInfo.GetCultureInfo("it-IT"), CultureInfo.GetCultureInfo("fr"), CultureInfo.GetCultureInfo("en-US") },
                sdmxObjects,
                CultureInfo.GetCultureInfo("en"));

            var sdmxJsonFormat = new SdmxJsonDataFormat(
                new InMemorySdmxSuperObjectRetrievalManager(new SuperObjectsBuilder(), sdmxObjects),
                DataType.GetFromEnum(DataEnumType.Json20),
                preferedLanguageTranslator,
                objectRetrievalManager
            );

            var dataWriterManager = new DataWriterManager(new SdmxJsonDataWriterFactory()
            {
                UseHierarchicalCodelists = useHcl
            });
            // -----------------------

            var outputFile = "tests/v21/hcl_tests.json";

            using (Stream writer = File.Create(outputFile))
            using (IDataWriterEngine dataWriter = dataWriterManager.GetDataWriterEngine(sdmxJsonFormat, writer))
            {
                var dimensionAtObservation = DatasetStructureReference.AllDimensions;
                var dsRef = new DatasetStructureReferenceCore("Test", dsd.AsReference, null, null, dimensionAtObservation); //"TIME_PERIOD"
                var datasetHeader = new DatasetHeaderCore("DS12345", DatasetActionEnumType.Information, dsRef);

                dataWriter.StartDataset(dataflow, dsd, datasetHeader, null);

                // series
                dataWriter.StartSeries();
                dataWriter.WriteSeriesKeyValue("REF_AREA", "USA");
                dataWriter.WriteSeriesKeyValue("MEASURE", "M1");
                dataWriter.WriteSeriesKeyValue("FREQ", "A");

                // observations
                dataWriter.WriteObservation(DimensionObject.TimeDimensionFixedId, "2021", "1");
                dataWriter.WriteObservation(DimensionObject.TimeDimensionFixedId, "2022", "2");
                dataWriter.WriteObservation(DimensionObject.TimeDimensionFixedId, "2023", "3");
            }

            var jObject = JObject.Parse(File.ReadAllText(outputFile), new JsonLoadSettings() { LineInfoHandling = LineInfoHandling.Ignore });

            Assert.IsNotNull(jObject);

            var refArea = jObject.SelectToken("data.structures[0].dimensions.observation[0]");

            Assert.IsNotNull(refArea);

            Assert.AreEqual("REF_AREA", refArea["id"]?.Value<string>());
            Assert.AreEqual(expectedCodeCount, ((JArray) refArea["values"])?.Count);
            Assert.AreEqual("USA", ((JArray)refArea["values"])[0]["id"]?.Value<string>());
            Assert.AreEqual(useHcl, ((JArray)refArea["values"])[0]["parents"] != null);
        }

        [TestCase("tests/v21/TEST,HCL_TEST,1.0.xml", "CONT_EN", "USA", 2, "USA/A2/A/W")]
        [TestCase("tests/v21/TEST,HCL_TEST,1.0.xml", "CONT_EN", "FRA", 2, "FRA/OECD")]
        [TestCase("tests/v21/TEST,HCL_TEST,1.0.xml", "CONT_FR", "USA", 2, "USA/A2/A/W")]
        [TestCase("tests/v21/TEST,HCL_TEST,1.0.xml", "CONT_FR", "GBR", 1, "GBR/OECD")]
        public void TestHclRetrieval(string hclStructurePath, string hierarchy, string code, int parentCount, string longestPath)
        {
            var sdmxObjects = GetSdmxObjects(hclStructurePath);
            var hcl = sdmxObjects.HierarchicalCodelists.First(x=>x.Id == "HCL_TEST");
            var dict = HclSupport.RetrieveHclCodes(hcl, hierarchy);

            Assert.IsNotNull(dict);
            Assert.IsTrue(dict.TryGetValue(code, out var hclCode));
            Assert.AreEqual(parentCount, hclCode.Parents.Count);

            var (height, path) = HclSupport.MaxHeight(dict, code);

            Assert.AreEqual(longestPath, path);
        }

        [TestCase("tests/v21/TEST,DF_AREA,1.0.xml", "CL_DEG_URB", "URB", 0)]
        [TestCase("tests/v21/TEST,DF_AREA,1.0.xml", "CL_DEG_URB", "TSUB", 1)]
        [TestCase("tests/v21/TEST,DF_AREA,1.0.xml", "CL_DEG_URB", "DTOW", 1)]
        public void TestCodelistParentsRetrieval(string dsdStructurePath, string codelistId, string codeId, int parentAmount)
        {
            var dsdSdmxObjects = GetSdmxObjects(dsdStructurePath);
            var codelist = dsdSdmxObjects.Codelists.First(x => x.Id == codelistId);
            var dict = HclSupport.RetrieveCodes(new CodelistSuperObject(codelist));

            Assert.IsNotNull(dict);
            Assert.IsTrue(dict.TryGetValue(codeId, out var hclCode));
            Assert.AreEqual(parentAmount, hclCode.Parents.Count);
        }

        [TestCase("tests/v21/TEST,HCL_TEST,1.0.xml", "tests/v21/TEST,DF_AREA,1.0.xml", "DF_AREA_LOCALISED_HIERARCHY", "en", 1)]
        [TestCase("tests/v21/TEST,HCL_TEST,1.0.xml", "tests/v21/TEST,DF_AREA,1.0.xml", "DF_AREA_LOCALISED_HIERARCHY", "ee", 0)]
        [TestCase("tests/v21/TEST,HCL_TEST,1.0.xml", "tests/v21/TEST,DF_AREA,1.0.xml", "DF_AREA_NONLOCALISED_HIERARCHY", "en", 2)]
        [TestCase("tests/v21/TEST,HCL_TEST,1.0.xml", "tests/v21/TEST,DF_AREA,1.0.xml", "DF_AREA_NONLOCALISED_HIERARCHY", "lv", 2)]
        [TestCase("tests/v21/TEST,HCL_TEST,1.0.xml", "tests/v21/TEST,DF_AREA,1.0.xml", "DF_AREA_DSD_LOCALISED_HIERARCHY", "en", 1)]
        [TestCase("tests/v21/TEST,HCL_TEST,1.0.xml", "tests/v21/TEST,DF_AREA,1.0.xml", "DF_AREA_DSD_LOCALISED_HIERARCHY", "hu", 0)]
        [TestCase("tests/v21/TEST,HCL_TEST,1.0.xml", "tests/v21/TEST,DF_AREA,1.0.xml", "DF_AREA_DSD_NONLOCALISED_HIERARCHY", "en", 1)]
        [TestCase("tests/v21/TEST,HCL_TEST,1.0.xml", "tests/v21/TEST,DF_AREA,1.0.xml", "DF_AREA_DSD_NONLOCALISED_HIERARCHY", "hu", 1)]
        [TestCase("tests/v21/TEST,HCL_TEST,1.0.xml", "tests/v21/TEST,DF_AREA,1.0.xml", "DF_AREA_NO_HIERARCHY", "en", 0)]
        [TestCase("tests/v21/TEST,HCL_TEST,1.0.xml", "tests/v21/TEST,DF_AREA,1.0.xml", "DF_AREA_HYBRID", "ee", 1)]
        [TestCase("tests/v21/TEST,HCL_TEST,1.0.xml", "tests/v21/TEST,DF_AREA,1.0.xml", "DF_AREA_HYBRID", "fr", 1)]
        [TestCase("tests/v21/TEST,HCL_TEST,1.0.xml", "tests/v21/TEST,DF_AREA,1.0.xml", "DF_AREA_HYBRID", null, 2)]
        [TestCase("tests/v21/TEST,HCL_TEST,1.0.xml", "tests/v21/TEST,DF_AREA,1.0.xml", "DF_AREA_HYBRID", "en", 2)]
        public void AnnotationReadTests(string hclStructurePath, string dsdStructurePath, string dfId, string language, int expectedCount)
        {
            var hclSdmxObjects = GetSdmxObjects(hclStructurePath);
            var dsdSdmxObjects = GetSdmxObjects(dsdStructurePath);

            dsdSdmxObjects.Merge(hclSdmxObjects);

            var objectRetrievalManager = new InMemoryRetrievalManager(dsdSdmxObjects);

            var dataflow = dsdSdmxObjects.Dataflows.First(x => x.Id == dfId);
            var dsd = objectRetrievalManager.GetMaintainableObject<IDataStructureObject>(dataflow.DataStructureRef);

            Assert.IsNotNull(dataflow);
            Assert.IsNotNull(dsd);

            var dict = HclSupport.RetrieveHclCodes(dataflow, dsd, objectRetrievalManager, language);

            Assert.AreEqual(expectedCount, dict.Count);

            if (expectedCount > 0)
            {
                Assert.IsTrue(dict.ContainsKey("REF_AREA"));
                Assert.AreEqual("USA/A2/A/W", HclSupport.MaxHeight(dict["REF_AREA"], "USA").path);
            }
        }

        [TestCase("REF_AREA:TEST:HCL_TEST(1.0).CONT_EN", true)]
        [TestCase("REF_AREA:TEST/HCL_TEST(1.0).CONT_EN", false)]
        public void HclReferenceParseTest(string reference, bool isValid)
        {
            var hclRef = HclSupport.ParseHclPath(reference);

            Assert.AreEqual(isValid, hclRef != null);
        }
        

        [Test]
        public void ParseMetaJson()
        {
            var json = "{en: \"<a href=\\\"mailto:STAT.Contact@oecd.org\\\">STAT.Contact@oecd.org</a>\", fr: \"<a href=\\\"mailto:STAT.Contact@oecd.org\\\">STAT.Contact@oecd.org</a>\"}";
            var token = JToken.Parse(json);

            Assert.IsNotNull(token);
        }
        [Test]
        public void MultipleMeasuresComplexTest()
        {
            var sdmxObjects = GetSdmxObjects(Path.Combine("tests", "v30", "test-sdmxv3.0.0-measures-array-ESTAT+STS+2.0-DF-DSD-full.xml"));

            var objectRetrievalManager = new InMemoryRetrievalManager(sdmxObjects);
            var dataflow = objectRetrievalManager.GetMaintainableObject<IDataflowObject>(new MaintainableRefObjectImpl("ESTAT", "SSTSCONS_PROD_M", "2.0"));
            var dsd = objectRetrievalManager.GetMaintainableObject<IDataStructureObject>(dataflow.DataStructureRef);

            Assume.That(dataflow, Is.Not.Null);
            Assume.That(dsd, Is.Not.Null);
            // WRITE XML
            string mode = "tests/Data/complex1series.json";
            var preferedLanguageTranslator = new BestMatchLanguageTranslator(
                 new List<CultureInfo>() { CultureInfo.GetCultureInfo("it-IT"), CultureInfo.GetCultureInfo("fr"), CultureInfo.GetCultureInfo("en-US") },
                 sdmxObjects,
                 CultureInfo.GetCultureInfo("en"));

            var dataType = DataType.GetFromEnum(DataEnumType.Json20);
            var sdmxJsonFormat = new SdmxJsonDataFormat(
                new InMemorySdmxSuperObjectRetrievalManager(new SuperObjectsBuilder(), sdmxObjects),
                dataType,
                preferedLanguageTranslator,
                new InMemoryRetrievalManager(sdmxObjects)
            );
            var datasetHeaderBean = new DatasetHeaderCore("SOME_DATASET_ID", DatasetAction.GetFromEnum(DatasetActionEnumType.Information), new DatasetStructureReferenceCore(dsd.AsReference)); 

            List<IComplexNodeValue> complexNodes1 = new List<IComplexNodeValue>();

            ComplexNodeValue node1 = new ComplexNodeValue(typeof(string), "2.3", null);
            ComplexNodeValue node11 = new ComplexNodeValue(typeof(string), "NaN", null);
            complexNodes1.Add(node1);
            complexNodes1.Add(node11);

            List<IComplexNodeValue> complexNodes2 = new List<IComplexNodeValue>();

            ComplexNodeValue node2 = new ComplexNodeValue(typeof(string), "30000", null);
            ComplexNodeValue node22 = new ComplexNodeValue(typeof(string), "INF", null);
            complexNodes2.Add(node2);
            complexNodes2.Add(node22);

            var obsKeyValue1 = new KeyValueImpl("MEASURE_1", complexNodes1);

            var obsKeyValue2 = new KeyValueImpl("MEASURE_1", complexNodes2);

            var obsConfValues = new List<IComplexNodeValue>();
            obsConfValues.Add(new ComplexNodeValue(typeof(string), "N"));
            obsConfValues.Add(new ComplexNodeValue(typeof(string), "C"));
            obsConfValues.Add(new ComplexNodeValue(typeof(string), "R"));

            var obsConfKeyValue = new KeyValueImpl("OBS_CONF", obsConfValues);
            var dataWriterManager = new DataWriterManager(new SdmxJsonDataWriterFactory()
            {
                UseHierarchicalCodelists = false
            });
            using (Stream writer = File.Create(mode))
            using (IDataWriterEngine dataWriter = dataWriterManager.GetDataWriterEngine(sdmxJsonFormat, writer))
            {

                var header = GetHeader(dsd);
                dataWriter.WriteHeader(header);
                dataWriter.StartDataset(dataflow, dsd, datasetHeaderBean);

                dataWriter.StartSeries();
                dataWriter.WriteSeriesKeyValue("FREQ", "M");
                dataWriter.WriteSeriesKeyValue("REF_AREA", "GR");
                dataWriter.WriteSeriesKeyValue("ADJUSTMENT", "N");
                dataWriter.WriteSeriesKeyValue("STS_INDICATOR", "PROD");
                dataWriter.WriteSeriesKeyValue("STS_ACTIVITY", "NS0030");
                dataWriter.WriteSeriesKeyValue("STS_INSTITUTION", "1");
                dataWriter.WriteSeriesKeyValue("STS_BASE_YEAR", "2000");
                dataWriter.WriteAttributeValue("TIME_FORMAT", "P1M");

                dataWriter.WriteObservation("1999-M01");
                dataWriter.WriteMeasureValue("MEASURE_2", "123.456");
                dataWriter.WriteComplexMeasureValue(obsKeyValue1);
                dataWriter.WriteComplexAttributeValue(obsConfKeyValue);

                dataWriter.WriteObservation("2000-M03");
                dataWriter.WriteMeasureValue("MEASURE_2", "13.456");
                dataWriter.WriteComplexMeasureValue(obsKeyValue2);
                dataWriter.WriteComplexAttributeValue(obsConfKeyValue);
            }

            // READ & VERIFY JSON
            JObject result = JObject.Parse(File.ReadAllText(mode), new JsonLoadSettings() { LineInfoHandling = LineInfoHandling.Ignore });
            var tokens = new Dictionary<string, string>
             {
                {"data.dataSets[0].series.0:0:0:0:0:0:0.attributes[0]", "0"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.observations.0[0][0]", "2.3"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.observations.0[0][1]", "NaN"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.observations.0[1]", "123.456"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.observations.0[2][0]", "N"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.observations.0[2][1]", "C"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.observations.0[2][2]", "R"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.observations.1[1]", "13.456"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.observations.1[0][0]", "30000"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.observations.1[0][1]", "INF"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.observations.1[2][0]", "N"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.observations.1[2][1]", "C"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.observations.1[2][2]", "R"},
                {"data.structures[0].dimensions.series[4].id", "STS_ACTIVITY"},
                {"data.structures[0].attributes.series[0].id", "TIME_FORMAT"},
                {"data.structures[0].attributes.observation[0].id", "OBS_CONF"},
                {"data.structures[0].dimensions.series[4].values[0].id", "NS0030"},
                {"data.structures[0].dimensions.observation[0].id", "TIME_PERIOD"},
                {"data.structures[0].dimensions.observation[0].values[0].name", "1999-M01"},
                {"data.structures[0].dimensions.observation[0].values[1].start", "2000-03-01T00:00:00"},
                {"data.structures[0].measures.observation[1].id", "MEASURE_2"},
 
             };

            ValidateTokens(result, tokens);
        }
        [Test]
        public void MultipleMeasuresComplexTest2Series()
        {
            var sdmxObjects = GetSdmxObjects(Path.Combine("tests", "v30", "test-sdmxv3.0.0-measures-array-ESTAT+STS+2.0-DF-DSD-full.xml"));

            var objectRetrievalManager = new InMemoryRetrievalManager(sdmxObjects);
            var dataflow = objectRetrievalManager.GetMaintainableObject<IDataflowObject>(new MaintainableRefObjectImpl("ESTAT", "SSTSCONS_PROD_M", "2.0"));
            var dsd = objectRetrievalManager.GetMaintainableObject<IDataStructureObject>(dataflow.DataStructureRef);

            Assume.That(dataflow, Is.Not.Null);
            Assume.That(dsd, Is.Not.Null);
            // WRITE XML
            string mode = "tests/Data/complex2series.json";
            var preferedLanguageTranslator = new BestMatchLanguageTranslator(
                 new List<CultureInfo>() { CultureInfo.GetCultureInfo("it-IT"), CultureInfo.GetCultureInfo("fr"), CultureInfo.GetCultureInfo("en-US") },
                 sdmxObjects,
                 CultureInfo.GetCultureInfo("en"));

            var dataType = DataType.GetFromEnum(DataEnumType.Json20);
            var sdmxJsonFormat = new SdmxJsonDataFormat(
                new InMemorySdmxSuperObjectRetrievalManager(new SuperObjectsBuilder(), sdmxObjects),
                dataType,
                preferedLanguageTranslator,
                new InMemoryRetrievalManager(sdmxObjects)
            );
            var datasetHeaderBean = new DatasetHeaderCore("SOME_DATASET_ID", DatasetAction.GetFromEnum(DatasetActionEnumType.Information), new DatasetStructureReferenceCore(dsd.AsReference)); 


            List<IComplexNodeValue> complexNodes1 = new List<IComplexNodeValue>();

            ComplexNodeValue node1 = new ComplexNodeValue(typeof(string), "2.3", null);
            ComplexNodeValue node11 = new ComplexNodeValue(typeof(string), "NaN", null);
            complexNodes1.Add(node1);
            complexNodes1.Add(node11);

            List<IComplexNodeValue> complexNodes2 = new List<IComplexNodeValue>();

            ComplexNodeValue node2 = new ComplexNodeValue(typeof(string), "30000", null);
            ComplexNodeValue node22 = new ComplexNodeValue(typeof(string), "INF", null);
            complexNodes2.Add(node2);
            complexNodes2.Add(node22);

            var obsKeyValue1 = new KeyValueImpl("MEASURE_1", complexNodes1);

            var obsKeyValue2 = new KeyValueImpl("MEASURE_1", complexNodes2);

            var obsConfValues = new List<IComplexNodeValue>();
            obsConfValues.Add(new ComplexNodeValue(typeof(string), "N"));
            obsConfValues.Add(new ComplexNodeValue(typeof(string), "C"));
            obsConfValues.Add(new ComplexNodeValue(typeof(string), "R"));

            var obsConfKeyValue = new KeyValueImpl("OBS_CONF", obsConfValues);
            var dataWriterManager = new DataWriterManager(new SdmxJsonDataWriterFactory()
            {
                UseHierarchicalCodelists = false
            });
            using (Stream writer = File.Create(mode))
            using (IDataWriterEngine dataWriter = dataWriterManager.GetDataWriterEngine(sdmxJsonFormat, writer))
            {

                var header = GetHeader(dsd);
                dataWriter.WriteHeader(header);
                dataWriter.StartDataset(dataflow, dsd, datasetHeaderBean);

                dataWriter.StartSeries();
                dataWriter.WriteSeriesKeyValue("FREQ", "M");
                dataWriter.WriteSeriesKeyValue("REF_AREA", "GR");
                dataWriter.WriteSeriesKeyValue("ADJUSTMENT", "N");
                dataWriter.WriteSeriesKeyValue("STS_INDICATOR", "PROD");
                dataWriter.WriteSeriesKeyValue("STS_ACTIVITY", "NS0030");
                dataWriter.WriteSeriesKeyValue("STS_INSTITUTION", "1");
                dataWriter.WriteSeriesKeyValue("STS_BASE_YEAR", "2000");
                dataWriter.WriteAttributeValue("TIME_FORMAT", "P1M");

                dataWriter.WriteObservation("1999-M01");
                dataWriter.WriteMeasureValue("MEASURE_2", "123.456");
                dataWriter.WriteComplexMeasureValue(obsKeyValue1);
                dataWriter.WriteComplexAttributeValue(obsConfKeyValue);


                dataWriter.StartSeries();
                dataWriter.WriteSeriesKeyValue("FREQ", "M");
                dataWriter.WriteSeriesKeyValue("REF_AREA", "EL");
                dataWriter.WriteSeriesKeyValue("ADJUSTMENT", "N");
                dataWriter.WriteSeriesKeyValue("STS_INDICATOR", "PROD");
                dataWriter.WriteSeriesKeyValue("STS_ACTIVITY", "NS0030");
                dataWriter.WriteSeriesKeyValue("STS_INSTITUTION", "1");
                dataWriter.WriteSeriesKeyValue("STS_BASE_YEAR", "2000");
                dataWriter.WriteAttributeValue("TIME_FORMAT", "P1M");

                dataWriter.WriteObservation("2000-M03");
                dataWriter.WriteMeasureValue("MEASURE_2", "13.456");
                dataWriter.WriteComplexMeasureValue(obsKeyValue2);
                dataWriter.WriteComplexAttributeValue(obsConfKeyValue);
            }

            // READ & VERIFY JSON
            JObject result = JObject.Parse(File.ReadAllText(mode), new JsonLoadSettings() { LineInfoHandling = LineInfoHandling.Ignore });
            var tokens = new Dictionary<string, string>
             {
                {"data.dataSets[0].series.0:0:0:0:0:0:0.attributes[0]", "0"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.observations.0[0][0]", "2.3"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.observations.0[0][1]", "NaN"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.observations.0[1]", "123.456"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.observations.0[2][0]", "N"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.observations.0[2][1]", "C"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.observations.0[2][2]", "R"},
                {"data.dataSets[0].series.0:1:0:0:0:0:0.observations.1[1]", "13.456"},
                {"data.dataSets[0].series.0:1:0:0:0:0:0.observations.1[0][0]", "30000"},
                {"data.dataSets[0].series.0:1:0:0:0:0:0.observations.1[0][1]", "INF"},
                {"data.dataSets[0].series.0:1:0:0:0:0:0.observations.1[2][0]", "N"},
                {"data.dataSets[0].series.0:1:0:0:0:0:0.observations.1[2][1]", "C"},
                {"data.dataSets[0].series.0:1:0:0:0:0:0.observations.1[2][2]", "R"},
                {"data.structures[0].dimensions.series[1].id", "REF_AREA"},
                {"data.structures[0].attributes.series[0].id", "TIME_FORMAT"},
                {"data.structures[0].attributes.observation[0].id", "OBS_CONF"},
                {"data.structures[0].dimensions.series[1].values[1].id", "EL"},
                {"data.structures[0].dimensions.observation[0].id", "TIME_PERIOD"},
                {"data.structures[0].dimensions.observation[0].values[0].name", "1999-M01"},
                {"data.structures[0].dimensions.observation[0].values[1].start", "2000-03-01T00:00:00"},
                {"data.structures[0].measures.observation[1].id", "MEASURE_2"},

             };
            ValidateTokens(result, tokens);
        }
        [Test]
        public void MultipleMeasuresComplexTest2SeriesAllDim()
        {
            var sdmxObjects = GetSdmxObjects(Path.Combine("tests", "v30", "test-sdmxv3.0.0-measures-array-ESTAT+STS+2.0-DF-DSD-full.xml"));

            var objectRetrievalManager = new InMemoryRetrievalManager(sdmxObjects);
            var dataflow = objectRetrievalManager.GetMaintainableObject<IDataflowObject>(new MaintainableRefObjectImpl("ESTAT", "SSTSCONS_PROD_M", "2.0"));
            var dsd = objectRetrievalManager.GetMaintainableObject<IDataStructureObject>(dataflow.DataStructureRef);

            Assume.That(dataflow, Is.Not.Null);
            Assume.That(dsd, Is.Not.Null);
            // WRITE XML
            string mode = "tests/Data/complex2series-alldim.json";
            var preferedLanguageTranslator = new BestMatchLanguageTranslator(
                 new List<CultureInfo>() { CultureInfo.GetCultureInfo("it-IT"), CultureInfo.GetCultureInfo("fr"), CultureInfo.GetCultureInfo("en-US") },
                 sdmxObjects,
                 CultureInfo.GetCultureInfo("en"));

            var dataType = DataType.GetFromEnum(DataEnumType.Json20);
            var sdmxJsonFormat = new SdmxJsonDataFormat(
                new InMemorySdmxSuperObjectRetrievalManager(new SuperObjectsBuilder(), sdmxObjects),
                dataType,
                preferedLanguageTranslator,
                new InMemoryRetrievalManager(sdmxObjects)
            );
            var datasetHeaderBean = new DatasetHeaderCore("SOME_DATASET_ID", 
                DatasetAction.GetFromEnum(DatasetActionEnumType.Information), 
                new DatasetStructureReferenceCore("test", dsd.AsReference, null, null, DatasetStructureReference.AllDimensions));

            List<IComplexNodeValue> complexNodes1 = new List<IComplexNodeValue>();

            ComplexNodeValue node1 = new ComplexNodeValue(typeof(string), "2.3", null);
            ComplexNodeValue node11 = new ComplexNodeValue(typeof(string), "NaN", null);
            complexNodes1.Add(node1);
            complexNodes1.Add(node11);

            List<IComplexNodeValue> complexNodes2 = new List<IComplexNodeValue>();

            ComplexNodeValue node2 = new ComplexNodeValue(typeof(string), "30000", null);
            ComplexNodeValue node22 = new ComplexNodeValue(typeof(string), "INF", null);
            complexNodes2.Add(node2);
            complexNodes2.Add(node22);

            var obsKeyValue1 = new KeyValueImpl("MEASURE_1", complexNodes1);

            var obsKeyValue2 = new KeyValueImpl("MEASURE_1", complexNodes2);

            var obsConfValues = new List<IComplexNodeValue>();
            obsConfValues.Add(new ComplexNodeValue(typeof(string), "N"));
            obsConfValues.Add(new ComplexNodeValue(typeof(string), "C"));
            obsConfValues.Add(new ComplexNodeValue(typeof(string), "R"));

            var obsConfKeyValue = new KeyValueImpl("OBS_CONF", obsConfValues);
            var dataWriterManager = new DataWriterManager(new SdmxJsonDataWriterFactory()
            {
                UseHierarchicalCodelists = false
            });
            var annotation = new AnnotationMutableCore() {Id="@SDMX",Title="TIME_PERID", Type="LAYOUT_ROW"};
            using (Stream writer = File.Create(mode))
            using (IDataWriterEngine dataWriter = dataWriterManager.GetDataWriterEngine(sdmxJsonFormat, writer))
            {

                var header = GetHeader(dsd);
                dataWriter.WriteHeader(header);
                dataWriter.StartDataset(dataflow, dsd, datasetHeaderBean, new AnnotationObjectCore(annotation, null));

                dataWriter.StartSeries();
                dataWriter.WriteSeriesKeyValue("FREQ", "M");
                dataWriter.WriteSeriesKeyValue("REF_AREA", "GR");
                dataWriter.WriteSeriesKeyValue("ADJUSTMENT", "N");
                dataWriter.WriteSeriesKeyValue("STS_INDICATOR", "PROD");
                dataWriter.WriteSeriesKeyValue("STS_ACTIVITY", "NS0030");
                dataWriter.WriteSeriesKeyValue("STS_INSTITUTION", "1");
                dataWriter.WriteSeriesKeyValue("STS_BASE_YEAR", "2000");
                dataWriter.WriteAttributeValue("TIME_FORMAT", "P1M");

                dataWriter.WriteObservation("1999-M01");
                dataWriter.WriteMeasureValue("MEASURE_2", "123.456");
                dataWriter.WriteComplexMeasureValue(obsKeyValue1);
                dataWriter.WriteComplexAttributeValue(obsConfKeyValue);

                dataWriter.WriteObservation("1999-M02");
                dataWriter.WriteMeasureValue("MEASURE_2", "7.891");
                dataWriter.WriteComplexMeasureValue(obsKeyValue1);
                dataWriter.WriteComplexAttributeValue(obsConfKeyValue);
                dataWriter.StartSeries();
                dataWriter.WriteSeriesKeyValue("FREQ", "M");
                dataWriter.WriteSeriesKeyValue("REF_AREA", "EL");
                dataWriter.WriteSeriesKeyValue("ADJUSTMENT", "N");
                dataWriter.WriteSeriesKeyValue("STS_INDICATOR", "PROD");
                dataWriter.WriteSeriesKeyValue("STS_ACTIVITY", "NS0030");
                dataWriter.WriteSeriesKeyValue("STS_INSTITUTION", "1");
                dataWriter.WriteSeriesKeyValue("STS_BASE_YEAR", "2000");
                dataWriter.WriteAttributeValue("TIME_FORMAT", "P1M");

                dataWriter.WriteObservation("2000-M03");
                dataWriter.WriteMeasureValue("MEASURE_2", "13.456");
                dataWriter.WriteComplexMeasureValue(obsKeyValue2);
                dataWriter.WriteComplexAttributeValue(obsConfKeyValue);
            }

            // READ & VERIFY JSON
            JObject result = JObject.Parse(File.ReadAllText(mode), new JsonLoadSettings() { LineInfoHandling = LineInfoHandling.Ignore });
            var tokens = new Dictionary<string, string>
             {
                {"data.dataSets[0].annotations[0]", "0"},
                {"data.dataSets[0].observations.0:0:0:0:0:0:0:0[0][0]", "2.3"},
                {"data.dataSets[0].observations.0:0:0:0:0:0:0:0[0][1]", "NaN"},
                {"data.dataSets[0].observations.0:0:0:0:0:0:0:0[1]", "123.456"},
                {"data.dataSets[0].observations.0:0:0:0:0:0:0:0[2]", "0"},
                {"data.dataSets[0].observations.0:0:0:0:0:0:0:0[3][0]", "N"},
                {"data.dataSets[0].observations.0:0:0:0:0:0:0:0[3][1]", "C"},
                {"data.dataSets[0].observations.0:0:0:0:0:0:0:0[3][2]", "R"},

                {"data.dataSets[0].observations.0:0:0:0:0:0:0:1[0][0]", "2.3"},
                {"data.dataSets[0].observations.0:0:0:0:0:0:0:1[0][1]", "NaN"},
                {"data.dataSets[0].observations.0:0:0:0:0:0:0:1[1]", "7.891"},
                {"data.dataSets[0].observations.0:0:0:0:0:0:0:1[2]", "0"},
                {"data.dataSets[0].observations.0:0:0:0:0:0:0:1[3][0]", "N"},
                {"data.dataSets[0].observations.0:0:0:0:0:0:0:1[3][1]", "C"},
                {"data.dataSets[0].observations.0:0:0:0:0:0:0:1[3][2]", "R"},

                {"data.dataSets[0].observations.0:1:0:0:0:0:0:2[1]", "13.456"},
                {"data.dataSets[0].observations.0:1:0:0:0:0:0:2[0][0]", "30000"},
                {"data.dataSets[0].observations.0:1:0:0:0:0:0:2[0][1]", "INF"},
                {"data.dataSets[0].observations.0:1:0:0:0:0:0:2[3][0]", "N"},
                {"data.dataSets[0].observations.0:1:0:0:0:0:0:2[3][1]", "C"},
                {"data.dataSets[0].observations.0:1:0:0:0:0:0:2[3][2]", "R"},
                {"data.structures[0].dimensions.observation[1].id", "REF_AREA"},
                {"data.structures[0].attributes.observation[0].id", "TIME_FORMAT"},
                {"data.structures[0].attributes.observation[1].id", "OBS_CONF"},
                {"data.structures[0].dimensions.observation[1].values[1].id", "EL"},
                {"data.structures[0].dimensions.observation[7].id", "TIME_PERIOD"},
                {"data.structures[0].dimensions.observation[7].values[0].name", "1999-M01"},
                {"data.structures[0].dimensions.observation[7].values[2].start", "2000-03-01T00:00:00"},
                {"data.structures[0].dimensions.observation[7].values[1].name", "1999-M02"},
                {"data.structures[0].measures.observation[1].id", "MEASURE_2"},
             };
            ValidateTokens(result, tokens);
        }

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
            string mode = "tests/Data/ShouldSupportArrayAttributesAtSeries-timeperiod.json";
            var preferedLanguageTranslator = new BestMatchLanguageTranslator(
                 new List<CultureInfo>() { CultureInfo.GetCultureInfo("it-IT"), CultureInfo.GetCultureInfo("fr"), CultureInfo.GetCultureInfo("en-US") },
                 sdmxObjects,
                 CultureInfo.GetCultureInfo("en"));

            var dataType = DataType.GetFromEnum(DataEnumType.Json20);
            var sdmxJsonFormat = new SdmxJsonDataFormat(
                new InMemorySdmxSuperObjectRetrievalManager(new SuperObjectsBuilder(), sdmxObjects),
                dataType,
                preferedLanguageTranslator,
                new InMemoryRetrievalManager(sdmxObjects)
            );
            var datasetHeaderBean = new DatasetHeaderCore("SOME_DATASET_ID", 
                DatasetAction.GetFromEnum(DatasetActionEnumType.Information), 
                new DatasetStructureReferenceCore(dsd.AsReference));

            List<IComplexNodeValue> complexNodes1 = new List<IComplexNodeValue>();

            ComplexNodeValue node1 = new ComplexNodeValue(typeof(string), "2.3", null);
            ComplexNodeValue node11 = new ComplexNodeValue(typeof(string), "NaN", null);
            complexNodes1.Add(node1);
            complexNodes1.Add(node11);

            List<IComplexNodeValue> complexNodes2 = new List<IComplexNodeValue>();

            ComplexNodeValue node2 = new ComplexNodeValue(typeof(string), "30000", null);
            ComplexNodeValue node22 = new ComplexNodeValue(typeof(string), "INF", null);
            complexNodes2.Add(node2);
            complexNodes2.Add(node22);

            var obsKeyValue1 = new KeyValueImpl("MEASURE_1", complexNodes1);

            var obsKeyValue2 = new KeyValueImpl("MEASURE_1", complexNodes2);

            var obsConfValues = new List<IComplexNodeValue>();
            obsConfValues.Add(new ComplexNodeValue(typeof(string), "N"));
            obsConfValues.Add(new ComplexNodeValue(typeof(string), "C"));
            obsConfValues.Add(new ComplexNodeValue(typeof(string), "R"));

            var obsConfKeyValue = new KeyValueImpl("OBS_CONF", obsConfValues);
            var dataWriterManager = new DataWriterManager(new SdmxJsonDataWriterFactory()
            {
                UseHierarchicalCodelists = false
            });
            using (Stream writer = File.Create(mode))
            using (IDataWriterEngine dataWriter = dataWriterManager.GetDataWriterEngine(sdmxJsonFormat, writer))
            {

                var header = GetHeader(dsd);
                dataWriter.WriteHeader(header);
                dataWriter.StartDataset(dataflow, dsd, datasetHeaderBean);

                dataWriter.StartGroup("Sibling");
                dataWriter.WriteGroupKeyValue("REF_AREA","IT");
                dataWriter.WriteGroupKeyValue("ADJUSTMENT","C");
                dataWriter.WriteGroupKeyValue("STS_INDICATOR","TOVD");
                dataWriter.WriteGroupKeyValue("STS_ACTIVITY","NS0040");
                dataWriter.WriteGroupKeyValue("STS_INSTITUTION","1");
                dataWriter.WriteGroupKeyValue("STS_BASE_YEAR","2000");
                dataWriter.WriteAttributeValue("DECIMALS", "2");
                dataWriter.WriteAttributeValue("TITLE_COMPL", "Elements of the full national etc.");
                dataWriter.WriteAttributeValue("UNIT_MULT", "0");

                dataWriter.StartGroup("Sibling");
                dataWriter.WriteGroupKeyValue("REF_AREA","IT");
                dataWriter.WriteGroupKeyValue("ADJUSTMENT","C");
                dataWriter.WriteGroupKeyValue("STS_INDICATOR","TOVT");
                dataWriter.WriteGroupKeyValue("STS_ACTIVITY","NS0040");
                dataWriter.WriteGroupKeyValue("STS_INSTITUTION","1");
                dataWriter.WriteGroupKeyValue("STS_BASE_YEAR","2000");
                dataWriter.WriteAttributeValue("DECIMALS", "2");
                dataWriter.WriteAttributeValue("TITLE_COMPL", "Elements of the full national etc.");
                dataWriter.WriteAttributeValue("UNIT_MULT", "0");

                dataWriter.StartGroup("Sibling");
                dataWriter.WriteGroupKeyValue("REF_AREA","IT");
                dataWriter.WriteGroupKeyValue("ADJUSTMENT","S");
                dataWriter.WriteGroupKeyValue("STS_INDICATOR","PROD");
                dataWriter.WriteGroupKeyValue("STS_ACTIVITY","NS0021");
                dataWriter.WriteGroupKeyValue("STS_INSTITUTION","1");
                dataWriter.WriteGroupKeyValue("STS_BASE_YEAR","2000");
                dataWriter.WriteAttributeValue("DECIMALS", "2");
                dataWriter.WriteAttributeValue("TITLE_COMPL", "Elements of the full national etc.");
                dataWriter.WriteAttributeValue("UNIT_MULT", "0");

                dataWriter.StartGroup("Sibling");
                dataWriter.WriteGroupKeyValue("REF_AREA","IT");
                dataWriter.WriteGroupKeyValue("ADJUSTMENT","W");
                dataWriter.WriteGroupKeyValue("STS_INDICATOR","PROD");
                dataWriter.WriteGroupKeyValue("STS_ACTIVITY","NS0020");
                dataWriter.WriteGroupKeyValue("STS_INSTITUTION","1");
                dataWriter.WriteGroupKeyValue("STS_BASE_YEAR","2000");
                dataWriter.WriteAttributeValue("DECIMALS", "2");
                dataWriter.WriteAttributeValue("TITLE_COMPL", "Elements of the full national etc.");
                dataWriter.WriteAttributeValue("UNIT_MULT", "0");

                dataWriter.StartGroup("Sibling");
                dataWriter.WriteGroupKeyValue("REF_AREA","IT");
                dataWriter.WriteGroupKeyValue("ADJUSTMENT","W");
                dataWriter.WriteGroupKeyValue("STS_INDICATOR","TOVD");
                dataWriter.WriteGroupKeyValue("STS_ACTIVITY","NS0050");
                dataWriter.WriteGroupKeyValue("STS_INSTITUTION","1");
                dataWriter.WriteGroupKeyValue("STS_BASE_YEAR","2000");
                dataWriter.WriteAttributeValue("DECIMALS", "2");
                dataWriter.WriteAttributeValue("TITLE_COMPL", "Elements of the full national etc.");
                dataWriter.WriteAttributeValue("UNIT_MULT", "0");

                dataWriter.StartGroup("Sibling");
                dataWriter.WriteGroupKeyValue("REF_AREA","IT");
                dataWriter.WriteGroupKeyValue("ADJUSTMENT","W");
                dataWriter.WriteGroupKeyValue("STS_INDICATOR","TOVT");
                dataWriter.WriteGroupKeyValue("STS_ACTIVITY","NS0030");
                dataWriter.WriteGroupKeyValue("STS_INSTITUTION","1");
                dataWriter.WriteGroupKeyValue("STS_BASE_YEAR","2000");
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

            // READ & VERIFY JSON
            JObject result = JObject.Parse(File.ReadAllText(mode), new JsonLoadSettings() { LineInfoHandling = LineInfoHandling.Ignore });
            var tokens = new Dictionary<string, string>
             {
                {"data.dataSets[0].series.0:0:0:0:0:0:0.attributes[0]", "0"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.attributes[1]", "0"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.attributes[2]", "0"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.attributes[3]", "0"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.attributes[4][0]", "IT"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.observations.0[0]", "1.1"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.observations.0[1]", "2"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.observations.0[2][0]", "1.1"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.observations.0[2][1]", "2"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.observations.0[3]", "0"},
                {"data.dataSets[0].series.0:0:0:0:0:0:0.observations.0[4][0]", "F"},
                {"data.structures[0].dimensions.series[1].id", "REF_AREA"},
                {"data.structures[0].attributes.series[0].id", "AVAILABILITY"},
                {"data.structures[0].attributes.series[1].id", "BREAKS"},
                {"data.structures[0].attributes.series[2].id", "COLLECTION"},
                {"data.structures[0].attributes.series[3].id", "TIME_FORMAT"},
                {"data.structures[0].attributes.observation[0].id", "OBS_CONF"},
                {"data.structures[0].attributes.observation[1].id", "OBS_STATUS"},
                {"data.structures[0].dimensions.series[1].values[0].id", "IT"},
                {"data.structures[0].dimensions.observation[0].id", "TIME_PERIOD"},
                {"data.structures[0].dimensions.observation[0].values[0].name", "2005-01"},
                {"data.structures[0].dimensions.observation[0].values[1].start", "2005-02-01T00:00:00"},
                {"data.structures[0].measures.observation[1].id", "MEASURE2"},

             };
            ValidateTokens(result, tokens);
        }
        private static void ValidateTokens(JObject result, Dictionary<string, string> tokens)
        {
            foreach (var expected in tokens)
            {
                System.Diagnostics.Debug.WriteLine(expected.Key);
                var tokenToCheck = result.SelectToken(expected.Key);
                Assert.NotNull(tokenToCheck, expected.Key);
                if (expected.Key.EndsWith("start") || expected.Key.EndsWith("end"))
                {
                    var value = DateUtil.FormatDate(tokenToCheck.Value<DateTime>(), TimeFormatEnumType.DateTime);
                    Assert.That(value, Is.EqualTo(expected.Value));
                }
                else
                {
                    var value1 = tokenToCheck.Value<object>();
                    var value = Convert.ToString(value1, CultureInfo.InvariantCulture);
                    Assert.That(value, Is.EqualTo(expected.Value));
                }
            }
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
        private static void VerifyJsonResult(JObject jObject)
        {
            Assert.IsNotNull(jObject.SelectToken("meta.id"));
            Assert.IsNotNull(jObject.SelectToken("meta.schema"));
            Assert.IsNotNull(jObject.SelectToken("meta.prepared").Value<DateTime>());
            Assert.AreEqual(false, jObject.SelectToken("meta.test").Value<bool>());

            Assert.IsNotNull(jObject.SelectToken("data"));
            Assert.IsNotNull(jObject.SelectToken("data.dataSets"));
            Assert.IsNotNull(jObject.SelectToken("data.dataSets[0].action"));
            Assert.IsNotNull(jObject.SelectToken("data.dataSets[0].links"));
            Assert.IsNotNull(jObject.SelectToken("data.dataSets[0].links[0].urn"));
            Assert.IsNotNull(jObject.SelectToken("data.dataSets[0].links[0].rel"));
            Assert.IsNotNull(jObject.SelectToken("data.structures"));
            Assert.IsNotNull(jObject.SelectToken("data.structures[0].links"));
            Assert.IsNotNull(jObject.SelectToken("data.structures[0].dimensions"));
            Assert.IsNotNull(jObject.SelectToken("data.structures[0].attributes"));
            Assert.IsNotNull(jObject.SelectToken("data.structures[0].measures"));
            Assert.IsNotNull(jObject.SelectToken("data.structures[0].annotations"));
        }

        #region DataStructureObject wrapper
        private class UnorderedDataStructureObject(IDataStructureObject structure) : IDataStructureObject
        {
            public ISet<ISdmxObject> Composites => structure.Composites;

            public ISet<ICrossReference> CrossReferences => structure.CrossReferences;

            public IList<ICrossReference> AllCrossReferences => structure.AllCrossReferences;

            public ISdmxStructure Parent => structure.Parent;

            public ISet<IIdentifiableObject> IdentifiableComposites => structure.IdentifiableComposites;

            public IIdentifiableObject IdentifiableParent => structure.IdentifiableParent;

            public IMaintainableObject MaintainableParent => structure.MaintainableParent;

            ISdmxObject ISdmxObject.Parent => structure.Parent;

            public SdmxStructureType StructureType => structure.StructureType;

            public bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties) => structure.DeepEquals(sdmxObject, includeFinalProperties);

            public bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties, IDiffReport report) => structure.DeepEquals(sdmxObject, includeFinalProperties, report);

            public ISet<T> GetComposites<T>(Type type) => structure.GetComposites<T>(type);

            public T GetParent<T>(bool includeThisInSearch) where T : class => structure.GetParent<T>(includeThisInSearch);

            public IReadOnlyList<string> GetSupportedLanguages() => structure.GetSupportedLanguages();

            public string BeanKey => structure.BeanKey;

            public IList<IAnnotation> Annotations => structure.Annotations;

            public ISet<IAnnotation> GetAnnotationsByTitle(string title) => structure.GetAnnotationsByTitle(title);

            public ISet<IAnnotation> GetAnnotationsByType(string type) => structure.GetAnnotationsByType(type);

            public bool HasAnnotationType(string annoationType) => structure.HasAnnotationType(annoationType);

            public IList<ITextTypeWrapper> AllTextTypes => structure.AllTextTypes;

            public IList<ILinkObject> Links => structure.Links;

            public IStructureReference AsReference => structure.AsReference;

            public string Id => structure.Id;

            public Uri Uri => structure.Uri;

            public Uri Urn => structure.Urn;

            public string GetFullIdPath(bool includeDifferentTypes) => structure.GetFullIdPath(includeDifferentTypes);

            public string Description => structure.Description;

            public IList<ITextTypeWrapper> Descriptions => structure.Descriptions;

            public string Name => structure.Name;

            public IList<ITextTypeWrapper> Names => structure.Names;

            public int CompareTo(IMaintainableObject other) => structure.CompareTo(other);

            public string AgencyId => structure.AgencyId;

            public ISdmxDate EndDate => structure.EndDate;

            public TertiaryBool IsExternalReference => structure.IsExternalReference;

            public TertiaryBool IsFinal => structure.IsFinal;

            public IDataStructureMutableObject MutableInstance => structure.MutableInstance;

            public IList<IAttributeObject> ObservationAttributes => structure.ObservationAttributes;

            public IMeasure PrimaryMeasure => structure.PrimaryMeasure;

            public IList<IMeasure> Measures => structure.Measures;

            public IMeasure GetMeasure(string id) => structure.GetMeasure(id);

            public ICrossReference MetadataStructure => structure.MetadataStructure;

            public IDimension TimeDimension => structure.TimeDimension;

            public IAttributeObject GetAttribute(string id) => structure.GetAttribute(id);

            public IComponent GetComponent(string id) => structure.GetComponent(id);

            public IDimension GetDimension(string id) => structure.GetDimension(id);

            public IAttributeObject GetDimensionGroupAttribute(string id) => structure.GetDimensionGroupAttribute(id);

            public IList<IDimension> GetDimensions(params SdmxStructureEnumType[] include) => structure.GetDimensions(include).Reverse().ToList();

            public IGroup GetGroup(string groupId) => structure.GetGroup(groupId);

            public IAttributeObject GetGroupAttribute(string id) => structure.GetGroupAttribute(id);

            public IList<IAttributeObject> GetGroupAttributes(string groupId, bool includeDimensionGroups) => structure.GetGroupAttributes(groupId, includeDimensionGroups);

            public IAttributeObject GetObservationAttribute(string id) => structure.GetObservationAttribute(id);

            public IList<IAttributeObject> GetObservationAttributes(string crossSectionalConcept) => structure.GetObservationAttributes(crossSectionalConcept);

            public IList<IAttributeObject> GetSeriesAttributes(string crossSectionalConcept) => structure.GetSeriesAttributes(crossSectionalConcept);

            public IList<IMetadataAttributeUsage> GetMetadataAttributes() => structure.GetMetadataAttributes();

            public IMetadataAttributeUsage GetMetadataAttribute(string id) => structure.GetMetadataAttribute(id);

            public IList<IMetadataAttributeUsage> GetDatasetMetadataAttributes() => structure.GetDatasetMetadataAttributes();

            public IList<IMetadataAttributeUsage> GetGroupMetadataAttributes() => structure.GetGroupMetadataAttributes();

            public IList<IMetadataAttributeUsage> GetGroupMetadataAttributes(string groupId, bool includeDimensionGroup) => structure.GetGroupMetadataAttributes(groupId, includeDimensionGroup);

            public IList<IMetadataAttributeUsage> GetDimensionGroupMetadataAttributes() => structure.GetDimensionGroupMetadataAttributes();

            public IList<IMetadataAttributeUsage> GetObservationMetadataAttributes() => structure.GetObservationMetadataAttributes();

            public IList<IMetadataAttributeUsage> GetObservationMetadataAttributes(string crossSectionalConcept) => structure.GetObservationMetadataAttributes(crossSectionalConcept);

            public IList<IMetadataAttributeUsage> GetSeriesMetadataAttributes(string crossSectionalConcept) => structure.GetSeriesMetadataAttributes(crossSectionalConcept);

            public IDataStructureObject GetStub(Uri actualLocation, bool isServiceUrl) => structure.GetStub(actualLocation, isServiceUrl);

            public bool HasFrequencyDimension() => structure.HasFrequencyDimension();

            public bool IsCompatible(SdmxSchema schemaVersion) => structure.IsCompatible(schemaVersion);

            public IAttributeList AttributeList => structure.AttributeList;

            public IList<IAttributeObject> Attributes => structure.Attributes;

            public IList<IComponent> Components => structure.Components;

            public IList<IAttributeObject> DatasetAttributes => structure.DatasetAttributes;

            public IList<IAttributeObject> DimensionGroupAttributes => structure.DimensionGroupAttributes;

            public IDimensionList DimensionList => structure.DimensionList;

            public IDimension FrequencyDimension => structure.FrequencyDimension;

            public IList<IAttributeObject> GroupAttributes => structure.GroupAttributes;

            public IList<IGroup> Groups => structure.Groups;

            public IMeasureList MeasureList => structure.MeasureList;

            IMaintainableMutableObject IMaintainableObject.MutableInstance => structure.MutableInstance;

            public Uri ServiceUrl => structure.ServiceUrl;

            public ISdmxDate StartDate
            {
                get => structure.StartDate;
                set => structure.StartDate = value;
            }

            public Uri StructureUrl => structure.StructureUrl;

            public string Version => structure.Version;

            IMaintainableObject IMaintainableObject.GetStub(Uri actualLocation, bool isServiceUrl) => structure.GetStub(actualLocation, isServiceUrl);

            public bool IsFixedVersion => structure.IsFixedVersion;

            public SdmxStandard SdmxVersion
            {
                get => structure.SdmxVersion;
                set => structure.SdmxVersion = value;
            }

            public IList<ICrossReference> CrossReferencedConstrainables => structure.CrossReferencedConstrainables;
        }
        #endregion
    }
}