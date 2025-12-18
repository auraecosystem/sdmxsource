using System.Collections.Generic;
using System.Linq;
using System.Text;
using Moq;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Common;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Api.Util;
using Org.Sdmxsource.Sdmx.Querybuilder.Builder;
using Org.Sdmxsource.Sdmx.SdmxObjects.Builder.Common.Data;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.DataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.MetadataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Util.Objects;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using DataType = Org.Sdmxsource.Sdmx.Api.Constants.DataType;

namespace SdmxQueryBuilderTests
{
    [TestFixture]
    public class DataQueryWriterRestV2Test
    {
        private Mock<ISdmxObjectRetrievalManager> _retrievalManager;
        private IList<IDataflowObject> _dataflows;
        private IList<IDataStructureObject> _dsds;
        private IDataflowObject _dataflow;

        [SetUp]
        public void SetUp()
        {                       
            _retrievalManager = new Mock<ISdmxObjectRetrievalManager>();

            _dataflows = GetDataflows();
            _dsds = GetDsds(_dataflows);
            _dataflow = _dataflows.First();

            _retrievalManager.Setup(x => x.GetMaintainableObject<IDataflowObject>(It.IsAny<IMaintainableRefObject>()))
             .Returns((object arg) =>
             {
                 return _dataflow;
             });

            _retrievalManager.Setup(x => x.GetMaintainableObject<IDataStructureObject>(It.IsAny<IMaintainableRefObject>()))
              .Returns((object arg) =>
              {
                  return _dsds[0];
              });

            _retrievalManager.Setup(x => x.GetMaintainableObjects<IDataflowObject>(It.IsAny<IMaintainableRefObject>()))
            .Returns((IMaintainableRefObject maintainableRefObj) =>
            {
                var structureReferenceBean = new StructureReferenceImpl(maintainableRefObj, SdmxStructureEnumType.Dataflow);
                return new HashSet<IDataflowObject>(_dataflows.Where(d => MaintainableUtil<IDataflowObject>.Match(d, structureReferenceBean)));
            });

            _retrievalManager.Setup(x => x.GetMaintainableObjects<IDataStructureObject>(It.IsAny<IMaintainableRefObject>()))
            .Returns((IMaintainableRefObject maintainableRefObj) =>
            {
                var structureReferenceBean = new StructureReferenceImpl(maintainableRefObj, SdmxStructureEnumType.Dsd);
                return new HashSet<IDataStructureObject>(_dsds.Where(d => MaintainableUtil<IDataStructureObject>.Match(d, structureReferenceBean)));
            });            
        }
      
        [TestCase("data/dataflow", "data/dataflow/TEST_AGENCY/DF_TEST1,DF_TEST2/1.0.0,3.2.0,2.0.0/*/")]
        //[TestCase("data/dataflow", "data/dataflow/TEST_AGENCY/DF_TEST1,DF_TEST2/2.0.0,1.0.0,3.2.0/*/")] // This case is in Java, there is a difference in the behavior handling HashMap in contrast to Dictionary of c#
        [TestCase("data/dataflow/TEST_AGENCY/DF_TEST2/3.2.0", "data/dataflow/TEST_AGENCY/DF_TEST2/3.2.0/*/")]
        [TestCase("data/dataflow/TEST_AGENCY/DF_TEST1/2.0.0", "data/dataflow/TEST_AGENCY/DF_TEST1/2.0.0/*/")]
        [TestCase("data/dataflow/TEST_AGENCY/DF_TEST1/2.0.0/M.A.D", "data/dataflow/TEST_AGENCY/DF_TEST1/2.0.0/M.A.D/")]
        [TestCase("data/dataflow/TEST_AGENCY/DF_TEST1/2.0.0/M.*.D", "data/dataflow/TEST_AGENCY/DF_TEST1/2.0.0/M.*.D/")]
        [TestCase("data/dataflow/TEST_AGENCY/DF_TEST1/2.0.0/M.*.D?c[TIME_PERIOD]=ge:2004+le:2007", "data/dataflow/TEST_AGENCY/DF_TEST1/2.0.0/M.*.D/?c[TIME_PERIOD]=ge:2004+le:2007")]      
        [TestCase("data/dataflow/TEST_AGENCY/DF_TEST1/2.0.0/?c[OBS_STATUS]=A", "data/dataflow/TEST_AGENCY/DF_TEST1/2.0.0/*/?c[OBS_STATUS]=A")]
        //[TestCase("data/dataflow/TEST_AGENCY/DF_TEST1/2.0.0/?c[FREQ]=M&c[TIME_PERIOD]=gt:2004+lt:2007", "data/dataflow/TEST_AGENCY/DF_TEST1/2.0.0/*/?c[TIME_PERIOD]=gt:2004+lt:2007&c[FREQ]=M")] This case is in Java, there is a difference in the behavior handling HashMap in contrast to Dictionary of c#
        [TestCase("data/dataflow/TEST_AGENCY/DF_TEST1/2.0.0/?c[FREQ]=M&c[TIME_PERIOD]=gt:2004+lt:2007", "data/dataflow/TEST_AGENCY/DF_TEST1/2.0.0/*/?c[FREQ]=M&c[TIME_PERIOD]=gt:2004+lt:2007")]
        public void TestStructureQueryWriter(string queryString, string expected)
        {
            RestDataRequestParams v2RequestParams = RestDataRequestParams.CreateV2RequestParams(queryString);
            RestDataQueryParamsV2 queryParamsV2 = new RestDataQueryParamsV2(v2RequestParams, _retrievalManager.Object, DataType.GetFromEnum(DataEnumType.Compact30), false);
            ICommonDataQuery commonDataQuery = new RestCommonDataQueryBuilderV2().BuildCommonDataQuery(queryParamsV2);
            StringBuilder builder = new StringBuilder();
            RestDataQueryWriterV2 queryWriterRestV2 = new RestDataQueryWriterV2(builder);
            queryWriterRestV2.WriteDataQuery(commonDataQuery);
            Assert.AreEqual(expected, builder.ToString());
        }

