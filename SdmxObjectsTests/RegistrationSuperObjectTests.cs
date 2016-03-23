using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Registry;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.ConceptScheme;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.DataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.Registry;

namespace SdmxObjectsTests
{
    [TestFixture]
    class RegistrationSuperObjectTests
    {
        private IRegistrationObject reigstrationbean;
        private IProvisionAgreementSuperObject provBean;

        [SetUp]
        public virtual void SetUp()
        {
            reigstrationbean = Utils.Registration;
            var codelist = new CodelistSuperObject(Utils.Codelist);
            var concept = new ConceptSuperObject(Utils.ConceptScheme.Items.FirstOrDefault(), codelist);
            var primaryMeasure = new PrimaryMeasureSuperObject(Utils.DataStructure.PrimaryMeasure, codelist, concept);
            var dimensions = new List<IDimensionSuperObject>(Utils.DataStructure.DimensionList.Dimensions.Select(x => new DimensionSuperObject(x, codelist, concept)));
            var attributes = new List<IAttributeSuperObject>(Utils.DataStructure.Attributes.Select(x => new AttributeSuperObject(x, codelist, concept)));
            var dataStructure = new DataStructureSuperObject(Utils.DataStructure, dimensions, attributes, primaryMeasure);
            var dataflow = new DataflowSuperObject(Utils.DataFlow, dataStructure);
            var dataProvider = Utils.DataProvider;
            provBean = new ProvisionAgreementSuperObject(Utils.ProvisionAgreement,dataflow,dataProvider);
        }

        /// <summary>
        /// Creates the sut.
        /// </summary>
        /// <returns></returns>
        public RegistrationSuperObject CreateSUT()
        {
            return new RegistrationSuperObject(reigstrationbean,provBean);
        }

        public class When_constructing_a_RegistrationSuperObject : RegistrationSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_construct_object()
            {
                CreateSUT();
            }

            [Test]
            public void Should_have_the_same_children_as_the_original_ICategoryObject()
            {
                var sut = CreateSUT();
            }
        }
    }
}