// -----------------------------------------------------------------------
// <copyright file="IRelatedStructuresMutableObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The RelatedStructuresMutableObject interface.
    /// </summary>
    public interface IRelatedStructuresMutableObject : IMutableObject
    {
        /// <summary>
        ///     Gets  the category scheme reference
        /// </summary>
        IList<IStructureReference> CategorySchemeRef { get; }

        /// <summary>
        ///     Gets the concept scheme reference
        /// </summary>
        IList<IStructureReference> ConceptSchemeRef { get; }

        /// <summary>
        ///     Gets the data structure reference
        /// </summary>
        IList<IStructureReference> DataStructureRef { get; }

        /// <summary>
        ///     Gets the hierarchical codelist reference
        /// </summary>
        IList<IStructureReference> HierCodelistRef { get; }

        /// <summary>
        ///     Gets the metadata structure reference
        /// </summary>
        IList<IStructureReference> MetadataStructureRef { get; }

        /// <summary>
        ///     Gets the organization scheme reference
        /// </summary>
        IList<IStructureReference> OrgSchemeRef { get; }
    }
}