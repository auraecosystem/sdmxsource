// -----------------------------------------------------------------------
// <copyright file="INameableSuperObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base
{
    #region Using directives

    using System.Collections.Generic;
    using System.Globalization;

    #endregion

    /// <summary>
    ///     The NameableObjectBase interface.
    /// </summary>
    public interface INameableSuperObject : IIdentifiableSuperObject
    {
        /// <summary>
        ///     Gets the Description of the Identifiable object for a the default Locale
        /// </summary>
        /// <value> </value>
        /// <value> </value>
        string Description { get; }

        /// <summary>
        ///     Gets the descriptions.
        /// </summary>
        IDictionary<CultureInfo, string> Descriptions { get; }

        /// <summary>
        ///     Gets the Name of the Identifiable object for a the default Locale
        /// </summary>
        /// <value> </value>
        /// <value> </value>
        string Name { get; }

        /// <summary>
        ///     Gets the names.
        /// </summary>
        IDictionary<CultureInfo, string> Names { get; }

        /// <summary>
        ///     Gets the description of the Identifiable Object for the given Locale
        /// </summary>
        /// <param name="loc">
        ///     The locale
        /// </param>
        /// <returns>
        ///     The <see cref="string" /> .
        /// </returns>
        string GetDescription(CultureInfo loc);

        /// <summary>
        ///     Gets the Name of the Identifiable object for a given Locale
        /// </summary>
        /// <param name="loc">
        ///     The locale
        /// </param>
        /// <returns>
        ///     The <see cref="string" /> .
        /// </returns>
        string GetName(CultureInfo loc);
    }
}