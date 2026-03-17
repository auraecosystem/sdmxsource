/*******************************************************************************
 *  This software and the accompanying materials of the FMR tools are licensed under the
 *  Apache Licence, version 2.0 (the “Licence”) which accompanies the distribution and is
 *  available at: http://www.apache.org/licenses/LICENSE-2.0
 *  You may not use this file except in compliance with the Licence.
 *  This file is part of the FMR tools and source code libraries.
 *  The software is distributed on an “AS IS” BASIS, WITHOUT WARRANTIES OR
 *  CONDITIONS OF ANY KIND, either express or implied. See the Apache 2.0 Licence for
 *  more details regarding permissions and limitations under the Licence.
 * Copyright © 2022, Bank for International Settlements
 ******************************************************************************/

using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping.V3;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping.V3;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using SdmxCore.Io.Sdmx.Parsers;
using SdmxCoreTests.TestInstances;
using SdmxCoreTests.TestUtils;

namespace SdmxCoreTests.Format.Json.Reader.Generic
{
    public abstract class AbstractTestRepresentationMap : AbstractReaderTests
    {

        public AbstractTestRepresentationMap(string format, IJsonStructureReaderManager writer) : base(SdmxStructureEnumType.RepresentationMapV30, format, writer)
        {
        }
        [Test]
        public void Test1to1MappingNoEnumerationRef()
        {
            AssertReader(TestRepresentationMapInstances.Get1To1Mapping(null));
        }

        [Test]
        public void Test1to1MappingValuelistRef()
        {
            AssertReader(TestRepresentationMapInstances.Get1To1Mapping(false));
        }

        [Test]
        public void Test1to1MappingCodelistRef()
        {
            AssertReader(TestRepresentationMapInstances.Get1To1Mapping(true));
        }

        [Test]
        public void TestMappingWithAnnotations()
        {
            IRepresentationMapObject mapping = TestRepresentationMapInstances.Get1To1Mapping(null);
            var mut = new RepresentationMapMutableCore(mapping);
            var anno1 = new AnnotationMutableCore();
            anno1.Title = "Anno-Title";
            anno1.AddText("en", "Annotation on the Representation IDictionary");
            mut.AddAnnotation(anno1);

            IList<IMappedRelationshipMutableObject> mappedValues = mut.MappedValues;
            IMappedRelationshipMutableObject mappedRelationshipMut = mappedValues[0];
            var anno2 = new AnnotationMutableCore();
            anno2.Title = "FR_MAPPING_NOTE";
            anno2.AddText("en", "Test of a note on a mapping");
            mappedRelationshipMut.AddAnnotation(anno2);

            mappedValues.RemoveAt(0);
            mappedValues.Insert(0, mappedRelationshipMut);

            AssertReader(mut.ImmutableInstance);
        }

        [Test]
        public void TestMultiSourceMappingRef()
        {
            AssertReader(TestRepresentationMapInstances.GetMultiSourceMapping());
        }

        [Test]
        public void TestMultiTargetMapping()
        {
            AssertReader(TestRepresentationMapInstances.GetMultiTargetMapping());
        }

        [Test]
        public void TestRegEx()
        {
            AssertReader(TestRepresentationMapInstances.GetRegEx());
        }

        [Test]
        public void TestSubstringWithRegex()
        {
            AssertReader(TestRepresentationMapInstances.GetSubstringWithRegex());
        }

        [Test]
        public void TestMappingWithValidity()
        {
            IRepresentationMapMutableObject repMap = TestRepresentationMapUtil.GenerateMap(new MaintainableRefObjectImpl("ACY", "ONE2MANY_REPMAP", "1.0.0"), 1, 1);
            var map1 = repMap.AddMappedRelationship();
            map1.ValidTo = "2008-12-31";
            map1.AddTargetValue("Cx");
            map1.AddSourceValue().Value = "C";

            var map2 = repMap.AddMappedRelationship();
            map2.ValidFrom = "2009-01-01";
            map2.AddTargetValue("Cxx").AddSourceValue().Value = "C";

            AssertReader(repMap.ImmutableInstance);
        }

        [Test]
        public void TestGitHubSampleRepresentationMap()
        {
            AssertReader(TestRepresentationMapInstances.GetGitHubSample());
        }
    }

}