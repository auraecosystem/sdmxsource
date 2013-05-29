// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IMaintainableSuperObject.cs" company="EUROSTAT">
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
//   A Maintainable Object is one that is maintainable by a maintenance agency
//   @author Matt Nelson
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion


    /// <summary>
    /// A Maintainable Object is one that is maintainable by a maintenance agency
    /// </summary>
    public interface IMaintainableSuperObject : INameableSuperObject    
    {
        #region Public Properties

        /// <summary>
        /// Returns the agency id of the agency maintaining this object
        /// </summary>
        string AgencyId { get; }

        /// <summary>
        /// Return a maintainable object
        /// </summary>
        new IMaintainableObject BuiltFrom { get; }

        /// <summary>
        /// Returns the version of this maintainable object
        /// </summary>
        string Version { get; }

        #endregion


        #region Public Methods and Operators

        /// <summary>
        /// Returns true if this maintainable is final
        /// </summary>
        /// <returns>
        /// The boolean
        /// </returns>
        bool IsFinal();

        /// <summary>
        /// TODO
        /// </summary>
        /// <returns>
        /// The boolean
        /// </returns>
        bool IsStub();

        #endregion
    }
}
