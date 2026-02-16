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
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using Estat.Sri.SdmxParseBase;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
using Org.Sdmxsource.Sdmx.Api.Engine;
using Org.Sdmxsource.Sdmx.Api.Factory;
using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
using Org.Sdmxsource.Sdmx.Api.Model;
using Org.Sdmxsource.Sdmx.Api.Model.Header;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.ConceptScheme;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.DataParser.Engine;
using Org.Sdmxsource.Sdmx.DataParser.Factory;
using Org.Sdmxsource.Sdmx.DataParser.Manager;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Codelist;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.ConceptScheme;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.DataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.ConceptScheme;
using Org.Sdmxsource.Sdmx.Structureparser.Builder.SuperObjects;
using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
using Org.Sdmxsource.Sdmx.Util.Date;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using Org.Sdmxsource.Translator;
using Org.Sdmxsource.Util.Extensions;
using Org.Sdmxsource.Util.Io;
using Org.Sdmxsource.XmlHelper;

namespace SdmxDataParserTests
{
    /// <summary>
    ///     Test unit for SDMX Data Writers
    /// </summary>
    [TestFixture]
    public class TestDataWriters
    {
        private readonly IDataReaderManager _dataReaderManager = new DataReaderManager();
        private readonly IReadableDataLocationFactory _dataLocationFactory = new ReadableDataLocationFactory();

        #region Public Methods and Operators

        /// <summary>
        /// Tests the cross sectional data writer.
        /// </summary>
        /// <param name="dsd">
        /// The DSD.
        /// </param>
        [TestCase("tests/v20/ESTAT+DEMOGRAPHY+2.1.xml")]
        [TestCase("tests/v20/CENSUSHUB+ESTAT+1.1_alllevels.xml")]
        [TestCase("tests/v20/EGR_1_TS+ESTAT+1.4.xml")]
        [TestCase("tests/v20/CENSAGR_CAPOAZ_GEN+IT1+1.3.xml")]
        public void TestCrossSectionalDataWriter(string dsd)
        {
            ISdmxObjects objects;
            var file = new FileInfo(dsd);
            IStructureParsingManager manager = new StructureParsingManager(SdmxSchemaEnumType.Null);
            using (var readable = new FileReadableDataLocation(file))
            {
                IStructureWorkspace structureWorkspace = manager.ParseStructures(readable);
                objects = structureWorkspace.GetStructureObjects(false);
            }

            foreach (var dataStructureObject in objects.DataStructures)
            {
                var crossDsd = dataStructureObject as ICrossSectionalDataStructureObject;
                Assert.IsNotNull(crossDsd);
                using (var writer = XmlWriter.Create("cross-" + file.Name))
                {
                    var crossWriter = new CrossSectionalWriterEngine(writer, SdmxSchema.GetFromEnum(SdmxSchemaEnumType.VersionTwo));
                    crossWriter.WriteHeader(new HeaderImpl("TEST", "TEST"));
                    crossWriter.StartDataset(null, crossDsd, null);
                    foreach (var component in crossDsd.GetCrossSectionalAttachDataSet(true))
                    {
                        switch (component.StructureType.EnumType)
                        {
                            case SdmxStructureEnumType.Dimension:
                                crossWriter.WriteDataSetKeyValue(component.ConceptRef.ChildReference.Id, "DS");
                                break;
                            case SdmxStructureEnumType.DataAttribute:
                                crossWriter.WriteAttributeValue(component.ConceptRef.ChildReference.Id, "DS");
                                break;
                        }
                    }

                    crossWriter.StartXSGroup();
                    var timeDimension = crossDsd.GetDimensions(SdmxStructureEnumType.TimeDimension).FirstOrDefault();
                    IDimension freq = crossDsd.GetDimensions().FirstOrDefault(dimension => dimension.FrequencyDimension);
                    IAttributeObject timeFormat = crossDsd.Attributes.FirstOrDefault(o => o.TimeFormat);
                    if (timeDimension != null)
                    {
                        crossWriter.WriteXSGroupKeyValue(timeDimension.ConceptRef.ChildReference.Id, "2000");
                        if (freq != null)
                        {
                            crossWriter.WriteXSGroupKeyValue(freq.ConceptRef.ChildReference.Id, "A");
                        }

                        if (timeFormat != null)
                        {
                            crossWriter.WriteAttributeValue(timeFormat.ConceptRef.ChildReference.Id, "DS");
                        }
                    }

                    foreach (var component in crossDsd.GetCrossSectionalAttachGroup(true))
                    {
                        switch (component.StructureType.EnumType)
                        {
                            case SdmxStructureEnumType.Dimension:
                                {
                                    if (!component.Equals(freq))
                                    {
                                        crossWriter.WriteXSGroupKeyValue(component.ConceptRef.ChildReference.Id, "DS");
                                    }
                                }

                                break;
                            case SdmxStructureEnumType.DataAttribute:
                                if (!component.Equals(timeFormat))
                                {
                                    crossWriter.WriteAttributeValue(component.ConceptRef.ChildReference.Id, "DS");
                                }

                                break;
                        }
                    }

                    crossWriter.StartSection();
                    foreach (var component in crossDsd.GetCrossSectionalAttachSection(true))
                    {
                        switch (component.StructureType.EnumType)
                        {
                            case SdmxStructureEnumType.Dimension:
                                crossWriter.WriteXSGroupKeyValue(component.ConceptRef.ChildReference.Id, "DS");
                                break;
                            case SdmxStructureEnumType.DataAttribute:
                                crossWriter.WriteAttributeValue(component.ConceptRef.ChildReference.Id, "DS");
                                break;
                        }
                    }

                    if (crossDsd.CrossSectionalMeasures.Count > 0)
                    {
                        for (int index = 0; index < crossDsd.CrossSectionalMeasures.Count; index++)
                        {
                            var crossSectionalMeasure = crossDsd.CrossSectionalMeasures[index];
                            crossWriter.StartXSObservation(crossSectionalMeasure.Code, "1.002");
                            foreach (var component in crossDsd.GetCrossSectionalAttachObservation())
                            {
                                switch (component.StructureType.EnumType)
                                {
                                    case SdmxStructureEnumType.Dimension:
                                        crossWriter.WriteXSGroupKeyValue(component.ConceptRef.ChildReference.Id, "XS" + index);
                                        break;
                                    case SdmxStructureEnumType.DataAttribute:
                                        crossWriter.WriteAttributeValue(component.ConceptRef.ChildReference.Id, "XSOBS");
                                        break;
                                }
                            }
                        }
                    }
                    else
                    {
                        crossWriter.StartXSObservation(crossDsd.PrimaryMeasure.ConceptRef.ChildReference.Id, "1.002");
                        foreach (var component in crossDsd.GetCrossSectionalAttachObservation())
                        {
                            switch (component.StructureType.EnumType)
                            {
                                case SdmxStructureEnumType.Dimension:
                                    crossWriter.WriteXSGroupKeyValue(component.ConceptRef.ChildReference.Id, "PM");
                                    break;
                                case SdmxStructureEnumType.DataAttribute:
                                    crossWriter.WriteAttributeValue(component.ConceptRef.ChildReference.Id, "PM");
                                    break;
                            }
                        }
                    }

                    crossWriter.Close();
                }
            }
        }


        [TestCase("","")]
        [TestCase("\u0002", "")]
        [TestCase("\u0002ok", "ok")]
        [TestCase("o\u0002k", "ok")]
        [TestCase("ok\u0002", "ok")]
        public void SanitizeXmlTest(string input, string result)
        {
            Assert.AreEqual(result, XmlSanitizerExtensions.RemoveInvalidXmlChars(input));
        }

        /// <summary>
        /// Test unit for <see cref="CompactDataWriterEngine"/>
        /// </summary>
        /// <param name="format">
        /// The format.
        /// </param>
        [TestCase(DataEnumType.Compact20)]
        [TestCase(DataEnumType.Compact21)]
        [TestCase(DataEnumType.Compact30)]
        [TestCase(DataEnumType.Generic20)]
        [TestCase(DataEnumType.Generic21)]
        [TestCase(DataEnumType.EdiTs)]
        public void TestDataWriterEngine(DataEnumType format)
        {
            string outfile = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}.xml", format);
            DataType fromEnum = DataType.GetFromEnum(format);
            var objects = GetSdmxObjects("tests/v21/Structure/test-sdmxv2.1-ESTAT+STS+2.0.xml");
            IDataStructureObject dataStructureObject = objects.DataStructures.First();
            dynamic series = BuildSeries(objects);
            var dataWriterManager = new DataWriterManager();
            var startTime = new DateTime(2005, 1, 1);
            using (Stream writer = File.Create(outfile))
            {
                Stopwatch sw;
                using (IDataWriterEngine dataWriter = dataWriterManager.GetDataWriterEngine(new SdmxDataFormatCore(fromEnum), writer))
                {
                    var header = GetHeader(dataStructureObject);
                    dataWriter.WriteHeader(header);

                    dataWriter.StartDataset(null, dataStructureObject, null);
                    sw = new Stopwatch();
                    sw.Start();

                    sw.Stop();
                    Trace.WriteLine(sw.Elapsed);
                    sw.Reset();

                    sw.Start();
                    foreach (var key in series)
                    {
                        dataWriter.StartSeries();
                        dataWriter.WriteSeriesKeyValue("FREQ", key.f.Id);
                        dataWriter.WriteSeriesKeyValue("REF_AREA", "DE");
                        dataWriter.WriteSeriesKeyValue("ADJUSTMENT", key.ad.Id);
                        dataWriter.WriteSeriesKeyValue("STS_INDICATOR", "PROD");
                        dataWriter.WriteSeriesKeyValue("STS_ACTIVITY", key.ac.Id);
                        dataWriter.WriteSeriesKeyValue("STS_INSTITUTION", "1");
                        dataWriter.WriteSeriesKeyValue("STS_BASE_YEAR", "2000");
                        var getPeriod = GetPeriodFunc(key.f.Id, startTime);
                        dataWriter.WriteAttributeValue("TIME_FORMAT", GetTimeFormat(key.f.Id));

                        for (int i = 0; i < 10; i++)
                        {
                            string period = getPeriod(i);
                            dataWriter.WriteObservation(period, i.ToString(CultureInfo.InvariantCulture));
                            dataWriter.WriteAttributeValue("OBS_STATUS", "A");

                            if (format != DataEnumType.EdiTs)
                            {
                                dataWriter.WriteAttributeValue("OBS_COM", "A podpora električni energiji, proizvedeni iz obnovljivih virov energije in v soproizvodnji ter B podpora elektro\u0002intenzivnim podjetjem v obliki znižanih prispevkov v podporno shemo za električno energijo - Pomoč za tekoče poslovanje (soproizvodnja)");
                            }
                        }
                    }

                    dataWriter.Close();
                }

                sw.Stop();
                Trace.WriteLine(sw.Elapsed);
            }

            if (fromEnum.BaseDataFormat.EnumType == BaseDataFormatEnumType.Generic)
            {
                var fileReadableDataLocation = new FileReadableDataLocation(outfile);

                XMLParser.ValidateXml(fileReadableDataLocation, fromEnum.SchemaVersion);
            }

            var dataReaderManager = new DataReaderManager();
            int dataSetCount = 0;
            using (var location = new FileReadableDataLocation(outfile))
            using (var reader = dataReaderManager.GetDataReaderEngine(location, dataStructureObject, null))
            {
                while (reader.MoveNextDataset())
                {
                    Assert.IsEmpty(reader.DatasetAttributes);
                    dataSetCount++;
                    int seriesCount = 0;
                    while (reader.MoveNextKeyable())
                    {
                        var keyValues = reader.CurrentKey;
                        if (keyValues.Series)
                        {
                            dynamic expectedSeries = series[seriesCount];
                            Assert.AreEqual(keyValues.Key.First(k => k.Concept.Equals("FREQ")).Code, expectedSeries.f.Id);
                            Assert.AreEqual(keyValues.Key.First(k => k.Concept.Equals("ADJUSTMENT")).Code, expectedSeries.ad.Id);
                            Assert.AreEqual(keyValues.Key.First(k => k.Concept.Equals("STS_ACTIVITY")).Code, expectedSeries.ac.Id);
                            Assert.AreEqual(keyValues.Key.First(k => k.Concept.Equals("REF_AREA")).Code, "DE");
                            Assert.AreEqual(keyValues.Key.First(k => k.Concept.Equals("STS_INDICATOR")).Code, "PROD");
                            Assert.AreEqual(keyValues.Key.First(k => k.Concept.Equals("STS_INSTITUTION")).Code, "1");
                            Assert.AreEqual(keyValues.Key.First(k => k.Concept.Equals("STS_BASE_YEAR")).Code, "2000");
                            if (fromEnum.SchemaVersion != SdmxSchemaEnumType.Edi)
                            {
                                Assert.AreEqual(keyValues.Attributes.First(k => k.Concept.Equals("TIME_FORMAT")).Code, GetTimeFormat(expectedSeries.f.Id));
                            }

                            seriesCount++;
                            var getPeriod = GetPeriodFunc(expectedSeries.f.Id, startTime);
                            int obsCount = 0;
                            while (reader.MoveNextObservation())
                            {
                                var currentObservation = reader.CurrentObservation;
                                Assert.AreEqual(obsCount.ToString(CultureInfo.InvariantCulture), currentObservation.ObservationValue);
                                Assert.AreEqual(getPeriod(obsCount), currentObservation.ObsTime);
                                obsCount++;
                            }

                            Assert.AreEqual(10, obsCount);
                        }
                    }

                    Assert.AreEqual(series.Length, seriesCount);
                }

                Assert.AreEqual(1, dataSetCount);
            }
            
        }

