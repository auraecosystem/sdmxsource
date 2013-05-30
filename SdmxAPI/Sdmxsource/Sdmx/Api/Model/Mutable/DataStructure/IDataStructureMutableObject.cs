// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataStructureMutableObject.cs" company="EUROSTAT">
// Copyright (c) 2012 Metadata Technology Ltd.
// All rights reserved. This program and the accompanying materials
// are made available under the terms of the GNU Public License v3.0
// which accompanies this distribution, and is available at
// http://www.gnu.org/licenses/gpl.html
// 
// This file is part of the SDMX Component Library.
// 
// The SDMX Component Library is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// The SDMX Component Library is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with The SDMX Component Library If not, see <http://www.gnu.org/licenses/>.
// 
// Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// <summary>
//   The DataStructureMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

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
        #region Public Properties

        /// <summary>
        ///     Gets or sets the attribute list.
        /// </summary>
        IAttributeListMutableObject AttributeList { get; set; }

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
        ///    Gets or sets the primary measure.
        /// </summary>
        IPrimaryMeasureMutableObject PrimaryMeasure { get; set; }

        #endregion


        #region Public Methods and Operators

        /// <summary>
        /// The add attribute.
        /// </summary>
        /// <param name="attribute">
        /// The attribute.
        /// </param>
        void AddAttribute(IAttributeMutableObject attribute);

        /// <summary>
        /// TODO
        /// </summary>
        /// <param name="conceptRef">
        /// The concept reference
        /// </param>
        /// <param name="codelistRef">
        /// The code list reference
        /// </param>
        /// <returns>
        /// The attribute
        /// </returns>
        IAttributeMutableObject AddAttribute(IStructureReference conceptRef, IStructureReference codelistRef);

        /// <summary>
        /// The add dimension.
        /// </summary>
        /// <param name="dimension">
        /// The dimension.
        /// </param>
        void AddDimension(IDimensionMutableObject dimension);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="conceptRef"></param>
        /// <param name="codelistRef"></param>
        /// <returns></returns>
        IDimensionMutableObject AddDimension(IStructureReference conceptRef, IStructureReference codelistRef);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="conceptRef"></param>
        /// <returns></returns>
        IPrimaryMeasureMutableObject AddPrimaryMeasure(IStructureReference conceptRef);

        /// <summary>
        /// The add group.
        /// </summary>
        /// <param name="group">
        /// The group.
        /// </param>
        void AddGroup(IGroupMutableObject group);

        #endregion
    }
}