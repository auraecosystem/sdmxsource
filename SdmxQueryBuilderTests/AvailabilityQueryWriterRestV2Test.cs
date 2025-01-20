using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Moq;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Api.Model.Query;
using Org.Sdmxsource.Sdmx.Querybuilder.Builder;
using Org.Sdmxsource.Sdmx.Sdmxobjects.Builder.Common.Availabledata;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.DataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.MetadataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Util.Objects;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using Org.Sdmxsource.Util.Extensions;

namespace SdmxQueryBuilderTests
{
    [TestFixture]
    public class AvailabilityQueryWriterRestV2Test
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

        [TestCase("availability/dataflow", "availability/dataflow/TEST_AGENCY/DF_TEST1/2.0.0/*/")]
        //[TestCase("availability/dataflow/TEST_AGENCY/DF_TEST2/3.2.0/*/FREQ", "availability/dataflow/TEST_AGENCY/DF_TEST2/3.2.0/*/FREQ/")]        
        [TestCase("availability/dataflow/TEST_AGENCY/DF_TEST1/2.0.0/*/FREQ", "availability/dataflow/TEST_AGENCY/DF_TEST1/2.0.0/*/FREQ/")]
        [TestCase("availability/dataflow/TEST_AGENCY/DF_TEST1/2.0.0/M.A.D", "availability/dataflow/TEST_AGENCY/DF_TEST1/2.0.0/M.A.D/")]
        [TestCase("availability/dataflow/TEST_AGENCY/DF_TEST1/2.0.0/M.*.D", "availability/dataflow/TEST_AGENCY/DF_TEST1/2.0.0/M.*.D/")]
        [TestCase("availability/dataflow/TEST_AGENCY/DF_TEST1/2.0.0/M.*.D?c[TIME_PERIOD]=ge:2004+le:2007", "availability/dataflow/TEST_AGENCY/DF_TEST1/2.0.0/M.*.D/?c[TIME_PERIOD]=ge:2004+le:2007")]
        [TestCase("availability/dataflow/TEST_AGENCY/DF_TEST1/2.0.0/?c[OBS_STATUS]=A", "availability/dataflow/TEST_AGENCY/DF_TEST1/2.0.0/*/?c[OBS_STATUS]=A")]
        [TestCase("availability/dataflow/TEST_AGENCY/DF_TEST1/2.0.0/?c[TIME_PERIOD]=gt:2004+lt:2007&c[FREQ]=M", "availability/dataflow/TEST_AGENCY/DF_TEST1/2.0.0/*/?c[TIME_PERIOD]=gt:2004+lt:2007&c[FREQ]=M")]
        public void TestAvailabilityQuery(string query, string expected)
        {
            if (!query.ToLower().StartsWith("availability/"))
            {
                throw new SdmxSemmanticException("Expecting REST Query for availability to start with 'availability/'");
            }

            string[] split = query.Split('?');
            string[] queryPrefix = split[0].Split('/').Where(x => !string.IsNullOrEmpty(x)).ToArray();
            Dictionary<string, string> queryParameters = new Dictionary<string, string>();

            if(split.Length > 1)
            {
                string[] queryPostFix = split[1].Split('&');

                for(int i = 0; i < queryPostFix.Length; i++)
                {
                    string[] param = queryPostFix[i].Split('=');
                    if(param.Length != 2)
                    {
                        throw new SdmxSemmanticException("Missing equals '=' in query parameters '" + queryPostFix[i] + "'");
                    }

                    queryParameters.Put(param[0], param[1]);                
                }                
            }

            // fill with nulls parameters that may have not been provided (e.g. key or componentid)
            queryPrefix = FillMissing(queryPrefix);

            ////--
            //IRestAvailabilityQuery restAvailabilityQuery = new RestAvailabilityQuery(string.Join("/", queryPrefix), queryParameters);
            //--
            RestAvailableDataQueryParamsV2 paramsV2 = new RestAvailableDataQueryParamsV2(_retrievalManager.Object, queryPrefix[1], queryPrefix[2], queryPrefix[3], queryPrefix[4], queryPrefix[5], queryPrefix[6], queryParameters);
            IRestAvailabilityQuery restAvailabilityQuery = new RestCommonAvailableDataQueryBuilderV2().BuildCommonAvailableDataQuery(paramsV2);
          
            AvailableConstraintQueryV2 availableConstraintQueryV2 = new AvailableConstraintQueryV2(restAvailabilityQuery, _retrievalManager.Object);

            StringBuilder builder = new StringBuilder();
            RestAvailabilityQueryWriterV2 queryWriterRestV2 = new RestAvailabilityQueryWriterV2(builder);
            queryWriterRestV2.WriteAvailabilityQuery(availableConstraintQueryV2);
            Assert.AreEqual(expected, builder.ToString());
        }

        private IList<IDataStructureObject> GetDsds(IList<IDataflowObject> dataflows)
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

        private List<IDataflowObject> GetDataflows()
        {
            return new List<IDataflowObject>
            {
                GetDataFlow("TEST1", "2.0.0"),
                GetDataFlow("TEST2", "3.2.0"),
                GetDataFlow("TEST1", "1.0.0")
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
            obsStatus.AttachmentLevel = AttributeAttachmentLevel.Observation;
            obsStatus.ConceptRef = new StructureReferenceImpl("TEST_AGENCY", "CROSS_DOMAIN", "1.1.0", SdmxStructureEnumType.Concept, "OBS_STATUS");
            dataStructureMutableObj.AddAttribute(obsStatus);

            IMeasureMutableObject measure = new MeasureMutableCore();
            measure.Id = "MEASURE1";

            measure.ConceptRef = new StructureReferenceImpl("TEST_AGENCY", "CROSS_DOMAIN", "1.1.0", SdmxStructureEnumType.Concept, measure.Id);
            dataStructureMutableObj.AddMeasure(measure);

            return new DataStructureObjectCore(dataStructureMutableObj);
        }

        private static string[] FillMissing(string[] originalArray)
        {
            int originalSize = originalArray.Length;
            int newSize = 8;
            string[] newArray = new string[newSize];

            // Copy the elements from the original array to the new array
            Array.Copy(originalArray, 0, newArray, 0, originalSize);

            // Fill the remaining elements with wildcard
            for (int i = originalSize; i < newSize; i++)
            {
                newArray[i] = "*";
            }
            return newArray;
        }
    }
}
