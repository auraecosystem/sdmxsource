// -----------------------------------------------------------------------
// <copyright file="IHierarchyMutableObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Reference;

    #endregion

    /// <summary>
    ///     The HierarchyMutableObject interface.
    /// </summary>
    public interface IHierarchyMutableObject : INameableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the child level.
        /// </summary>
        ILevelMutableObject ChildLevel { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether the hierarchy has formal levels
        /// </summary>
        /// <returns>
        ///     true this indicates that the hierarchy has formal levels. In this case, every code should have a level associated with it.
        ///     false this does not have formal levels.  This hierarchy may still have levels, getLevel() may still return a value, the levels are not formal and the call to a code for its level may return null.
        /// </returns>
        bool FormalLevels { get; set; }

        /// <summary>
        ///     Gets the hierarchical code Objects.
        /// </summary>
        IList<ICodeRefMutableObject> HierarchicalCodeObjects { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// The add hierarchical code.
        /// </summary>
        /// <param name="codeRef">
        /// The code ref.
        /// </param>
        void AddHierarchicalCode(ICodeRefMutableObject codeRef);

        #endregion
    }
}