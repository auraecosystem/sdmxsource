// -----------------------------------------------------------------------
// <copyright file="TestRESTCommonDataQueryBuilder.cs" company="EUROSTAT">
//   Date Created : 2014-04-30
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxQueryBuilderTests.
//     SdmxQueryBuilderTests is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxQueryBuilderTests is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxQueryBuilderTests.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using Moq;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model;
using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Common;
using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
using Org.Sdmxsource.Sdmx.Api.Model.Query;
using Org.Sdmxsource.Sdmx.SdmxObjects.Builder.Common;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.DataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.MetadataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Registry;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
using Org.Sdmxsource.Sdmx.Util.Objects.Container;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using Org.Sdmxsource.Util.Io;

namespace SdmxQueryBuilderTests
{
    /// <summary> Test unit class for <see cref="TestRESTCommonDataQueryBuilder"/> </summary>
    [TestFixture]
    public class TestRESTCommonDataQueryBuilder
    {
        #region Constants

        private Mock<ISdmxObjectRetrievalManager> _objectRetrievalManager;

        private ISdmxObjectRetrievalManager objectRetrievalManager;

        /// <summary>
        /// The parsing manager.
        /// </summary>
        private IStructureParsingManager parsingManager;

        /// <summary>
        /// The data query parse manager.
        /// </summary>
        private IDataQueryParseManager dataQueryParseManager;

        /// <summary>
        /// The file data flow.
        /// </summary>
        private const string FileDataFlow = "tests/v20/ESTAT+SSTSCONS_PROD_M+2.0.xml";

        /// <summary>
        /// The filekey bean.
        /// </summary>
        private const string FilekeyBean = "tests/v20/ESTAT+STS+2.0.xml";

        #endregion


        /// <summary>
        /// The init.
        /// </summary>
        [SetUp]
        public void Init()
        {
            IStructureWorkspace structureWorkspace;
            IDataflowObject dataflowObject;
            IDataStructureObject dataStructureObject;

            dataQueryParseManager = new DataQueryParseManager(SdmxSchemaEnumType.Null);
            parsingManager = new StructureParsingManager();
            _objectRetrievalManager = new Mock<ISdmxObjectRetrievalManager>();

            using (var fileDataFlowReadableDataLocation = new FileReadableDataLocation(FileDataFlow))
            {
                structureWorkspace = parsingManager.ParseStructures(fileDataFlowReadableDataLocation);
                ISdmxObjects structureBeans = structureWorkspace.GetStructureObjects(false);
                dataflowObject = structureBeans.Dataflows.First();
                Assert.IsNotNull(dataflowObject);
            }

            using (var fileKeybeanReadableDataLocation = new FileReadableDataLocation(FilekeyBean))
            {
                structureWorkspace = parsingManager.ParseStructures(fileKeybeanReadableDataLocation);
                ISdmxObjects structureBeans = structureWorkspace.GetStructureObjects(false);
                dataStructureObject = structureBeans.DataStructures.First();
                Assert.IsNotNull(dataStructureObject);
            }

            _objectRetrievalManager.Setup(m => m.GetMaintainableObject<IDataflowObject>(It.IsAny<IMaintainableRefObject>())).Returns(dataflowObject);
            _objectRetrievalManager.Setup(m => m.GetMaintainableObject<IDataStructureObject>(It.IsAny<IMaintainableRefObject>())).Returns(dataStructureObject);


            this.objectRetrievalManager = _objectRetrievalManager.Object;
        }

        [TestCase("detail", "full", "IT1", "CROSS_DOMAIN", "1.1")]
        public void TestBasicBuildCommonDataQuery(string param1, string param2, string agencyId, string dataflowId, string version)
        {
            // Given
            Dictionary<string, string> queryParameters = new Dictionary<string, string>();
            queryParameters.Add(param1, param2);

            ExtendedRESTDataQueryImpl request = ExtendedRESTDataQueryImpl.CreateExtendedRESTDataQuery(new String[] { "data", "IT1,61_69,1.0", "ITF........", "ALL" }, queryParameters);
            RestDataQueryParams queryParams = new RestDataQueryParams(request, objectRetrievalManager, DataType.GetFromEnum(DataEnumType.Generic21), false);

            IDataflowObject dataflow = GetDataFlow(queryParams.Request.FlowRef, agencyId, dataflowId);
            IDataStructureObject dataStructure = GetDataStructure(dataflow, "FREQ", agencyId, version);

            _objectRetrievalManager.Setup(m => m.GetMaintainableObject<IDataflowObject>(It.IsAny<IMaintainableRefObject>())).Returns(dataflow);
            _objectRetrievalManager.Setup(m => m.GetMaintainableObject<IDataStructureObject>(It.IsAny<IMaintainableRefObject>())).Returns(dataStructure);

            // When
            ICommonDataQuery commonDataQuery = new RestCommonDataQueryBuilder().BuildCommonDataQuery(queryParams);

            // Then
            Assert.IsNotNull(commonDataQuery.Dataflow);
            Assert.IsNotNull(commonDataQuery.DataStructure);
            Assert.IsFalse(commonDataQuery.IncludeHistory());
            Assert.AreEqual("AllDimensions", commonDataQuery.DimensionAtObservation);
            Assert.IsNull(commonDataQuery.FirstNObservations);
            Assert.IsNull(commonDataQuery.LastNObservations);
        }


