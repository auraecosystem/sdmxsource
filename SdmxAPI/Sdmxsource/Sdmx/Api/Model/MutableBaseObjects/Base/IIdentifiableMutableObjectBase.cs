// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IIdentifiableMutableObjectBase.cs" company="EUROSTAT">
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
//   An Identifiable Object is one which can be identified uniquely with a URN.
//   <p />
//   An identifiable also has other attributes such as name and description
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.Base
{
    using System;

    /// <summary>
    ///     An Identifiable Object is one which can be identified uniquely with a URN.
    ///     <p />
    ///     An identifiable also has other attributes such as name and description
    /// </summary>
    public interface IIdentifiableMutableObjectBase : IAnnotableMutableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the Id of the Identifiable Object
        /// </summary>
        /// <returns> </returns>
        string Id { get; set; }

        /// <summary>
        ///     Gets or sets the URN of the Identifiable Object
        /// </summary>
        /// <returns> </returns>
         Uri Urn { get; set; }

        #endregion
    }
}