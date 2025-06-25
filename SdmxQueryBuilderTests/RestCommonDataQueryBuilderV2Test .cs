using System.Collections.Generic;
using System.Linq;
using Moq;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Common;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.DataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.MetadataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

namespace SdmxQueryBuilderTests
{
    [TestFixture]
    public class RestCommonDataQueryBuilderV2Test
    {
      
        [Test]
        public void TestParseTimeFilter()
        {
            // Given
            string input = "ge:2005-01+lt:2005-03,ge:2006-01+le:2006-03,eq:2007-01";
            IList<ICommonTimePeriodFilter> commonTimePeriodFilters = new ComponentFilterParserUtils().ParseTime(input);
            Assert.IsNotNull(commonTimePeriodFilters);
            Assert.IsNotEmpty(commonTimePeriodFilters);
            Assert.AreEqual(3, commonTimePeriodFilters.Count);

            ICommonTimePeriodFilter first = commonTimePeriodFilters.First();
            Assert.That(first.LogicalOperator, Is.AnyOf(null, LogicalOperator.None));
            Assert.NotNull(first.StartOrEqualPeriod);
            Assert.That(first.StartOrEqualPeriod.DateInSdmxFormat, Is.EqualTo("2005-01"));
            Assert.That(first.StartOrEqualPeriod.RangeType, Is.EqualTo(RangeType.Inclusive));
            Assert.NotNull(first.EndPeriod);
            Assert.That(first.EndPeriod.DateInSdmxFormat, Is.EqualTo("2005-03"));
            Assert.That(first.EndPeriod.RangeType, Is.EqualTo(RangeType.Exclusive));

            ICommonTimePeriodFilter second = commonTimePeriodFilters[1];
            Assert.That(second.LogicalOperator, Is.AnyOf(null, LogicalOperator.Or));
            Assert.NotNull(second.StartOrEqualPeriod);
            Assert.That(second.StartOrEqualPeriod.DateInSdmxFormat, Is.EqualTo("2006-01"));
            Assert.That(second.StartOrEqualPeriod.RangeType, Is.EqualTo(RangeType.Inclusive));
            Assert.NotNull(second.EndPeriod);
            Assert.That(second.EndPeriod.DateInSdmxFormat, Is.EqualTo("2006-03"));
            Assert.That(second.EndPeriod.RangeType, Is.EqualTo(RangeType.Inclusive));

            ICommonTimePeriodFilter third = commonTimePeriodFilters[2];
            Assert.That(third.LogicalOperator, Is.AnyOf(null, LogicalOperator.Or));
            Assert.NotNull(third.StartOrEqualPeriod);
            Assert.That(third.StartOrEqualPeriod.DateInSdmxFormat, Is.EqualTo("2007-01"));
            Assert.That(third.StartOrEqualPeriod.RangeType, Is.EqualTo(RangeType.Exact));
            Assert.Null(third.EndPeriod);
        }

        [Test]
        public void TestParseTimeFilter1()
        {
            // Given
            string input = "ge:2005-01-01+lt:2005-03-01";
            IList<ICommonTimePeriodFilter> commonTimePeriodFilters = new ComponentFilterParserUtils().ParseTime(input);
            Assert.NotNull(commonTimePeriodFilters);
            Assert.IsNotEmpty(commonTimePeriodFilters);
            Assert.AreEqual(1, commonTimePeriodFilters.Count);

            ICommonTimePeriodFilter first = commonTimePeriodFilters.First();
            Assert.That(first.LogicalOperator, Is.AnyOf(null, LogicalOperator.None));
            Assert.NotNull(first.StartOrEqualPeriod);
            Assert.That(first.StartOrEqualPeriod.DateInSdmxFormat, Is.EqualTo("2005-01-01"));
            Assert.That(first.StartOrEqualPeriod.RangeType, Is.EqualTo(RangeType.Inclusive));
            Assert.NotNull(first.EndPeriod);
            Assert.That(first.EndPeriod.DateInSdmxFormat, Is.EqualTo("2005-03-01"));
            Assert.That(first.EndPeriod.RangeType, Is.EqualTo(RangeType.Exclusive));
        }

        public static IDataflowObject GetDataFlow(IStructureReference flowRef)
        {
            //as a sample dsd ref, copy ids from dataflow ref and just change the type
            IStructureReference dsdRef = new StructureReferenceImpl(flowRef.AgencyId, flowRef.MaintainableId, flowRef.Version, SdmxStructureEnumType.Dsd);
            IDataflowMutableObject dataflowMutableObject = new DataflowMutableCore();
            dataflowMutableObject.DataStructureRef = dsdRef;
            dataflowMutableObject.AgencyId = "IT1";
            dataflowMutableObject.Id = "CROSS_DOMAIN";
            dataflowMutableObject.AddName("en", "Published book");
            return new DataflowObjectCore(dataflowMutableObject);
        }

