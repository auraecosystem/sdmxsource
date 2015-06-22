// -----------------------------------------------------------------------
// <copyright file="IServiceRetrievalManager.cs" company="EUROSTAT">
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