using System.IO;
using System.Linq;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.DataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.MetadataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.SdmxObjects.Util;
using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
using Org.Sdmxsource.Sdmx.Util.Extension;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

namespace SdmxObjectsTests
{
    [TestFixture]
    internal class ConstraintUtilsTest
    {
        private readonly IStructureParsingManager _structureParsingManager = new StructureParsingManager();

        [TestCase("tests/v21/Structure/ActualConstraint.xml", "/data/IT1,DF_IND_TURN,1.0/M.IT.S...2015/ALL/?detail=full&startPeriod=2006-12-30&endPeriod=2007-04-30", 36)]
        [TestCase("tests/v21/Structure/ActualConstraint.xml", "/data/IT1,DF_IND_TURN,1.0/M.IT.S.TOVD+TOVE.C+D.2015/ALL/?detail=full", 832)]
        public void ShouldEstimate(string filePath, string restQuery, int expectedEstimate)
        {
            ISdmxObjects sdmxObjects = GetSdmxObjects(filePath);
            var dsd = BuildDsd();
            sdmxObjects.AddDataStructure(dsd);
            sdmxObjects.AddDataflow(BuildDataflow(dsd));
            var retrievalManager = new InMemoryRetrievalManager(sdmxObjects);
            var constraints = sdmxObjects.ContentConstraintObjects;
            var rest = new RESTDataQueryCore(restQuery);
            var dataQuery = new DataQueryImpl(rest, retrievalManager);
            int actualEstimate = ConstraintUtils.GetEstimation(dataQuery, constraints.ToArray());
            Assert.AreEqual(expectedEstimate, actualEstimate);
        }

        /// <summary>
        /// Gets the SDMX objects.
        /// </summary>
        /// <returns>The <see cref="ISdmxObjects"/>.</returns>
        private ISdmxObjects GetSdmxObjects(string fileName)
        {
            return new FileInfo(fileName).GetSdmxObjects(this._structureParsingManager);
        }


        private static IDataStructureObject BuildDsd()
        {
            var dsd = new DataStructureMutableCore();
            dsd.Id = "IND_TURN";
            dsd.AgencyId = "TEST";
            dsd.Version = "1.0.0";
            dsd.AddName("en", "Test dsd");

            var freq = dsd.AddDimension(new StructureReferenceImpl("urn:sdmx:org.sdmx.infomodel.conceptscheme.Concept=ESTAT:STS_SCHEME(1.0).FREQ"), new StructureReferenceImpl("urn:sdmx:org.sdmx.infomodel.codelist.Codelist=SDMX:CL_FREQ(1.0)"));
            freq.FrequencyDimension = true;
            dsd.AddDimension(new StructureReferenceImpl("urn:sdmx:org.sdmx.infomodel.conceptscheme.Concept=ESTAT:STS_SCHEME(1.0).REF_AREA"), new StructureReferenceImpl("urn:sdmx:org.sdmx.infomodel.codelist.Codelist=ECB:CL_AREA_EE(1.0)"));
            dsd.AddDimension(new StructureReferenceImpl("urn:sdmx:org.sdmx.infomodel.conceptscheme.Concept=ESTAT:STS_SCHEME(1.0).SEASONAL_ADJUST"), new StructureReferenceImpl("urn:sdmx:org.sdmx.infomodel.codelist.Codelist=TEST:CL_SEASONAL_ADJUST(1.0)"));
            dsd.AddDimension(new StructureReferenceImpl("urn:sdmx:org.sdmx.infomodel.conceptscheme.Concept=ESTAT:STS_SCHEME(1.0).INDICATOR"), new StructureReferenceImpl("urn:sdmx:org.sdmx.infomodel.codelist.Codelist=TEST:CL_INDICATOR(3.3)"));
            dsd.AddDimension(new StructureReferenceImpl("urn:sdmx:org.sdmx.infomodel.conceptscheme.Concept=ESTAT:STS_SCHEME(1.0).ACTIVITY"), new StructureReferenceImpl("urn:sdmx:org.sdmx.infomodel.codelist.Codelist=TEST:CL_ACTIVITY(3.3)"));
            dsd.AddDimension(new StructureReferenceImpl("urn:sdmx:org.sdmx.infomodel.conceptscheme.Concept=ESTAT:STS_SCHEME(1.0).BASE_PER"), new StructureReferenceImpl("urn:sdmx:org.sdmx.infomodel.codelist.Codelist=TEST:CL_BASE_PER(4.3)"));

            var timeDimension = new DimensionMutableCore();
            timeDimension.TimeDimension = true;
            timeDimension.ConceptRef = new StructureReferenceImpl("urn:sdmx:org.sdmx.infomodel.conceptscheme.Concept=ESTAT:STS_SCHEME(1.0).TIME_PERIOD");
            dsd.Dimensions.Add(timeDimension);
            dsd.AddPrimaryMeasure(new StructureReferenceImpl("urn:sdmx:org.sdmx.infomodel.conceptscheme.Concept=ESTAT:STS_SCHEME(1.0).OBS_VALUE"));
            return dsd.ImmutableInstance;
        }
        
        private static IDataflowObject BuildDataflow(IDataStructureObject dsd)
        {
            var df = new DataflowMutableCore();
            df.Id = "DF_IND_TURN";
            df.AgencyId = "IT1";
            df.Version = "1.0";

            df.AddName("en", "Test df");
            df.DataStructureRef = dsd.AsReference;
            return df.ImmutableInstance;
        }
    }
}