        public static IDataStructureObject GetDataStructure(IDataflowObject dataflow, string identifiableId)
        {
            IDimensionListMutableObject dimensionListMutableBean = new DimensionListMutableCore();
            IList<IDimensionMutableObject> dimensionMutableObjectList = new List<IDimensionMutableObject>();
            IDimensionMutableObject dimensionMutableObject = new DimensionMutableCore
            {
                ConceptRef = new CrossReferenceImpl(dataflow, "IT1", "CROSS_DOMAIN", "1.1", SdmxStructureEnumType.Concept, identifiableId),
                Id = identifiableId
            };
            dimensionMutableObjectList.Add(dimensionMutableObject);
            dimensionListMutableBean.Dimensions.Add(dimensionMutableObject);
            dimensionListMutableBean.Id = "DimensionDescriptor";

            IDataStructureMutableObject dataStructureMutableBean = new DataStructureMutableCore
            {
                Id = "61_Published_Books",
                AgencyId = "IT1",
                Version = "1.0"
            };
            dataStructureMutableBean.AddName("en", "name");
            dataStructureMutableBean.DimensionList = dimensionListMutableBean;
            return new DataStructureObjectCore(dataStructureMutableBean);
        }
       
        [Test]
        public void TestBuildTimeParameter()
        {
            var queryParameters = new Dictionary<string, string>
                {           
                    { "c[TIME_PERIOD]", "ge:2005-01+lt:2005-03,ge:2006-01+le:2006-03,eq:2007-01" }
                };
            var queryString = new List<string> { "data", "dataflow", "IT1", "61_69", "1.0", "ITF.*.*.*.*.*.*.*.*" };    

            Mock<ISdmxObjectRetrievalManager> retrievalManagerMock = new Mock<ISdmxObjectRetrievalManager>();
            var restDataQuery = new RESTDataQueryCoreV2(queryString, queryParameters);

            IStructureReference flowRef = new StructureReferenceImpl("IT1", "61_69", "1.0", SdmxStructureEnumType.Dataflow);
            IDataflowObject dataflow = GetDataFlow(flowRef);
            retrievalManagerMock.Setup(x => x.GetMaintainableObject<IDataflowObject>(flowRef, restDataQuery.QueryMetadata)).Returns(dataflow);

            IDataStructureObject dataStructure = GetDataStructure(dataflow, "EDIZIONE");
            retrievalManagerMock.Setup(m => m.GetMaintainableObject<IDataStructureObject>(dataflow.DataStructureRef.MaintainableReference)).Returns(dataStructure);
                                                  
            var dataQuery = new DataQueryV2Impl(restDataQuery, retrievalManagerMock.Object);         
             
            Assert.NotNull(dataQuery.TimeFilters);
            Assert.IsNotEmpty(dataQuery.TimeFilters);
            Assert.AreEqual(3, dataQuery.TimeFilters.Count);

            ICommonTimePeriodFilter first = dataQuery.TimeFilters.First();
            Assert.That(first.LogicalOperator, Is.AnyOf(null, LogicalOperator.None));
            Assert.NotNull(first.StartOrEqualPeriod);
            Assert.That(first.StartOrEqualPeriod.DateInSdmxFormat, Is.EqualTo("2005-01"));
            Assert.That(first.StartOrEqualPeriod.RangeType, Is.EqualTo(RangeType.Inclusive));
            Assert.NotNull(first.EndPeriod);
            Assert.That(first.EndPeriod.DateInSdmxFormat, Is.EqualTo("2005-03"));
            Assert.That(first.EndPeriod.RangeType, Is.EqualTo(RangeType.Exclusive));

            ICommonTimePeriodFilter second = dataQuery.TimeFilters[1];
            Assert.That(second.LogicalOperator, Is.AnyOf(null, LogicalOperator.Or));
            Assert.NotNull(second.StartOrEqualPeriod);
            Assert.That(second.StartOrEqualPeriod.DateInSdmxFormat, Is.EqualTo("2006-01"));
            Assert.That(second.StartOrEqualPeriod.RangeType, Is.EqualTo(RangeType.Inclusive));
            Assert.NotNull(second.EndPeriod);
            Assert.That(second.EndPeriod.DateInSdmxFormat, Is.EqualTo("2006-03"));
            Assert.That(second.EndPeriod.RangeType, Is.EqualTo(RangeType.Inclusive));

            ICommonTimePeriodFilter third = dataQuery.TimeFilters[2];
            Assert.That(third.LogicalOperator, Is.AnyOf(null, LogicalOperator.Or));
            Assert.NotNull(third.StartOrEqualPeriod);
            Assert.That(third.StartOrEqualPeriod.DateInSdmxFormat, Is.EqualTo("2007-01"));
            Assert.That(third.StartOrEqualPeriod.RangeType, Is.EqualTo(RangeType.Exact));
            Assert.Null(third.EndPeriod);
            Assert.NotNull(dataQuery.SelectionGroups);
        }

