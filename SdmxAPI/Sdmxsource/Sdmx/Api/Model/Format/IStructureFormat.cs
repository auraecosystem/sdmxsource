// -----------------------------------------------------------------------
// <copyright file="IStructureFormat.cs" company="">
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
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Format
{

    using Org.Sdmxsource.Sdmx.Api.Constants;

    /// <summary>
    /// IStructureFormat is an Interface which wrappers a strongly typed and non-extensible <see cref="DataType"/> enumeration.  The purpose of the wrapper is to
    /// allow for additional implementations to be provided which may describe non-sdmx formats which are not supported by the <see cref="DataType"/> enum.
    /// </summary>
    public interface IStructureFormat
    {
        /// <summary>
        /// Gets the SDMX Structure Output Type that this interface is describing.
        /// If this is not describing an SDMX message then this will return null and the implementation class will be expected to expose additional methods
        /// to describe the output format
        /// </summary>
        StructureOutputFormat SdmxOutputFormat { get; }
    }
}
