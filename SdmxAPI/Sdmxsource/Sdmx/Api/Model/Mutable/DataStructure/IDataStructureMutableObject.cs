// -----------------------------------------------------------------------
// <copyright file="IDataStructureMutableObject.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The DataStructureMutableObject interface.
    /// </summary>
    public interface IDataStructureMutableObject : IMaintainableMutableObject
    {
        /// <summary>
        ///     Gets or sets the attribute list.
        /// </summary>
        IAttributeListMutableObject AttributeList { get; set; }

        /// <summary>
        ///     Gets the attributes.this may return null or an empty list if none exist
        /// </summary>
        /// <value>
        ///     The attributes.
        /// </value>
        IList<IAttributeMutableObject> Attributes { get; }

        /// <summary>
        ///     Gets or sets the dimension list.
        /// </summary>
        IDimensionListMutableObject DimensionList { get; set; }

        /// <summary>
        ///     Gets the dimensions.
        /// </summary>
        IList<IDimensionMutableObject> Dimensions { get; }

        /// <summary>
        ///     Gets the groups.
        /// </summary>
        IList<IGroupMutableObject> Groups { get; }

        /// <summary>
        ///     Gets a representation of itself in a @object which can not be modified, modifications to the mutable @object
        ///     are not reflected in the returned instance of the IMaintainableObject.
        /// </summary>
        /// <value> </value>
        new IDataStructureObject ImmutableInstance { get; }

        /// <summary>
        ///     Gets or sets the measure list.
        /// </summary>
        IMeasureListMutableObject MeasureList { get; set; }

        /// <summary>
        ///     Gets or sets the SDMX primary measure.
        ///     Obsolete in SDMX v3.0.0 schema
        /// </summary>
        IPrimaryMeasureMutableObject PrimaryMeasure { get; set; }

        /// <summary>
        /// Gets or sets the list of SDMX measures.
        /// Introduced in SDMX v3.0.0 schema
        /// </summary>
        IList<IMeasureMutableObject> Measures { get; set; }

        /// <summary>
        /// A data structure definition may be related to a metadata structure definition in order to use its
	    /// metadata attributes as part of the data.
        /// Introduced in SDMX 3.0.0
        /// Returns the reference to the Metadata Structure; else null
        /// </summary>
        IStructureReference MetadataStructure { get; set; }

        /// <summary>
        ///     The add attribute.
        /// </summary>
        /// <param name="attribute">
        ///     The attribute.
        /// </param>
        void AddAttribute(IAttributeMutableObject attribute);

        /// <summary>
        ///     Adds the attribute.
        /// </summary>
        /// <param name="conceptRef">The concept reference</param>
        /// <param name="codelistRef">The code list reference</param>
        /// <returns>
        ///     The attribute
        /// </returns>
        IAttributeMutableObject AddAttribute(IStructureReference conceptRef, IStructureReference codelistRef);

        /// <summary>
        ///     Adds a measure to the list
        /// </summary>
        /// <param name="measure">The measure to add.</param>
        void AddMeasure(IMeasureMutableObject measure);

        /// <summary>
        ///     Adds the dimension.
        /// </summary>
        /// <param name="dimension">The dimension.</param>
        void AddDimension(IDimensionMutableObject dimension);

        /// <summary>
        ///     Adds the dimension.
        /// </summary>
        /// <param name="conceptRef">The concept preference.</param>
        /// <param name="codelistRef">The codelist preference.</param>
        /// <returns>The dimension that was created.</returns>
        IDimensionMutableObject AddDimension(IStructureReference conceptRef, IStructureReference codelistRef);

        /// <summary>
        ///     Adds the group.
        /// </summary>
        /// <param name="group">The group.</param>
        void AddGroup(IGroupMutableObject group);

        /// <summary>
        ///     Adds the primary measure.
        /// </summary>
        /// <param name="conceptRef">The concept preference.</param>
        /// <returns>The primary measure created.</returns>
        IPrimaryMeasureMutableObject AddPrimaryMeasure(IStructureReference conceptRef);

        /// <summary>
        ///     Gets the attribute.
        /// </summary>
        /// <param name="id">The unique identifier.</param>
        /// <returns> Returns the attribute with the given id, or null if there is no match.</returns>
        IAttributeMutableObject GetAttribute(string id);

        /// <summary>
        ///     Gets the dimension.
        /// </summary>
        /// <param name="id">The unique identifier.</param>
        /// <returns>Returns the dimension with the given id, or null if there is no match.</returns>
        IDimensionMutableObject GetDimension(string id);

        /// <summary>
        ///     Removes the component  (dimension or attribute) with the given id
        /// </summary>
        /// <param name="id">The unique identifier.</param>
        /// <returns>this instance</returns>
        IDataStructureMutableObject RemoveComponent(string id);
    }
}