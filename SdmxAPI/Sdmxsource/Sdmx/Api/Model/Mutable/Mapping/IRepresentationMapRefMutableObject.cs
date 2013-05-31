// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IRepresentationMapRefMutableObject.cs" company="EUROSTAT">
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
//   The RepresentationMapRefMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The RepresentationMapRefMutableObject interface.
    /// </summary>
    public interface IRepresentationMapRefMutableObject : IMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the codelist map.
        /// </summary>
        IStructureReference CodelistMap { get; set; }

        /// <summary>
        ///     Gets or sets the to text format.
        /// </summary>
        ITextFormatMutableObject ToTextFormat { get; set; }

        /// <summary>
        ///     Gets or sets the to value type.
        /// </summary>
        ToValue ToValueType { get; set; }

        /// <summary>
        ///     Gets the value mappings.
        /// </summary>
        IDictionary<string, string> ValueMappings { get; }

        #endregion
    }
}