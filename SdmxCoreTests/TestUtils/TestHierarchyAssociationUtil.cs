// -----------------------------------------------------------------------
// <copyright file="TestHierarchyAssociationUtil.cs" company="EUROSTAT">
//   Date Created : 2026-05-05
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
namespace SdmxCoreTests.TestUtils
{

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    public class TestHierarchyAssociationUtil
    {

        public static IHierarchyAssociation GenerateHierarchyAssociation(SdmxStructureEnumType targetMaint)
        {
            return GenerateHierarchyAssociation("HIERARCHY", targetMaint);
        }

        public static IHierarchyAssociation GenerateHierarchyAssociation(string hierarhcyId, SdmxStructureEnumType targetMaint)
        {
            string hierarchyAccociationRef = new StructureReferenceImpl("ACY", hierarhcyId, "1.0", SdmxStructureEnumType.Hierarchy).GetTargetUrn(true);
            string maintRef = new StructureReferenceImpl("ACY", "M1", "1.0", targetMaint).GetTargetUrn(true);
            return TestHierarchyAssociationUtil.GenerateHierarchyAssociation("ACY", "TEST", "1.0", hierarchyAccociationRef, maintRef, null);
        }

        public static IHierarchyAssociation GenerateHierarchyAssociation(string id, string hierarchyAssociationRef, string maintRef)
        {
            return GenerateHierarchyAssociation("ACY", id, "1.0", hierarchyAssociationRef, maintRef, null);
        }

        public static IHierarchyAssociation GenerateHierarchyAssociation(string agency, string id, string version, string hierarchyAssociationRef, string maintRef, string context)
        {
            IHierarchyAssociationMutableObject mutable = new HierarchyAssociationMutableCore();
            TestMaintainableUtil.SetMaintainableProperties(mutable, agency, id, version);
            if (hierarchyAssociationRef != null)
            {
                mutable.SetHierarchyRef(new StructureReferenceImpl(hierarchyAssociationRef));
            }
            if (maintRef != null)
            {
                mutable.SetLinkedStructure(new StructureReferenceImpl(maintRef));
            }
            if (context != null)
            {
                mutable.SetContextStructure(new StructureReferenceImpl(context));
            }
            return mutable.ImmutableInstance;
        }
    }



}