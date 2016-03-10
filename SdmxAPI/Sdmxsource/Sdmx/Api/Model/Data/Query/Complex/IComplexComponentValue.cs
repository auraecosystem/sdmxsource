// -----------------------------------------------------------------------
// <copyright file="IComplexComponentValue.cs" company="EUROSTAT">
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

    using Org.Sdmxsource.Sdmx.Api.Constants;

    #endregion

    /// <summary>
    /// It models the dimension or attribute or primary measure or time value for which data is requested.
    /// The value of the component is accompanied by the operator to apply to the string value.
    /// </summary>
    public interface IComplexComponentValue
    {
        /// <summary>
        ///     Gets the operator to apply.
        /// </summary>
        OrderedOperator OrderedOperator { get; }

        /// <summary>
        ///     Gets the operator to apply. Does not concern a dimension or time value
        /// </summary>
        TextSearch TextSearchOperator { get; }

        /// <summary>
        ///     Gets the value of the dimension or attribute
        /// </summary>
        string Value { get; }
    }
}