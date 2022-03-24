// -----------------------------------------------------------------------
// <copyright file="IMeasureListMutableObject.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     The MeasureListMutableObject interface.
    /// </summary>
    public interface IMeasureListMutableObject : IIdentifiableMutableObject
    {
        /// <summary>
        ///     Gets or sets the primary measure.
        ///     Obsolete in SDMX v3.0.0 schema
        /// </summary>
        IPrimaryMeasureMutableObject PrimaryMeasure { get; set; }

        /// <summary>
        /// Gets or sets the list of SDMX measures
        /// Introduced in SDMX v3.0.0 schema
        /// </summary>
        IList<IMeasureMutableObject> Measures { get; set; }
        /// <summary>
        /// Use PrimaryMeasure
        /// </summary>
        bool UsePrimaryMeasure { get; set; }

        /// <summary>
        ///     Adds a measure to the list.
        /// </summary>
        /// <param name="measure">The measure to add.</param>
        void AddMeasure(IMeasureMutableObject measure);
    }
}