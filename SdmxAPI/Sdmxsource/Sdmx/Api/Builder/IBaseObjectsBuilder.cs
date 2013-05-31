// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IBaseObjectsBuilder.cs" company="EUROSTAT">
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
//   Builds a BaseObjects container from the contents of the SdmxObjects container.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Builder
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.BaseObjects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;

    #endregion

    /// <summary>
    ///     Builds a BaseObjects container from the contents of the SdmxObjects container.
    /// </summary>
    public interface IBaseObjectsBuilder : IBuilder<IObjectsBase, ISdmxObjects>
    {
        #region Public Methods and Operators

        /// <summary>
        /// Builds base objects from the input objects, obtains any additional required objects from the retrieval manager
        /// </summary>
        /// <param name="buildFrom">
        /// The source SDMX Object
        /// </param>
        /// <param name="exitingObjects">
        /// if any base objects exist then they should be passed in here in order to reuse - new objects will be added to this container
        /// </param>
        /// <param name="objectRetrievalManager">The Retrieval Manager
        /// </param>
        /// <returns>
        /// The <see cref="IObjectsBase"/> .
        /// </returns>
        /// <exception cref="SdmxException">
        /// Could not build object
        /// </exception>
        IObjectsBase Build(ISdmxObjects buildFrom, IObjectsBase exitingObjects, ISdmxObjectRetrievalManager objectRetrievalManager);

        #endregion
    }
}