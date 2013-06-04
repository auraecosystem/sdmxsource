// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SubscriptionType.cs" company="EUROSTAT">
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
//   The subscription type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Constants
{
    /// <summary>
    ///     The subscription type.
    /// </summary>
    public enum SubscriptionType
    {
        /// <summary>
        ///     The data registration.
        /// </summary>
        DataRegistration, 

        /// <summary>
        ///     The metadata registration.
        /// </summary>
        MetadataRegistration, 

        /// <summary>
        ///     The structure.
        /// </summary>
        Structure
    }

    /// <summary>
    ///     The subscription Object constants.
    /// </summary>
    public static class SubscriptionBeanConstants
    {
        #region Constants

        /// <summary>
        ///     The wildcard.
        /// </summary>
        public const string Wildcard = "%";

        #endregion
    }
}