        /// <summary>
        /// Test unit for <see cref="CompactDataWriterEngine"/>
        /// </summary>
        /// <param name="format">
        /// The format.
        /// </param>
        [TestCase(DataEnumType.Compact20)]
        [TestCase(DataEnumType.Compact21)]
        [TestCase(DataEnumType.Generic20)]
        [TestCase(DataEnumType.Generic21)]
        public void TestDataWriterEngineNullObsValue(DataEnumType format)
        {
            string outfile = string.Format(System.Globalization.CultureInfo.InvariantCulture, "TestDataWriterEngineNullObsValue.{0}.xml", format);
            DataType fromEnum = DataType.GetFromEnum(format);
            var objects = GetSdmxObjects("tests/v21/Structure/test-sdmxv2.1-ESTAT+STS+2.0.xml");
            IDataStructureObject dataStructureObject = objects.DataStructures.First();
            dynamic series = BuildSeries(objects);
            var dataWriterManager = new DataWriterManager();
            var startTime = new DateTime(2005, 1, 1);
            using (Stream writer = File.Create(outfile))
            {
                Stopwatch sw;
                using (IDataWriterEngine dataWriter = dataWriterManager.GetDataWriterEngine(new SdmxDataFormatCore(fromEnum), writer))
                {
                    var header = GetHeader(dataStructureObject);
                    dataWriter.WriteHeader(header);

                    dataWriter.StartDataset(null, dataStructureObject, null);
                    sw = new Stopwatch();
                    sw.Start();

                    sw.Stop();
                    Trace.WriteLine(sw.Elapsed);
                    sw.Reset();

                    sw.Start();
                    foreach (var key in series)
                    {
                        dataWriter.StartSeries();
                        dataWriter.WriteSeriesKeyValue("FREQ", key.f.Id);
                        dataWriter.WriteSeriesKeyValue("REF_AREA", "DE");
                        dataWriter.WriteSeriesKeyValue("ADJUSTMENT", key.ad.Id);
                        dataWriter.WriteSeriesKeyValue("STS_INDICATOR", "PROD");
                        dataWriter.WriteSeriesKeyValue("STS_ACTIVITY", key.ac.Id);
                        dataWriter.WriteSeriesKeyValue("STS_INSTITUTION", "1");
                        dataWriter.WriteSeriesKeyValue("STS_BASE_YEAR", "2000");
                        var getPeriod = GetPeriodFunc(key.f.Id, startTime);
                        dataWriter.WriteAttributeValue("TIME_FORMAT", GetTimeFormat(key.f.Id));

                        for (int i = 0; i < 10; i++)
                        {
                            string period = getPeriod(i);
                            dataWriter.WriteObservation(period, string.Empty);
                            dataWriter.WriteAttributeValue("OBS_STATUS", "A");
                        }
                    }

                    dataWriter.Close();
                }

                sw.Stop();
                Trace.WriteLine(sw.Elapsed);
            }

            if (fromEnum.BaseDataFormat.EnumType == BaseDataFormatEnumType.Generic)
            {
                var fileReadableDataLocation = new FileReadableDataLocation(outfile);

                XMLParser.ValidateXml(fileReadableDataLocation, fromEnum.SchemaVersion);
            }

            var dataReaderManager = new DataReaderManager();
            int dataSetCount = 0;
            using (var location = new FileReadableDataLocation(outfile))
            using (var reader = dataReaderManager.GetDataReaderEngine(location, dataStructureObject, null))
            {
                while (reader.MoveNextDataset())
                {
                    Assert.IsEmpty(reader.DatasetAttributes);
                    dataSetCount++;
                    int seriesCount = 0;
                    while (reader.MoveNextKeyable())
                    {
                        var keyValues = reader.CurrentKey;
                        if (keyValues.Series)
                        {
                            dynamic expectedSeries = series[seriesCount];
                            Assert.AreEqual(keyValues.Key.First(k => k.Concept.Equals("FREQ")).Code, expectedSeries.f.Id);
                            Assert.AreEqual(keyValues.Key.First(k => k.Concept.Equals("ADJUSTMENT")).Code, expectedSeries.ad.Id);
                            Assert.AreEqual(keyValues.Key.First(k => k.Concept.Equals("STS_ACTIVITY")).Code, expectedSeries.ac.Id);
                            Assert.AreEqual(keyValues.Key.First(k => k.Concept.Equals("REF_AREA")).Code, "DE");
                            Assert.AreEqual(keyValues.Key.First(k => k.Concept.Equals("STS_INDICATOR")).Code, "PROD");
                            Assert.AreEqual(keyValues.Key.First(k => k.Concept.Equals("STS_INSTITUTION")).Code, "1");
                            Assert.AreEqual(keyValues.Key.First(k => k.Concept.Equals("STS_BASE_YEAR")).Code, "2000");
                            if (fromEnum.SchemaVersion != SdmxSchemaEnumType.Edi)
                            {
                                Assert.AreEqual(keyValues.Attributes.First(k => k.Concept.Equals("TIME_FORMAT")).Code, GetTimeFormat(expectedSeries.f.Id));
                            }

                            seriesCount++;
                            var getPeriod = GetPeriodFunc(expectedSeries.f.Id, startTime);
                            int obsCount = 0;
                            while (reader.MoveNextObservation())
                            {
                                var currentObservation = reader.CurrentObservation;
                                Assert.AreEqual(null, currentObservation.ObservationValue);
                                Assert.AreEqual(getPeriod(obsCount), currentObservation.ObsTime);
                                obsCount++;
                            }

                            Assert.AreEqual(10, obsCount);
                        }
                    }

                    Assert.AreEqual(series.Length, seriesCount);
                }

                Assert.AreEqual(1, dataSetCount);
            }

        }

        /// <summary>
        /// Test unit for <see cref="CompactDataWriterEngine"/>
        /// </summary>
        /// <param name="format">
        /// The format.
        /// </param>
        [TestCase(DataEnumType.Compact21)]
        [TestCase(DataEnumType.Generic21)]
        public void TestDataWriterEngineMultiDataset(DataEnumType format)
        {
            string outfile = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}-multi.xml", format);
            FileInfo result = new FileInfo(outfile);
            
            DataType fromEnum = DataType.GetFromEnum(format);
            var objects = GetSdmxObjects("tests/v21/Structure/test-sdmxv2.1-ESTAT+STS+2.0.xml");
            IDataStructureObject dataStructureObject = objects.DataStructures.First();
            var dataWriterManager = new DataWriterManager();
            var startTime = new DateTime(2012, 1, 1);

            using (Stream writer = result.Create())
            using (IDataWriterEngine dataWriter = dataWriterManager.GetDataWriterEngine(new SdmxDataFormatCore(fromEnum), writer))
            {
                var header = new HeaderImpl("IDTEST", "ZZ9");
                dataWriter.WriteHeader(header);

                IDatasetHeader dataSetHeader = new DatasetHeaderCore("UPDATE", DatasetAction.GetFromEnum(DatasetActionEnumType.Replace), new DatasetStructureReferenceCore(dataStructureObject.AsReference));
                dataWriter.StartDataset(null, dataStructureObject, dataSetHeader);
                dataWriter.StartSeries();
                dataWriter.WriteSeriesKeyValue("FREQ", "M");
                dataWriter.WriteSeriesKeyValue("REF_AREA", "DE");
                dataWriter.WriteSeriesKeyValue("ADJUSTMENT", "N");
                dataWriter.WriteSeriesKeyValue("STS_INDICATOR", "PROD");
                dataWriter.WriteSeriesKeyValue("STS_ACTIVITY", "NS0030");
                dataWriter.WriteSeriesKeyValue("STS_INSTITUTION", "1");
                dataWriter.WriteSeriesKeyValue("STS_BASE_YEAR", "2000");
                var getPeriod1 = GetPeriodFunc("M", startTime);
                dataWriter.WriteAttributeValue("TIME_FORMAT", GetTimeFormat("M"));

                for (int i = 0; i < 5; i++)
                {
                    string period = getPeriod1(i);
                    dataWriter.WriteObservation(period, i.ToString(CultureInfo.InvariantCulture));
                    dataWriter.WriteAttributeValue("OBS_STATUS", "A");
                }

                IDatasetHeader dataSetHeaderDelete = new DatasetHeaderCore("DELETE", DatasetAction.GetFromEnum(DatasetActionEnumType.Delete), new DatasetStructureReferenceCore(dataStructureObject.AsReference));
                dataWriter.StartDataset(null, dataStructureObject, dataSetHeaderDelete);
                dataWriter.StartSeries();
                dataWriter.WriteSeriesKeyValue("FREQ", "M");
                dataWriter.WriteSeriesKeyValue("REF_AREA", "DE");
                dataWriter.WriteSeriesKeyValue("ADJUSTMENT", "N");
                dataWriter.WriteSeriesKeyValue("STS_INDICATOR", "PROD");
                dataWriter.WriteSeriesKeyValue("STS_ACTIVITY", "NS0030");
                dataWriter.WriteSeriesKeyValue("STS_INSTITUTION", "1");
                dataWriter.WriteSeriesKeyValue("STS_BASE_YEAR", "2000");
                var getPeriod = GetPeriodFunc("M", new DateTime(2006, 1, 1));

                for (int i = 0; i < 4; i++)
                {
                    string period = getPeriod(i);
                    dataWriter.WriteObservation(period, "NaN");
                }
            }

            if (fromEnum.BaseDataFormat.EnumType == BaseDataFormatEnumType.Generic)
            {
                var fileReadableDataLocation = new FileReadableDataLocation(result);

                XMLParser.ValidateXml(fileReadableDataLocation, fromEnum.SchemaVersion);
            }

            int obsCount = GetObsCount(result, dataStructureObject);
            Assert.That(obsCount, Is.EqualTo(9));

