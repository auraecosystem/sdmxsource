// -----------------------------------------------------------------------
// <copyright file="IDataQuerySelection.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Data.Query
{
    #region Using directives

    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     A DataQuerySelection represents a single dimension, with one or more code selections for it.
    /// </summary>
    public interface IDataQuerySelection
    {
        /// <summary>
        ///     Gets the component Id that the code selection(s) are for.
        ///     The component Id is either a reference to a dimension or an attribute
        /// </summary>
        /// <value> </value>
        string ComponentId { get; }

        /// <summary>
        ///     Gets a value indicating whether the more then one value exists for this dimension
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        bool HasMultipleValues { get; }

        /// <summary>
        ///     Gets the value of the code that has been selected for the dimension.
        ///     <p />
        ///     If more then one value exists then calling this method will result in a exception.
        ///     Check that hasMultipleValues() returns false before calling this method
        /// </summary>
        /// <value> </value>
        string Value { get; }

        /// <summary>
        ///     Gets all the code values that have been selected for this dimension
        /// </summary>
        /// <value> </value>
        ISet<string> Values { get; }
    }
}