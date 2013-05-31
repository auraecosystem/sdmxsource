// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IServiceRetrievalManager.cs" company="EUROSTAT">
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
//   Gives the ability to retrieve the structure, or the service Uri for the application, allowing Objects to be built as a stub
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     Gives the ability to retrieve the structure, or the service Uri for the application, allowing Objects to be built as a stub
    /// </summary>
    public interface IServiceRetrievalManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Creates a stub @object from the given maintainable artefact
        /// </summary>
        /// <param name="maintainableObject"> Maintainable Object
        /// </param>
        /// <returns>
        /// The <see cref="IMaintainableObject"/> .
        /// </returns>
        IMaintainableObject CreateStub(IMaintainableObject maintainableObject);

        /// <summary>
        /// Gets the Uri to obtain structures from, this will be either a service Uri
        /// </summary>
        /// <param name="maintainableObject">
        /// The maintainableObject.
        /// </param>
        /// <returns>
        /// The <see cref="ArtefactUrl"/> .
        /// </returns>
        ArtefactUrl GetStructureOrServiceUrl(IMaintainableObject maintainableObject);

        #endregion
    }
}