        [TestCase("includeHistory", "true", "IT1", "CROSS_DOMAIN", "1.1")]
        public void TestBuildCommonDataQueryMoreParameters(string param1, string param2, string agencyId, string dataflowId, string version)
        {
            // Given
            IDictionary<string, string> queryParameters = new Dictionary<string, string>();
            queryParameters.Add("includeHistory", "true");
            queryParameters.Add("detail", "full");
            queryParameters.Add("dimensionAtObservation", "EDIZIONE");
            queryParameters.Add("updatedAfter", "2022");
            queryParameters.Add("firstNObservations", "1");
            queryParameters.Add("lastNObservations", "1");

            ExtendedRESTDataQueryImpl request = ExtendedRESTDataQueryImpl.CreateExtendedRESTDataQuery(new String[] { "data", "IT1,61_69,1.0", "ITF........", "ALL" }, queryParameters);
            RestDataQueryParams queryParams = new RestDataQueryParams(request, objectRetrievalManager, DataType.GetFromEnum(DataEnumType.Generic21), false);

            IDataflowObject dataflow = GetDataFlow(queryParams.Request.FlowRef, agencyId, dataflowId);
            IDataStructureObject dataStructure = GetDataStructure(dataflow, "EDIZIONE", agencyId, version);

            _objectRetrievalManager.Setup(m => m.GetMaintainableObject<IDataflowObject>(It.IsAny<IMaintainableRefObject>())).Returns(dataflow);
            _objectRetrievalManager.Setup(m => m.GetMaintainableObject<IDataStructureObject>(It.IsAny<IMaintainableRefObject>())).Returns(dataStructure);

            // When
            ICommonDataQuery commonDataQuery = new RestCommonDataQueryBuilder().BuildCommonDataQuery(queryParams);

            // Then
            Assert.NotNull(commonDataQuery.LastUpdatedDateTimeRange);
            Assert.IsTrue(commonDataQuery.IncludeHistory());
            Assert.AreEqual(1, commonDataQuery.LastUpdatedDateTimeRange.Count);
            Assert.AreEqual("EDIZIONE", commonDataQuery.DimensionAtObservation);
            Assert.AreEqual(1, commonDataQuery.SelectionGroups.Count);
            Assert.IsNotNull(commonDataQuery.FirstNObservations);
            Assert.NotNull(commonDataQuery.SelectionGroups);
        }


        [TestCase("detail", "full", "IT1", "CROSS_DOMAIN", "1.1")]
        public void TestContentConstraintsWithCubeRegion(string param1, string param2, string agencyId, string dataflowId, string version)
        {
            // Given
            Dictionary<string, string> queryParameters = new Dictionary<string, string>();
            queryParameters.Add(param1, param2);

            ExtendedRESTDataQueryImpl request = ExtendedRESTDataQueryImpl.CreateExtendedRESTDataQuery(new String[] { "data", "IT1,61_69,1.0", ".ITF.......", "ALL" }, queryParameters);
            RestDataQueryParams queryParams = new RestDataQueryParams(request, objectRetrievalManager, DataType.GetFromEnum(DataEnumType.Generic21), true);

            IDataflowObject dataflow = GetDataFlow(queryParams.Request.FlowRef, agencyId, dataflowId);
            IDataStructureObject dataStructure = GetDataStructure(dataflow, "FREQ", agencyId, version);

            // Initialize content constraints
            IKeyValuesMutable KVMutable = new KeyValuesMutableImpl();
            KVMutable.Id = "FREQ";
            KVMutable.AddValue("da");
            KVMutable.AddValue("ta");

            IContentConstraintObject contentConstraintObject = GetCubeRegionContentConstraintObject(KVMutable, agencyId);
            var sdmxObject = new SdmxObjectsImpl();
            sdmxObject.AddContentConstraintObject(contentConstraintObject);

            _objectRetrievalManager.Setup(m => m.GetMaintainableObject<IDataflowObject>(It.IsAny<IMaintainableRefObject>())).Returns(dataflow);
            _objectRetrievalManager.Setup(m => m.GetMaintainableObject<IDataStructureObject>(It.IsAny<IMaintainableRefObject>())).Returns(dataStructure);
            _objectRetrievalManager.Setup(m => m.GetMaintainables(It.IsAny<IRestStructureQuery>())).Returns(sdmxObject);

            // When
            ICommonDataQuery commonDataQuery = new RestCommonDataQueryBuilder().BuildCommonDataQuery(queryParams);

            List<IComplexComponentValue> complexComponentValues = new List<IComplexComponentValue>(commonDataQuery.SelectionGroups[0].Selections.FirstOrDefault().Values);

            // Then
            Assert.IsNotNull(commonDataQuery.SelectionGroups);
            Assert.AreEqual(1, commonDataQuery.SelectionGroups.Count);
            Assert.AreEqual(1, commonDataQuery.SelectionGroups[0].Selections.Count);
            Assert.AreEqual(complexComponentValues[0].Value, "da");
            Assert.AreEqual(complexComponentValues[1].Value, "ta");
        }