            using (var input = _dataLocationFactory.GetReadableDataLocation(result))
            using (var reader = _dataReaderManager.GetDataReaderEngine(input, dataStructureObject, null))
            {
                Assert.That(reader.MoveNextDataset(), Is.True);
                Assert.That(reader.CurrentDatasetHeader.Action, Is.EqualTo(DatasetAction.GetFromEnum(DatasetActionEnumType.Replace)));
                Assert.That(reader.MoveNextKeyable());
                Assert.That(reader.CurrentKey.Series, Is.True);
                Assert.That(reader.MoveNextObservation(), Is.True);
                Assert.That(reader.MoveNextObservation(), Is.True);
                Assert.That(reader.MoveNextObservation(), Is.True);
                Assert.That(reader.MoveNextObservation(), Is.True);
                Assert.That(reader.MoveNextObservation(), Is.True);
                Assert.That(reader.MoveNextObservation(), Is.False);
                Assert.That(reader.MoveNextKeyable(), Is.False);
                Assert.That(reader.MoveNextDataset(), Is.True);
                Assert.That(reader.CurrentDatasetHeader.Action, Is.EqualTo(DatasetAction.GetFromEnum(DatasetActionEnumType.Delete)));
                Assert.That(reader.MoveNextKeyable());
                Assert.That(reader.CurrentKey.Series, Is.True);
                Assert.That(reader.MoveNextObservation(), Is.True);
                Assert.That(reader.MoveNextObservation(), Is.True);
                Assert.That(reader.MoveNextObservation(), Is.True);
                Assert.That(reader.MoveNextObservation(), Is.True);
                Assert.That(reader.MoveNextObservation(), Is.False);
                Assert.That(reader.MoveNextKeyable(), Is.False);
                Assert.That(reader.MoveNextDataset(), Is.False);
            }
        }
        
        /// <summary>
        /// Builds the series.
        /// </summary>
        /// <param name="objects">The objects.</param>
        /// <returns>The <see cref="System.Object"/>.</returns>
        private static dynamic BuildSeries(ISdmxObjects objects)
        {
            ICodelistObject freqCl = objects.GetCodelists(new MaintainableRefObjectImpl(null, "CL_FREQ", null)).First();
            ICodelistObject adjCl = objects.GetCodelists(new MaintainableRefObjectImpl(null, "CL_ADJUSTMENT", null)).First();
            ICodelistObject actCl = objects.GetCodelists(new MaintainableRefObjectImpl(null, "CL_STS_ACTIVITY", null)).First();
            var freqCodes = new[] { "Q", "A", "M" };
            var validFreqCodes = freqCl.Items.Where(code => freqCodes.Contains(code.Id));
            var series = (from f in validFreqCodes from ad in adjCl.Items from ac in actCl.Items.Where(code => code.Id.StartsWith("NS0")) select new { f, ad, ac }).ToArray();
            return series;
        }

        /// <summary>
        /// Writes the time format.
        /// </summary>
        /// <param name="key">The frequency code.</param>
        /// <returns>The TIme format.</returns>
        private static string GetTimeFormat(string key)
        {
            switch (key)
            {
                case "Q":

                    return "P3M";
                case "A":

                    return "P1Y";
                case "M":

                    return "P1M";
                default:
                    Assert.Fail("Test bug. Check CL_FREQ codes");
                    break;
            }

            return null;
        }

        /// <summary>
        /// Gets the period function.
        /// </summary>
        /// <param name="key">
        /// The frequency code.
        /// </param>
        /// <param name="startTime">
        /// The start time.
        /// </param>
        /// <returns>
        /// The method that returns the period.
        /// </returns>
        private static Func<int, string> GetPeriodFunc(string key, DateTime startTime)
        {
            Func<int, string> getPeriod = null;
            switch (key)
            {
                case "Q":
                    getPeriod = i =>
                        {
                            DateTime months = startTime.AddMonths(3 * i);
                            return DateUtil.FormatDate(months, TimeFormatEnumType.QuarterOfYear);
                        };
                    break;
                case "A":
                    getPeriod = i =>
                        {
                            DateTime months = startTime.AddMonths(12 * i);
                            return DateUtil.FormatDate(months, TimeFormatEnumType.Year);
                        };
                    break;
                case "M":
                    getPeriod = i =>
                        {
                            DateTime months = startTime.AddMonths(i + 1);
                            return DateUtil.FormatDate(months, TimeFormatEnumType.Month);
                        };
                    break;
                default:
                    Assert.Fail("Test bug. Check CL_FREQ codes");
                    break;
            }

            return getPeriod;
        }

        /// <summary>
        /// Gets the header.
        /// </summary>
        /// <param name="dataStructureObject">The data structure object.</param>
        /// <returns>The <see cref="IHeader"/>.</returns>
        private static IHeader GetHeader(IDataStructureObject dataStructureObject)
        {
            IList<IDatasetStructureReference> structures = new List<IDatasetStructureReference> { new DatasetStructureReferenceCore(dataStructureObject.AsReference) };
            IList<IParty> receiver = new List<IParty> { new PartyCore(new List<ITextTypeWrapper>(), "ZZ9", new List<IContact>(), null) };
            var sender = new PartyCore(new List<ITextTypeWrapper> { new TextTypeWrapperImpl("en", "TEST SENDER", null) }, "ZZ1", null, null);
            IHeader header = new HeaderImpl(
                additionalAttributes: null,
                structures: structures,
                dataProviderReference: null,
                datasetAction: DatasetAction.GetFromEnum(DatasetActionEnumType.Information),
                id: "TEST_DATAFLOW",
                datasetId: "DATASET_ID",
                embargoDate: null,
                extracted: DateTime.Now,
                prepared: DateTime.Now,
                reportingBegin: null,
                reportingEnd: null,
                name: new List<ITextTypeWrapper> { new TextTypeWrapperImpl("en", "test header name", null) },
                source: new List<ITextTypeWrapper> { new TextTypeWrapperImpl("en", "source 1", null) },
                receiver: receiver,
                sender: sender,
                test: true);
            return header;
        }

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

        /// <summary>
        /// Tests the data writer engine all dimensions.
        /// </summary>
        /// <param name="format">
        /// The format.
        /// </param>
        [TestCase(DataEnumType.Compact21)]
        [TestCase(DataEnumType.Generic21)]
        public void TestDataWriterEngineAllDimensions(DataEnumType format)
        {
            string outfile = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}-alldim.xml", format);
            DataType fromEnum = DataType.GetFromEnum(format);
            using (Stream writer = File.Create(outfile))
            {
                IConceptSchemeMutableObject conceptScheme = new ConceptSchemeMutableCore { Id = "CONCEPTS_TEST", AgencyId = "TEST" };
                conceptScheme.AddName("en", "Dummy concept scheme build for this tests");

                ////conceptScheme.Annotations.Add(new AnnotationMutableCore() { Id = "ANNOTABLETEST", Title = "Test", Type = "ATYPE" });
                conceptScheme.FinalStructure = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.True);

                IConceptSchemeObject parent = conceptScheme.ImmutableInstance;

                IConceptObject freqConcept = CreateConcept(parent, "FREQ", "Frequency");

                IConceptObject adjustmentConcept = CreateConcept(parent, "ADJUSTMENT", "The Adjustment");

                IConceptObject activityConcpet = CreateConcept(parent, "STS_ACTIVITY", "Name of activity ");

                IConceptObject timeDimensionConcpet = CreateConcept(parent, "TIME_PERIOD", "Name of  Time Period");
                IConceptObject decimalsConcept = CreateConcept(parent, "DECIMALS", "Name of concept");

                IConceptObject obsConcept = CreateConcept(parent, "OBS_VALUE", "Name of  observation value");

                ICodelistObject freqCl = CreateCodelist("CL_FREQ", "Freq codelist", "Q", "A", "M");
                ICodelistObject adjCl = CreateCodelist("CL_ADJUSTMENT", "Adjustment codelist", "N", "S", "W");
                ICodelistObject actCl = CreateCodelist("CL_ACTIVITY", "Activity codelist", "A", "B", "C");
                ICodelistObject deciCl = CreateCodelist("CL_DECIMALS", "DECIMALS codelist", "1", "2", "0");

                IDataStructureMutableObject mutable = new DataStructureMutableCore { Id = "TEST_DSD", AgencyId = "TEST" };
                mutable.AddName("en", "FOO BAR");
                mutable.AddDimension(
                    new DimensionMutableCore { ConceptRef = freqConcept.AsReference, FrequencyDimension = true, Representation = new RepresentationMutableCore { Representation = freqCl.AsReference } });
                mutable.AddDimension(new DimensionMutableCore { ConceptRef = adjustmentConcept.AsReference, Representation = new RepresentationMutableCore { Representation = adjCl.AsReference } });
                mutable.AddDimension(new DimensionMutableCore { ConceptRef = activityConcpet.AsReference, Representation = new RepresentationMutableCore { Representation = actCl.AsReference } });
                mutable.AddDimension(new DimensionMutableCore { ConceptRef = timeDimensionConcpet.AsReference, TimeDimension = true });

                IList<string> dimList = new List<string> { freqConcept.Id, adjustmentConcept.Id, adjustmentConcept.Id };
                var attributeMutableCore = new AttributeMutableCore
                                               {
                                                   ConceptRef = decimalsConcept.AsReference, 
                                                   Representation = new RepresentationMutableCore { Representation = deciCl.AsReference }, 
                                                   AttachmentLevel = AttributeAttachmentLevel.DimensionGroup, 
                                                   AssignmentStatus = AttributeAssignmentStatus.Mandatory.ToString()
                                               };
                attributeMutableCore.DimensionReferences.AddAll(dimList);
                mutable.AddAttribute(attributeMutableCore);

                mutable.PrimaryMeasure = new PrimaryMeasureMutableCore { ConceptRef = obsConcept.AsReference };

                var manager = new DataWriterManager();
                IDataWriterEngine dataWriter = manager.GetDataWriterEngine(new SdmxDataFormatCore(fromEnum), writer);

                IDataStructureObject dataStructureObject = mutable.ImmutableInstance;
                IList<IDatasetStructureReference> structures = new List<IDatasetStructureReference>
                                                                   {
                                                                       new DatasetStructureReferenceCore(
                                                                           null, 
                                                                           dataStructureObject.AsReference, 
                                                                           null, 
                                                                           null, 
                                                                           DatasetStructureReference.AllDimensions)
                                                                   };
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
                dataWriter.WriteHeader(header);

                dataWriter.StartDataset(null, dataStructureObject, new DatasetHeaderCore(null, DatasetAction.GetFromEnum(DatasetActionEnumType.Information), structures.First()));
                var sw = new Stopwatch();
                sw.Start();
                var series = from f in freqCl.Items from ad in adjCl.Items from ac in actCl.Items select new { f, ad, ac };

                sw.Stop();
                Trace.WriteLine(sw.Elapsed);
                sw.Reset();

                var startTime = new DateTime(2005, 1, 1);
                sw.Start();
                foreach (var key in series)
                {
                    dataWriter.StartSeries();
                    dataWriter.WriteSeriesKeyValue(freqConcept.Id, key.f.Id);
                    dataWriter.WriteSeriesKeyValue(adjustmentConcept.Id, key.ad.Id);
                    dataWriter.WriteSeriesKeyValue(activityConcpet.Id, key.ac.Id);

                    Func<int, string> getPeriod = null;
                    switch (key.f.Id)
                    {
                        case "Q":
                            getPeriod = i =>
                                {
                                    DateTime months = startTime.AddMonths(3 * i);
                                    return DateUtil.FormatDate(months, TimeFormatEnumType.QuarterOfYear);
                                };
                            dataWriter.WriteAttributeValue(decimalsConcept.Id, "1");
                            break;
                        case "A":
                            getPeriod = i =>
                                {
                                    DateTime months = startTime.AddMonths(12 * i);
                                    return DateUtil.FormatDate(months, TimeFormatEnumType.Year);
                                };
                            dataWriter.WriteAttributeValue(decimalsConcept.Id, "0");
                            break;
                        case "M":
                            getPeriod = i =>
                                {
                                    DateTime months = startTime.AddMonths(i + 1);
                                    return DateUtil.FormatDate(months, TimeFormatEnumType.Month);
                                };
                            dataWriter.WriteAttributeValue(decimalsConcept.Id, "2");
                            break;
                        default:
                            Assert.Fail("Test bug. Check CL_FREQ codes");
                            break;
                    }

                    for (int i = 0; i < 100; i++)
                    {
                        string period = getPeriod(i);
                        dataWriter.WriteObservation(DimensionObject.TimeDimensionFixedId, period, i.ToString(CultureInfo.InvariantCulture));
                    }
                }

                dataWriter.Close();
                sw.Stop();
                Trace.WriteLine(sw.Elapsed);
            }

            if (fromEnum.BaseDataFormat.EnumType == BaseDataFormatEnumType.Generic)
            {
                var fileReadableDataLocation = new FileReadableDataLocation(outfile);

                XMLParser.ValidateXml(fileReadableDataLocation, fromEnum.SchemaVersion);
            }
        }

        [TestCase(SdmxSchemaEnumType.VersionTwo)]
        [TestCase(SdmxSchemaEnumType.VersionTwoPointOne)]
        public void TestDataflowInformation(SdmxSchemaEnumType version)
        {
            var sdmxObjects = GetSdmxObjects("tests/v21/264D_264_SALDI+2.1.xml");
            var fileInfo = new FileInfo("dataflowtest.xml");
            using (XmlWriter writer = XmlWriter.Create(fileInfo.Name, new XmlWriterSettings { Indent = true }))
            using (var compactDataWriterEngine = new CompactDataWriterEngine(writer, SdmxSchema.GetFromEnum(version)))
            {
                HeaderImpl header = new HeaderImpl("TEST_ID", "TEST_SENDER");
                compactDataWriterEngine.WriteHeader(header);
                DatasetHeaderCore header1 = new DatasetHeaderCore((string)null, DatasetAction.GetFromEnum(DatasetActionEnumType.Information), new DatasetStructureReferenceCore(sdmxObjects.Dataflows.First().AsReference), SdmxStructureEnumType.Dataflow);
                compactDataWriterEngine.StartDataset(sdmxObjects.Dataflows.First(), sdmxObjects.DataStructures.First(), header1);
                var annotation = new AnnotationMutableCore() { Title = "TEST_TITLE", Type = "TEST_TYPE" };
                annotation.AddText("en", "TEST_TEXT");
                var a = new AnnotationObjectCore(annotation, null);
                compactDataWriterEngine.StartSeries(a);
                compactDataWriterEngine.WriteSeriesKeyValue("A","B");
                compactDataWriterEngine.WriteSeriesKeyValue("C", "D");
                compactDataWriterEngine.WriteSeriesKeyValue("E", "F");
                compactDataWriterEngine.WriteAttributeValue("DECIMALS", "3");
            }
            IReportedDateEngine reportedDateEngine = new ReportedDateEngine();
            var sdmxDataReaderFactory = new SdmxDataReaderFactory(new DataInformationManager(new FixedConceptEngine(), reportedDateEngine), null);
            using (var sourceData = new ReadableDataLocationFactory().GetReadableDataLocation(fileInfo))
            using (var dataReaderEngine = sdmxDataReaderFactory.GetDataReaderEngine(sourceData, sdmxObjects.DataStructures.First(), null))
            {
                Assert.NotNull(dataReaderEngine);
                Assert.NotNull(dataReaderEngine.Header);
                Assert.IsTrue(dataReaderEngine.MoveNextDataset());
                if (version == SdmxSchemaEnumType.VersionTwo)
                {
                    Assert.AreEqual(dataReaderEngine.CurrentDatasetHeader.DataStructureReference.StructureReference.MaintainableStructureEnumType, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dataflow));
                    Assert.AreEqual(dataReaderEngine.CurrentDatasetHeader.DataStructureReference.StructureReference.MaintainableId, sdmxObjects.Dataflows.First().Id);
                    Assert.AreEqual(dataReaderEngine.CurrentDatasetHeader.DataStructureReference.StructureReference.AgencyId, sdmxObjects.Dataflows.First().AgencyId);
                }
                else
                {
                    Assert.AreEqual(dataReaderEngine.CurrentDatasetHeader.DataStructureReference.StructureReference.MaintainableStructureEnumType, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dataflow));
                }
            }
        }

        /// <summary>
        /// Tests the data writer engine all dimensions.
        /// </summary>
        /// <param name="format">
        /// The format.
        /// </param>
        [TestCase(DataEnumType.Compact21)]
        [TestCase(DataEnumType.Generic21)]
        public void TestDataWriterEngineAllDimensionsWithSeriesAnnotations(DataEnumType format)
        {
            var annotation = new AnnotationMutableCore() {Title = "TEST_TITLE", Type = "TEST_TYPE"};
            annotation.AddText("en", "TEST_TEXT");
            var a = new AnnotationObjectCore(annotation, null);
            string outfile = string.Format(System.Globalization.CultureInfo.InvariantCulture, "TestDataWriterEngineAllDimensionsWithAnnotations-{0}-alldim.xml", format);
            DataType fromEnum = DataType.GetFromEnum(format);
            int obscount = 0;
            using (Stream writer = File.Create(outfile))
            {
                IConceptSchemeMutableObject conceptScheme = new ConceptSchemeMutableCore { Id = "CONCEPTS_TEST", AgencyId = "TEST" };
                conceptScheme.AddName("en", "Dummy concept scheme build for this tests");

                ////conceptScheme.Annotations.Add(new AnnotationMutableCore() { Id = "ANNOTABLETEST", Title = "Test", Type = "ATYPE" });
                conceptScheme.FinalStructure = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.True);

                IConceptSchemeObject parent = conceptScheme.ImmutableInstance;

                IConceptObject freqConcept = CreateConcept(parent, "FREQ", "Frequency");

                IConceptObject adjustmentConcept = CreateConcept(parent, "ADJUSTMENT", "The Adjustment");

                IConceptObject activityConcpet = CreateConcept(parent, "STS_ACTIVITY", "Name of activity ");

                IConceptObject timeDimensionConcpet = CreateConcept(parent, "TIME_PERIOD", "Name of  Time Period");
                IConceptObject decimalsConcept = CreateConcept(parent, "DECIMALS", "Name of concept");

                IConceptObject obsConcept = CreateConcept(parent, "OBS_VALUE", "Name of  observation value");

                ICodelistObject freqCl = CreateCodelist("CL_FREQ", "Freq codelist", "Q", "A", "M");
                ICodelistObject adjCl = CreateCodelist("CL_ADJUSTMENT", "Adjustment codelist", "N", "S", "W");
                ICodelistObject actCl = CreateCodelist("CL_ACTIVITY", "Activity codelist", "A", "B", "C");
                ICodelistObject deciCl = CreateCodelist("CL_DECIMALS", "DECIMALS codelist", "1", "2", "0");

                IDataStructureMutableObject mutable = new DataStructureMutableCore { Id = "TEST_DSD", AgencyId = "TEST" };
                mutable.AddName("en", "FOO BAR");
                mutable.AddDimension(
                    new DimensionMutableCore { ConceptRef = freqConcept.AsReference, FrequencyDimension = true, Representation = new RepresentationMutableCore { Representation = freqCl.AsReference } });
                mutable.AddDimension(new DimensionMutableCore { ConceptRef = adjustmentConcept.AsReference, Representation = new RepresentationMutableCore { Representation = adjCl.AsReference } });
                mutable.AddDimension(new DimensionMutableCore { ConceptRef = activityConcpet.AsReference, Representation = new RepresentationMutableCore { Representation = actCl.AsReference } });
                mutable.AddDimension(new DimensionMutableCore { ConceptRef = timeDimensionConcpet.AsReference, TimeDimension = true });

                IList<string> dimList = new List<string> { freqConcept.Id, adjustmentConcept.Id, adjustmentConcept.Id };
                var attributeMutableCore = new AttributeMutableCore
                                               {
                                                   ConceptRef = decimalsConcept.AsReference, 
                                                   Representation = new RepresentationMutableCore { Representation = deciCl.AsReference }, 
                                                   AttachmentLevel = AttributeAttachmentLevel.DimensionGroup, 
                                                   AssignmentStatus = AttributeAssignmentStatus.Mandatory.ToString()
                                               };
                attributeMutableCore.DimensionReferences.AddAll(dimList);
                mutable.AddAttribute(attributeMutableCore);

                mutable.PrimaryMeasure = new PrimaryMeasureMutableCore { ConceptRef = obsConcept.AsReference };

                var manager = new DataWriterManager();
                IDataWriterEngine dataWriter = manager.GetDataWriterEngine(new SdmxDataFormatCore(fromEnum), writer);

                IDataStructureObject dataStructureObject = mutable.ImmutableInstance;
                IList<IDatasetStructureReference> structures = new List<IDatasetStructureReference>
                                                                   {
                                                                       new DatasetStructureReferenceCore(
                                                                           null, 
                                                                           dataStructureObject.AsReference, 
                                                                           null, 
                                                                           null, 
                                                                           DatasetStructureReference.AllDimensions)
                                                                   };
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
                dataWriter.WriteHeader(header);

                dataWriter.StartDataset(null, dataStructureObject, new DatasetHeaderCore(null, DatasetAction.GetFromEnum(DatasetActionEnumType.Information), structures.First()));
                var sw = new Stopwatch();
                sw.Start();
                var series = from f in freqCl.Items from ad in adjCl.Items from ac in actCl.Items select new { f, ad, ac };

                sw.Stop();
                Trace.WriteLine(sw.Elapsed);
                sw.Reset();

                var startTime = new DateTime(2005, 1, 1);
                sw.Start();
                foreach (var key in series)
                {
                    dataWriter.StartSeries(a);
                    dataWriter.WriteSeriesKeyValue(freqConcept.Id, key.f.Id);
                    dataWriter.WriteSeriesKeyValue(adjustmentConcept.Id, key.ad.Id);
                    dataWriter.WriteSeriesKeyValue(activityConcpet.Id, key.ac.Id);

                    Func<int, string> getPeriod = null;
                    switch (key.f.Id)
                    {
                        case "Q":
                            getPeriod = i =>
                                {
                                    DateTime months = startTime.AddMonths(3 * i);
                                    return DateUtil.FormatDate(months, TimeFormatEnumType.QuarterOfYear);
                                };
                            dataWriter.WriteAttributeValue(decimalsConcept.Id, "1");
                            break;
                        case "A":
                            getPeriod = i =>
                                {
                                    DateTime months = startTime.AddMonths(12 * i);
                                    return DateUtil.FormatDate(months, TimeFormatEnumType.Year);
                                };
                            dataWriter.WriteAttributeValue(decimalsConcept.Id, "0");
                            break;
                        case "M":
                            getPeriod = i =>
                                {
                                    DateTime months = startTime.AddMonths(i + 1);
                                    return DateUtil.FormatDate(months, TimeFormatEnumType.Month);
                                };
                            dataWriter.WriteAttributeValue(decimalsConcept.Id, "2");
                            break;
                        default:
                            Assert.Fail("Test bug. Check CL_FREQ codes");
                            break;
                    }

                    for (int i = 0; i < 100; i++)
                    {
                        string period = getPeriod(i);
                        dataWriter.WriteObservation(DimensionObject.TimeDimensionFixedId, period, i.ToString(CultureInfo.InvariantCulture));
                        obscount++;
                    }
                }

                dataWriter.Close();
                sw.Stop();
                Trace.WriteLine(sw.Elapsed);
            }

            if (fromEnum.BaseDataFormat.EnumType == BaseDataFormatEnumType.Generic)
            {
                var fileReadableDataLocation = new FileReadableDataLocation(outfile);

                XMLParser.ValidateXml(fileReadableDataLocation, fromEnum.SchemaVersion);
            }

            int annotationCount = 0;
            using (var reader = XmlReader.Create(outfile))
            {
                while (reader.Read())
                {
                    var nodeType = reader.NodeType;
                    switch (nodeType)
                    {
                        case XmlNodeType.Element:
                            if (reader.LocalName.Equals("Annotation"))
                            {
                                annotationCount++;
                            }
                            break;
                    }
                }
            }

            Assert.That(annotationCount, Is.EqualTo(obscount));
        }
        /// <summary>
        /// Test unit for <see cref="CompactDataWriterEngine"/>
        /// </summary>
        /// <param name="format">
        /// The format.
        /// </param>
        /// <param name="dimAtObs">
        /// The dim at OBS.
        /// </param>
        [TestCase(DataEnumType.Compact21, "STS_ACTIVITY")]
        [TestCase(DataEnumType.Generic21, "STS_ACTIVITY")]
        [TestCase(DataEnumType.Compact21, "ADJUSTMENT")]
        [TestCase(DataEnumType.Generic21, "ADJUSTMENT")]
        [TestCase(DataEnumType.Compact21, "FREQ")]
        [TestCase(DataEnumType.Generic21, "FREQ")]
        public void TestDataWriterEngineDimensionAtObs(DataEnumType format, string dimAtObs)
        {
            string outfile = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}-{1}.xml", format, dimAtObs);
            DataType fromEnum = DataType.GetFromEnum(format);
            using (Stream writer = File.Create(outfile))
            {
                IConceptSchemeMutableObject conceptScheme = new ConceptSchemeMutableCore { Id = "CONCEPTS_TEST", AgencyId = "TEST" };
                conceptScheme.AddName("en", "Dummy concept scheme build for this tests");

                ////conceptScheme.Annotations.Add(new AnnotationMutableCore() { Id = "ANNOTABLETEST", Title = "Test", Type = "ATYPE" });
                conceptScheme.FinalStructure = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.True);

                IConceptSchemeObject parent = conceptScheme.ImmutableInstance;

                IConceptObject freqConcept = CreateConcept(parent, "FREQ", "Frequency");

                IConceptObject adjustmentConcept = CreateConcept(parent, "ADJUSTMENT", "The Adjustment");

                IConceptObject activityConcpet = CreateConcept(parent, "STS_ACTIVITY", "Name of activity ");

                IConceptObject timeDimensionConcpet = CreateConcept(parent, "TIME_PERIOD", "Name of  Time Period");
                IConceptObject decimalsConcept = CreateConcept(parent, "DECIMALS", "Name of concept");

                IConceptObject obsConcept = CreateConcept(parent, "OBS_VALUE", "Name of  observation value");

                ICodelistObject freqCl = CreateCodelist("CL_FREQ", "Freq codelist", "Q", "A", "M");
                ICodelistObject adjCl = CreateCodelist("CL_ADJUSTMENT", "Adjustment codelist", "N", "S", "W");
                ICodelistObject actCl = CreateCodelist("CL_ACTIVITY", "Activity codelist", "A", "B", "C");
                ICodelistObject deciCl = CreateCodelist("CL_DECIMALS", "DECIMALS codelist", "1", "2", "0");

                IDataStructureMutableObject mutable = new DataStructureMutableCore { Id = "TEST_DSD", AgencyId = "TEST" };
                mutable.AddName("en", "FOO BAR");
                mutable.AddDimension(
                    new DimensionMutableCore { ConceptRef = freqConcept.AsReference, FrequencyDimension = true, Representation = new RepresentationMutableCore { Representation = freqCl.AsReference } });
                mutable.AddDimension(new DimensionMutableCore { ConceptRef = adjustmentConcept.AsReference, Representation = new RepresentationMutableCore { Representation = adjCl.AsReference } });
                mutable.AddDimension(new DimensionMutableCore { ConceptRef = activityConcpet.AsReference, Representation = new RepresentationMutableCore { Representation = actCl.AsReference } });
                mutable.AddDimension(new DimensionMutableCore { ConceptRef = timeDimensionConcpet.AsReference, TimeDimension = true });

                IList<string> dimList = new List<string> { freqConcept.Id, adjustmentConcept.Id, adjustmentConcept.Id };
                var attributeMutableCore = new AttributeMutableCore
                                               {
                                                   ConceptRef = decimalsConcept.AsReference, 
                                                   Representation = new RepresentationMutableCore { Representation = deciCl.AsReference }, 
                                                   AttachmentLevel = AttributeAttachmentLevel.DimensionGroup, 
                                                   AssignmentStatus = AttributeAssignmentStatus.Mandatory.ToString()
                                               };
                attributeMutableCore.DimensionReferences.AddAll(dimList);
                mutable.AddAttribute(attributeMutableCore);

                mutable.PrimaryMeasure = new PrimaryMeasureMutableCore { ConceptRef = obsConcept.AsReference };

                var manager = new DataWriterManager();
                IDataWriterEngine dataWriter = manager.GetDataWriterEngine(new SdmxDataFormatCore(fromEnum), writer);

                IDataStructureObject dataStructureObject = mutable.ImmutableInstance;
                IList<IDatasetStructureReference> structures = new List<IDatasetStructureReference> { new DatasetStructureReferenceCore(null, dataStructureObject.AsReference, null, null, dimAtObs) };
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
                dataWriter.WriteHeader(header);

                dataWriter.StartDataset(null, dataStructureObject, new DatasetHeaderCore(null, DatasetAction.GetFromEnum(DatasetActionEnumType.Information), structures.First()));
                var sw = new Stopwatch();
                sw.Start();

                var startTime = new DateTime(2005, 1, 1);

                var series = (from f in freqCl.Items
                              from ad in adjCl.Items
                              from ac in actCl.Items
                              from t in Enumerable.Range(0, 100)
                              select new { Freq = f.Id, Adj = ad.Id, Activity = ac.Id, Time = BuildPeriodResolver(f.Id, startTime)(t) }).OrderBy(
                                  arg => BuildOrderBy(arg.Freq, arg.Adj, arg.Activity, arg.Time, dimAtObs)).ToArray();

                sw.Stop();
                Trace.WriteLine(sw.Elapsed);
                sw.Reset();

                sw.Start();
                string lastKey = null;
                int i = 0;
                foreach (var key in series)
                {
                    var currentKey = new List<string>();
                    string crossValue = null;
                    if (!string.Equals(freqConcept.Id, dimAtObs))
                    {
                        currentKey.Add(key.Freq);
                    }
                    else
                    {
                        crossValue = key.Freq;
                    }

                    if (!string.Equals(adjustmentConcept.Id, dimAtObs))
                    {
                        currentKey.Add(key.Adj);
                    }
                    else
                    {
                        crossValue = key.Adj;
                    }

                    if (!string.Equals(activityConcpet.Id, dimAtObs))
                    {
                        currentKey.Add(key.Activity);
                    }
                    else
                    {
                        crossValue = key.Activity;
                    }

                    if (!string.Equals(timeDimensionConcpet.Id, dimAtObs))
                    {
                        currentKey.Add(key.Time);
                    }
                    else
                    {
                        crossValue = key.Time;
                    }

                    var currentKeyValues = string.Join(",", currentKey);

                    if (lastKey == null || !lastKey.Equals(currentKeyValues))
                    {
                        lastKey = currentKeyValues;
                        i = 0;

                        dataWriter.StartSeries();
                        if (!string.Equals(freqConcept.Id, dimAtObs))
                        {
                            dataWriter.WriteSeriesKeyValue(freqConcept.Id, key.Freq);
                        }

                        if (!string.Equals(adjustmentConcept.Id, dimAtObs))
                        {
                            dataWriter.WriteSeriesKeyValue(adjustmentConcept.Id, key.Adj);
                        }

                        if (!string.Equals(activityConcpet.Id, dimAtObs))
                        {
                            dataWriter.WriteSeriesKeyValue(activityConcpet.Id, key.Activity);
                        }

                        if (!string.Equals(timeDimensionConcpet.Id, dimAtObs))
                        {
                            dataWriter.WriteSeriesKeyValue(timeDimensionConcpet.Id, key.Time);
                        }
                    }

                    dataWriter.WriteObservation(crossValue, i.ToString(CultureInfo.InvariantCulture));
                    i++;
                }

                dataWriter.Close();
                sw.Stop();
                Trace.WriteLine(sw.Elapsed);
            }

            if (fromEnum.BaseDataFormat.EnumType == BaseDataFormatEnumType.Generic)
            {
                var fileReadableDataLocation = new FileReadableDataLocation(outfile);

                XMLParser.ValidateXml(fileReadableDataLocation, fromEnum.SchemaVersion);
            }
        }

        [Test]
        public void TestFlatJsonDataWriterEngine()
        {
            DataType dataType = DataType.GetFromEnum(DataEnumType.Json);
            ISdmxObjects sdmxObjects = GetSdmxObjects("tests/v20/GENERAL_DATASET_WITH_FLAG.xml");
            IDataStructureObject dataStructureObject = sdmxObjects.DataStructures.First();
            var dataWriterManager = new DataWriterManager(new SdmxJsonDataWriterFactory());
            var fileName = "testFlat.json";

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
                        preferedLanguageTranslator),
                    writer))
                {
                    dataWriter.WriteHeader(sdmxObjects.Header);

                    IDatasetStructureReference dsRef = new DatasetStructureReferenceCore("Test", dataStructureObject.AsReference, null, null, DatasetStructureReference.AllDimensions);
                    IDatasetHeader datasetHeader = new DatasetHeaderCore("DS12345", DatasetActionEnumType.Information, dsRef);
                    dataWriter.StartDataset(null, dataStructureObject, datasetHeader, null);
                    dataWriter.WriteAttributeValue("CURRENCY", "EUR");

                    dataWriter.StartSeries();
                    dataWriter.WriteAttributeValue("TIME_FORMAT", "P1Y");

                    dataWriter.WriteSeriesKeyValue("LOCATION", "FRA");
                    dataWriter.WriteSeriesKeyValue("SUBJECT", "SUB1");

                    dataWriter.WriteObservation("TIME_PERIOD", "2000", "1");
                    dataWriter.WriteObservation("TIME_PERIOD", "2001", "2");
                    dataWriter.WriteObservation("TIME_PERIOD", "2002", "3");

                    dataWriter.WriteAttributeValue("OBS_STATUS", "E");

                    dataWriter.Close();
                }
            }

            JObject result = JObject.Parse(File.ReadAllText(fileName), new JsonLoadSettings() {LineInfoHandling = LineInfoHandling.Ignore});

            VerifyJsonResult(result);

            VerifyJObject("\"Information\"", result, "dataSets[0].action");
            VerifyJObject("[1,null,0]", result, "dataSets[0].observations.0:0:0");
            VerifyJObject("[2,null,0]", result, "dataSets[0].observations.0:0:1");
            VerifyJObject("[3,0,0]", result, "dataSets[0].observations.0:0:2");

            VerifyJObject("\"Dataset general public avec Flag\"", result, "structure.name");
            VerifyJObject("\"FR description\"", result, "structure.description");
            VerifyJObject("{\"id\":\"LOCATION\",\"name\":\"Pays\",\"keyPosition\":0,\"role\":\"LOCATION\",\"values\":[{\"id\":\"FRA\",\"name\":\"France\"}]}", 
                result, "structure.dimensions.observation[0]");
            VerifyJObject("{\"id\":\"SUBJECT\",\"name\":\"Sujet\",\"keyPosition\":1,\"role\":\"SUBJECT\",\"values\":[{\"id\":\"SUB1\",\"name\":\"Sujet 1\"}]}",
                result, "structure.dimensions.observation[1]");
            VerifyJObject("{\"id\":\"TIME_PERIOD\",\"name\":\"Temps\",\"keyPosition\":2,\"role\":\"TIME\",\"values\":[{\"start\":\"2000-01-01T00:00:00\",\"end\":\"2000-12-31T23:59:59\",\"id\":\"2000\",\"name\":\"2000\"},{\"start\":\"2001-01-01T00:00:00\",\"end\":\"2001-12-31T23:59:59\",\"id\":\"2001\",\"name\":\"2001\"},{\"start\":\"2002-01-01T00:00:00\",\"end\":\"2002-12-31T23:59:59\",\"id\":\"2002\",\"name\":\"2002\"}]}",
                result, "structure.dimensions.observation[2]");
            VerifyJObject("{\"id\":\"CURRENCY\",\"name\":\"Devise\",\"role\":\"CURRENCY\",\"values\":[{\"id\":\"EUR\",\"name\":\"Euro\"}]}",
                result, "structure.attributes.dataSet[0]");
            VerifyJObject("{\"id\":\"OBS_STATUS\",\"name\":\"Observation Status\",\"role\":\"OBS_STATUS\",\"values\":[{\"id\":\"E\",\"name\":\"Estimated value\"}]}",
                result, "structure.attributes.observation[0]");
            VerifyJObject("{\"id\":\"TIME_FORMAT\",\"name\":\"Time Format\",\"role\":\"TIME_FORMAT\",\"values\":[{\"id\":\"P1Y\",\"name\":\"Annual\"}]}",
                result, "structure.attributes.observation[1]");
        }

        [Test]
        public void TestFlatWithoutTimeJsonDataWriterEngine()
        {
            DataType dataType = DataType.GetFromEnum(DataEnumType.Json);
            ISdmxObjects sdmxObjects = GetSdmxObjects("tests/v20/GENERAL_DATASET_WITH_FLAG_WITHOUT_TIME.xml");
            IDataStructureObject dataStructureObject = sdmxObjects.DataStructures.First();
            var dataWriterManager = new DataWriterManager(new SdmxJsonDataWriterFactory());
            var fileName = "testFlatWithoutTime.json";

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
            VerifyJObject("{\"id\":\"LOCATION\",\"name\":\"Pays\",\"keyPosition\":0,\"role\":\"LOCATION\",\"values\":[{\"id\":\"FRA\",\"name\":\"France\"}]}",
                result, "structure.dimensions.observation[0]");
            VerifyJObject("{\"id\":\"SUBJECT\",\"name\":\"Sujet\",\"keyPosition\":1,\"role\":\"SUBJECT\",\"values\":[{\"id\":\"SUB1\",\"name\":\"Sujet 1\"},{\"id\":\"SUB2\",\"name\":\"Sujet 2\"}]}",
                result, "structure.dimensions.observation[1]");
            VerifyJObject("{\"id\":\"CURRENCY\",\"name\":\"Devise\",\"role\":\"CURRENCY\",\"values\":[]}",
                result, "structure.attributes.dataSet[0]");
            VerifyJObject("{\"id\":\"OBS_STATUS\",\"name\":\"Observation Status\",\"role\":\"OBS_STATUS\",\"values\":[]}",
                result, "structure.attributes.observation[0]");
        }

        [Test]
        public void TestSeriesJsonDataWriterEngine()
        {
            DataType dataType = DataType.GetFromEnum(DataEnumType.Json);
            ISdmxObjects sdmxObjects = GetSdmxObjects("tests/v20/GENERAL_DATASET_WITH_FLAG.xml");
            var dataWriterManager = new DataWriterManager(new SdmxJsonDataWriterFactory());
            var fileName = "testSeries.json";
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
            VerifyJObject("{\"id\":\"LOCATION\",\"name\":\"Pays\",\"keyPosition\":0,\"role\":\"LOCATION\",\"values\":[{\"id\":\"FRA\",\"name\":\"France\"}]}",
                result, "structure.dimensions.series[0]");
            VerifyJObject("{\"id\":\"SUBJECT\",\"name\":\"Sujet\",\"keyPosition\":1,\"role\":\"SUBJECT\",\"values\":[{\"id\":\"SUB1\",\"name\":\"Sujet 1\"},{\"id\":\"SUB2\",\"name\":\"Sujet 2\"}]}",
                result, "structure.dimensions.series[1]");
            VerifyJObject("{\"id\":\"TIME_PERIOD\",\"name\":\"Temps\",\"keyPosition\":2,\"role\":\"TIME\",\"values\":[{\"start\":\"2000-01-01T00:00:00\",\"end\":\"2000-12-31T23:59:59\",\"id\":\"2000\",\"name\":\"2000\"},{\"start\":\"2001-01-01T00:00:00\",\"end\":\"2001-12-31T23:59:59\",\"id\":\"2001\",\"name\":\"2001\"}]}",
                result, "structure.dimensions.observation[0]");
            VerifyJObject("{\"id\":\"CURRENCY\",\"name\":\"Devise\",\"role\":\"CURRENCY\",\"values\":[{\"id\":\"EUR\",\"name\":\"Euro\"}]}",
                result, "structure.attributes.dataSet[0]");
            VerifyJObject("{\"id\":\"OBS_STATUS\",\"name\":\"Observation Status\",\"role\":\"OBS_STATUS\",\"values\":[{\"id\":\"E\",\"name\":\"Estimated value\"}]}",
                result, "structure.attributes.observation[0]");
            VerifyJObject("{\"id\":\"TIME_FORMAT\",\"name\":\"Time Format\",\"role\":\"TIME_FORMAT\",\"values\":[{\"id\":\"P1Y\",\"name\":\"Annual\"}]}",
                result, "structure.attributes.series[0]");
        }

        [Test]
        public void TestSeriesJsonDataWriterEngineMisplacedAttributes()
        {
            DataType dataType = DataType.GetFromEnum(DataEnumType.Json);
            ISdmxObjects sdmxObjects = GetSdmxObjects("tests/v20/GENERAL_DATASET_WITH_FLAG.xml");
            var dataWriterManager = new DataWriterManager(new SdmxJsonDataWriterFactory());
            var fileName = "MisplacedAttributeTestSeries.json";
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
            VerifyJObject("{\"id\":\"LOCATION\",\"name\":\"Pays\",\"keyPosition\":0,\"role\":\"LOCATION\",\"values\":[{\"id\":\"FRA\",\"name\":\"France\"}]}",
                result, "structure.dimensions.series[0]");
            VerifyJObject("{\"id\":\"SUBJECT\",\"name\":\"Sujet\",\"keyPosition\":1,\"role\":\"SUBJECT\",\"values\":[{\"id\":\"SUB1\",\"name\":\"Sujet 1\"},{\"id\":\"SUB2\",\"name\":\"Sujet 2\"}]}",
                result, "structure.dimensions.series[1]");
            VerifyJObject("{\"id\":\"TIME_PERIOD\",\"name\":\"Temps\",\"keyPosition\":2,\"role\":\"TIME\",\"values\":[{\"start\":\"2000-01-01T00:00:00\",\"end\":\"2000-12-31T23:59:59\",\"id\":\"2000\",\"name\":\"2000\"},{\"start\":\"2001-01-01T00:00:00\",\"end\":\"2001-12-31T23:59:59\",\"id\":\"2001\",\"name\":\"2001\"}]}",
                result, "structure.dimensions.observation[0]");
            VerifyJObject("{\"id\":\"CURRENCY\",\"name\":\"Devise\",\"role\":\"CURRENCY\",\"values\":[{\"id\":\"EUR\",\"name\":\"Euro\"},{\"id\":\"USD\",\"name\":\"Dollar\"},{\"id\":\"HUF\",\"name\":\"Forint\"}]}",
                result, "structure.attributes.dataSet[0]");
            VerifyJObject("{\"id\":\"OBS_STATUS\",\"name\":\"Observation Status\",\"role\":\"OBS_STATUS\",\"values\":[{\"id\":\"B\",\"name\":\"Break\"},{\"id\":\"C\",\"name\":\"Non-publishable and confidential value\"},{\"id\":\"E\",\"name\":\"Estimated value\"},{\"id\":\"D\",\"name\":\"Difference in methodology\"}]}",
                result, "structure.attributes.observation[0]");
            VerifyJObject("{\"id\":\"TIME_FORMAT\",\"name\":\"Time Format\",\"role\":\"TIME_FORMAT\",\"values\":[{\"id\":\"P1M\",\"name\":\"Monthly\"},{\"id\":\"P1Y\",\"name\":\"Annual\"},{\"id\":\"P3M\",\"name\":\"Quarterly\"},{\"id\":\"P6M\",\"name\":\"Half-yearly\"}]}",
                result, "structure.attributes.series[0]");
        }


        [Test]
        [TestCase(DataEnumType.Csv)]
        [TestCase(DataEnumType.CsvV20, "DATAFLOW;IT1:264D_264_SALDI(1.0);I;")]
        public void TestCsvDataWriterNormalizeTime(DataEnumType dataEnumType, string structureColumnValue= "IT1:264D_264_SALDI(1.0);")
        {
            var componentsInReport = new List<string>()
            {
                "FREQ", "REF_AREA", "IND_TYPE", "ADJUSTMENT", "MEASURE",
                "OBS_VALUE",
                "ETA", "SESSO", "GRADO_ISTRUZ", "CATEG_PROF", "TIME_PERIOD"
            };

            var csvOptions = new SdmxCsvOptions(null, componentsInReport, true)
            {
                CsvLabels = CsvLabels.GetFromEnum(CsvLabelsEnumType.Id), 
                UseNormalizedTime = true
            };

            var filePath = "tests/v21/264D_264_SALDI+2.1.xml";


            var lines = WriteCsvFile(filePath, dataEnumType, csvOptions, true, out var dsd, (dataWriter) =>
            {
                dataWriter.StartSeries();
                dataWriter.WriteSeriesKeyValue("FREQ", "A");
                dataWriter.WriteSeriesKeyValue("REF_AREA", "ITF11");
                dataWriter.WriteSeriesKeyValue("IND_TYPE", "COF");
                dataWriter.WriteSeriesKeyValue("ADJUSTMENT", "C");
                dataWriter.WriteSeriesKeyValue("MEASURE", "1");
                dataWriter.WriteSeriesKeyValue("ETA", "Y0-14");
                dataWriter.WriteSeriesKeyValue("SESSO", "1");
                dataWriter.WriteSeriesKeyValue("GRADO_ISTRUZ", "1");
                dataWriter.WriteSeriesKeyValue("CATEG_PROF", "1");

                if (dataEnumType == DataEnumType.Csv)
                {
                    dataWriter.WriteObservation("TIME_PERIOD", "2015", "101");
                    dataWriter.WriteObservation("TIME_PERIOD", "2015-S1", "102");
                    dataWriter.WriteObservation("TIME_PERIOD", "2016-S2", "103");
                    dataWriter.WriteObservation("TIME_PERIOD", "2015-Q1", "104");
                    dataWriter.WriteObservation("TIME_PERIOD", "2015-Q2", "105");
                    dataWriter.WriteObservation("TIME_PERIOD", "2015-Q3", "106");
                    dataWriter.WriteObservation("TIME_PERIOD", "2015-Q4", "107");
                    dataWriter.WriteObservation("TIME_PERIOD", "2015-02", "108");
                    dataWriter.WriteObservation("TIME_PERIOD", "2015-10", "109");
                    dataWriter.WriteObservation("TIME_PERIOD", "2016-02", "110");
                    dataWriter.WriteObservation("TIME_PERIOD", "2016-12", "111");
                    dataWriter.WriteObservation("TIME_PERIOD", "2004-W01", "112");
                    dataWriter.WriteObservation("TIME_PERIOD", "2017-W01", "113");
                    dataWriter.WriteObservation("TIME_PERIOD", "2019-W01", "114");
                    dataWriter.WriteObservation("TIME_PERIOD", "2015-01-04", "115");
                }
                else
                {
                    dataWriter.WriteObservation("2015");
                    dataWriter.WriteMeasureValue("OBS_VALUE","101");
                    dataWriter.WriteObservation("2015-S1");
                    dataWriter.WriteMeasureValue("OBS_VALUE","102");
                    dataWriter.WriteObservation("2016-S2");
                    dataWriter.WriteMeasureValue("OBS_VALUE","103");
                    dataWriter.WriteObservation("2015-Q1");
                    dataWriter.WriteMeasureValue("OBS_VALUE","104");
                    dataWriter.WriteObservation("2015-Q2");
                    dataWriter.WriteMeasureValue("OBS_VALUE","105");
                    dataWriter.WriteObservation("2015-Q3");
                    dataWriter.WriteMeasureValue("OBS_VALUE","106");
                    dataWriter.WriteObservation("2015-Q4");
                    dataWriter.WriteMeasureValue("OBS_VALUE","107");
                    dataWriter.WriteObservation("2015-02");
                    dataWriter.WriteMeasureValue("OBS_VALUE","108");
                    dataWriter.WriteObservation("2015-10");
                    dataWriter.WriteMeasureValue("OBS_VALUE","109");
                    dataWriter.WriteObservation("2016-02");
                    dataWriter.WriteMeasureValue("OBS_VALUE","110");
                    dataWriter.WriteObservation("2016-12");
                    dataWriter.WriteMeasureValue("OBS_VALUE","111");
                    dataWriter.WriteObservation("2004-W01");
                    dataWriter.WriteMeasureValue("OBS_VALUE","112");
                    dataWriter.WriteObservation("2017-W01");
                    dataWriter.WriteMeasureValue("OBS_VALUE","113");
                    dataWriter.WriteObservation("2019-W01");
                    dataWriter.WriteMeasureValue("OBS_VALUE","114");
                    dataWriter.WriteObservation("2015-01-04");
                    dataWriter.WriteMeasureValue("OBS_VALUE","115");
                }

                dataWriter.Close();
            });

            // ---------------------------------------
            Assert.AreEqual(16, lines.Count);
            Assert.AreEqual(structureColumnValue + "A;ITF11;COF;C;1;Y0-14;1;1;1;2015-12-31;101", lines[1]);
            Assert.AreEqual(structureColumnValue + "A;ITF11;COF;C;1;Y0-14;1;1;1;2015-06-30;102", lines[2]);
            Assert.AreEqual(structureColumnValue + "A;ITF11;COF;C;1;Y0-14;1;1;1;2016-12-31;103", lines[3]);
            Assert.AreEqual(structureColumnValue + "A;ITF11;COF;C;1;Y0-14;1;1;1;2015-03-31;104", lines[4]);
            Assert.AreEqual(structureColumnValue + "A;ITF11;COF;C;1;Y0-14;1;1;1;2015-06-30;105", lines[5]);
            Assert.AreEqual(structureColumnValue + "A;ITF11;COF;C;1;Y0-14;1;1;1;2015-09-30;106", lines[6]);
            Assert.AreEqual(structureColumnValue + "A;ITF11;COF;C;1;Y0-14;1;1;1;2015-12-31;107", lines[7]);
            Assert.AreEqual(structureColumnValue + "A;ITF11;COF;C;1;Y0-14;1;1;1;2015-02-28;108", lines[8]);
            Assert.AreEqual(structureColumnValue + "A;ITF11;COF;C;1;Y0-14;1;1;1;2015-10-31;109", lines[9]);
            Assert.AreEqual(structureColumnValue + "A;ITF11;COF;C;1;Y0-14;1;1;1;2016-02-29;110", lines[10]);
            Assert.AreEqual(structureColumnValue + "A;ITF11;COF;C;1;Y0-14;1;1;1;2016-12-31;111", lines[11]);
            Assert.AreEqual(structureColumnValue + "A;ITF11;COF;C;1;Y0-14;1;1;1;2004-01-04;112", lines[12]);
            Assert.AreEqual(structureColumnValue + "A;ITF11;COF;C;1;Y0-14;1;1;1;2017-01-08;113", lines[13]);
            Assert.AreEqual(structureColumnValue + "A;ITF11;COF;C;1;Y0-14;1;1;1;2019-01-06;114", lines[14]);
            Assert.AreEqual(structureColumnValue + "A;ITF11;COF;C;1;Y0-14;1;1;1;2015-01-04;115", lines[15]);
        }

        [Test]
        [TestCase(DataEnumType.Csv)]
        [TestCase(DataEnumType.CsvV20, "DATAFLOW;IT1:264D_264_SALDI(1.0);I;")]
        public void TestCsvDataWriterEngineNoAttributes(DataEnumType dataEnumType, string structureColumnValue = "IT1:264D_264_SALDI(1.0);")
        {
            var reportedComponents = new List<string>()
            {
                "FREQ", "REF_AREA", "IND_TYPE", "ADJUSTMENT", "MEASURE",
                "OBS_VALUE",
                "ETA", "SESSO", "GRADO_ISTRUZ", "CATEG_PROF", "TIME_PERIOD"
            };

            var csvOptions = new SdmxCsvOptions(null, reportedComponents, true) { CsvLabels = CsvLabels.GetFromEnum(CsvLabelsEnumType.Id) };
            var filePath = "tests/v21/264D_264_SALDI+2.1.xml";
            
            var lines = WriteCsvFile(filePath, dataEnumType, csvOptions, true, out var dsd, (dataWriter) =>
            {
                dataWriter.StartSeries();
                dataWriter.WriteSeriesKeyValue("FREQ", "A");
                dataWriter.WriteSeriesKeyValue("REF_AREA", "ITF11");
                dataWriter.WriteSeriesKeyValue("IND_TYPE", "COF");
                dataWriter.WriteSeriesKeyValue("ADJUSTMENT", "C");
                dataWriter.WriteSeriesKeyValue("MEASURE", "1");
                dataWriter.WriteSeriesKeyValue("ETA", "Y0-14");
                dataWriter.WriteSeriesKeyValue("SESSO", "1");
                dataWriter.WriteSeriesKeyValue("GRADO_ISTRUZ", "1");
                dataWriter.WriteSeriesKeyValue("CATEG_PROF", "1");

                if (dataEnumType == DataEnumType.Csv)
                {
                    dataWriter.WriteObservation("TIME_PERIOD", "2012", "3656.221957");
                    dataWriter.WriteObservation("TIME_PERIOD", "2013", "4807.252229");
                    dataWriter.WriteObservation("TIME_PERIOD", "2014", "5669.606888");
                    dataWriter.WriteObservation("TIME_PERIOD", "2015", "9472.412453");
                }
                else
                {
                    dataWriter.WriteObservation("2012");
                    dataWriter.WriteMeasureValue("OBS_VALUE", "3656.221957");
                    dataWriter.WriteObservation("2013");
                    dataWriter.WriteMeasureValue("OBS_VALUE", "4807.252229");
                    dataWriter.WriteObservation("2014");
                    dataWriter.WriteMeasureValue("OBS_VALUE", "5669.606888");
                    dataWriter.WriteObservation("2015");
                    dataWriter.WriteMeasureValue("OBS_VALUE", "9472.412453");
                }

                dataWriter.StartSeries();
                dataWriter.WriteSeriesKeyValue("FREQ", "A");
                dataWriter.WriteSeriesKeyValue("REF_AREA", "066002");
                dataWriter.WriteSeriesKeyValue("IND_TYPE", "COF");
                dataWriter.WriteSeriesKeyValue("ADJUSTMENT", "C");
                dataWriter.WriteSeriesKeyValue("MEASURE", "1");
                dataWriter.WriteSeriesKeyValue("ETA", "Y0-14");
                dataWriter.WriteSeriesKeyValue("SESSO", "1");
                dataWriter.WriteSeriesKeyValue("GRADO_ISTRUZ", "1");
                dataWriter.WriteSeriesKeyValue("CATEG_PROF", "1");

                if (dataEnumType == DataEnumType.Csv)
                {
                    dataWriter.WriteObservation("TIME_PERIOD", "2012", "3656.221957");
                    dataWriter.WriteObservation("TIME_PERIOD", "2013", "4807.252229");
                    dataWriter.WriteObservation("TIME_PERIOD", "2014", "5669.606888");
                    dataWriter.WriteObservation("TIME_PERIOD", "2015", "9472.412453");
                }
                else
                {
                    dataWriter.WriteObservation("2012");
                    dataWriter.WriteMeasureValue("OBS_VALUE", "3656.221957");
                    dataWriter.WriteObservation("2013");
                    dataWriter.WriteMeasureValue("OBS_VALUE", "4807.252229");
                    dataWriter.WriteObservation("2014");
                    dataWriter.WriteMeasureValue("OBS_VALUE", "5669.606888");
                    dataWriter.WriteObservation("2015");
                    dataWriter.WriteMeasureValue("OBS_VALUE", "9472.412453");
                }

                dataWriter.Close();
            });
            // ---------------------------------------

            var dimensions = dsd.DimensionList.Dimensions;
            var csvHeaders = lines[0].Split(';');

            Assert.AreEqual(9, lines.Count);

            var structureIdColumn = dataEnumType == DataEnumType.CsvV20 ? "STRUCTURE" : "DATAFLOW";
            Assert.AreEqual(structureIdColumn, csvHeaders[0]);

            var structuralColumnsCount = dataEnumType == DataEnumType.CsvV20 ? 3 : 1;
            var headerColumnCount = dataEnumType == DataEnumType.CsvV20 ? 1 + structuralColumnsCount + dimensions.Count : 1 + structuralColumnsCount + dimensions.Count;
            Assert.AreEqual(headerColumnCount, csvHeaders.Length);

            for (var i = 0; i < dimensions.Count; i++)
                Assert.AreEqual(dimensions[i].Id, csvHeaders[i + structuralColumnsCount]);

            Assert.AreEqual("OBS_VALUE", csvHeaders[dimensions.Count + structuralColumnsCount]);

            Assert.AreEqual(structureColumnValue + "A;ITF11;COF;C;1;Y0-14;1;1;1;2012;3656,221957", lines[1]);
            Assert.AreEqual(structureColumnValue + "A;ITF11;COF;C;1;Y0-14;1;1;1;2013;4807,252229", lines[2]);
            Assert.AreEqual(structureColumnValue + "A;ITF11;COF;C;1;Y0-14;1;1;1;2014;5669,606888", lines[3]);
            Assert.AreEqual(structureColumnValue + "A;ITF11;COF;C;1;Y0-14;1;1;1;2015;9472,412453", lines[4]);
            Assert.AreEqual(structureColumnValue + "A;066002;COF;C;1;Y0-14;1;1;1;2012;3656,221957", lines[5]);
            Assert.AreEqual(structureColumnValue + "A;066002;COF;C;1;Y0-14;1;1;1;2013;4807,252229", lines[6]);
            Assert.AreEqual(structureColumnValue + "A;066002;COF;C;1;Y0-14;1;1;1;2014;5669,606888", lines[7]);
            Assert.AreEqual(structureColumnValue + "A;066002;COF;C;1;Y0-14;1;1;1;2015;9472,412453", lines[8]);
        }

        [Test]
        public void TestCsvDataWriterEngine()
        {
            var csvOptions = new SdmxCsvOptions(null, null, true) { CsvLabels = CsvLabels.GetFromEnum(CsvLabelsEnumType.Id) };
            var filePath = "tests/v21/264D_264_SALDI+2.1.xml";

            var lines = WriteCsvFile(filePath, DataEnumType.Csv, csvOptions, false, out var dsd, (dataWriter)=>
            {
                dataWriter.WriteAttributeValue("COLLECTION", "A");
                dataWriter.WriteAttributeValue("TIME_FORMAT", "P1Y");
                dataWriter.WriteAttributeValue("TITLE", "Test csv");
                dataWriter.WriteAttributeValue("METADATA_EN", "dataset level attribute");

                dataWriter.StartSeries();
                dataWriter.WriteSeriesKeyValue("FREQ", "A");
                dataWriter.WriteSeriesKeyValue("REF_AREA", "ITF11");
                dataWriter.WriteSeriesKeyValue("IND_TYPE", "COF");
                dataWriter.WriteSeriesKeyValue("ADJUSTMENT", "C");
                dataWriter.WriteSeriesKeyValue("MEASURE", "1");
                dataWriter.WriteSeriesKeyValue("ETA", "Y0-14");
                dataWriter.WriteSeriesKeyValue("SESSO", "1");
                dataWriter.WriteSeriesKeyValue("GRADO_ISTRUZ", "1");
                dataWriter.WriteSeriesKeyValue("CATEG_PROF", "1");

                dataWriter.WriteAttributeValue("CONF_STATUS", "C");

                dataWriter.WriteObservation("TIME_PERIOD", "2012", "3656.221957");
                dataWriter.WriteAttributeValue("OBS_STATUS", "p_0");
                dataWriter.WriteAttributeValue("DECIMALS", "4");
                dataWriter.WriteAttributeValue("NOTA_EN", "some note here");

                dataWriter.WriteObservation("TIME_PERIOD", "2013", "4807.252229");
                dataWriter.WriteAttributeValue("OBS_STATUS", "p_z");

                dataWriter.WriteObservation("TIME_PERIOD", "2014", "5669.606888");
                dataWriter.WriteObservation("TIME_PERIOD", "2015", "9472.412453");
                dataWriter.WriteAttributeValue("BREAK", "obs level attribute");

                dataWriter.StartSeries();
                dataWriter.WriteSeriesKeyValue("FREQ", "A");
                dataWriter.WriteSeriesKeyValue("REF_AREA", "066002");
                dataWriter.WriteSeriesKeyValue("IND_TYPE", "COF");
                dataWriter.WriteSeriesKeyValue("ADJUSTMENT", "C");
                dataWriter.WriteSeriesKeyValue("MEASURE", "1");
                dataWriter.WriteSeriesKeyValue("ETA", "Y0-14");
                dataWriter.WriteSeriesKeyValue("SESSO", "1");
                dataWriter.WriteSeriesKeyValue("GRADO_ISTRUZ", "1");
                dataWriter.WriteSeriesKeyValue("CATEG_PROF", "1");

                dataWriter.WriteObservation("TIME_PERIOD", "2012", "3656.221957");
                dataWriter.WriteAttributeValue("OBS_STATUS", "p_0");
                dataWriter.WriteAttributeValue("DECIMALS", "4");
                dataWriter.WriteAttributeValue("NOTA_EN", "some note here");

                dataWriter.WriteObservation("TIME_PERIOD", "2013", "4807.252229");
                dataWriter.WriteAttributeValue("OBS_STATUS", "p_z");

                dataWriter.WriteObservation("TIME_PERIOD", "2014", "5669.606888");
                dataWriter.WriteObservation("TIME_PERIOD", "2015", "9472.412453");
                dataWriter.WriteAttributeValue("BREAK", "obs level attribute");

                dataWriter.Close();
            });

            // ---------------------------------------

            var dimensions = dsd.DimensionList.Dimensions;
            var attributes = dsd.AttributeList.Attributes;
            var csvHeaders = lines[0].Split(';');

            Assert.AreEqual(9, lines.Count);
            Assert.AreEqual("DATAFLOW", lines[0].Substring(0, 8));
            Assert.AreEqual(2 + dimensions.Count + attributes.Count, csvHeaders.Length);

            for (var i = 0; i < dimensions.Count; i++)
                Assert.AreEqual(dimensions[i].Id, csvHeaders[i + 1]);

            Assert.AreEqual("OBS_VALUE", csvHeaders[dimensions.Count + 1]);

            for (var i = 0; i < attributes.Count; i++)
                Assert.AreEqual(attributes[i].Id, csvHeaders[i + 2 + dimensions.Count]);

            Assert.AreEqual("IT1:264D_264_SALDI(1.0);A;ITF11;COF;C;1;Y0-14;1;1;1;2012;3656,221957;;C;;p_0;4;;some note here;;A;P1Y;Test csv;dataset level attribute;;;;;", lines[1]);
            Assert.AreEqual("IT1:264D_264_SALDI(1.0);A;ITF11;COF;C;1;Y0-14;1;1;1;2013;4807,252229;;C;;p_z;;;;;A;P1Y;Test csv;dataset level attribute;;;;;", lines[2]);
            Assert.AreEqual("IT1:264D_264_SALDI(1.0);A;ITF11;COF;C;1;Y0-14;1;1;1;2014;5669,606888;;C;;;;;;;A;P1Y;Test csv;dataset level attribute;;;;;", lines[3]);
            Assert.AreEqual("IT1:264D_264_SALDI(1.0);A;ITF11;COF;C;1;Y0-14;1;1;1;2015;9472,412453;;C;;;;;;obs level attribute;A;P1Y;Test csv;dataset level attribute;;;;;", lines[4]);
            Assert.AreEqual("IT1:264D_264_SALDI(1.0);A;066002;COF;C;1;Y0-14;1;1;1;2012;3656,221957;;;;p_0;4;;some note here;;A;P1Y;Test csv;dataset level attribute;;;;;", lines[5]);
            Assert.AreEqual("IT1:264D_264_SALDI(1.0);A;066002;COF;C;1;Y0-14;1;1;1;2013;4807,252229;;;;p_z;;;;;A;P1Y;Test csv;dataset level attribute;;;;;", lines[6]);
            Assert.AreEqual("IT1:264D_264_SALDI(1.0);A;066002;COF;C;1;Y0-14;1;1;1;2014;5669,606888;;;;;;;;;A;P1Y;Test csv;dataset level attribute;;;;;", lines[7]);
            Assert.AreEqual("IT1:264D_264_SALDI(1.0);A;066002;COF;C;1;Y0-14;1;1;1;2015;9472,412453;;;;;;;;obs level attribute;A;P1Y;Test csv;dataset level attribute;;;;;", lines[8]);
        }

        [Test]
        [TestCase("FREQ,REPORTING_TYPE,SERIES,REF_AREA,SEX,TIME_PERIOD,OBS_VALUE,OBS_STATUS,UNIT_MULT,UNIT_MEASURE,NATURE", "A,G,SI_POV_DAY1,1,F,2012,3656.221957,A,0,CON_USD,C")]
        [TestCase("FREQ,REPORTING_TYPE,SERIES,REF_AREA,SEX,TIME_PERIOD,STRING_TYPE,STRING_MULTILANG_TYPE", "A,G,SI_POV_DAY1,1,F,2012,String,Alphanumeric")]
        [TestCase("FREQ,REPORTING_TYPE,SERIES,REF_AREA,SEX,OBS_STATUS,UNIT_MULT,UNIT_MEASURE,NATURE", "A,G,SI_POV_DAY1,1,F,2012,0,CON_USD,1,CON_USD,C")]
        [TestCase("FREQ,REPORTING_TYPE,SERIES,REF_AREA,SEX,TIME_PERIOD,OBS_VALUE,OBS_STATUS,UNIT_MULT,UNIT_MEASURE,NATURE",
            "A,G,SI_POV_DAY1,1,F,2012,3656.221957,A,0,CON_USD,C",
            true,
            "STRUCTURE;STRUCTURE_ID;STRUCTURE_NAME;ACTION;FREQ;Frequency of observation;REPORTING_TYPE;Reporting type;SERIES;SDG Series;REF_AREA;Reference area;SEX;Sex;TIME_PERIOD;Time period;OBS_VALUE;Observation value;OBS_STATUS;Observation status;UNIT_MULT;Unit multiplier;UNIT_MEASURE;Unit of measure;NATURE;Nature of data points",
            "DATAFLOW;UNSD:DF_JENS_DAILY(1.0);Jens Daily;I;A;Annual;G;Global;SI_POV_DAY1;Proportion of population below international poverty line;1;World;F;Female;2012;;3656,221957;;A;Normal value;0;Units;CON_USD;Constant USD;C;Country Data")]
        [TestCase("FREQ,REPORTING_TYPE,SERIES,REF_AREA,SEX,TIME_PERIOD,STRING_TYPE,STRING_MULTILANG_TYPE",
            "A,G,SI_POV_DAY1,1,F,2012,String,Alphanumeric",
            true,
            "STRUCTURE;STRUCTURE_ID;STRUCTURE_NAME;ACTION;FREQ;Frequency of observation;REPORTING_TYPE;Reporting type;SERIES;SDG Series;REF_AREA;Reference area;SEX;Sex;TIME_PERIOD;Time period;STRING_TYPE;String;STRING_MULTILANG_TYPE;String (multilang)",
            "DATAFLOW;UNSD:DF_JENS_DAILY(1.0);Jens Daily;I;A;Annual;G;Global;SI_POV_DAY1;Proportion of population below international poverty line;1;World;F;Female;2012;;String;;Alphanumeric;")]
        [TestCase("FREQ,REPORTING_TYPE,SERIES,REF_AREA,SEX,OBS_STATUS,UNIT_MULT,UNIT_MEASURE,NATURE",
            "A,G,SI_POV_DAY1,1,F,2012,0,CON_USD,1,CON_USD,C",
            true,
            "STRUCTURE;STRUCTURE_ID;STRUCTURE_NAME;ACTION;FREQ;Frequency of observation;REPORTING_TYPE;Reporting type;SERIES;SDG Series;REF_AREA;Reference area;SEX;Sex;OBS_STATUS;Observation status;UNIT_MULT;Unit multiplier;UNIT_MEASURE;Unit of measure;NATURE;Nature of data points",
            "DATAFLOW;UNSD:DF_JENS_DAILY(1.0);Jens Daily;I;A;Annual;G;Global;SI_POV_DAY1;Proportion of population below international poverty line;1;World;F;Female;2012;2012;0;Units;CON_USD;Constant USD;1;1")]
        public void TestCsvV20DataWriterEngine(string componentsToReport, string valuesToWrite, bool isName = false, string expectedHeaderRow = null, string expectedRow = null)
        {
            var reportedComponents = componentsToReport.Split(",").ToList();
            var reportedValues = valuesToWrite.Split(",");

            var csvOptions = new SdmxCsvOptions(null, reportedComponents, true)
            {
                CsvLabels = !isName 
                    ? CsvLabels.GetFromEnum(CsvLabelsEnumType.Both) 
                    : CsvLabels.GetFromEnum(CsvLabelsEnumType.Name)
            };

            var filePath = "tests/v21/CsvV2.xml";

            var sdmxObjects = GetSdmxObjects(filePath);
            var dsd = sdmxObjects.DataStructures.First();

            var dimensions = dsd.DimensionList.Dimensions.Where(d => reportedComponents.Contains(d.Id)).ToList();
            var attributes = dsd.AttributeList.Attributes.Where(a => reportedComponents.Contains(a.Id)).ToList();
            var metadataAttributes = new List<string> { "STRING_TYPE", "STRING_MULTILANG_TYPE" }
                .Where(x => reportedComponents.Contains(x))
                .ToList();

            bool reportMeasures = false;
            var obsValue = "";
            if (reportedComponents.Contains("OBS_VALUE"))
            {
                obsValue = reportedValues[reportedComponents.IndexOf("OBS_VALUE")];
                reportMeasures = true;
            }

            var lines = WriteCsvFile(filePath, DataEnumType.CsvV20, csvOptions, false, out var dataStructure, (dataWriter) =>
            {
                //normal attributes
                foreach (var attribute in attributes)
                {
                    var i = reportedComponents.IndexOf(attribute.Id);
                    dataWriter.WriteAttributeValue(attribute.Id, reportedValues[i]);
                }

                //Metadata attributes
                foreach (var metaAttribute in metadataAttributes)
                {
                    var i = reportedComponents.IndexOf(metaAttribute);
                    dataWriter.WriteAttributeValue(metaAttribute, reportedValues[i]);
                }

                dataWriter.StartSeries();

                foreach (var dimension in dimensions.Where(d=> !d.TimeDimension))
                {
                    var i = reportedComponents.IndexOf(dimension.Id);
                    dataWriter.WriteSeriesKeyValue(dimension.Id, reportedValues[i]);                    
                }

                if(dimensions.Any(d=> d.TimeDimension))
                {
                    var timeDim = dimensions.FirstOrDefault(d => d.TimeDimension);
                    var i = reportedComponents.IndexOf(timeDim.Id);
                    dataWriter.WriteObservation(reportedValues[i]);
                    if (reportMeasures)
                    {
                        dataWriter.WriteMeasureValue("OBS_VALUE", obsValue);
                    }
                }
                else
                {
                    var i = reportedComponents.IndexOf(dsd.DimensionList.Dimensions.Last(d => reportedComponents.Contains(d.Id, StringComparer.OrdinalIgnoreCase)).Id);
                    dataWriter.WriteObservation(reportedValues[i]);
                    if (reportMeasures)
                    {
                        dataWriter.WriteMeasureValue("OBS_VALUE", obsValue);
                    }
                }

            });

            // ---------------------------------------

            var csvHeaders = lines[0].Split(';');
            var rowValues = lines[1].Split(';');

            Assert.AreEqual(2, lines.Count);
            Assert.AreEqual("STRUCTURE", csvHeaders[0]);
            Assert.AreEqual("STRUCTURE_ID", csvHeaders[1]);

            

            if (!isName)
            {
                Assert.AreEqual("ACTION", csvHeaders[2]);
                Assert.AreEqual(3 + reportedComponents.Count, csvHeaders.Length);

                for (var i = 0; i < reportedComponents.Count; i++)
                {
                    Assert.IsTrue(csvHeaders[i + 3].StartsWith(reportedComponents[i]));
                    Assert.IsTrue(rowValues[i + 3].StartsWith(reportedValues[i].Replace(".", ",")));
                }
            }
            else
            {
                Assert.AreEqual("STRUCTURE_NAME", csvHeaders[2]);
                Assert.AreEqual("ACTION", csvHeaders[3]);

                Assert.AreEqual(4 + reportedComponents.Count * 2, csvHeaders.Length);

                Assert.AreEqual(expectedHeaderRow, lines[0]);
                Assert.AreEqual(expectedRow, lines[1]);
            }
        }

        private static List<string> WriteCsvFile(string filePath, DataEnumType dataEnumType, SdmxCsvOptions csvOptions, bool clearAttributes, out IDataStructureObject dsd, Action<IDataWriterEngine> writeCsv)
        {
            var dataType = DataType.GetFromEnum(dataEnumType);
            var sdmxObjects = GetSdmxObjects(filePath);
            var dataflow = sdmxObjects.Dataflows.First();
            dsd = sdmxObjects.DataStructures.First();

            if (clearAttributes)
            {
                var mutable = dsd.MutableInstance;
                mutable.Attributes.Clear();
                mutable.AttributeList = null;
                dsd = mutable.ImmutableInstance;
            }

            var dataWriterManager = new DataWriterManager(new SdmxCsvDataWriterFactory());
            var fileName = "output.csv";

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
                    new SdmxCsvDataFormat(
                            new InMemorySdmxSuperObjectRetrievalManager(new SuperObjectsBuilder(), sdmxObjects)
                            , csvOptions
                            , preferedLanguageTranslator
                            , dataType
                            , new InMemoryRetrievalManager(sdmxObjects)
                        ),
                    writer))
                {
                    dataWriter.StartDataset(dataflow, dsd, null);
                    writeCsv(dataWriter); 
                }
            }

            var lines = new List<string>();

            using (var r = new StreamReader(fileName))
            {
                while (!r.EndOfStream)
                {
                    lines.Add(r.ReadLine());
                }
            }

            return lines;
        }

        #endregion

        #region Methods

        private static void VerifyJsonResult(JObject jObject)
        {
            VerifyJObject("\"TEST\"", jObject, "header.id");
            Assert.IsNotNull(jObject.SelectToken("header.prepared").Value<DateTime>());
            Assert.AreEqual(false, jObject.SelectToken("header.test").Value<bool>());
            VerifyJObject("\"OECD\"", jObject, "header.sender.id");
            VerifyJObject("\"Organisation de coopération et de développement économiques\"", jObject, "header.sender.name");
        }

        private static void VerifyJObject(string expected, JObject jObject, string path)
        {
            Assert.IsNotNull(jObject.SelectToken(path));
            Assert.AreEqual(expected, jObject.SelectToken(path).ToString(Newtonsoft.Json.Formatting.None));
        }

        /// <summary>
        /// Builds the order by string.
        /// </summary>
        /// <param name="freq">The frequency.</param>
        /// <param name="adjustment">The adjustment.</param>
        /// <param name="stsActivity">The STS activity.</param>
        /// <param name="time">The time.</param>
        /// <param name="dimensionAtObs">The dimension at observation.</param>
        /// <returns>
        /// The string to use for comparison.
        /// </returns>
        private static string BuildOrderBy(string freq, string adjustment, string stsActivity, string time, string dimensionAtObs)
        {
            string[] values;
            switch (dimensionAtObs)
            {
                case "FREQ":
                    values = new[] { adjustment, stsActivity, time, freq };
                    break;
                case "ADJUSTMENT":
                    values = new[] { freq, stsActivity, time, adjustment };
                    break;
                case "STS_ACTIVITY":
                    values = new[] { freq, adjustment, time, stsActivity };
                    break;
                default:
                    values = new[] { freq, adjustment, stsActivity, time };
                    break;
            }

            return string.Join(",", values);
        }

        /// <summary>
        /// Builds the period resolver.
        /// </summary>
        /// <param name="freq">
        /// The frequency.
        /// </param>
        /// <param name="startTime">
        /// The start time.
        /// </param>
        /// <returns>
        /// The period resolve method
        /// </returns>
        private static Func<int, string> BuildPeriodResolver(string freq, DateTime startTime)
        {
            Func<int, string> getPeriod = null;
            switch (freq)
            {
                case "Q":
                    getPeriod = i =>
                        {
                            DateTime months = startTime.AddMonths(3 * i);
                            return DateUtil.FormatDate(months, TimeFormatEnumType.QuarterOfYear);
                        };
                    break;
                case "A":
                    getPeriod = i =>
                        {
                            DateTime months = startTime.AddMonths(12 * i);
                            return DateUtil.FormatDate(months, TimeFormatEnumType.Year);
                        };
                    break;
                case "M":
                    getPeriod = i =>
                        {
                            DateTime months = startTime.AddMonths(i + 1);
                            return DateUtil.FormatDate(months, TimeFormatEnumType.Month);
                        };
                    break;
                default:
                    Assert.Fail("Test bug. Check CL_FREQ codes");
                    break;
            }

            return getPeriod;
        }

        /// <summary>
        /// Creates and returns a codelist with the specified <paramref name="id"/>, <paramref name="name"/> and
        ///     <paramref name="codes"/>
        /// </summary>
        /// <param name="id">
        /// The id.
        /// </param>
        /// <param name="name">
        /// The name.
        /// </param>
        /// <param name="codes">
        /// The codes.
        /// </param>
        /// <returns>
        /// The <see cref="ICodelistObject"/>.
        /// </returns>
        private static ICodelistObject CreateCodelist(string id, string name, params string[] codes)
        {
            var codelist = new CodelistMutableCore { Id = id, AgencyId = "TEST" };
            codelist.AddName("en", name);

            if (codes == null || codes.Length == 0)
            {
                for (int i = 0; i < 10; i++)
                {
                    string s = i.ToString(CultureInfo.InvariantCulture);
                    var code = new CodeMutableCore { Id = "CODE" + s };
                    code.AddName("en", "Description of " + s);
                    codelist.AddItem(code);
                }
            }
            else
            {
                foreach (string codeId in codes)
                {
                    var code = new CodeMutableCore { Id = codeId };
                    code.AddName("en", "Description of " + codeId);
                    codelist.AddItem(code);
                }
            }

            return codelist.ImmutableInstance;
        }

        /// <summary>
        /// Creates and returns a concept with the specified <paramref name="id"/>, <paramref name="name"/> and adds it to
        ///     <paramref name="parent"/>
        /// </summary>
        /// <param name="parent">
        /// The parent.
        /// </param>
        /// <param name="id">
        /// The id.
        /// </param>
        /// <param name="name">
        /// The name.
        /// </param>
        /// <returns>
        /// The <see cref="IConceptObject"/>.
        /// </returns>
        private static IConceptObject CreateConcept(IConceptSchemeObject parent, string id, string name)
        {
            var concept = new ConceptMutableCore { Id = id };
            concept.AddName("en", name);

            //// parent.AddItem(concept);
            return new ConceptCore(parent, concept);
        }

        /// <summary>
        /// Gets the obs count.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="dsd">The DSD.</param>
        /// <returns>Observation count</returns>
        private int GetObsCount(FileInfo result, IDataStructureObject dsd)
        {
            int obsCount = 0;
            using (var readableLocation = _dataLocationFactory.GetReadableDataLocation(result))
            using (var reader = _dataReaderManager.GetDataReaderEngine(readableLocation, dsd, null))
            {
                while (reader.MoveNextDataset())
                {
                    while (reader.MoveNextKeyable())
                    {
                        if (reader.CurrentKey.Series)
                        {
                            while (reader.MoveNextObservation())
                            {
                                obsCount++;
                            }
                        }
                    }
                }
            }

            return obsCount;
        }
        #endregion
    }
}