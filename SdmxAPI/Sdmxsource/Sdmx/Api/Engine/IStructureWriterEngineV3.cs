// -----------------------------------------------------------------------
// <copyright file="IStructureWriterEngineV3.cs" company="EUROSTAT">
//   Date Created : 2022-01-07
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
namespace Org.Sdmxsource.Sdmx.Api.Engine
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     Classes that support this interface can write one or many structures.
    ///     <p />
    ///     The location and format that the structures are written to and in, are implementation dependent.
    /// </summary>
    public interface IStructureWriterEngineV3 : IStructureWriterEngine
    {
        /// <summary>
        ///     Writes the @maintainableObject out to the output location in the format specified by the implementation
        /// </summary>
        /// <param name="maintainableObject">
        ///     The maintainableObject.
        /// </param>
        /// <param name="appVersion">
        ///     The app version
        /// </param>
        /// <param name="appId">
        ///     The app Id
        /// </param>
        // FIXME appVersion is SDMXRI/Conv business not SdmxSource
        void WriteStructure(IMaintainableObject maintainableObject, string appVersion, string appId);

        /// <summary>
        ///     Writes the sdmxObjects to the output location in the format specified by the implementation
        /// </summary>
        /// <param name="sdmxObjects">
        ///     SDMX objects
        /// </param>
        /// <param name="appVersion">
        ///     The app version
        /// </param>
        /// <param name="appId">
        ///     The app Id
        /// </param>
        // FIXME appVersion is SDMXRI/Conv business not SdmxSource
        void WriteStructures(ISdmxObjects sdmxObjects, string appVersion, string appId);

        /// <summary>
        /// Closes the writer
        /// </summary>
        void Close();
    }
}