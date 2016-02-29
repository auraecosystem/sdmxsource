using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FluentAssertions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
using Org.Sdmxsource.Sdmx.Structureparser.Builder.SuperObjects;
using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

namespace SdmxStructureParserTests
{
    [TestFixture]
    class AttributeSuperObjectBuilderTests
    {
        public AttributeSuperObjectBuilder CreateSUT()
        {
            return new AttributeSuperObjectBuilder();
        }


        public class When_building_a_AttributeSuperObject : AttributeSuperObjectBuilderTests
        {
            private ISdmxObjectRetrievalManager retrievalManager;

            [SetUp]
            public void SetUp()
            {
                retrievalManager = new InMemoryRetrievalManager(Utils.Structures);
            }

            [Test]
            public void Should_create_a_instance_of_AttributeSuperObject()
            {
                var sut = CreateSUT();
                var attributeSuperObject = sut.Build(Utils.DataStructure.Attributes.FirstOrDefault(), retrievalManager,null);
                attributeSuperObject.Should().BeOfType<AttributeSuperObject>();
            }
        }
    }
}
