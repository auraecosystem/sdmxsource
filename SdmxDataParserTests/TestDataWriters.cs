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
    using System.Diagnostics;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Xml;

    using Newtonsoft.Json.Linq;
    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Engine;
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
    using Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport;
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

    /// <summary>
    ///     Test unit for SDMX Data Writers
    /// </summary>
    [TestFixture]
    public class TestDataWriters
    {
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
        [TestCase(DataEnumType.Compact21)]
        [TestCase(DataEnumType.Generic21)]
        public void TestDataWriterEngineMultiDataset(DataEnumType format)
        {
            string outfile = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}-multi.xml", format);
            DataType fromEnum = DataType.GetFromEnum(format);
            var objects = GetSdmxObjects("tests/v21/Structure/test-sdmxv2.1-ESTAT+STS+2.0.xml");
            IDataStructureObject dataStructureObject = objects.DataStructures.First();
            var dataWriterManager = new DataWriterManager();
            var startTime = new DateTime(2012, 1, 1);
            
            using (Stream writer = File.Create(outfile))
            {
                using (IDataWriterEngine dataWriter = dataWriterManager.GetDataWriterEngine(new SdmxDataFormatCore(fromEnum), writer))
                {
                    var header = new HeaderImpl("IDTEST", "ZZ9");
                    dataWriter.WriteHeader(header);

                    IDatasetHeader dataSetHeader = new DatasetHeaderCore(
                        "UPDATE", 
                        DatasetAction.GetFromEnum(DatasetActionEnumType.Replace), 
                        new DatasetStructureReferenceCore(dataStructureObject.AsReference));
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

                    IDatasetHeader dataSetHeaderDelete = new DatasetHeaderCore(
                        "DELETE", 
                        DatasetAction.GetFromEnum(DatasetActionEnumType.Delete), 
                        new DatasetStructureReferenceCore(dataStructureObject.AsReference));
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

                    for (int i = 0; i < 5; i++)
                    {
                        string period = getPeriod(i);
                        dataWriter.WriteObservation(period, "NaN");
                    }

                    dataWriter.Close();
                }
            }

            if (fromEnum.BaseDataFormat.EnumType == BaseDataFormatEnumType.Generic)
            {
                var fileReadableDataLocation = new FileReadableDataLocation(outfile);

                XMLParser.ValidateXml(fileReadableDataLocation, fromEnum.SchemaVersion);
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
                        Encoding.UTF8,
                        preferedLanguageTranslator),
                    writer))
                {
                    dataWriter.WriteHeader(sdmxObjects.Header);

                    IDatasetStructureReference dsRef = new DatasetStructureReferenceCore("Test", dataStructureObject.AsReference, null, null, DatasetStructureReference.AllDimensions);
                    IDatasetHeader datasetHeader = new DatasetHeaderCore("DS12345", DatasetActionEnumType.Information, dsRef);
                    dataWriter.StartDataset(null, dataStructureObject, datasetHeader);

                    dataWriter.StartSeries();
                    dataWriter.WriteAttributeValue("TIME_FORMAT", "P1Y");

                    dataWriter.WriteSeriesKeyValue("TIME_PERIOD", "2000");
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

            Assert.AreEqual("Information", result.SelectToken("dataSets[0].action").ToString());
            Assert.AreEqual("[\"1\",null,0]", result.SelectToken("dataSets[0].observations.0:0:0:0").ToString(Newtonsoft.Json.Formatting.None));
            Assert.AreEqual("[\"2\",null,0]", result.SelectToken("dataSets[0].observations.0:0:0:1").ToString(Newtonsoft.Json.Formatting.None));
            Assert.AreEqual("[\"3\",0,0]", result.SelectToken("dataSets[0].observations.0:0:0:2").ToString(Newtonsoft.Json.Formatting.None));

            Assert.AreEqual("Dataset general public avec Flag", result.SelectToken("structure.name").ToString());
            Assert.AreEqual("FR description", result.SelectToken("structure.description").ToString());
            Assert.AreEqual("{\"id\":\"LOCATION\",\"name\":\"Pays\",\"keyPosition\":0,\"role\":null,\"values\":[{\"id\":\"FRA\",\"name\":\"France\"}]}", 
                result.SelectToken("structure.dimensions.observation[0]").ToString(Newtonsoft.Json.Formatting.None));
            Assert.AreEqual("{\"id\":\"SUBJECT\",\"name\":\"Sujet\",\"keyPosition\":1,\"role\":null,\"values\":[{\"id\":\"SUB1\",\"name\":\"Sujet 1\"}]}",
                result.SelectToken("structure.dimensions.observation[1]").ToString(Newtonsoft.Json.Formatting.None));
            Assert.AreEqual("{\"id\":\"TIME_PERIOD\",\"name\":\"Temps\",\"keyPosition\":2,\"role\":\"time\",\"values\":[{\"start\":\"2000-01-01T00:00:00\",\"end\":\"2000-12-31T00:00:00\",\"id\":\"2000\",\"name\":\"2000\"},{\"start\":\"2001-01-01T00:00:00\",\"end\":\"2001-12-31T00:00:00\",\"id\":\"2001\",\"name\":\"2001\"},{\"start\":\"2002-01-01T00:00:00\",\"end\":\"2002-12-31T00:00:00\",\"id\":\"2002\",\"name\":\"2002\"}]}",
                result.SelectToken("structure.dimensions.observation[2]").ToString(Newtonsoft.Json.Formatting.None));
            Assert.AreEqual("{\"id\":\"OBS_STATUS\",\"name\":\"Observation Status\",\"role\":null,\"values\":[{\"id\":\"E\",\"name\":\"Estimated value\"}]}",
                result.SelectToken("structure.attributes.observation[0]").ToString(Newtonsoft.Json.Formatting.None));
            Assert.AreEqual("{\"id\":\"TIME_FORMAT\",\"name\":\"Time Format\",\"role\":null,\"values\":[{\"id\":\"P1Y\",\"name\":\"Annual\"}]}",
                result.SelectToken("structure.attributes.observation[1]").ToString(Newtonsoft.Json.Formatting.None));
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
                        Encoding.UTF8,
                        preferedLanguageTranslator),
                    writer))
                {
                    dataWriter.WriteHeader(sdmxObjects.Header);

                    dataWriter.StartDataset(null, sdmxObjects.DataStructures.First(), null);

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

            Assert.AreEqual("Information", result.SelectToken("dataSets[0].action").ToString());
            Assert.AreEqual("0", result.SelectToken("dataSets[0].series.0:0.attributes[0]").ToString(Newtonsoft.Json.Formatting.None));
            Assert.AreEqual("\"1\"", result.SelectToken("dataSets[0].series.0:0.observations.0[0]").ToString(Newtonsoft.Json.Formatting.None));
            Assert.AreEqual("\"2\"", result.SelectToken("dataSets[0].series.0:0.observations.1[0]").ToString(Newtonsoft.Json.Formatting.None));
            Assert.AreEqual("null", result.SelectToken("dataSets[0].series.0:1.attributes[0]").ToString(Newtonsoft.Json.Formatting.None));
            Assert.AreEqual("\"3\"", result.SelectToken("dataSets[0].series.0:1.observations.0[0]").ToString(Newtonsoft.Json.Formatting.None));
            Assert.AreEqual("\"4\"", result.SelectToken("dataSets[0].series.0:1.observations.1[0]").ToString(Newtonsoft.Json.Formatting.None));
            Assert.AreEqual("0", result.SelectToken("dataSets[0].series.0:1.observations.1[1]").ToString(Newtonsoft.Json.Formatting.None));

            Assert.AreEqual("Dataset general public avec Flag", result.SelectToken("structure.name").ToString());
            Assert.AreEqual("FR description", result.SelectToken("structure.description").ToString());
            Assert.AreEqual("{\"id\":\"LOCATION\",\"name\":\"Pays\",\"keyPosition\":0,\"role\":null,\"values\":[{\"id\":\"FRA\",\"name\":\"France\"}]}",
                result.SelectToken("structure.dimensions.series[0]").ToString(Newtonsoft.Json.Formatting.None));
            Assert.AreEqual("{\"id\":\"SUBJECT\",\"name\":\"Sujet\",\"keyPosition\":1,\"role\":null,\"values\":[{\"id\":\"SUB1\",\"name\":\"Sujet 1\"},{\"id\":\"SUB2\",\"name\":\"Sujet 2\"}]}",
                result.SelectToken("structure.dimensions.series[1]").ToString(Newtonsoft.Json.Formatting.None));
            Assert.AreEqual("{\"id\":\"TIME_PERIOD\",\"name\":\"Temps\",\"keyPosition\":2,\"role\":\"time\",\"values\":[{\"start\":\"2000-01-01T00:00:00\",\"end\":\"2000-12-31T00:00:00\",\"id\":\"2000\",\"name\":\"2000\"},{\"start\":\"2001-01-01T00:00:00\",\"end\":\"2001-12-31T00:00:00\",\"id\":\"2001\",\"name\":\"2001\"}]}",
                result.SelectToken("structure.dimensions.observation[0]").ToString(Newtonsoft.Json.Formatting.None));
            Assert.AreEqual("{\"id\":\"OBS_STATUS\",\"name\":\"Observation Status\",\"role\":null,\"values\":[{\"id\":\"E\",\"name\":\"Estimated value\"}]}",
                result.SelectToken("structure.attributes.observation[0]").ToString(Newtonsoft.Json.Formatting.None));
            Assert.AreEqual("{\"id\":\"TIME_FORMAT\",\"name\":\"Time Format\",\"role\":null,\"values\":[{\"id\":\"P1Y\",\"name\":\"Annual\"}]}",
                result.SelectToken("structure.attributes.series[0]").ToString(Newtonsoft.Json.Formatting.None));
        }

        private void VerifyJsonResult(JObject result)
        {
            Assert.AreEqual("TEST", result.SelectToken("header.id").ToString());
            Assert.IsNotNull(result.SelectToken("header.prepared").Value<DateTime>());
            Assert.AreEqual(false, result.SelectToken("header.test").Value<bool>());
            Assert.AreEqual("OECD", result.SelectToken("header.sender.id").ToString());
            Assert.AreEqual("Organisation de coopération et de développement économiques", result.SelectToken("header.sender.name").ToString());
        }


        [TestCase( "fr-FR" )]
        [TestCase( "en-US" )]
        [TestCase( "" )]
        [TestCase( "hu-HU" )]
        [Test]
        public void TestJsonSeriesDataWithDatasetAttribute( string cultureName )
        {
            //set cultureInfo (locale)
            CultureInfo currentCulture = CultureInfo.GetCultureInfo( cultureName );

            //load sdmx structure info from xml
            ISdmxObjects sdmxObjects = GetSdmxObjects( "tests/v20/AIR_WITH_DS_ATTR.xml" );

            var outFileName = $"Test.AIR_WITH_DS.{( string.IsNullOrWhiteSpace( cultureName ) ? "null" : currentCulture.TwoLetterISOLanguageName )}.Series.json";

            TestJsonDataWithDatasetAttribute( currentCulture, sdmxObjects, outFileName );

        }

        [TestCase( "fr-FR" )]
        [TestCase( "en-US" )]
        [TestCase( "" )]
        [TestCase( "hu-HU" )]
        [Test]
        public void TestJsonFlatDataWithDatasetAttribute( string cultureName  )
        {
            //set cultureInfo (locale)
            CultureInfo currentCulture = CultureInfo.GetCultureInfo( cultureName );

            //load sdmx structure info from xml
            ISdmxObjects sdmxObjects = GetSdmxObjects( "tests/v20/AIR_WITH_DS_ATTR.xml" );

            var outFileName = $"Test.AIR_WITH_DS.{( string.IsNullOrWhiteSpace( cultureName ) ? "null" : currentCulture.TwoLetterISOLanguageName )}.Flat.json";

            IDatasetStructureReference dsRef = new DatasetStructureReferenceCore( 
                                "Test", 
                                sdmxObjects.DataStructures.First().AsReference, 
                                null, 
                                null, 
                                DatasetStructureReference.AllDimensions );
            IDatasetHeader datasetHeader = new DatasetHeaderCore( "DS12345", DatasetActionEnumType.Information, dsRef );

            TestJsonDataWithDatasetAttribute( currentCulture, sdmxObjects, outFileName, datasetHeader );
        }


        private void TestJsonDataWithDatasetAttribute( 
            CultureInfo currentCulture, 
            ISdmxObjects sdmxObjects, 
            string outFileName,
            IDatasetHeader customDatasetHeader = null )
        {
            IDataStructureObject dataStructureObject = sdmxObjects.DataStructures.First( );

            var dataWriterManager = new DataWriterManager( new SdmxJsonDataWriterFactory() );

            //generate series datapoint collection        
            ICodelistObject yearCl = sdmxObjects.GetCodelists( new MaintainableRefObjectImpl( "OECD", "CL_AIR_YEA", "1.0" ) ).First();
            ICodelistObject polCl = sdmxObjects.GetCodelists( new MaintainableRefObjectImpl( "OECD", "CL_AIR_POL", "1.0" ) ).First( );
            ICodelistObject countryCl = sdmxObjects.GetCodelists( new MaintainableRefObjectImpl( "OECD", "CL_AIR_COU", "1.0" ) ).First();
            ICodelistObject varCl = sdmxObjects.GetCodelists( new MaintainableRefObjectImpl( "OECD", "CL_AIR_VAR", "1.0" ) ).First();
            var series = (from pol in polCl.Items from cou in countryCl.Items from var in varCl.Items.Where(code => code.Id.StartsWith("MOB")) select new { cou, pol, var }).ToArray();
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

            //create a stream
            using ( Stream writer = File.Create( outFileName ) ) {

                DataType fromEnum = DataType.GetFromEnum( DataEnumType.Json );

                var superObjects = new SuperObjectsBuilder( ).Build( sdmxObjects );

                //create dataWriter 
                using ( IDataWriterEngine dataWriter = dataWriterManager.GetDataWriterEngine(
                            new SdmxJsonDataFormat( new InMemorySdmxSuperObjectRetrievalManager( superObjects ), 
                            fromEnum,
                            Encoding.UTF8,
                            preferedLanguageTranslator), 
                            writer ) ) {
                    //write header
                    dataWriter.WriteHeader( sdmxObjects.Header );

                    dataWriter.StartDataset( null, dataStructureObject, customDatasetHeader );

                    var unitCl = sdmxObjects.GetCodelists( new MaintainableRefObjectImpl( "OECD", "CL_AIR_UNIT", "1.0" ) ).First( );
                    var powerCodeCl = sdmxObjects.GetCodelists( new MaintainableRefObjectImpl( "OECD", "CL_AIR_POWERCODE", "1.0" ) ).First( );
                    var timeFormatCl = sdmxObjects.GetCodelists( new MaintainableRefObjectImpl( "OECD", "CL_AIR_TIME_FORMAT", "1.0" ) ).First( );
                    var referencePeriodCl = sdmxObjects.GetCodelists( new MaintainableRefObjectImpl( "OECD", "CL_AIR_REFERENCEPERIOD", "1.0" ) ).First( );
                    var obsStatusCl = sdmxObjects.GetCodelists( new MaintainableRefObjectImpl( "OECD", "CL_AIR_OBS_STATUS", "1.0" ) ).First( );

                    dataWriter.WriteAttributeValue( "TIME_FORMAT", GetRandomCodeListItem( timeFormatCl ).Id );
                    //The following two attributes should not appear in the result, as their attachment levels are different
                    dataWriter.WriteAttributeValue( "UNIT", GetRandomCodeListItem( unitCl ).Id );
                    dataWriter.WriteAttributeValue( "OBS_STATUS", GetRandomCodeListItem( obsStatusCl ).Id );

                    var s = 0;

                    foreach ( var key in series ) {
                        dataWriter.StartSeries( );
                        dataWriter.WriteSeriesKeyValue( "COU", key.cou.Id );
                        dataWriter.WriteSeriesKeyValue( "POL", key.pol.Id );
                        dataWriter.WriteSeriesKeyValue( "VAR", key.var.Id );


                        dataWriter.WriteAttributeValue( "UNIT", "KG" ); //GetRandomCodeListItem( unitCl ).Id );
                        
                        //The following two attributes should not appear in the result, as their attachment levels are different
                        dataWriter.WriteAttributeValue( "TIME_FORMAT", GetRandomCodeListItem( timeFormatCl ).Id );
                        dataWriter.WriteAttributeValue( "OBS_STATUS", GetRandomCodeListItem( obsStatusCl ).Id );

                        dataWriter.WriteAttributeValue( "REFERENCEPERIOD", GetRandomCodeListItem( referencePeriodCl ).Id );
                        dataWriter.WriteAttributeValue( "POWERCODE", GetRandomCodeListItem(  powerCodeCl ).Id );

                        for ( int i = 0; i < 5; i++ ) {
                            dataWriter.WriteObservation( "TIME_PERIOD",  yearCl.Items[ i ].Id, ( s * 10 + i ).ToString( CultureInfo.InvariantCulture ) );

                            dataWriter.WriteAttributeValue( "OBS_STATUS", "P" ); //GetRandomCodeListItem( obsStatusCl ).Id );
                            
                            //The following two attributes should not appear in the result, as their attachment levels are different
                            dataWriter.WriteAttributeValue( "TIME_FORMAT", GetRandomCodeListItem( timeFormatCl ).Id );
                            dataWriter.WriteAttributeValue( "UNIT", GetRandomCodeListItem( unitCl ).Id );
                        }

                        s++;
                    }

                    dataWriter.Close( );
                }
            }
        }


        [Test]
        public void TestJsonDataWriterEngineAll()
        {
            string outfile = "Test-alldim.json";
            using (Stream writer = File.Create(outfile))
            {
                IConceptSchemeMutableObject conceptScheme = new ConceptSchemeMutableCore
                {
                    Id = "CONCEPTS_TEST",
                    AgencyId = "TEST"
                };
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

                IDataStructureMutableObject mutable = new DataStructureMutableCore {Id = "TEST_DSD", AgencyId = "TEST"};
                mutable.AddName("en", "FOO BAR");
                mutable.AddDimension(
                    new DimensionMutableCore
                    {
                        ConceptRef = freqConcept.AsReference,
                        FrequencyDimension = true,
                        Representation = new RepresentationMutableCore {Representation = freqCl.AsReference}
                    });
                mutable.AddDimension(new DimensionMutableCore
                {
                    ConceptRef = adjustmentConcept.AsReference,
                    Representation = new RepresentationMutableCore {Representation = adjCl.AsReference}
                });
                mutable.AddDimension(new DimensionMutableCore
                {
                    ConceptRef = activityConcpet.AsReference,
                    Representation = new RepresentationMutableCore {Representation = actCl.AsReference}
                });
                mutable.AddDimension(new DimensionMutableCore
                {
                    ConceptRef = timeDimensionConcpet.AsReference,
                    TimeDimension = true
                });

                IList<string> dimList = new List<string> {freqConcept.Id, adjustmentConcept.Id, adjustmentConcept.Id};
                var attributeMutableCore = new AttributeMutableCore
                {
                    ConceptRef = decimalsConcept.AsReference,
                    Representation = new RepresentationMutableCore {Representation = deciCl.AsReference},
                    AttachmentLevel = AttributeAttachmentLevel.DimensionGroup,
                    AssignmentStatus = AttributeAssignmentStatus.Mandatory.ToString()
                };
                attributeMutableCore.DimensionReferences.AddAll(dimList);
                mutable.AddAttribute(attributeMutableCore);

                mutable.PrimaryMeasure = new PrimaryMeasureMutableCore {ConceptRef = obsConcept.AsReference};

                //var manager = new DataWriterManager( );
                DataType fromEnum = DataType.GetFromEnum(DataEnumType.Json);
                ISdmxObjects sdmxObjects = GetSdmxObjects("tests/v21/Structure/test-sdmxv2.1-ESTAT+STS+2.0.xml");
                IDataStructureObject dataStructureObject = sdmxObjects.DataStructures.First();
                var dataWriterManager = new DataWriterManager(new SdmxJsonDataWriterFactory());
                var superObjects = new SuperObjectsBuilder().Build(sdmxObjects);
                IDataWriterEngine dataWriter = new JsonDataWriterEngine(writer,
                    new InMemorySdmxSuperObjectRetrievalManager(superObjects),
                    new PreferedLanguageTranslator(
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
                        CultureInfo.GetCultureInfo("en")),
                    Encoding.UTF8);

                //IDataStructureObject dataStructureObject = mutable.ImmutableInstance;
                IList<IDatasetStructureReference> structures = new List<IDatasetStructureReference>
                {
                    new DatasetStructureReferenceCore(
                        null,
                        dataStructureObject.AsReference,
                        null,
                        null,
                        DatasetStructureReference.AllDimensions)
                };
                IList<IParty> receiver = new List<IParty>
                {
                    new PartyCore(new List<ITextTypeWrapper>(), "ZZ9", new List<IContact>(), null)
                };
                var sender =
                    new PartyCore(new List<ITextTypeWrapper> {new TextTypeWrapperImpl("en", "TEST SENDER", null)}, "ZZ1",
                        null, null);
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
                    new List<ITextTypeWrapper> {new TextTypeWrapperImpl("en", "test header name", null)},
                    new List<ITextTypeWrapper> {new TextTypeWrapperImpl("en", "source 1", null)},
                    receiver,
                    sender,
                    true);
                dataWriter.WriteHeader(header);

                dataWriter.StartDataset(null, dataStructureObject,
                    new DatasetHeaderCore(null, DatasetAction.GetFromEnum(DatasetActionEnumType.Information),
                        structures.First()));
                var sw = new Stopwatch();
                sw.Start();
                var series = from f in freqCl.Items from ad in adjCl.Items from ac in actCl.Items select new {f, ad, ac};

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
                                DateTime months = startTime.AddMonths(3*i);
                                return DateUtil.FormatDate(months, TimeFormatEnumType.QuarterOfYear);
                            };
                            dataWriter.WriteAttributeValue(decimalsConcept.Id, "1");
                            break;
                        case "A":
                            getPeriod = i =>
                            {
                                DateTime months = startTime.AddMonths(12*i);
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
                        dataWriter.WriteObservation(DimensionObject.TimeDimensionFixedId, period,
                            i.ToString(CultureInfo.InvariantCulture));
                    }
                }

                dataWriter.Close();
                sw.Stop();
                Trace.WriteLine(sw.Elapsed);
            }
        }

        #endregion

        #region Methods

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

        private static Random rnd = new Random();
        private static ICode GetRandomCodeListItem( ICodelistObject codeList ) {
            return codeList.Items[ rnd.Next( codeList.Items.Count )];
        }

        #endregion
    }
}