// -----------------------------------------------------------------------
// <copyright file="SdmxMaintainableReferenceTest.cs" company="EUROSTAT">
//   Date Created : 2019-11-25
//   Copyright (c) 2012, 2019 by the European Union. 
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxSourceUtilTests.
// 
//     SdmxSourceUtilTests is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxSourceUtilTests is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxSourceUtilTests.  If not, see <http://www.gnu.org/licenses/>.
//     
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

using System;
using System.Linq;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Util.Sdmx;

namespace SdmxSourceUtilTests
{
    public class SdmxMaintainableReferenceTest
    {
        // TODO better checks
        [TestCase(SdmxStructureEnumType.CodeList, SdmxStructureEnumType.Dsd, 3, 0)]
        [TestCase(SdmxStructureEnumType.CodeList, SdmxStructureEnumType.ConceptScheme, 5, 0)]
        // was 2 before SDMXRI-3009 added StructureMapV30 as a parent of Dataflow/DSD (new path Dataflow>StructureMapV30>Dsd)
        [TestCase(SdmxStructureEnumType.Dataflow, SdmxStructureEnumType.Dsd, 3, 1)]
        [TestCase(SdmxStructureEnumType.ContentConstraint, SdmxStructureEnumType.CodeList, 1, 12)]
        public void ShouldGetCorrectPath(SdmxStructureEnumType source, SdmxStructureEnumType target, int expectedParentAndSiblingPathCount, int expectedDescendantPathCount)
        {
            var fullPaths = SdmxMaintainableReferenceTree.GetSpecificPath(SdmxStructureType.GetFromEnum(source), SdmxStructureType.GetFromEnum(target));
            Assert.That(fullPaths.ParentsAndSiblings.Count, Is.EqualTo(expectedParentAndSiblingPathCount));
            Assert.That(fullPaths.Descendants.Count, Is.EqualTo(expectedDescendantPathCount));
        }

        // SDMX 3.0.0 StructureMaps reference dataflows/DSDs directly as source/target (no StructureSet wrapper),
        // so they must be returned as parents, e.g. when querying a dataflow with references=parents
        [TestCase(SdmxStructureEnumType.Dataflow)]
        [TestCase(SdmxStructureEnumType.Dsd)]
        public void ShouldHaveStructureMapV30AsParent(SdmxStructureEnumType structureType)
        {
            var parents = SdmxMaintainableReferenceTree.GetParentReferences(SdmxStructureType.GetFromEnum(structureType));
            Assert.That(parents.Select(p => p.EnumType), Does.Contain(SdmxStructureEnumType.StructureMapV30));
            Assert.That(parents.Select(p => p.EnumType), Does.Contain(SdmxStructureEnumType.StructureSet));
        }

        [Test]
        public void ShouldHaveDataflowToDsdPathViaStructureMapV30()
        {
            var fullPaths = SdmxMaintainableReferenceTree.GetSpecificPath(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dataflow), SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dsd));
            var paths = fullPaths.ParentsAndSiblings
                .Select(path => string.Join(">", path.Select(p => p.StructureType.EnumType)))
                .ToList();
            Assert.That(paths, Does.Contain("Dataflow>StructureMapV30>Dsd"), string.Join(" | ", paths));
        }

        //CategoryScheme->dataflow,metadataflow->
        //ProvisionAgreement->
        //Datadflow->Datastructure->Codelist,ConceptScheme->Codelist
        [TestCase("Dataflow", "DataStructure,ConceptScheme")]
        [TestCase("ConceptScheme", "")]
        [TestCase("ProvisionAgreement", "Dataflow,Metadataflow,MetadataStructure,ConceptScheme,DataStructure")]
        [TestCase("StructureSet", "ConceptScheme,Dataflow,DataStructure,HierarchicalCodelist,Metadataflow,MetadataStructure,ReportingTaxonomy")]
        public void ShouldGetDescendatsAsChildren(string structureString,string expectedCalls)
        {
            var requiredCalls = SdmxMaintainableReferenceTree.GetChildrenCallsForDescendants(structureString);
            
            var stringCalls = requiredCalls.Count > 0 ? requiredCalls.Aggregate((i,j)=>i + "," +j).TrimEnd(',') : string.Empty;
            Console.WriteLine(stringCalls);
            Assert.AreEqual(stringCalls, expectedCalls);
            
        }
    }
}