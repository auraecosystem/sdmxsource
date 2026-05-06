// -----------------------------------------------------------------------
// <copyright file="TestHierarchyAssociationInstances.cs" company="EUROSTAT">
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
namespace Io.Sdmx.Im.Util.Model.Testinstances
{
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using SdmxCoreTests.TestInstances;
    using SdmxCoreTests.TestUtils;

    /// <summary> 
    /// Generates different types of Hierarchy for test cases to use, for example to ensure formats are read or written correctly 
    /// </summary> 
    public class TestHierarchyAssociationInstances
    {

        /// <summary> 
        /// </summary> 
        public static IHierarchyAssociation GetStub(bool completeStub)
        {
            try
            {
                //NOTE SDMXSOURCE_SDMXCORE CHANGE: no completeStub parameter in sdmxsource interface           
                return GetAssociationToDimensionContextDataflow().GetStub(new Uri("https://mystub.com/"), true);
            }
            catch (Exception ex) when (ex is UriFormatException)
            {
                throw new SystemException(ex.Message, ex);
            }
        }

        /// <summary>
        /// </summary>
        /// <returns>
        ///  A <see cref="IHierarchyAssociation"/> with <see cref="IHierarchyAssociationMutableObject.Links"/> populated
        ///  via <see cref="TestLinkUtil.CreateLinks"/>.
        /// </returns>
        public static IHierarchyAssociation GetAssociationWithLinks()
        {
            IHierarchyAssociationMutableObject mutable = GetAssociationToDimensionContextDataflow().MutableInstance;
            mutable.Links = TestLinkUtil.CreateLinks();
            return mutable.ImmutableInstance;
        }

        /// <summary> 
        /// </summary>
        /// <returns>
        ///  link to Dimension in the Context of a Dataflow 
        /// </returns> 
        public static IHierarchyAssociation GetAssociationToDimensionContextDataflow()
        {
            IStructureReference hierarchyRef = new StructureReferenceImpl("ECB", "H_REF_AREA", "1.0", SdmxStructureEnumType.HierarchyV30);
            IStructureReference dimRef = new StructureReferenceImpl("ECB", "EXR", "1.0", SdmxStructureEnumType.Dimension, "REF_AREA");
            IStructureReference flowRef = new StructureReferenceImpl("ECB", "DF_EXR", "2.0", SdmxStructureEnumType.Dataflow);
            return TestHierarchyAssociationUtil.GenerateHierarchyAssociation("ACY", "H1", "1.0.2", hierarchyRef.TargetUrn.ToString(), dimRef.TargetUrn.ToString(), flowRef.TargetUrn.ToString());
        }

    }

}