        [Test]
        public void TestBasicBuildCommonDataQuery()
        {          
            Dictionary<string, string> queryParameters = new Dictionary<string, string>();
            var queryString = new List<string> { "data", "dataflow", "IT1", "61_69", "1.0", "all" };

            var restDataQuery = new RESTDataQueryCoreV2(queryString, queryParameters);

            IStructureReference flowRef = new StructureReferenceImpl("IT1", "61_69", "1.0", SdmxStructureEnumType.Dataflow);
            IDataflowObject dataflow = GetDataFlow(flowRef);

            Mock<ISdmxObjectRetrievalManager> retrievalManagerMock = new Mock<ISdmxObjectRetrievalManager>();
            retrievalManagerMock.Setup(x => x.GetMaintainableObject<IDataflowObject>(flowRef, restDataQuery.QueryMetadata)).Returns(dataflow);

            IDataStructureObject dataStructure = GetDataStructure(dataflow, "FREQ");
            retrievalManagerMock.Setup(m => m.GetMaintainableObject<IDataStructureObject>(dataflow.DataStructureRef.MaintainableReference)).Returns(dataStructure);

            IDataQueryV2 dataQuery = new DataQueryV2Impl(restDataQuery, retrievalManagerMock.Object);

            Assert.NotNull(dataQuery.Dataflow);
            Assert.AreEqual(dataflow, dataQuery.Dataflow);
            Assert.NotNull(dataQuery.DataStructure);
            Assert.AreEqual(dataStructure, dataQuery.DataStructure);
            Assert.False(dataQuery.IncludeHistory);
            Assert.AreEqual("AllDimensions", dataQuery.DimensionAtObservation);
            Assert.Null(dataQuery.FirstNObservations);
            Assert.Null(dataQuery.LastNObservations);

        }

        [Test]
        public void TestSortParemeter()
        {
            var queryString = new List<string> { "data", "dataflow", "IT1", "61_69", "1.0", "all" };
            Dictionary<string, string> queryParameters = new Dictionary<string, string>
            {
                { "sort", "STS_ACTIVITY:asc+TIME_PERIOD:desc" }
            };
            var restDataQuery = new RESTDataQueryCoreV2(queryString, queryParameters);

            Mock<ISdmxObjectRetrievalManager> retrievalManagerMock = new Mock<ISdmxObjectRetrievalManager>();

            IStructureReference flowRef = new StructureReferenceImpl("IT1", "61_69", "1.0", SdmxStructureEnumType.Dataflow);
            IDataflowObject dataflow = GetDataFlow(flowRef);
            HashSet<IDataflowObject> dataflows = [dataflow];
            retrievalManagerMock.Setup(m => m.GetMaintainableObject<IDataflowObject>(flowRef, restDataQuery.QueryMetadata)).Returns(dataflow);
            IDataStructureObject dataStructure = GetDataStructure(dataflow, "FREQ");
            retrievalManagerMock.Setup(m => m.GetMaintainableObject<IDataStructureObject>(dataflow.DataStructureRef.MaintainableReference)).Returns(dataStructure);

            IDataQueryV2 dataQuery = new DataQueryV2Impl(restDataQuery, retrievalManagerMock.Object);

            Assert.AreEqual(2, dataQuery.SortFilters.Count);
            Assert.AreEqual("STS_ACTIVITY", dataQuery.SortFilters.First().SortKey);
            Assert.AreEqual(SortOrder.Asceding, dataQuery.SortFilters.First().SortOrder);
            Assert.AreEqual("TIME_PERIOD", dataQuery.SortFilters[1].SortKey);
            Assert.AreEqual(SortOrder.Desceding, dataQuery.SortFilters[1].SortOrder);
        }

