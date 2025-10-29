using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Factory;
using Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Manager;
using Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Model;

namespace SdmxQueryBuilderTests
{
    [TestFixture]
    public class DataQueryRestv1WithTime
    {
        [Test]
        public void SelectionGroupWithTime()
        {
            var df = DataQueryWriterRestV2Test.GetDataFlow("TEST", "1.2.3");
            var kf = DataQueryWriterRestV2Test.GetDataStructure(df);
            var dimensionOberservation = "TIME_PERIOD";
            var expected = "data/TEST_AGENCY,DF_TEST,1.2.3/all/ALL/?detail=full&startPeriod=1995-01-01&endPeriod=1996-12-31&dimensionAtObservation=TIME_PERIOD";
            ISet<IDataQuerySelection> selections = new HashSet<IDataQuerySelection>();
            var aSelGroup = new DataQuerySelectionGroupImpl(selections, new SdmxDateCore("1995-01-01"), new SdmxDateCore("1996-12-31"));

            ICollection<IDataQuerySelectionGroup> selGroup = [aSelGroup];

            IDataQuery query = new DataQueryFluentBuilder().Initialize(kf, df).WithDataQuerySelectionGroup(selGroup).WithDimensionAtObservation(dimensionOberservation).Build();
            var actual = BuildDataQuery(query);
            Assert.AreEqual(expected, actual);
        }
        /// <summary>
        /// Helper method that allows the manipulation of the query string
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        private static string BuildDataQuery(IDataQuery query)
        {
            var structureQueryFormat = new RestQueryFormat();
            var dataQueryFactory = new DataQueryFactory();
            var dataQueryBuilderManager = new DataQueryBuilderManager(dataQueryFactory);
            return dataQueryBuilderManager.BuildDataQuery(query, structureQueryFormat);
        }

    }
}