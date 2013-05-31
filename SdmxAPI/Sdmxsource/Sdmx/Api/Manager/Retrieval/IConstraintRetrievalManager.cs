// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IConstraintRetrievalManager.cs" company="EUROSTAT">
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
//   The constraint retrieval manager is used to retrieve constraints for the purpose of building a data query.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;

    #endregion

    /// <summary>
    ///     The constraint retrieval manager is used to retrieve constraints for the purpose of building a data query.
    /// </summary>
    public interface IConstraintRetrievalManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Gets a IContentConstraintObject defining the data that is allowed for the IConstrainableObject.
        ///     Will merge constraints attached to the child constrainableObject structures of the input constrainableObject.
        /// </summary>
        /// <param name="constrainableObject">Constrainable Object
        /// </param>
        /// <returns>
        /// The <see cref="IContentConstraintObject"/> .
        /// </returns>
        IContentConstraintObject GetConstraintDefiningAllowedData(IConstrainableObject constrainableObject);

        /// <summary>
        /// Gets a IContentConstraintObject defining the data present for the IConstrainableObject.
        ///     Gets null if no constraint exists.
        /// </summary>
        /// <param name="constrainableObject">Constrainable Object
        /// </param>
        /// <returns>
        /// The <see cref="IContentConstraintObject"/> .
        /// </returns>
        IContentConstraintObject GetContentConstraintDefiningDataPresent(IConstrainableObject constrainableObject);

        #endregion
    }
}