// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IAgency.cs" company="EUROSTAT">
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
//   Represents an SDMX Agency
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    /// <summary>
    ///     Represents an SDMX Agency
    /// </summary>
    public interface IAgency : IOrganisation
    {
        #region Public Properties

        /// <summary>
        ///     Gets the id of the agency scheme concatenated with the id of the agency, for all agencies that are not in the default scheme.
        ///     If an Agency is in the default scheme, this method will just return the agencies' id.
        /// </summary>
        /// <value> </value>
        string FullId { get; }

        /// <summary>
        /// Gets the Maintainable Parent
        /// </summary>
        IAgencyScheme GetMaintainableParent { get; }

        #endregion
    }
}