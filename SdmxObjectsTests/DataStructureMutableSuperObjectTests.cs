using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.DataStructure;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.ConceptScheme;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.DataStructure;

namespace SdmxObjectsTests
{
    [TestFixture]
    class DataStructureMutableSuperObjectTests
    {
        private IPrimaryMeasureSuperObject primaryMeasure;
        private ICodelistSuperObject codelist;
        private IConceptSuperObject concept;
        private IDataStructureObject dataStructure;
        private List<IDimensionSuperObject> dimensions;
        private List<IAttributeSuperObject> attributes;

        [SetUp]
        public virtual void SetUp()
        {
            codelist = new CodelistSuperObject(Utils.Codelist);
            primaryMeasure = new PrimaryMeasureSuperObject(Utils.DataStructure.PrimaryMeasure, null, new ConceptSuperObject(Utils.ConceptScheme.GetItemById(Utils.DataStructure.PrimaryMeasure.ConceptRef.FullId), null));
            concept = new ConceptSuperObject(Utils.ConceptScheme.Items.FirstOrDefault(), codelist);
            dataStructure = Utils.DataStructure;
            dimensions = new List<IDimensionSuperObject>(Utils.DataStructure.DimensionList.Dimensions.Select(x => new DimensionSuperObject(x, codelist, concept)));
            attributes = new List<IAttributeSuperObject>(Utils.DataStructure.Attributes.Select(x => new AttributeSuperObject(x, codelist, concept)));
        }

        public DataStructureMutableSuperObject CreateSUT()
        {
            return new DataStructureMutableSuperObject(new DataStructureSuperObject(dataStructure, dimensions, attributes, primaryMeasure));
        }

        public class When_constructing_a_DataStructureSuperObject : DataStructureMutableSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_construct_object()
            {
                CreateSUT();
            }
        }
    }
}