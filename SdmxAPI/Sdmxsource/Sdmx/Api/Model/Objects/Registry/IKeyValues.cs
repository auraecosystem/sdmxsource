// -----------------------------------------------------------------------
// <copyright file="IKeyValues.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     Represents an SDMX IKeyValues as defined in a SDMX ContentConstraint
    /// </summary>
    public interface IKeyValues : ISdmxStructure
    {
        /// <summary>
        ///     Gets the cascade values.
        /// </summary>
        /// <value>
        ///     Returns a list of all the values which are cascade values
        /// </value>
        IList<string> CascadeValues { get; }

        /// <summary>
        ///     Gets the identifier of the component that the values are for
        /// </summary>
        /// <value> </value>
        string Id { get; }

        /// <summary>
        ///     Gets the time range that is being constrained, this is mutually exclusive with the <see cref="Values" />
        /// </summary>
        /// <value> </value>
        ITimeRange TimeRange { get; }

        /// <summary>
        ///     Gets a copy of the list of the allowed / disallowed values in the constraint.
        ///     <p />
        ///     This is mutually exclusive with the <see cref="TimeRange" /> method, and will return an empty list if
        ///     <see cref="TimeRange" /> returns a non-null value
        /// </summary>
        /// <value> </value>
        IList<string> Values { get; }

        /// <summary>
        ///     Where the values are coded, and the codes have child codes, if a value if to be cascaded, then include all the
        ///     child
        ///     codes in the constraint for inclusion / exclusion
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        ///     true if the value is set to be cascaded
        /// </returns>
        bool IsCascadeValue(string value);
    }
}