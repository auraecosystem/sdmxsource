// -----------------------------------------------------------------------
// <copyright file="IComplexDataQuerySelection.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex
{
    #region Using directives

    using System;
    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     It represents a single component (dimension or attribute),
    ///         with one or more code selections for it along with an operator.
    /// </summary>
    public interface IComplexDataQuerySelection : IDisposable
    {
        /// <summary>
        ///     Gets the component Id that the code selection(s) are for.  The component Id is either a reference to a
        ///     dimension
        ///     or an attribute
        /// </summary>
        string ComponentId { get; }

        /// <summary>
        ///     Gets the component value of the code that has been selected for the component.
        ///     <p />
        ///     If more then one value exists then calling this method will result in a exception.
        ///     Check that hasMultipleValues() returns false before calling this method
        /// </summary>
        IComplexComponentValue Value { get; }

        /// <summary>
        ///     Gets all the code values that have been selected for this component
        /// </summary>
        ISet<IComplexComponentValue> Values { get; }

        /// <summary>
        ///     Returns true if more then one value exists for this component
        /// </summary>
        /// <returns>
        ///     The boolean
        /// </returns>
        bool HasMultipleValues();
    }
}