        private static IList<IDataStructureObject> GetDsds(IList<IDataflowObject> dataflows)
        {
            IList<IDataStructureObject> dsds = new List<IDataStructureObject>();
            foreach (var dataflow in dataflows)
            {
                if (dataflow != null)
                {
                    dsds.Add(GetDataStructure(dataflow));
                }             
            }

            return dsds;
        }

        private static List<IDataflowObject> GetDataflows()
        {
            return new List<IDataflowObject>
            {
                GetDataFlow("TEST1", "1.0.0"),
                GetDataFlow("TEST2", "3.2.0"),
                GetDataFlow("TEST1", "2.0.0")
            };
        }

        public static IDataflowObject GetDataFlow(string id, string version)
        {
            return GetDataFlow(new StructureReferenceImpl("TEST_AGENCY", id, version, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dsd)));
        }

        public static IDataflowObject GetDataFlow(IStructureReference flowRef)
        {
            //as a sample dsd ref, copy ids from dataflow ref and just change the type
            DataflowMutableCore dataflowMutableObject = new DataflowMutableCore();
            dataflowMutableObject.DataStructureRef = flowRef;
            dataflowMutableObject.AgencyId = flowRef.AgencyId;
            dataflowMutableObject.Id = "DF_" + flowRef.MaintainableId;
            dataflowMutableObject.Version = flowRef.Version;
            dataflowMutableObject.AddName("en", "Published book");
            return new DataflowObjectCore(dataflowMutableObject);
        }

        public static IDataStructureObject GetDataStructure(IDataflowObject dataflow)
        {
            IDimensionListMutableObject dimensionListMutableObj = new DimensionListMutableCore();
            List<IDimensionMutableObject> dimensionMutableBeanList = new List<IDimensionMutableObject>();
            string[] dimensions = ["FREQ", "REF_AREA", "INDICATOR"];
            foreach (string dimension in dimensions)
            {
                DimensionMutableCore dimensionMutableObj = new DimensionMutableCore();
                dimensionMutableObj.ConceptRef = new StructureReferenceImpl("TEST_AGENCY", "CROSS_DOMAIN", "1.1.0", SdmxStructureEnumType.Concept, dimension);
                dimensionMutableObj.Id = dimension;
                IRepresentationMutableObject representationMutableObj = new RepresentationMutableCore();
                representationMutableObj.Representation = new StructureReferenceImpl("TEST_AGENCY", "CL_" + dimension, "2.0.1", SdmxStructureEnumType.CodeList);
                dimensionMutableObj.Representation = representationMutableObj;
                dimensionMutableBeanList.Add(dimensionMutableObj);
            }

            dimensionListMutableObj.Dimensions.AddAll(dimensionMutableBeanList);
            dimensionListMutableObj.Id = "DimensionDescriptor";

            IDataStructureMutableObject dataStructureMutableObj = new DataStructureMutableCore();
            dataStructureMutableObj.Id = dataflow.DataStructureRef.MaintainableId;
            dataStructureMutableObj.AgencyId = dataflow.DataStructureRef.AgencyId;
            dataStructureMutableObj.Version = dataflow.DataStructureRef.Version;
            dataStructureMutableObj.AddName("en", "name");
            dataStructureMutableObj.DimensionList = dimensionListMutableObj;

            IDimensionMutableObject timeDimension = new DimensionMutableCore();
            timeDimension.TimeDimension = true;
            timeDimension.ConceptRef = new StructureReferenceImpl("TEST_AGENCY", "CROSS_DOMAIN", "1.1.0", SdmxStructureEnumType.Concept, "TIME_PERIOD");
            dataStructureMutableObj.AddDimension(timeDimension);

            IAttributeMutableObject obsStatus = new AttributeMutableCore();
            obsStatus.Id = "OBS_STATUS";
            obsStatus.AttachmentLevel =  AttributeAttachmentLevel.Observation;
            obsStatus.ConceptRef = new StructureReferenceImpl("TEST_AGENCY", "CROSS_DOMAIN", "1.1.0", SdmxStructureEnumType.Concept, "OBS_STATUS");
            dataStructureMutableObj.AddAttribute(obsStatus);

            IMeasureMutableObject measure = new MeasureMutableCore();
            measure.Id = "MEASURE1";

            measure.ConceptRef = new StructureReferenceImpl("TEST_AGENCY", "CROSS_DOMAIN", "1.1.0", SdmxStructureEnumType.Concept, measure.Id);
            dataStructureMutableObj.AddMeasure(measure);

            return new DataStructureObjectCore(dataStructureMutableObj);
        }

    }
}
