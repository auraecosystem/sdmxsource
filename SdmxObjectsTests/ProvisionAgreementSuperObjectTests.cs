using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Registry;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Registry;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.ConceptScheme;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.DataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.Registry;
using Rhino.Mocks;

namespace SdmxObjectsTests
{
    [TestFixture]
    class ProvisionAgreementSuperObjectTests
    {
        private IProvisionAgreementObject provisionAgreement;
        private IDataflowSuperObject dataflow;
        private IDataProvider dataProvider;

        [SetUp]
        public virtual void SetUp()
        {
            var codelist = new CodelistSuperObject(Utils.Codelist);
            var concept = new ConceptSuperObject(Utils.ConceptScheme.Items.FirstOrDefault(), codelist);
            var primaryMeasure = new PrimaryMeasureSuperObject(Utils.DataStructure.PrimaryMeasure, codelist, concept);
            var dimensions = new List<IDimensionSuperObject>(Utils.DataStructure.DimensionList.Dimensions.Select(x => new DimensionSuperObject(x, codelist, concept)));
            var attributes = new List<IAttributeSuperObject>(Utils.DataStructure.Attributes.Select(x => new AttributeSuperObject(x, codelist, concept)));
            var dataStructure = new DataStructureSuperObject(Utils.DataStructure, dimensions, attributes, primaryMeasure);
            dataflow = new DataflowSuperObject(Utils.DataFlow,dataStructure);
            dataProvider = Utils.DataProvider;
            provisionAgreement = Utils.ProvisionAgreement;
        }

        /// <summary>
        /// Creates the sut.
        /// </summary>
        /// <returns></returns>
        public ProvisionAgreementSuperObject CreateSUT()
        {
            return new ProvisionAgreementSuperObject(provisionAgreement,dataflow,dataProvider);
        }

        public class When_constructing_a_ProvisionAgreementSuperObject : ProvisionAgreementSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_construct_object()
            {
                CreateSUT();
            }
        }
    }
}