// -----------------------------------------------------------------------
// <copyright file="IObjectQueryMetadata.cs" company="EUROSTAT">
//   Date Created : 2021-08-17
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
using Org.Sdmxsource.Sdmx.Api.Constants;

namespace Org.Sdmxsource.Sdmx.Api.Model.Query
{
    /// <summary>
    ///     Contains information about a query.
    /// </summary>
    public interface IObjectQueryMetadata
    {
        /// <summary>
        ///     Gets a value indicating whether this is a query for all of the latest versions of the given artefacts
        /// </summary>
        bool IsReturnLatest { get; }

        /// <summary>
        ///     Gets a value indicating whether this is a query for all of the stable versions of the given artefacts
        /// </summary>
        bool IsReturnStable { get; }

        /// <summary>
        ///     Gets a value indicating whether is a query that may return stub artefacts.
        /// </summary>
        bool IsReturnStub { get; }

        /// <summary>
        /// The structure format for the data request
        /// </summary>
        StructureOutputFormatEnumType StructureReferenceFormat { get; }
    }
}