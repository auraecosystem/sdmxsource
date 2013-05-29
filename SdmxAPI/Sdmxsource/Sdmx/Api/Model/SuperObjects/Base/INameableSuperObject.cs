// --------------------------------------------------------------------------------------------------------------------
// <copyright file="INameableSuperObject.cs" company="EUROSTAT">
// Copyright (c) 2012 Metadata Technology Ltd.
// All rights reserved. This program and the accompanying materials
// are made available under the terms of the GNU Public License v3.0
// which accompanies this distribution, and is available at
// http://www.gnu.org/licenses/gpl.html
// 
// This file is part of the SDMX Component Library.
// 
// The SDMX Component Library is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// The SDMX Component Library is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with The SDMX Component Library If not, see <http://www.gnu.org/licenses/>.
// 
// Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// <summary>
//   TODO
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System.Globalization;

namespace Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base
{
    #region Using directives

    using System.Collections.Generic;

    #endregion


    /// <summary>
    /// TODO
    /// </summary>
    public interface INameableSuperObject : IIdentifiableSuperObject
    {
        #region Public Properties

        /// <summary>
        ///  Returns the Description of the Identifiable object for a the default Locale
        /// </summary>
        string Description { get; }

        /// <summary>
        /// Returns all the descriptions for each locale, the map is <locale, description>
        /// </summary>
        IDictionary<CultureInfo, string> Descriptions { get; }

        /// <summary>
        /// Returns the Name of the Identifiable object for a the default Locale
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Returns all the names for each locale, the map is <locale, description>
        /// </summary>
        IDictionary<CultureInfo, string> Names { get; }

        #endregion


        #region Public Methods and Operators

        /// <summary>
        /// Returns the description of the Identifiable Object for the given Locale
        /// </summary>
        /// <param name="loc">
        /// The locale
        /// </param>
        /// <returns>
        /// The description
        /// </returns>
        string GetDescription(CultureInfo loc);

        /// <summary>
        /// Returns the Name of the Identifiable object for a given Locale
        /// </summary>
        /// <param name="loc">
        /// The locale
        /// </param>
        /// <returns>
        /// The name
        /// </returns>
        string GetName(CultureInfo loc);

        #endregion
    }
}
