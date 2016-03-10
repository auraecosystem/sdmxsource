// -----------------------------------------------------------------------
// <copyright file="ICrossSectionalDataStructureObject.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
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