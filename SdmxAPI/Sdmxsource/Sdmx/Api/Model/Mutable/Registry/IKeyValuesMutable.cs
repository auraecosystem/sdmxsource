// -----------------------------------------------------------------------
// <copyright file="IKeyValuesMutable.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The KeyValuesMutable interface.
    /// </summary>
    public interface IKeyValuesMutable : IMutableObject
    {
        /// <summary>
        ///     Gets the cascade.
        /// </summary>
        IList<string> Cascade { get; }

        /// <summary>
        ///     Gets or sets the id.
        /// </summary>
        string Id { get; set; }

        /// <summary>
        ///     Gets the key values.
        /// </summary>
        IList<string> KeyValues { get; }

        /// <summary>
        ///     Gets or sets the time range.
        /// </summary>
        ITimeRangeMutableObject TimeRange { get; set; }

        /// <summary>
        /// The add cascade.
        /// </summary>
        /// <param name="value_ren">The value</param>
        void AddCascade(string value_ren);

        /// <summary>
        /// The add value.
        /// </summary>
        /// <param name="value_ren">The value.</param>
        void AddValue(string value_ren);

        /// <summary>
        /// Is cascade value.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// True if cascade value .
        /// </returns>
        bool IsCascadeValue(string value);
    }
}