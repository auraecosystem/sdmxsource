// -----------------------------------------------------------------------
// <copyright file="ICrossSectionalDataStructureObject.cs" company="EUROSTAT">
//   Date Created : 2016-03-15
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     A Cross Sectional Data Structure extends DataStructure by adding cross sectional information as it was modeled in
    ///     SDMX Version 2.0
    /// </summary>
    public interface ICrossSectionalDataStructureObject : IDataStructureObject
    {
        /// <summary>
        ///     Gets a list of the cross sectional measures
        /// </summary>
        /// <value> </value>
        IList<ICrossSectionalMeasure> CrossSectionalMeasures { get; }

        /// <summary>
        ///     Gets a representation of itself in a @object which can be modified, modifications to the mutable @object
        ///     are not reflected in the instance of the IMaintainableObject.
        /// </summary>
        /// <value> </value>
        new ICrossSectionalDataStructureMutableObject MutableInstance { get; }

        /// <summary>
        ///     Get the cross sectional measures that the attribute is linked to, returns an empty list if there is no cross
        ///     sectional measures
        ///     defined by the attribute.
        /// </summary>
        /// <param name="attribute">
        ///     The attribute.
        /// </param>
        /// <returns>
        ///     The <see cref="IList{T}" /> .
        /// </returns>
        IList<ICrossSectionalMeasure> GetAttachmentMeasures(IAttributeObject attribute);

        /// <summary>
        ///     Gets the codelist reference for the dimension with the given id
        /// </summary>
        /// <param name="dimensionId">
        ///     The dimension Id.
        /// </param>
        /// <returns>
        ///     The <see cref="ICrossReference" /> .
        /// </returns>
        ICrossReference GetCodelistForMeasureDimension(string dimensionId);

        /// <summary>
        ///     The get cross sectional attach data set.
        /// </summary>
        /// <param name="returnOnlyIfLowestLevel">
        ///     The return only if lowest level.
        /// </param>
        /// <param name="returnEnumTypes">
        ///     The return enumeration types.
        /// </param>
        /// <returns>
        ///     The <see cref="IList{T}" /> .
        /// </returns>
        IList<IComponent> GetCrossSectionalAttachDataSet(
            bool returnOnlyIfLowestLevel, 
            params SdmxStructureType[] returnEnumTypes);

        /// <summary>
        ///     The get cross sectional attach group.
        /// </summary>
        /// <param name="returnOnlyIfLowestLevel">
        ///     The return only if lowest level.
        /// </param>
        /// <param name="returnEnumTypes">
        ///     The return enumeration types.
        /// </param>
        /// <returns>
        ///     The <see cref="IList{T}" /> .
        /// </returns>
        IList<IComponent> GetCrossSectionalAttachGroup(
            bool returnOnlyIfLowestLevel, 
            params SdmxStructureType[] returnEnumTypes);

        /// <summary>
        ///     The get cross sectional attach observation.
        /// </summary>
        /// <param name="returnEnumTypes">
        ///     The return enumeration types.
        /// </param>
        /// <returns>
        ///     The <see cref="IList{T}" /> .
        /// </returns>
        IList<IComponent> GetCrossSectionalAttachObservation(params SdmxStructureType[] returnEnumTypes);

        /// <summary>
        ///     The get cross sectional attach section.
        /// </summary>
        /// <param name="returnOnlyIfLowestLevel">
        ///     The return only if lowest level.
        /// </param>
        /// <param name="returnEnumTypes">
        ///     The return enumeration types.
        /// </param>
        /// <returns>
        ///     The <see cref="IList{T}" /> .
        /// </returns>
        IList<IComponent> GetCrossSectionalAttachSection(
            bool returnOnlyIfLowestLevel, 
            params SdmxStructureType[] returnEnumTypes);

        /// <summary>
        ///     Gets the cross sectional measure with the given id.
        ///     <p />
        ///     Gets null if no measure is found with the id.
        /// </summary>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <returns>
        ///     The <see cref="ICrossSectionalMeasure" /> .
        /// </returns>
        ICrossSectionalMeasure GetCrossSectionalMeasure(string id);

        /// <summary>
        ///     Gets a value indicating whether the the given dimension is to be treated as the measure dimension
        /// </summary>
        /// <param name="dim">
        ///     Dimensions object
        /// </param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        bool IsMeasureDimension(IDimension dim);
    }
}