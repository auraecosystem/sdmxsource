// --------------------------------------------------------------------------------------------------------------------
// <copyright file="INameableMutableObject.cs" company="EUROSTAT">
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
//   The NameableMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    #region Using directives

    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     The NameableMutableObject interface.
    /// </summary>
    public interface INameableMutableObject : IIdentifiableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the description.
        /// </summary>
        IList<ITextTypeWrapperMutableObject> Descriptions { get; set; }

        /// <summary>
        ///     Gets the name.
        /// </summary>
        IList<ITextTypeWrapperMutableObject> Names { get; set; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Adds a description, edits the current value if the locale already exists
        /// </summary>
        /// <param name="locale">The locale
        /// </param>
        /// <param name="name">The description name
        /// </param>
        void AddDescription(string locale, string name);

        /// <summary>
        /// Adds a name, edits the current value if the locale already exists
        /// </summary>
        /// <param name="locale">The locale
        /// </param>
        /// <param name="name">The name
        /// </param>
        void AddName(string locale, string name);

        /// <summary>
        /// The get name.
        /// </summary>
        /// <param name="defaultIfNull">
        /// The default if null.
        /// </param>
        /// <returns>
        /// The <see cref="string"/> .
        /// </returns>
        string GetName(bool defaultIfNull);

        #endregion
    }
}