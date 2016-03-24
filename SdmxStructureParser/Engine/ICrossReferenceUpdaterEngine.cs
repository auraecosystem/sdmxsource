// -----------------------------------------------------------------------
// <copyright file="ICrossReferenceUpdaterEngine.cs" company="EUROSTAT">
//   Date Created : 2016-03-15
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxStructureParser.
//     SdmxStructureParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxStructureParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureParser.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Engine
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    /// A common interface for cross-reference updates. 
    /// </summary>
    /// <typeparam name="T">
    ///     The Maintainable Object
    /// </typeparam>
    public interface ICrossReferenceUpdaterEngine<T>
        where T : IMaintainableObject
    {
        /// <summary>
        ///     Updates the maintainable (T) by altering any references that exist in the key of the updateReferences Map, to the
        ///     corresponding value in the Map, the version
        ///     of the maintainable is also changed to the newVersionNumber.
        /// </summary>
        /// <param name="maintainable">
        ///     The maintainable to alter
        /// </param>
        /// <param name="updateReferences">
        ///     The references from/to map
        /// </param>
        /// <param name="newVersionNumber">
        ///     The version number to give the new maintainable.
        /// </param>
        /// <returns>
        ///     The <typeparamref name="T" /> newly created maintainable.
        /// </returns>
        T UpdateReferences(
            T maintainable, 
            IDictionary<IStructureReference, IStructureReference> updateReferences, 
            string newVersionNumber);
    }
}