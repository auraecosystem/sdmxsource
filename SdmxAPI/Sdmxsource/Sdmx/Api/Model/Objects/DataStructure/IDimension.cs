// -----------------------------------------------------------------------
// <copyright file="IDimension.cs" company="EUROSTAT">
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

    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    /// Represents an SDMX Dimensions in a Data Structure.
    /// <p />
    /// Each break down described above is an example of a dimension, which links semantic with coded/uncoded values.
    /// <p />
    /// A dimension defines the semantic using a (<c>IConceptObject</c>, and the representation using either (
    /// <c>ICodelistObject</c>
    /// a <c>ITextFormat</c> or just free text)
    /// </summary>
    /// <seealso cref="Org.Sdmxsource.Sdmx.Api.Model.Objects.Base.IComponent" />
    /// <seealso cref="System.IComparable{Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure.IDimension}" />
    public interface IDimension : IComponent, IComparable<IDimension>
    {
        /// <summary>
        ///     Gets cross references to the concept(s) that are defining the role of this dimension. The list is a copy of the
        ///     underlying list.
        ///     <p />
        ///     Gets an empty list if there are no concept roles defined,
        /// </summary>
        /// <value> </value>
        IList<ICrossReference> ConceptRole { get; }

        /// <summary>
        ///     Gets a value indicating whether the dimension is the frequency dimension.
        ///     <p />
        ///     <b>NOTE :</b> This is mutually exclusive with isMeasureDimension() and isTimeDimension().
        /// </summary>
        /// <value> </value>
        bool FrequencyDimension { get; }

        /// <summary>
        ///     Gets a value indicating whether the dimension is the measure dimension.
        ///     <p />
        ///     <b>NOTE :</b> This is mutually exclusive with isFrequencyDimension() and isTimeDimension().
        /// </summary>
        /// <value> </value>
        bool MeasureDimension { get; }

        /// <summary>
        ///     Gets the index of this dimension in the dimension list
        /// </summary>
        /// <value> </value>
        int Position { get; }

        /// <summary>
        ///     Gets a value indicating whether the dimension is the time dimension.
        ///     <p />
        ///     <b>NOTE :</b> This is mutually exclusive with isFrequencyDimension() and isMeasureDimension().
        /// </summary>
        /// <value> </value>
        bool TimeDimension { get; }

        // $$$ string TIME_DIMENSION_FIXED_ID = "TIME_PERIOD";
    }
}