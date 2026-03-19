// -----------------------------------------------------------------------
// <copyright file="AbstractTestWritingRepresentationMap.cs" company="EUROSTAT">
//   Date Created : 2026-03-17
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

namespace SdmxCoreTests.Format.Json.Engine.Structure.Writer.Generic
{
    using Io.Sdmx.Core.Sdmx.Api.Engine.Structure;
    using NUnit.Framework;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping.V3;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping.V3;
    using SdmxCoreTests.TestInstances;

    public abstract class AbstractTestWritingRepresentationMap : AbstractWriterTests
    {

        public AbstractTestWritingRepresentationMap(string format, IStructureWriterEngine writer)
                : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.RepresentationMap), format, writer)
        {
        }

        [Test]
        public void Test1to1MappingNoEnumerationRef()
        {
            AssertWriter(TestRepresentationMapInstances.Get1To1Mapping(null));
        }

        [Test]
        public void Test1to1MappingValuelistRef()
        {
            AssertWriter(TestRepresentationMapInstances.Get1To1Mapping(false));
        }

        [Test]
        public void Test1to1MappingCodelistRef()
        {
            AssertWriter(TestRepresentationMapInstances.Get1To1Mapping(true));
        }

        [Test]
        public void TestMappingWithAnnotations()
        {
            IRepresentationMapObject mapping = TestRepresentationMapInstances.Get1To1Mapping(null);
            IRepresentationMapMutableObject mut = new RepresentationMapMutableCore(mapping);
            IAnnotationMutableObject anno1 = new AnnotationMutableCore();
            anno1.Title = "Anno-Title";
            anno1.AddText("en", "Annotation on the Representation IDictionary");
            mut.AddAnnotation(anno1);

            IList<IMappedRelationshipMutableObject> mappedValues = mut.MappedValues;
            IMappedRelationshipMutableObject mappedRelationshipMut = mappedValues[0];
            IAnnotationMutableObject anno2 = new AnnotationMutableCore();
            anno2.Title = "FR_MAPPING_NOTE";
            anno2.AddText("en", "Test of a note on a mapping");
            mappedRelationshipMut.AddAnnotation(anno2);

            mappedValues.RemoveAt(0);
            mappedValues.Insert(0, mappedRelationshipMut);

            AssertWriter(mut.ImmutableInstance);
        }

        [Test]
        public void TestMultiSourceMappingRef()
        {
            AssertWriter(TestRepresentationMapInstances.GetMultiSourceMapping());
        }

        [Test]
        public void TestMultiTargetMapping()
        {
            AssertWriter(TestRepresentationMapInstances.GetMultiTargetMapping());
        }

        [Test]
        public void TestRegEx()
        {
            AssertWriter(TestRepresentationMapInstances.GetRegEx());
        }

        [Test]
        public void TestSubstringWithRegex()
        {
            AssertWriter(TestRepresentationMapInstances.GetSubstringWithRegex());
        }

        [Test]
        public void TestMappingWithValidity()
        {
            AssertWriter(TestRepresentationMapInstances.GetMappingWithValidity());
        }
    }

}