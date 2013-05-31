// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IStructureWorkspace.cs" company="EUROSTAT">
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
//   The structure workspace is built from an input source of SdmxObjects, the workspace provides means to retrieve the contained sdmxObjects,
//   output the contained sdmxObjects in different flavours and also provide a simple mechanism for retrieving subsets.
//   The structure workspace has the concept of what it was created with, and can supply, if given enough information the artifacts that
//   the workspace artifacts cross reference.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model
{
    #region Using directives

    using System.Collections.Generic;
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.BaseObjects;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Util;

    #endregion

    /// <summary>
    ///     The structure workspace is built from an input source of SdmxObjects, the workspace provides means to retrieve the contained sdmxObjects,
    ///     output the contained sdmxObjects in different flavors and also provide a simple mechanism for retrieving subsets.
    ///     The structure workspace has the concept of what it was created with, and can supply, if given enough information the artifacts that
    ///     the workspace artifacts cross reference.
    /// </summary>
    public interface IStructureWorkspace
    {
        #region Public Properties

        /// <summary>
        ///     Gets a map containing identifiable keys against a set of identifiable objects that the
        ///     identifiable key cross references
        /// </summary>
        /// <value> </value>
        IDictionaryOfSets<IIdentifiableObject, IIdentifiableObject> CrossReferences { get; }

        /// <summary>
        ///     Gets the header that was present with the file.
        /// </summary>
        /// <value> </value>
        IHeader Header { get; }

        /// <summary>
        ///     Gets the base objects.
        ///     All the cross-referenced objects must be present for the base objects to be built successfully.
        /// </summary>
        /// <value> </value>
        IObjectsBase BaseObjects { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Gets structure sdmxObjects, if include cross references is set to true then it will also include
        ///     any cross referenced sdmxObjects - if there were no cross references supplied, then an exception will
        ///     be thrown
        /// </summary>
        /// <param name="includeCrossReferences">Cross reference. </param>
        /// <returns>
        /// The <see cref="ISdmxObjects"/> .
        /// </returns>
        ISdmxObjects GetStructureObjects(bool includeCrossReferences);

        /// <summary>
        /// Gets a subset of the workspace, based on the query objects.
        /// </summary>
        /// <param name="query">The query </param>
        /// <returns>
        /// The <see cref="IStructureWorkspace"/> . </returns>
        IStructureWorkspace GetSubsetWorkspace(params IStructureReference[] query);

        /// <summary>
        /// Merges a structure workspace into the current workspace. It will not overwrite duplicates.
        /// </summary>
        /// <param name="workspace">The workspace. </param>
        void MergeWorkspace(IStructureWorkspace workspace);

        /// <summary>
        /// Writes all of the structures in the workspace to the specified OutputStream as a SDMX Structure document
        /// </summary>
        /// <param name="structureType">
        /// The structureType 
        /// </param>
        /// <param name="outputStream">
        /// The stream.
        /// </param>
        /// <param name="includeCrossReferences">
        /// The include Cross References.
        /// </param>
        void WriteStructures(SdmxSchema structureType, Stream outputStream, bool includeCrossReferences);

        #endregion
    }
}