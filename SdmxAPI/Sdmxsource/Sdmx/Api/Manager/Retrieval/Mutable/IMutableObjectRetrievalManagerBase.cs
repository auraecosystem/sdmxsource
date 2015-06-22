// -----------------------------------------------------------------------
// <copyright file="IMutableObjectRetrievalManagerBase.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2015 by the European Commission, represented by Eurostat. 
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxAPI.
// 
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Mutable
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     This interface is reponsible for providing methods to Retrieve Mutable varients of the BaseObjects
    /// </summary>
    public interface IMutableObjectRetrievalManagerBase
    {
        // TODO FINISH INTERFACE    
        #region Public Methods and Operators

        /// <summary>
        /// Gets a single HierarchicalCodelistBaseObjectsExternal, this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <returns>
        /// The <see cref="IHierarchicalCodelistMutableObjectBase"/> .
        /// </returns>
        IHierarchicalCodelistMutableObjectBase GetHierarchicCodeListObjectBase(IMaintainableRefObject xref);

        #endregion
    }
}