// -----------------------------------------------------------------------
// <copyright file="IContentConstraintModel.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model
{
    using Org.Sdmxsource.Sdmx.Api.Model.Data;

    /// <summary>
    ///     TODO: Update summary.
    /// </summary>
    public interface IContentConstraintModel
    {
        /// <summary>
        /// Returns true if the key is valid with respect to the constraint
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>True if key is valid</returns>
        bool IsValidKey(IKeyable key);

        /// <summary>
        /// Returns true if the key value pair are valid with respect to the constraint
        /// </summary>
        /// <param name="kv">The key value</param>
        /// <returns>True if is valid key value</returns>
        bool IsValidKeyValue(IKeyValue kv);

        /// <summary>
        /// Returns true if the observation is valid with respect to the constraint
        /// </summary>
        /// <param name="obs">The observation</param>
        /// <returns>True if is valid observation</returns>
        bool IsValidObservation(IObservation obs);
    }
}