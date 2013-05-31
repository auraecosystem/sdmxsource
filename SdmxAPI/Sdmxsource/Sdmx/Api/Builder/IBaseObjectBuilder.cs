// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IBaseObjectBuilder.cs" company="EUROSTAT">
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
//   Base interface for specific base objects builder classes, to be built from corresponding plain objects.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Builder
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.BaseObjects;
    using Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    /// Base interface for specific base object builder classes, to be built from corresponding plain objects.
    /// </summary>
    /// <typeparam name="TK">
    /// structure base object (to)
    /// </typeparam>
    /// <typeparam name="TV">
    /// corresponding object (from)
    /// </typeparam>
    public interface IBaseObjectBuilder<out TK, in TV>
        where TK : IObjectBase where TV : ISdmxObject
    {
        #region Public Methods and Operators

        /// <summary>
        /// Build a BaseObject from a SdmxObject and a corresponding SdmxObjectRetrievalManager (optional) to resolve any cross referenced artifacts
        /// </summary>
        /// <param name="buildFrom">
        /// - the SdmxObject to build from
        /// </param>
        /// <param name="objectRetrievalManager">
        /// - to resolve any cross referenced artifacts declared by V - the buildFrom argument
        /// </param>
        /// <param name="exitingObjects">
        /// - can be null if none already exit
        /// </param>
        /// <returns>
        /// K - the Sdmx base object representation of the SdmxObject argument
        /// </returns>
        TK Build(TV buildFrom, ISdmxObjectRetrievalManager objectRetrievalManager, IObjectsBase exitingObjects);

        #endregion
    }
}