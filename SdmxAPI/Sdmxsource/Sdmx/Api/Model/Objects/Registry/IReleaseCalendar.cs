// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IReleaseCalendar.cs" company="EUROSTAT">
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
//   The ReleaseCalendar interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The ReleaseCalendar interface.
    /// </summary>
    public interface IReleaseCalendar : ISdmxStructure
    {
        #region Public Properties

        /// <summary>
        ///     Gets the offset.
        /// </summary>
        string Offset { get; }

        /// <summary>
        ///     Gets the periodicity.
        /// </summary>
        string Periodicity { get; }

        /// <summary>
        ///     Gets the tolerance.
        /// </summary>
        string Tolerance { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        ///     The create mutable object.
        /// </summary>
        /// <returns>
        ///     The <see cref="IReleaseCalendarMutableObject" /> .
        /// </returns>
        IReleaseCalendarMutableObject CreateMutableObject();

        #endregion
    }
}