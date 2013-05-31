// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICodeRefMutableObject.cs" company="EUROSTAT">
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
//   The CodeRefMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Reference
{
    #region Using directives

    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The CodeRefMutableObject interface.
    /// </summary>
    public interface ICodeRefMutableObject : IIdentifiableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the code id.
        /// </summary>
        string CodeId { get; set; }

        /// <summary>
        ///     Gets or sets the code reference.
        /// </summary>
        IStructureReference CodeReference { get; set; }

        /// <summary>
        ///     Gets the code refs.
        /// </summary>
        IList<ICodeRefMutableObject> CodeRefs { get; }

        /// <summary>
        ///     Gets or sets the codelist alias ref.
        /// </summary>
        string CodelistAliasRef { get; set; }

        /// <summary>
        ///     Gets or sets the level reference.
        /// </summary>
        string LevelReference { get; set; }

        /// <summary>
        ///     Gets or sets the valid from.
        /// </summary>
        DateTime ValidFrom { get; set; }

        /// <summary>
        ///     Gets or sets the valid to.
        /// </summary>
        DateTime ValidTo { get; set; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// The add code ref.
        /// </summary>
        /// <param name="codeRef">
        /// The code ref.
        /// </param>
        void AddCodeRef(ICodeRefMutableObject codeRef);

        #endregion
    }
}