        [Test]
        public void TestKeysExample()
        {
            // Arrange
            var queryParameters = new Dictionary<string, string>();
            var queryString = new List<string> { "data", "dataflow", "IT1", "61_69", "1.0", "D.USD.EUR.SP00.A" };
            var restDataQuery = new RESTDataQueryCoreV2(queryString, queryParameters);
            //var restDataRequestParams = RestDataRequestParams.CreateV2RequestParams("dataflow", "IT1", "61_69", "1.0", "D.USD.EUR.SP00.A", queryParameters);
            //  var queryParams = new RestDataQueryParamsV2(restDataRequestParams, _beanRetrievalManager, DATA_TYPE.GENERIC_2_1, false);
            Mock<ISdmxObjectRetrievalManager> retrievalManagerMock = new Mock<ISdmxObjectRetrievalManager>();

            var flowRef = new StructureReferenceImpl("IT1", "61_69", "1.0", SdmxStructureEnumType.Dataflow);
            var dataflow = GetDataFlow(flowRef);
            retrievalManagerMock.Setup(m => m.GetMaintainableObject<IDataflowObject>(flowRef, restDataQuery.QueryMetadata))
            .Returns(dataflow);

            var dataStructure = GetSampleDatastructureManyDimensions(dataflow);
            retrievalManagerMock.Setup(m => m.GetMaintainableObject<IDataStructureObject>(dataflow.DataStructureRef.MaintainableReference))
            .Returns(dataStructure);

            // Act
            IDataQueryV2 dataQuery = new DataQueryV2Impl(restDataQuery, retrievalManagerMock.Object);

            // Assert
            Assert.IsNotNull(dataQuery.Dataflow);
            Assert.AreEqual(dataflow, dataQuery.Dataflow);
            Assert.IsNotNull(dataQuery.DataStructure);
            Assert.AreEqual(dataStructure, dataQuery.DataStructure);
            Assert.IsFalse(dataQuery.IncludeHistory);
            Assert.AreEqual("AllDimensions", dataQuery.DimensionAtObservation);
            Assert.IsNull(dataQuery.FirstNObservations);
            Assert.IsNull(dataQuery.LastNObservations);

            Assert.AreEqual(1, dataQuery.SelectionGroups.Count);
            Assert.AreEqual(5, dataQuery.SelectionGroups[0].Selections.Count);
            Assert.AreEqual("CURRENCY2 : EUR", dataQuery.SelectionGroups[0].GetSelectionsForConcept("CURRENCY2").ToString());
            Assert.AreEqual("TEST2 : A", dataQuery.SelectionGroups[0].GetSelectionsForConcept("TEST2").ToString());
            Assert.AreEqual("CURRENCY : USD", dataQuery.SelectionGroups[0].GetSelectionsForConcept("CURRENCY").ToString());
            Assert.AreEqual("FREQ : D", dataQuery.SelectionGroups[0].GetSelectionsForConcept("FREQ").ToString());
            Assert.AreEqual("TEST1 : SP00", dataQuery.SelectionGroups[0].GetSelectionsForConcept("TEST1").ToString());
        }

        public static IDataStructureObject GetSampleDatastructureManyDimensions(IDataflowObject dataflow)
        {
            string TEST_AGENCY_ID = "IT1";
            string TEST_CONCEPT_SCHEME_ID = "CSSID";
            string TEST_VERSION = "1.0";

            IDataStructureMutableObject dsd = new DataStructureMutableCore();
            // Mandatory information
            // agency
            dsd.AgencyId = "IT1";
            // id
            dsd.Id = ("TEST_ID");
            // a name
            dsd.AddName("en", "Mandatory name");
            // a dimension
            dsd.AddDimension(
                    new StructureReferenceImpl(TEST_AGENCY_ID, TEST_CONCEPT_SCHEME_ID, TEST_VERSION, SdmxStructureEnumType.Concept, "FREQ"),
                    new StructureReferenceImpl(TEST_AGENCY_ID, "FREQ", TEST_VERSION, SdmxStructureEnumType.CodeList)
            );
            dsd.AddDimension(
                    new StructureReferenceImpl(TEST_AGENCY_ID, TEST_CONCEPT_SCHEME_ID, TEST_VERSION, SdmxStructureEnumType.Concept, "CURRENCY"),
                    new StructureReferenceImpl(TEST_AGENCY_ID, "CURRENCY", TEST_VERSION, SdmxStructureEnumType.CodeList)
            );
            dsd.AddDimension(
                    new StructureReferenceImpl(TEST_AGENCY_ID, TEST_CONCEPT_SCHEME_ID, TEST_VERSION, SdmxStructureEnumType.Concept, "CURRENCY2"),
                    new StructureReferenceImpl(TEST_AGENCY_ID, "CURRENCY", TEST_VERSION, SdmxStructureEnumType.CodeList)
            );
            dsd.AddDimension(
                    new StructureReferenceImpl(TEST_AGENCY_ID, TEST_CONCEPT_SCHEME_ID, TEST_VERSION, SdmxStructureEnumType.Concept, "TEST1"),
                    new StructureReferenceImpl(TEST_AGENCY_ID, "TEST1", TEST_VERSION, SdmxStructureEnumType.CodeList)
            );
            dsd.AddDimension(
                    new StructureReferenceImpl(TEST_AGENCY_ID, TEST_CONCEPT_SCHEME_ID, TEST_VERSION, SdmxStructureEnumType.Concept, "TEST2"),
                    new StructureReferenceImpl(TEST_AGENCY_ID, "TEST2", TEST_VERSION, SdmxStructureEnumType.CodeList)
            );

            return new DataStructureObjectCore(dsd);
        }

    }
}

