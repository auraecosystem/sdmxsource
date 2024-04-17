// -----------------------------------------------------------------------
// <copyright file="TestCrossDataReader.cs" company="EUROSTAT">
//   Date Created : 2014-08-01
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
    using System.Xml;

    using log4net;

    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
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
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.MetadataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util.Io;

    /// <summary>
    ///     The test cross data reader.
    /// </summary>
    public class TestCrossDataReader
    {
        #region Fields

        /// <summary>
        /// The _log
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(TestCrossDataReader));

        /// <summary>
        ///     The _factory
        /// </summary>
        private readonly IReadableDataLocationFactory _factory;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="TestCrossDataReader" /> class.
        /// </summary>
        public TestCrossDataReader()
        {
            this._factory = new ReadableDataLocationFactory();
        }

        #endregion

        #region Public Methods and Operators

        [TestCase(@"tests/Data/demo-wc.xml", @"tests/v20/demo_xs_dsd.xml")]
        public void TestDemoFile(string dataFile, string dsdFIle)
        {
            IStructureParsingManager manager = new StructureParsingManager();
            IDataStructureObject dsd;
            using (var dsdLocation = _factory.GetReadableDataLocation(new FileInfo(dsdFIle)))
            {
                var structureWorkspace = manager.ParseStructures(dsdLocation);
                dsd = structureWorkspace.GetStructureObjects(false).DataStructures.First();

            }

            var fileInfo = new FileInfo(dataFile);
            IDataReaderManager parseManager = new DataReaderManager();
            var crossDsd = (ICrossSectionalDataStructureObject)dsd;
            var mandatoryDataSetAttributes =
                crossDsd.GetCrossSectionalAttachDataSet(true, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.DataAttribute))
                    .Cast<IAttributeObject>()
                    .Where(o => o.Mandatory)
                    .ToDictionary(component => component.Id);
            using (var dataLocation = _factory.GetReadableDataLocation(fileInfo))
            {
                var dataReaderEngine = parseManager.GetDataReaderEngine(dataLocation, dsd, null);
                int datasetCount = 0;
                while (dataReaderEngine.MoveNextDataset())
                {
                    datasetCount++;
                    _log.DebugFormat("DataSet {0}", dataReaderEngine.DatasetAttributes);
                    Assert.NotNull(dataReaderEngine.DatasetAttributes);
                    Assert.That(dataReaderEngine.DatasetAttributes, Is.Not.Empty);
                    Assert.That(dataReaderEngine.CurrentDatasetHeader, Is.Not.Null);

                    int keyCount = 0;
                    while (dataReaderEngine.MoveNextKeyable())
                    {
                        keyCount++;
                        var key = dataReaderEngine.CurrentKey;
                        _log.DebugFormat("Key {0}", key.Series);
                        if (key.Series)
                        {
                            int obsCount = 0;
                            while (dataReaderEngine.MoveNextObservation())
                            {
                                obsCount++;
                                
                                var obs = dataReaderEngine.CurrentObservation;
                                _log.DebugFormat("obs {0}", obs);
                                Assert.NotNull(obs);
                            }

                            Assert.AreEqual(14, obsCount);
                        }
                    }

                    Assert.AreEqual(12, keyCount);
                }

                Assert.AreEqual(1, datasetCount);
            }
        }

        [TestCase(@"tests/Data/demo-wc.xml", @"tests/v20/demo_xs_dsd.xml")]
        public void EnsureThatDimensionsAreReadDemo(string dataFile, string dsdFIle)
        {
            IStructureParsingManager manager = new StructureParsingManager();
            IDataStructureObject dsd;
            using (var dsdLocation = _factory.GetReadableDataLocation(new FileInfo(dsdFIle)))
            {
                var structureWorkspace = manager.ParseStructures(dsdLocation);
                dsd = structureWorkspace.GetStructureObjects(false).DataStructures.First();

            }

            var fileInfo = new FileInfo(dataFile);
            IDataReaderManager parseManager = new DataReaderManager();
            var crossDsd = (ICrossSectionalDataStructureObject)dsd;
            var mandatoryDataSetAttributes =
                crossDsd.GetCrossSectionalAttachDataSet(true, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.DataAttribute))
                    .Cast<IAttributeObject>()
                    .Where(o => o.Mandatory)
                    .ToDictionary(component => component.Id);
            using (var dataLocation = _factory.GetReadableDataLocation(fileInfo))
            {
                var dataReaderEngine = parseManager.GetDataReaderEngine(dataLocation, dsd, null);
                int datasetCount = 0;
                while (dataReaderEngine.MoveNextDataset())
                {
                    datasetCount++;
                    _log.DebugFormat("DataSet {0}", dataReaderEngine.DatasetAttributes);
                    Assert.NotNull(dataReaderEngine.DatasetAttributes);
                    Assert.That(dataReaderEngine.DatasetAttributes, Is.Not.Empty);
                    Assert.That(dataReaderEngine.CurrentDatasetHeader, Is.Not.Null);

                    int keyCount = 0;
                    while (dataReaderEngine.MoveNextKeyable())
                    {
                        keyCount++;
                        var key = dataReaderEngine.CurrentKey;
                        _log.DebugFormat("Key {0}", key.Series);
                        Assert.That(key.Key, Is.Not.Empty);
                        Assert.That(key.Key.All(k => !string.IsNullOrWhiteSpace(k.Code) && !string.IsNullOrWhiteSpace(k.Concept)));
                        foreach (var dimension in dataReaderEngine.DataStructure.GetDimensions(SdmxStructureEnumType.Dimension))
                        {
                            Assert.That(key.GetKeyValue(dimension.Id), Is.Not.Null.And.Not.Empty);
                        }
                        if (key.Series)
                        {
                            int obsCount = 0;
                            while (dataReaderEngine.MoveNextObservation())
                            {
                                obsCount++;
                                
                                var obs = dataReaderEngine.CurrentObservation;
                                _log.DebugFormat("obs {0}", obs);
                                Assert.NotNull(obs);
                            }

                            Assert.AreEqual(14, obsCount);
                        }
                    }

                    Assert.AreEqual(12, keyCount);
                }

                Assert.AreEqual(1, datasetCount);
            }
        }

        [TestCase(@"tests/Data/ESTAT+DUMMY_CENSUS_DATAFLOW1+2.0_2018_01_10_16_27_00.dataset.xml", @"tests/v20/ESTAT+DUMMY_CENSUS_DATAFLOW1+2.0_2018_01_10_16_37_35.ESTAT+CENSUSHUB+1.1_partial_structure.xml")]
        public void EnsurThatAllDimensionsAreReadNoTimeDimension(string dataFile, string dsdFIle)
        {
            IStructureParsingManager manager = new StructureParsingManager();
            IDataStructureObject dsd;
            using (var dsdLocation = _factory.GetReadableDataLocation(new FileInfo(dsdFIle)))
            {
                var structureWorkspace = manager.ParseStructures(dsdLocation);
                dsd = structureWorkspace.GetStructureObjects(false).DataStructures.First();
            }

            var fileInfo = new FileInfo(dataFile);
            IDataReaderManager parseManager = new DataReaderManager();
            var crossDsd = (ICrossSectionalDataStructureObject)dsd;
            var mandatoryDataSetAttributes =
                crossDsd.GetCrossSectionalAttachDataSet(true, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.DataAttribute))
                    .Cast<IAttributeObject>()
                    .Where(o => o.Mandatory)
                    .ToDictionary(component => component.Id);
            using (var dataLocation = _factory.GetReadableDataLocation(fileInfo))
            {
                var dataReaderEngine = parseManager.GetDataReaderEngine(dataLocation, dsd, null);
                int datasetCount = 0;
                int obsCount = 0;
                while (dataReaderEngine.MoveNextDataset())
                {
                    datasetCount++;
                    _log.DebugFormat("DataSet {0}", dataReaderEngine.DatasetAttributes);
                    Assert.NotNull(dataReaderEngine.DatasetAttributes);
                    Assert.That(dataReaderEngine.DatasetAttributes, Is.Empty);
                    Assert.That(dataReaderEngine.CurrentDatasetHeader, Is.Not.Null);
                    var dimeAtObs = dataReaderEngine.CurrentDatasetHeader.DataStructureReference.DimensionAtObservation;

                    int keyCount = 0;
                    while (dataReaderEngine.MoveNextKeyable())
                    {
                        keyCount++;
                        var key = dataReaderEngine.CurrentKey;
                        _log.DebugFormat("Key {0}", key.Series);
                        Assert.That(key.Key, Is.Not.Empty);
                        Assert.That(key.Key.All(k => !string.IsNullOrWhiteSpace(k.Code) && !string.IsNullOrWhiteSpace(k.Concept)));
                        foreach (var dimension in dataReaderEngine.DataStructure.GetDimensions(SdmxStructureEnumType.Dimension))
                        {
                            if (!dimension.Id.Equals(dimeAtObs))
                            {
                                Assert.That(key.GetKeyValue(dimension.Id), Is.Not.Null.And.Not.Empty);
                            }
                        }

                        if (key.Series)
                        {
                            while (dataReaderEngine.MoveNextObservation())
                            {
                                obsCount++;
                                
                                var obs = dataReaderEngine.CurrentObservation;
                                Assert.NotNull(obs);
                                Assert.That(obs.ObservationValue, Is.Not.Null.And.Not.Empty);
                                ValidateCrossSectionalValue(obs, dimeAtObs);
                                _log.DebugFormat("obs {0}", obs);
                            }
                        }
                    }

                    Assert.AreEqual(9, keyCount);
                }
                Assert.AreEqual(9, obsCount);

                Assert.AreEqual(1, datasetCount);
            }
        }

        private static void ValidateCrossSectionalValue(IObservation obs, string dimeAtObs)
        {
            var obsConcept = obs.CrossSectionalValue;
            Assert.That(obsConcept, Is.Not.Null);
            Assert.That(obsConcept.Concept, Is.EqualTo(dimeAtObs));
            Assert.That(obsConcept.Code, Is.Not.Null.And.Not.Empty);
        }

        /// <summary>
        ///     Tests the cross writer with no XS measure and without time.
        /// </summary>
        [Test]
        public void TestCrossWriterNoXSMeasureWithOutTime()
        {
            ICrossSectionalDataStructureObject crossSectionalDataStructureObject = BuildCrossDsdNoTime();
            var fileInfo = new FileInfo("cross-TestCrossWriterNoXSMeasureWithOutTime.xml");
            WriteCrossDataNoTime(fileInfo.ToString(), crossSectionalDataStructureObject);
            IReportedDateEngine reportedDateEngine = new ReportedDateEngine();
            var sdmxDataReaderFactory = new SdmxDataReaderFactory(new DataInformationManager(new FixedConceptEngine(), reportedDateEngine), null);
            using (var sourceData = this._factory.GetReadableDataLocation(fileInfo))
            using (var dataReaderEngine = sdmxDataReaderFactory.GetDataReaderEngine(sourceData, crossSectionalDataStructureObject, null))
            {
                Assert.NotNull(dataReaderEngine);
                Assert.NotNull(dataReaderEngine.Header);
                Assert.IsTrue(dataReaderEngine.MoveNextDataset());
                Assert.That(dataReaderEngine.CurrentDatasetHeader, Is.Not.Null);
                var dimAtObs = dataReaderEngine.CurrentDatasetHeader.DataStructureReference.DimensionAtObservation;
                Assert.That(dimAtObs, Is.EqualTo("STS_ACTIVITY"));

                Assert.IsTrue(dataReaderEngine.MoveNextKeyable());
                Assert.AreEqual("Q", dataReaderEngine.CurrentKey.GetKeyValue("FREQ"));
                Assert.AreEqual("N", dataReaderEngine.CurrentKey.GetKeyValue("ADJUSTMENT"));
                Assert.IsTrue(dataReaderEngine.MoveNextObservation());
                IObservation currentObservation = dataReaderEngine.CurrentObservation;
                Assert.IsNotNull(currentObservation);
                ValidateCrossSectionalValue(currentObservation, dimAtObs);
                Assert.That(currentObservation.CrossSectionalValue.Code, Is.EqualTo("A"));
                Assert.False(String.IsNullOrWhiteSpace(currentObservation.ObservationValue));
            }
        }

        /// <summary>
        ///     Tests the cross writer with no XS measure with out time flat.
        /// </summary>
        [Test]
        public void TestCrossWriterNoXSMeasureWithOutTimeFlat()
        {
            ICrossSectionalDataStructureObject crossSectionalDataStructureObject = BuildCrossDsdNoTimeFlat();
            var fileInfo = new FileInfo("cross-test.TestCrossWriterNoXSMeasureWithOutTimeFlat.xml");
            WriteCrossDataNoTimeFlat(fileInfo.ToString(), crossSectionalDataStructureObject);
            IReportedDateEngine reportedDateEngine = new ReportedDateEngine();
            var sdmxDataReaderFactory = new SdmxDataReaderFactory(new DataInformationManager(new FixedConceptEngine(), reportedDateEngine), null);
            using (var sourceData = this._factory.GetReadableDataLocation(fileInfo))
            using (var dataReaderEngine = sdmxDataReaderFactory.GetDataReaderEngine(sourceData, crossSectionalDataStructureObject, null))
            {
                Assert.NotNull(dataReaderEngine);
                Assert.NotNull(dataReaderEngine.Header);
                Assert.IsTrue(dataReaderEngine.MoveNextDataset());
                Assert.That(dataReaderEngine.CurrentDatasetHeader, Is.Not.Null);
                var dimAtObs = dataReaderEngine.CurrentDatasetHeader.DataStructureReference.DimensionAtObservation;

                // Note FREQ is this particular test is just the first dim at obs
                Assert.That(dimAtObs, Is.EqualTo("FREQ")); 
                Assert.IsTrue(dataReaderEngine.MoveNextKeyable());
                // Assert.AreEqual("Q", dataReaderEngine.CurrentKey.GetKeyValue("FREQ"));
                Assert.AreEqual("N", dataReaderEngine.CurrentKey.GetKeyValue("ADJUSTMENT"));
                Assert.AreEqual("A", dataReaderEngine.CurrentKey.GetKeyValue("STS_ACTIVITY"));
                Assert.IsTrue(dataReaderEngine.MoveNextObservation());
                IObservation currentObservation = dataReaderEngine.CurrentObservation;
                Assert.IsNotNull(currentObservation);
                ValidateCrossSectionalValue(currentObservation, dimAtObs);
                Assert.That(currentObservation.CrossSectionalValue.Code, Is.EqualTo("Q"));
                 Assert.False(String.IsNullOrWhiteSpace(currentObservation.ObservationValue));
            }
        }

        /// <summary>
        ///     Tests the cross writer no XS measure with time.
        /// </summary>
        [Test]
        public void TestCrossWriterNoXSMeasureWithTime()
        {
            ICrossSectionalDataStructureObject crossSectionalDataStructureObject = BuildCrossDsd();
            var fileInfo = new FileInfo("cross-TestCrossWriterNoXSMeasureWithTime.xml");
            WriteCrossData(fileInfo.ToString(), crossSectionalDataStructureObject, null, null, SdmxSchema.GetFromEnum(SdmxSchemaEnumType.VersionTwo));
            IReportedDateEngine reportedDateEngine = new ReportedDateEngine();
            var sdmxDataReaderFactory = new SdmxDataReaderFactory(new DataInformationManager(new FixedConceptEngine(), reportedDateEngine), null);
            using (var sourceData = this._factory.GetReadableDataLocation(fileInfo))
            using (var dataReaderEngine = sdmxDataReaderFactory.GetDataReaderEngine(sourceData, crossSectionalDataStructureObject, null))
            {
                Assert.NotNull(dataReaderEngine);
                Assert.NotNull(dataReaderEngine.Header);
                Assert.IsTrue(dataReaderEngine.MoveNextDataset());
                Assert.That(dataReaderEngine.CurrentDatasetHeader, Is.Not.Null);
                var dimAtObs = dataReaderEngine.CurrentDatasetHeader.DataStructureReference.DimensionAtObservation;
                Assert.That(dimAtObs, Is.EqualTo("STS_ACTIVITY")); 
                Assert.IsTrue(dataReaderEngine.MoveNextKeyable());
                Assert.AreEqual("Q", dataReaderEngine.CurrentKey.GetKeyValue("FREQ"));
                Assert.AreEqual("N", dataReaderEngine.CurrentKey.GetKeyValue("ADJUSTMENT"));
                Assert.IsTrue(dataReaderEngine.MoveNextObservation());
                IObservation currentObservation = dataReaderEngine.CurrentObservation;
                ValidateCrossSectionalValue(currentObservation, dimAtObs);
                Assert.That(currentObservation.CrossSectionalValue.Code, Is.EqualTo("A"));
                Assert.AreEqual("2005-Q1", currentObservation.ObsTime);
            }
        }

        [Test]
        public void TestDataflowInformationV20()
        {
            ICrossSectionalDataStructureObject crossSectionalDataStructureObject = BuildCrossDsd();
            var fileInfo = new FileInfo("cross-TestCrossWriterNoXSMeasureWithTime.xml");
            var sdmxObjects = GetSdmxObjects("tests/v21/Dataflow.xml");
            WriteCrossData(fileInfo.ToString(), crossSectionalDataStructureObject,sdmxObjects.Dataflows.First(), null, SdmxSchema.GetFromEnum(SdmxSchemaEnumType.VersionTwo));
            IReportedDateEngine reportedDateEngine = new ReportedDateEngine();
            var sdmxDataReaderFactory = new SdmxDataReaderFactory(new DataInformationManager(new FixedConceptEngine(), reportedDateEngine), null);
            using (var sourceData = this._factory.GetReadableDataLocation(fileInfo))
            using (var dataReaderEngine = sdmxDataReaderFactory.GetDataReaderEngine(sourceData, crossSectionalDataStructureObject, null))
            {
                Assert.NotNull(dataReaderEngine);
                Assert.NotNull(dataReaderEngine.Header);
                Assert.IsTrue(dataReaderEngine.MoveNextDataset());
                Assert.AreEqual(dataReaderEngine.CurrentDatasetHeader.DataStructureReference.StructureReference.MaintainableId, sdmxObjects.Dataflows.First().Id);
                Assert.AreEqual(dataReaderEngine.CurrentDatasetHeader.DataStructureReference.StructureReference.AgencyId, sdmxObjects.Dataflows.First().AgencyId);
            }
        }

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
        ///     Tests the cross writer no XS measure with time.
        /// </summary>
        [Test]
        public void TestCrossWriterNoXSMeasureWithCustomPMConcept()
        {
            ICrossSectionalDataStructureObject crossSectionalDataStructureObject = BuildCrossDsdPMConceptName();
            var fileInfo = new FileInfo("cross-TestCrossWriterNoXSMeasureWithCustomPMConcept.xml");
            WriteCrossData(fileInfo.ToString(), crossSectionalDataStructureObject, null, null, SdmxSchema.GetFromEnum(SdmxSchemaEnumType.VersionTwo));
            IReportedDateEngine reportedDateEngine = new ReportedDateEngine();
            var sdmxDataReaderFactory = new SdmxDataReaderFactory(new DataInformationManager(new FixedConceptEngine(), reportedDateEngine), null);
            using (var sourceData = this._factory.GetReadableDataLocation(fileInfo))
            using (var dataReaderEngine = sdmxDataReaderFactory.GetDataReaderEngine(sourceData, crossSectionalDataStructureObject, null))
            {
                Assert.NotNull(dataReaderEngine);
                Assert.NotNull(dataReaderEngine.Header);
                Assert.IsTrue(dataReaderEngine.MoveNextDataset());
                Assert.That(dataReaderEngine.CurrentDatasetHeader, Is.Not.Null);
                var dimAtObs = dataReaderEngine.CurrentDatasetHeader.DataStructureReference.DimensionAtObservation;
                Assert.That(dimAtObs, Is.EqualTo("STS_ACTIVITY")); 
                Assert.IsTrue(dataReaderEngine.MoveNextKeyable());
                Assert.AreEqual("Q", dataReaderEngine.CurrentKey.GetKeyValue("FREQ"));
                Assert.AreEqual("N", dataReaderEngine.CurrentKey.GetKeyValue("ADJUSTMENT"));
                Assert.IsTrue(dataReaderEngine.MoveNextObservation());
                IObservation currentObservation = dataReaderEngine.CurrentObservation;
                ValidateCrossSectionalValue(currentObservation, dimAtObs);
                Assert.That(currentObservation.CrossSectionalValue.Code, Is.EqualTo("A"));
                Assert.AreEqual("2005-Q1", currentObservation.ObsTime);
            }
        }

        /// <summary>
        ///     Tests the cross writer XS measure with out time measure.
        /// </summary>
        [Test]
        public void TestCrossWriterXSMeasureWithOutTimeMeasure()
        {
            ICrossSectionalDataStructureObject crossSectionalDataStructureObject = BuildCrossDsdNoTimeMeasure();
            var fileInfo = new FileInfo("cross-test.TestCrossWriterXSMeasureWithOutTimeMeasure.xml");
            WriteCrossDataNoTimeMeasure(fileInfo.ToString(), crossSectionalDataStructureObject);
            IReportedDateEngine reportedDateEngine = new ReportedDateEngine();
            var sdmxDataReaderFactory = new SdmxDataReaderFactory(new DataInformationManager(new FixedConceptEngine(), reportedDateEngine), null);
            using (var sourceData = this._factory.GetReadableDataLocation(fileInfo))
            using (var dataReaderEngine = sdmxDataReaderFactory.GetDataReaderEngine(sourceData, crossSectionalDataStructureObject, null))
            {
                Assert.NotNull(dataReaderEngine);
                Assert.NotNull(dataReaderEngine.Header);
                Assert.IsTrue(dataReaderEngine.MoveNextDataset());
                Assert.That(dataReaderEngine.CurrentDatasetHeader, Is.Not.Null);
                var dimAtObs = dataReaderEngine.CurrentDatasetHeader.DataStructureReference.DimensionAtObservation;
                Assert.That(dimAtObs, Is.EqualTo("STS_ACTIVITY")); 
                Assert.IsTrue(dataReaderEngine.MoveNextKeyable());
                Assert.AreEqual("Q", dataReaderEngine.CurrentKey.GetKeyValue("FREQ"));
                Assert.AreEqual("N", dataReaderEngine.CurrentKey.GetKeyValue("ADJUSTMENT"));
                Assert.IsTrue(dataReaderEngine.MoveNextObservation());
                IObservation currentObservation = dataReaderEngine.CurrentObservation;
                Assert.IsNotNull(currentObservation);
                ValidateCrossSectionalValue(currentObservation, dimAtObs);
                Assert.That(currentObservation.CrossSectionalValue.Code, Is.EqualTo("A"));
                Assert.False(String.IsNullOrWhiteSpace(currentObservation.ObservationValue));
            }
        }

        /// <summary>
        ///     Tests the like NSIWC.
        /// </summary>
        [Test]
        public void TestLikeNsiWcXsNoXsMeasure()
        {
            ICrossSectionalDataStructureObject dsd = BuildCrossDsdNoTime();
            var fileInfo = new FileInfo("cross-TestLikeNsiWcXsNoXsMeasure.xml");
            WriteCrossDataNoTime(fileInfo.ToString(), dsd);
            IDataReaderManager manager = new DataReaderManager();
            IList<IDictionary<string, string>> dataSetStoreList = new List<IDictionary<string, string>>();
            using (var sourceData = this._factory.GetReadableDataLocation(fileInfo))
            using (var compact = manager.GetDataReaderEngine(sourceData, dsd, null))
            {
                var obsCount = 0;
                while (compact.MoveNextKeyable())
                {
                    if (compact.CurrentKey.Series)
                    {
                        IList<IKeyValue> keyValues = compact.CurrentKey.Key;

                        int index = 1;
                        while (compact.MoveNextObservation())
                        {
                            obsCount++;
                            var dataSetStore = new Dictionary<string, string>(StringComparer.Ordinal);
                            foreach (var key in keyValues)
                            {
                                dataSetStore.Add(key.Concept, key.Code);
                            }

                            IObservation currentObservation = compact.CurrentObservation;
                            Assert.False(String.IsNullOrWhiteSpace(currentObservation.ObservationValue));
                            Assert.True(String.IsNullOrWhiteSpace(currentObservation.ObsTime));
                            if (currentObservation.CrossSection)
                            {
                                Assert.IsNotNull(currentObservation.CrossSectionalValue);
                                dataSetStore.Add(currentObservation.CrossSectionalValue.Concept, currentObservation.CrossSectionalValue.Code);
                            }

                            dataSetStore.Add(PrimaryMeasure.FixedId, currentObservation.ObservationValue);
                            var i = int.Parse(currentObservation.ObservationValue, NumberStyles.Any, CultureInfo.InvariantCulture);
                            Assert.AreEqual(index, i);

                            index++;
                            dataSetStoreList.Add(dataSetStore);
                        }
                    }
                }

                Assert.That(obsCount, Is.GreaterThan(0));
            }
        }

        /// <summary>
        ///     Tests the like NSIWC.
        /// </summary>
        [Test]
        public void TestLikeNsiWcXsNoXsMeasureFlat()
        {
            ICrossSectionalDataStructureObject crossSectionalDataStructureObject = BuildCrossDsdNoTimeFlat();
            var fileInfo = new FileInfo("cross-test.TestCrossWriterNoXSMeasureWithOutTimeFlat.xml");
            WriteCrossDataNoTimeFlat(fileInfo.ToString(), crossSectionalDataStructureObject);
            IDataReaderManager manager = new DataReaderManager();
            IList<IDictionary<string, string>> dataSetStoreList = new List<IDictionary<string, string>>();
            using (var sourceData = this._factory.GetReadableDataLocation(fileInfo))
            using (var compact = manager.GetDataReaderEngine(sourceData, crossSectionalDataStructureObject, null))
            {
                var obsCount = 0;
                while (compact.MoveNextKeyable())
                {
                    if (compact.CurrentKey.Series)
                    {
                        IList<IKeyValue> keyValues = compact.CurrentKey.Key;

                        int index = 1;
                        while (compact.MoveNextObservation())
                        {
                            obsCount++;
                            var dataSetStore = new Dictionary<string, string>(StringComparer.Ordinal);
                            foreach (var key in keyValues)
                            {
                                dataSetStore.Add(key.Concept, key.Code);
                            }

                            IObservation currentObservation = compact.CurrentObservation;
                            Assert.False(String.IsNullOrWhiteSpace(currentObservation.ObservationValue));
                            Assert.True(String.IsNullOrWhiteSpace(currentObservation.ObsTime));
                            if (currentObservation.CrossSection)
                            {
                                Assert.IsNotNull(currentObservation.CrossSectionalValue);
                                dataSetStore.Add(currentObservation.CrossSectionalValue.Concept, currentObservation.CrossSectionalValue.Code);
                            }

                            dataSetStore.Add(PrimaryMeasure.FixedId, currentObservation.ObservationValue);
                            int i = int.Parse(currentObservation.ObservationValue, NumberStyles.Any, CultureInfo.InvariantCulture);
                            Assert.AreEqual(index, i);

                            index++;
                            dataSetStoreList.Add(dataSetStore);
                        }
                    }
                }


                Assert.That(obsCount, Is.GreaterThan(0));
            }
        }

        /// <summary>
        ///     Tests the like NSIWC.
        /// </summary>
        [Test]
        public void TestLikeNsiWcXsXsMeasure()
        {
            ICrossSectionalDataStructureObject crossSectionalDataStructureObject = BuildCrossDsdNoTimeMeasure();
            var fileInfo = new FileInfo("cross-test.TestCrossWriterXSMeasureWithOutTimeMeasure.xml");
            WriteCrossDataNoTimeMeasure(fileInfo.ToString(), crossSectionalDataStructureObject);
            IDataReaderManager manager = new DataReaderManager();
            IList<IDictionary<string, string>> dataSetStoreList = new List<IDictionary<string, string>>();
            using (var sourceData = this._factory.GetReadableDataLocation(fileInfo))
            using (var compact = manager.GetDataReaderEngine(sourceData, crossSectionalDataStructureObject, null))
            {
                while (compact.MoveNextKeyable())
                {
                    if (compact.CurrentKey.Series)
                    {
                        IList<IKeyValue> keyValues = compact.CurrentKey.Key;

                        int index = 1;
                        while (compact.MoveNextObservation())
                        {
                            var dataSetStore = new Dictionary<string, string>(StringComparer.Ordinal);
                            foreach (var key in keyValues)
                            {
                                dataSetStore.Add(key.Concept, key.Code);
                            }

                            IObservation currentObservation = compact.CurrentObservation;
                            Assert.False(String.IsNullOrWhiteSpace(currentObservation.ObservationValue));
                            Assert.True(String.IsNullOrWhiteSpace(currentObservation.ObsTime));
                            if (currentObservation.CrossSection)
                            {
                                Assert.IsNotNull(currentObservation.CrossSectionalValue);
                            }

                            dataSetStore.Add(PrimaryMeasure.FixedId, currentObservation.ObservationValue);
                            int i = int.Parse(currentObservation.ObservationValue, NumberStyles.Any, CultureInfo.InvariantCulture);
                            Assert.AreEqual(index, i);

                            index++;
                            dataSetStoreList.Add(dataSetStore);
                        }
                    }
                }
            }
        }

        #endregion

        #region Methods

        /// <summary>
        ///     Builds the cross DSD.
        /// </summary>
        /// <returns>The XS DSD</returns>
        private static ICrossSectionalDataStructureObject BuildCrossDsd()
        {
            ICrossSectionalDataStructureMutableObject dsdMutableObject = new CrossSectionalDataStructureMutableCore { AgencyId = "TEST", Id = "TEST_DSD", Version = "1.0" };

            dsdMutableObject.AddName("en", "Test data");

            // FREQ="Q" ADJUSTMENT="N" STS_ACTIVITY="A" 
            dsdMutableObject.AddDimension(
                new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "FREQ"), 
                new StructureReferenceImpl("SDMX", "CL_FREQ", "1.0", SdmxStructureEnumType.CodeList));
            dsdMutableObject.AddDimension(
                new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "ADJUSTMENT"), 
                new StructureReferenceImpl("SDMX", "CL_ADJUSTMENT", "1.0", SdmxStructureEnumType.CodeList));
            dsdMutableObject.AddDimension(
                new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "STS_ACTIVITY"), 
                new StructureReferenceImpl("STS", "CL_STS_ACTIVITY", "1.0", SdmxStructureEnumType.CodeList));
            dsdMutableObject.AddDimension(new DimensionMutableCore { ConceptRef = new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "TIME"), TimeDimension = true });

            dsdMutableObject.AddPrimaryMeasure(new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "OBS_VALUE"));

            dsdMutableObject.AddCrossSectionalAttachGroup("FREQ");
            dsdMutableObject.AddCrossSectionalAttachGroup("TIME_PERIOD");
            dsdMutableObject.AddCrossSectionalAttachSection("ADJUSTMENT");
            dsdMutableObject.AddCrossSectionalAttachObservation("STS_ACTIVITY");
            var attributeMutableObject = dsdMutableObject.AddAttribute(
                new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "DECIMALS"), 
                new StructureReferenceImpl("STS", "CL_DECIMALS", "1.0", SdmxStructureEnumType.CodeList));
            dsdMutableObject.AddCrossSectionalAttachObservation("DECIMALS");
            attributeMutableObject.AttachmentLevel = AttributeAttachmentLevel.Observation;
            attributeMutableObject.AssignmentStatus = "Mandatory";
            return dsdMutableObject.ImmutableInstance;
        }

        /// <summary>
        ///     Builds the cross DSD.
        /// </summary>
        /// <returns>The XS DSD</returns>
        private static ICrossSectionalDataStructureObject BuildCrossDsdPMConceptName()
        {
            ICrossSectionalDataStructureMutableObject dsdMutableObject = new CrossSectionalDataStructureMutableCore { AgencyId = "TEST", Id = "TEST_DSD", Version = "1.0" };

            dsdMutableObject.AddName("en", "Test data");

            // FREQ="Q" ADJUSTMENT="N" STS_ACTIVITY="A" 
            dsdMutableObject.AddDimension(
                new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "FREQ"),
                new StructureReferenceImpl("SDMX", "CL_FREQ", "1.0", SdmxStructureEnumType.CodeList));
            dsdMutableObject.AddDimension(
                new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "ADJUSTMENT"),
                new StructureReferenceImpl("SDMX", "CL_ADJUSTMENT", "1.0", SdmxStructureEnumType.CodeList));
            dsdMutableObject.AddDimension(
                new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "STS_ACTIVITY"),
                new StructureReferenceImpl("STS", "CL_STS_ACTIVITY", "1.0", SdmxStructureEnumType.CodeList));
            dsdMutableObject.AddDimension(new DimensionMutableCore { ConceptRef = new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "TIME"), TimeDimension = true });

            dsdMutableObject.AddPrimaryMeasure(new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "ENT_NAME"));

            dsdMutableObject.AddCrossSectionalAttachGroup("FREQ");
            dsdMutableObject.AddCrossSectionalAttachGroup("TIME_PERIOD");
            dsdMutableObject.AddCrossSectionalAttachSection("ADJUSTMENT");
            dsdMutableObject.AddCrossSectionalAttachObservation("STS_ACTIVITY");
            var attributeMutableObject = dsdMutableObject.AddAttribute(
                new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "DECIMALS"),
                new StructureReferenceImpl("STS", "CL_DECIMALS", "1.0", SdmxStructureEnumType.CodeList));
            dsdMutableObject.AddCrossSectionalAttachObservation("DECIMALS");
            attributeMutableObject.AttachmentLevel = AttributeAttachmentLevel.Observation;
            attributeMutableObject.AssignmentStatus = "Mandatory";
            return dsdMutableObject.ImmutableInstance;
        }

        /// <summary>
        ///     Builds the cross DSD.
        /// </summary>
        /// <returns>The XS DSD</returns>
        private static ICrossSectionalDataStructureObject BuildCrossDsdNoTime()
        {
            ICrossSectionalDataStructureMutableObject dsdMutableObject = new CrossSectionalDataStructureMutableCore { AgencyId = "TEST", Id = "TEST_DSD", Version = "1.0" };

            dsdMutableObject.AddName("en", "Test data");

            // FREQ="Q" ADJUSTMENT="N" STS_ACTIVITY="A" 
            dsdMutableObject.AddDimension(
                new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "FREQ"), 
                new StructureReferenceImpl("SDMX", "CL_FREQ", "1.0", SdmxStructureEnumType.CodeList));
            dsdMutableObject.AddDimension(
                new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "ADJUSTMENT"), 
                new StructureReferenceImpl("SDMX", "CL_ADJUSTMENT", "1.0", SdmxStructureEnumType.CodeList));
            dsdMutableObject.AddDimension(
                new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "STS_ACTIVITY"), 
                new StructureReferenceImpl("STS", "CL_STS_ACTIVITY", "1.0", SdmxStructureEnumType.CodeList));

            dsdMutableObject.AddPrimaryMeasure(new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "OBS_VALUE"));

            dsdMutableObject.AddCrossSectionalAttachGroup("FREQ");
            dsdMutableObject.AddCrossSectionalAttachSection("ADJUSTMENT");
            dsdMutableObject.AddCrossSectionalAttachObservation("STS_ACTIVITY");
            var attributeMutableObject = dsdMutableObject.AddAttribute(
                new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "DECIMALS"), 
                new StructureReferenceImpl("STS", "CL_DECIMALS", "1.0", SdmxStructureEnumType.CodeList));
            dsdMutableObject.AddCrossSectionalAttachObservation("DECIMALS");
            attributeMutableObject.AttachmentLevel = AttributeAttachmentLevel.Observation;
            attributeMutableObject.AssignmentStatus = "Mandatory";
            return dsdMutableObject.ImmutableInstance;
        }

        /// <summary>
        ///     Builds the cross DSD.
        /// </summary>
        /// <returns>The XS DSD</returns>
        private static ICrossSectionalDataStructureObject BuildCrossDsdNoTimeFlat()
        {
            ICrossSectionalDataStructureMutableObject dsdMutableObject = new CrossSectionalDataStructureMutableCore { AgencyId = "TEST", Id = "TEST_DSD", Version = "1.0" };

            dsdMutableObject.AddName("en", "Test data");

            // FREQ="Q" ADJUSTMENT="N" STS_ACTIVITY="A" 
            dsdMutableObject.AddDimension(
                new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "FREQ"), 
                new StructureReferenceImpl("SDMX", "CL_FREQ", "1.0", SdmxStructureEnumType.CodeList));
            dsdMutableObject.AddDimension(
                new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "ADJUSTMENT"), 
                new StructureReferenceImpl("SDMX", "CL_ADJUSTMENT", "1.0", SdmxStructureEnumType.CodeList));
            dsdMutableObject.AddDimension(
                new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "STS_ACTIVITY"), 
                new StructureReferenceImpl("STS", "CL_STS_ACTIVITY", "1.0", SdmxStructureEnumType.CodeList));

            dsdMutableObject.AddPrimaryMeasure(new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "OBS_VALUE"));

            dsdMutableObject.AddCrossSectionalAttachObservation("FREQ");
            dsdMutableObject.AddCrossSectionalAttachObservation("ADJUSTMENT");
            dsdMutableObject.AddCrossSectionalAttachObservation("STS_ACTIVITY");
            var attributeMutableObject = dsdMutableObject.AddAttribute(
                new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "DECIMALS"), 
                new StructureReferenceImpl("STS", "CL_DECIMALS", "1.0", SdmxStructureEnumType.CodeList));
            dsdMutableObject.AddCrossSectionalAttachObservation("DECIMALS");
            attributeMutableObject.AttachmentLevel = AttributeAttachmentLevel.Observation;
            attributeMutableObject.AssignmentStatus = "Mandatory";
            return dsdMutableObject.ImmutableInstance;
        }

        /// <summary>
        ///     Builds the cross DSD.
        /// </summary>
        /// <returns>The XS DSD</returns>
        private static ICrossSectionalDataStructureObject BuildCrossDsdNoTimeMeasure()
        {
            ICrossSectionalDataStructureMutableObject dsdMutableObject = new CrossSectionalDataStructureMutableCore { AgencyId = "TEST", Id = "TEST_DSD", Version = "1.0" };

            dsdMutableObject.AddName("en", "Test data");

            // FREQ="Q" ADJUSTMENT="N" STS_ACTIVITY="A" 
            dsdMutableObject.AddDimension(
                new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "FREQ"), 
                new StructureReferenceImpl("SDMX", "CL_FREQ", "1.0", SdmxStructureEnumType.CodeList));
            dsdMutableObject.AddDimension(
                new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "ADJUSTMENT"), 
                new StructureReferenceImpl("SDMX", "CL_ADJUSTMENT", "1.0", SdmxStructureEnumType.CodeList));
            dsdMutableObject.AddDimension(
                new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "STS_ACTIVITY"), 
                new StructureReferenceImpl("STS", "CL_STS_ACTIVITY", "1.0", SdmxStructureEnumType.CodeList)).MeasureDimension = true;

            dsdMutableObject.AddPrimaryMeasure(new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "OBS_VALUE"));
            dsdMutableObject.AddCrossSectionalMeasures(
                new CrossSectionalMeasureMutableCore
                    {
                        Code = "A", 
                        ConceptRef = new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "A"), 
                        MeasureDimension = "STS_ACTIVITY"
                    });
            dsdMutableObject.AddCrossSectionalMeasures(
                new CrossSectionalMeasureMutableCore
                    {
                        Code = "B", 
                        ConceptRef = new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "B"), 
                        MeasureDimension = "STS_ACTIVITY"
                    });
            dsdMutableObject.AddCrossSectionalAttachGroup("FREQ");
            dsdMutableObject.AddCrossSectionalAttachSection("ADJUSTMENT");
            var attributeMutableObject = dsdMutableObject.AddAttribute(
                new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "DECIMALS"), 
                new StructureReferenceImpl("STS", "CL_DECIMALS", "1.0", SdmxStructureEnumType.CodeList));
            dsdMutableObject.AddCrossSectionalAttachObservation("DECIMALS");
            attributeMutableObject.AttachmentLevel = AttributeAttachmentLevel.Observation;
            attributeMutableObject.AssignmentStatus = "Mandatory";
            return dsdMutableObject.ImmutableInstance;
        }

        /// <summary>
        /// Writes the cross data.
        /// </summary>
        /// <param name="outputFileName">
        /// Name of the output file.
        /// </param>
        /// <param name="crossSectionalDataStructureObject">
        /// The cross sectional data structure object.
        /// </param>
        /// <param name="dataflowObject"></param>
        /// <param name="datasetHeader"></param>
        /// <param name="sdmxSchema"></param>
        private static void WriteCrossData(string outputFileName, ICrossSectionalDataStructureObject crossSectionalDataStructureObject, IDataflowObject dataflowObject, IDatasetHeader datasetHeader, SdmxSchema sdmxSchema)
        {
            using (XmlWriter writer = XmlWriter.Create(outputFileName, new XmlWriterSettings { Indent = true }))
            using (ICrossSectionalWriterEngine crossSectionalWriter = new CrossSectionalWriterEngine(writer, sdmxSchema))
            {
                crossSectionalWriter.WriteHeader(new HeaderImpl("TEST_ID", "TEST_SENDER"));
                crossSectionalWriter.StartDataset(dataflowObject, crossSectionalDataStructureObject, datasetHeader);
                crossSectionalWriter.StartXSGroup();
                crossSectionalWriter.WriteXSGroupKeyValue("FREQ", "Q");
                crossSectionalWriter.WriteXSGroupKeyValue("TIME_PERIOD", "2005-Q1");
                crossSectionalWriter.StartSection();
                crossSectionalWriter.WriteSectionKeyValue("ADJUSTMENT", "N");
                crossSectionalWriter.StartXSObservation("OBS_VALUE", "1");
                crossSectionalWriter.WriteXSObservationKeyValue("STS_ACTIVITY", "A");
                crossSectionalWriter.WriteAttributeValue("DECIMALS", "3");
            }
        }

        /// <summary>
        /// Writes the cross data.
        /// </summary>
        /// <param name="outputFileName">
        /// Name of the output file.
        /// </param>
        /// <param name="crossSectionalDataStructureObject">
        /// The cross sectional data structure object.
        /// </param>
        private static void WriteCrossDataNoTime(string outputFileName, ICrossSectionalDataStructureObject crossSectionalDataStructureObject)
        {
            using (XmlWriter writer = XmlWriter.Create(outputFileName, new XmlWriterSettings { Indent = true }))
            using (ICrossSectionalWriterEngine crossSectionalWriter = new CrossSectionalWriterEngine(writer, SdmxSchema.GetFromEnum(SdmxSchemaEnumType.VersionTwo)))
            {
                crossSectionalWriter.WriteHeader(new HeaderImpl("TEST_ID", "TEST_SENDER"));
                crossSectionalWriter.StartDataset(null, crossSectionalDataStructureObject, null);
                crossSectionalWriter.StartXSGroup();
                crossSectionalWriter.WriteXSGroupKeyValue("FREQ", "Q");
                crossSectionalWriter.StartSection();
                crossSectionalWriter.WriteSectionKeyValue("ADJUSTMENT", "N");
                crossSectionalWriter.StartXSObservation("OBS_VALUE", "1");
                crossSectionalWriter.WriteXSObservationKeyValue("STS_ACTIVITY", "A");
                crossSectionalWriter.WriteAttributeValue("DECIMALS", "3");
            }
        }

        /// <summary>
        /// Writes the cross data.
        /// </summary>
        /// <param name="outputFileName">
        /// Name of the output file.
        /// </param>
        /// <param name="crossSectionalDataStructureObject">
        /// The cross sectional data structure object.
        /// </param>
        private static void WriteCrossDataNoTimeFlat(string outputFileName, ICrossSectionalDataStructureObject crossSectionalDataStructureObject)
        {
            using (XmlWriter writer = XmlWriter.Create(outputFileName, new XmlWriterSettings { Indent = true }))
            using (ICrossSectionalWriterEngine crossSectionalWriter = new CrossSectionalWriterEngine(writer, SdmxSchema.GetFromEnum(SdmxSchemaEnumType.VersionTwo)))
            {
                crossSectionalWriter.WriteHeader(new HeaderImpl("TEST_ID", "TEST_SENDER"));
                crossSectionalWriter.StartDataset(null, crossSectionalDataStructureObject, null);
                crossSectionalWriter.StartXSGroup();
                crossSectionalWriter.StartSection();
                crossSectionalWriter.StartXSObservation("OBS_VALUE", "1");
                crossSectionalWriter.WriteXSObservationKeyValue("FREQ", "Q");
                crossSectionalWriter.WriteXSObservationKeyValue("ADJUSTMENT", "N");
                crossSectionalWriter.WriteXSObservationKeyValue("STS_ACTIVITY", "A");
                crossSectionalWriter.WriteAttributeValue("DECIMALS", "3");
            }
        }

        /// <summary>
        /// Writes the cross data.
        /// </summary>
        /// <param name="outputFileName">
        /// Name of the output file.
        /// </param>
        /// <param name="crossSectionalDataStructureObject">
        /// The cross sectional data structure object.
        /// </param>
        private static void WriteCrossDataNoTimeMeasure(string outputFileName, ICrossSectionalDataStructureObject crossSectionalDataStructureObject)
        {
            using (XmlWriter writer = XmlWriter.Create(outputFileName, new XmlWriterSettings { Indent = true }))
            using (ICrossSectionalWriterEngine crossSectionalWriter = new CrossSectionalWriterEngine(writer, SdmxSchema.GetFromEnum(SdmxSchemaEnumType.VersionTwo)))
            {
                crossSectionalWriter.WriteHeader(new HeaderImpl("TEST_ID", "TEST_SENDER"));
                crossSectionalWriter.StartDataset(null, crossSectionalDataStructureObject, null);
                crossSectionalWriter.StartXSGroup();
                crossSectionalWriter.WriteXSGroupKeyValue("FREQ", "Q");
                crossSectionalWriter.StartSection();
                crossSectionalWriter.WriteSectionKeyValue("ADJUSTMENT", "N");
                crossSectionalWriter.StartXSObservation("A", "1");
                crossSectionalWriter.WriteAttributeValue("DECIMALS", "3");
                crossSectionalWriter.StartXSObservation("B", "2");
                crossSectionalWriter.WriteAttributeValue("DECIMALS", "3");
            }
        }

        #endregion
    }
}