        [TestCase("detail", "full", "IT1", "CROSS_DOMAIN", "1.1")]
        public void TestCubeRegionWithTimeRange(string param1, string param2, string agencyId, string dataflowId, string version)
        {
            // Given
            Dictionary<string, string> queryParameters = new Dictionary<string, string>();
            queryParameters.Add(param1, param2);

            ExtendedRESTDataQueryImpl request = ExtendedRESTDataQueryImpl.CreateExtendedRESTDataQuery(new String[] { "data", "IT1,61_69,1.0", ".ITF.......", "ALL" }, queryParameters);
            RestDataQueryParams queryParams = new RestDataQueryParams(request, objectRetrievalManager, DataType.GetFromEnum(DataEnumType.Generic21), true);

            IDataflowObject dataflow = GetDataFlow(queryParams.Request.FlowRef, agencyId, dataflowId);
            IDataStructureObject dataStructure = GetDataStructure(dataflow, "FREQ", agencyId, version);

            IKeyValuesMutable KVMutable = new KeyValuesMutableImpl();
            KVMutable.Id = "FREQ";
            KVMutable.AddValue("da");
            KVMutable.AddValue("ta");
            KVMutable.TimeRange = GetTimeRange();

            IContentConstraintObject contentConstraintObject = GetCubeRegionContentConstraintObject(KVMutable, agencyId);
            var sdmxObject = new SdmxObjectsImpl();
            sdmxObject.AddContentConstraintObject(contentConstraintObject);

            _objectRetrievalManager.Setup(m => m.GetMaintainableObject<IDataflowObject>(It.IsAny<IMaintainableRefObject>())).Returns(dataflow);
            _objectRetrievalManager.Setup(m => m.GetMaintainableObject<IDataStructureObject>(It.IsAny<IMaintainableRefObject>())).Returns(dataStructure);
            _objectRetrievalManager.Setup(m => m.GetMaintainables(It.IsAny<IRestStructureQuery>())).Returns(sdmxObject);

            // When
            ICommonDataQuery commonDataQuery = new RestCommonDataQueryBuilder().BuildCommonDataQuery(queryParams);

            // Then
            Assert.IsNotNull(commonDataQuery.SelectionGroups);
            Assert.AreEqual(1, commonDataQuery.SelectionGroups.Count);
            Assert.AreEqual(0, commonDataQuery.SelectionGroups[0].Selections.Count);
            Assert.AreEqual("2021", commonDataQuery.SelectionGroups[0].DateFrom.DateInSdmxFormat);
            Assert.AreEqual("2022", commonDataQuery.SelectionGroups[0].DateTo.DateInSdmxFormat);
            Assert.AreEqual(OrderedOperatorEnumType.GreaterThanOrEqual, commonDataQuery.SelectionGroups[0].DateFromOperator.EnumType);
            Assert.AreEqual(OrderedOperatorEnumType.LessThanOrEqual, commonDataQuery.SelectionGroups[0].DateToOperator.EnumType);
        }


