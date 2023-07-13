// -----------------------------------------------------------------------
// <copyright file="IRepresentationMutableObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{   
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;

    #endregion

    /// <summary>
    ///     The RepresentationMutableObject interface.
    /// </summary>
    public interface IRepresentationMutableObject : IMutableObject
    {
        /// <summary>
        ///     Gets or sets the representation.
        /// </summary>
        IStructureReference Representation { get; set; }

        /// <summary>
        ///     Gets or sets the text format.
        /// </summary>
        ITextFormatMutableObject TextFormat { get; set; }

        /// <summary>
        ///     Gets or sets the minimum allowed occurrences for an attribute or measure value in a dataset.
        ///     Introduced in SDMX v3.0.0 schema.
        /// </summary>
        /// <returns>
        ///     the minimum number of a value that must be reported; default is 1
        ///     (<see cref="IAttributeObject.AssignmentStatus"/>)
        /// </returns>
        int? MinOccurs { get; set; }

        /// <summary>
        ///     The maxOccurs attribute indicates the maximum number of values that can be reported for the component.
        ///     Introduced in SDMX v3.0.0 schema.
        ///     When it is larger than 1, then it means that the component values are to reported as an array in the dataset
        /// </summary>
        /// <returns>
        ///     the maximum number of a value that must be reported; default is 1.
        /// </returns>
        IOccurenceObject MaxOccurs { get; set; }
    }
}