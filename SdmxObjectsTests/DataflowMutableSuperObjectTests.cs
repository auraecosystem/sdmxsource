using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.MutableSuperObjects.DataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.ConceptScheme;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.SuperObjects.DataStructure;

namespace SdmxObjectsTests
{
    [TestFixture]
    class DataflowMutableSuperObjectTests
    {
        private IPrimaryMeasureSuperObject primaryMeasure;
        private ICodelistSuperObject codelist;
        private IConceptSuperObject concept;
        private IDataStructureSuperObject dataStructure;
        private List<IDimensionSuperObject> dimensions;
        private List<IAttributeSuperObject> attributes;
        private IDataflowObject dataflow;

        [SetUp]
        public virtual void SetUp()
        {
            codelist = new CodelistSuperObject(Utils.Codelist);
            primaryMeasure = new PrimaryMeasureSuperObject(Utils.DataStructure.PrimaryMeasure, null, new ConceptSuperObject(Utils.ConceptScheme.GetItemById(Utils.DataStructure.PrimaryMeasure.ConceptRef.FullId), null));
            concept = new ConceptSuperObject(Utils.ConceptScheme.Items.FirstOrDefault(), codelist);
            dimensions = new List<IDimensionSuperObject>(Utils.DataStructure.DimensionList.Dimensions.Select(x => new DimensionSuperObject(x, codelist, concept)));
            attributes = new List<IAttributeSuperObject>(Utils.DataStructure.Attributes.Select(x => new AttributeSuperObject(x, codelist, concept)));
            dataStructure = new DataStructureSuperObject(Utils.DataStructure, dimensions, attributes, primaryMeasure);
            dataflow = Utils.DataFlow;
        }

        public DataflowMutableSuperObject CreateSUT()
        {
            return new DataflowMutableSuperObject(new DataflowSuperObject(dataflow, dataStructure));
        }

        public class When_constructing_a_DataflowSuperObject : DataflowSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_construct_object()
            {
                CreateSUT();
            }
        }
    }
}