        [TestCase("detail", "full", "IT1", "CROSS_DOMAIN", "1.1")]
        public void TestContentConstraintsWithAttribute(string param1, string param2, string agencyId, string dataflowId, string version)
        {
            // Given
            Dictionary<string, string> queryParameters = new Dictionary<string, string>();
            queryParameters.Add(param1, param2);

            ExtendedRESTDataQueryImpl request = ExtendedRESTDataQueryImpl.CreateExtendedRESTDataQuery(new String[] { "data", "IT1,61_69,1.0", "ITF........", "ALL" }, queryParameters);
            RestDataQueryParams queryParams = new RestDataQueryParams(request, objectRetrievalManager, DataType.GetFromEnum(DataEnumType.Generic21), true);

            IDataflowObject dataflow = GetDataFlow(queryParams.Request.FlowRef, agencyId, dataflowId);
            IDataStructureObject dataStructure = GetDataStructure(dataflow, "FREQ", agencyId, version);

            // Initialize content constraints
            var constraintAttribute = new KeyValuesMutableImpl();
            constraintAttribute.Id = "FREQ";
            constraintAttribute.AddValue("da");
            constraintAttribute.AddValue("ta");
            constraintAttribute.TimeRange = GetTimeRange();

            IContentConstraintObject contentConstraintObj = GetAttributeContentConstraintObject(constraintAttribute, agencyId);
            var sdmxObject = new SdmxObjectsImpl();
            sdmxObject.AddContentConstraintObject(contentConstraintObj);

            _objectRetrievalManager.Setup(m => m.GetMaintainableObject<IDataflowObject>(It.IsAny<IMaintainableRefObject>())).Returns(dataflow);
            _objectRetrievalManager.Setup(m => m.GetMaintainableObject<IDataStructureObject>(It.IsAny<IMaintainableRefObject>())).Returns(dataStructure);
            _objectRetrievalManager.Setup(m => m.GetMaintainables(It.IsAny<IRestStructureQuery>())).Returns(sdmxObject);

            // When
            ICommonDataQuery commonDataQuery = new RestCommonDataQueryBuilder().BuildCommonDataQuery(queryParams);

            List<IComplexComponentValue> complexComponentValues = new List<IComplexComponentValue>(commonDataQuery.SelectionGroups[0].Selections.FirstOrDefault().Values);

            // Then
            Assert.IsNotNull(commonDataQuery.SelectionGroups);
            Assert.AreEqual(1, commonDataQuery.SelectionGroups.Count);
            Assert.AreEqual(1, commonDataQuery.SelectionGroups[0].Selections.Count);
            Assert.AreEqual(complexComponentValues[0].Value, "da");
            Assert.AreEqual(complexComponentValues[1].Value, "ta");
        }


        private IDataflowObject GetDataFlow(IStructureReference flowRef, string agencyId, string id)
        {
            IDataflowMutableObject dataflowMutable = new DataflowMutableCore();
            dataflowMutable.DataStructureRef = flowRef;
            dataflowMutable.AgencyId = agencyId;
            dataflowMutable.Id = id;
            dataflowMutable.AddName("en", "Published book");
            return dataflowMutable.ImmutableInstance;
        }


        private IDataStructureObject GetDataStructure(IDataflowObject dataflow, string IdentifiableId, string agencyId, string version)
        {
            IDimensionMutableObject dimension = new DimensionMutableCore();
            dimension.ConceptRef = new CrossReferenceImpl(dataflow, agencyId, "CROSS_DOMAIN", version, SdmxStructureEnumType.Concept, IdentifiableId);
            dimension.Id = IdentifiableId;

            ///DATA STRUCUTRE 
            IDataStructureMutableObject dsd = new DataStructureMutableCore() { Id = "61_Published_Books", AgencyId = agencyId, Version = "1.0" };
            dsd.AddName("en", "name");
            dsd.AddDimension(dimension);
            return dsd.ImmutableInstance;
        }


        private IContentConstraintObject GetCubeRegionContentConstraintObject(IKeyValuesMutable KVMutable, string agencyId)
        {
            ICubeRegionMutableObject cubeRegionMutableBean = new CubeRegionMutableCore();
            cubeRegionMutableBean.AddKeyValue(KVMutable);

            IContentConstraintMutableObject mutableBean = new ContentConstraintMutableCore();
            mutableBean.AgencyId = agencyId;
            mutableBean.Id = "CCMB";
            mutableBean.AddName("en", "value");
            mutableBean.IsDefiningActualDataPresent = false;
            mutableBean.IncludedCubeRegion = cubeRegionMutableBean;

            return mutableBean.ImmutableInstance;
        }


        private IContentConstraintObject GetAttributeContentConstraintObject(IKeyValuesMutable constraintAttribute, string agencyId)
        {
            ICubeRegionMutableObject cubeRegionMutableBean = new CubeRegionMutableCore();
            cubeRegionMutableBean.AddAttributeValue(constraintAttribute);

            IContentConstraintMutableObject mutableBean = new ContentConstraintMutableCore();
            mutableBean.AgencyId = agencyId;
            mutableBean.Id = "CCMB";
            mutableBean.AddName("en", "value");
            mutableBean.IsDefiningActualDataPresent = false;
            mutableBean.IncludedCubeRegion = cubeRegionMutableBean;

            return mutableBean.ImmutableInstance;
        }


        private ITimeRangeMutableObject GetTimeRange()
        {
            ITimeRangeMutableObject timeRange = new TimeRangeMutableCore();
            timeRange.IsRange = true;
            timeRange.StartDate = new SdmxDateCore("2021");
            timeRange.EndDate = new SdmxDateCore("2022");
            return timeRange;
        }

    }
}