// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICodelistSuperObject.cs" company="EUROSTAT">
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
//   A CodelistSuperObject is a container for codes.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;

    #endregion


    /// <summary>
    /// A CodelistSuperObject is a container for codes.
    /// </summary>
    public interface ICodelistSuperObject : IMaintainableSuperObject
    {
        #region Public Properties

        /// <summary>
        /// Return The CodelistObject that this CodelistSuperObject was built from.
        /// </summary>
        new ICodelistObject BuiltFrom { get; }

        /// <summary>
        /// Returns the codes in this codelist. As codes are hierarchical only the top level codes, with no parents, will be returned.
        /// </summary>
        IList<ICodeSuperObject> Codes { get; }

        #endregion


        #region Public Methods and Operators

        /// <summary>
        /// Iterates through the code hierarchy and returns the ICodeSuperObject that has the same id as that supplied.
        /// </summary>
        /// <param name="id">
        /// The id of an ICodeSuperObject to search for.
        /// </param>
        /// <returns>
        /// The matching ICodeSuperObject or null if there was no match.
        /// </returns>
        ICodeSuperObject GetCodeByValue(string id);

        #endregion

    }
}
