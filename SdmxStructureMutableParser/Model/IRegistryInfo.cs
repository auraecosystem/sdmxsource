// -----------------------------------------------------------------------
// <copyright file="IRegistryInfo.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2015 by the European Commission, represented by Eurostat. 
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxStructureMutableParser.
// 
//     SdmxStructureMutableParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxStructureMutableParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureMutableParser.  If not, see <http://www.gnu.org/licenses/>.
//     
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Estat.Sri.SdmxStructureMutableParser.Model
{
    using Org.Sdmxsource.Sdmx.Api.Model.Header;

    /// <summary>
    ///     The RegistryInfo interface.
    /// </summary>
    public interface IRegistryInfo
    {
        #region Public Properties

        /// <summary>
        ///     Gets a value indicating whether the <see cref="QueryStructureRequest" /> is set.
        /// </summary>
        bool HasQueryStructureRequest { get; }

        /// <summary>
        ///     Gets a value indicating whether the <see cref="QueryStructureResponse" /> is set.
        /// </summary>
        bool HasQueryStructureResponse { get; }

        /// <summary>
        ///     Gets or sets the header.
        /// </summary>
        IHeader Header { get; set; }

        /// <summary>
        ///     Gets or sets the query structure request info.
        /// </summary>
        IQueryStructureRequestInfo QueryStructureRequest { get; set; }

        /// <summary>
        ///     Gets or sets the query structure response info.
        /// </summary>
        IQueryStructureResponseInfo QueryStructureResponse { get; set; }

        #endregion
    }
}