// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IKeyValue.cs" company="EUROSTAT">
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
//   A Dimensions point ties a code and concept together to represent an identifier
//   for an item of data
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Data
{
    #region Using directives

    using System;

    #endregion

    /// <summary>
    ///     A Dimensions point ties a code and concept together to represent an identifier
    ///     for an item of data
    /// </summary>
    public interface IKeyValue : IComparable<IKeyValue>
    {
        #region Public Properties

        /// <summary>
        ///     Gets the code that the value is for
        /// </summary>
        /// <value> </value>
        string Code { get; }

        /// <summary>
        ///     Gets the key (concept/dimension) that this KeyValue is for
        /// </summary>
        /// <value> </value>
        string Concept { get; }

        #endregion
    }
}