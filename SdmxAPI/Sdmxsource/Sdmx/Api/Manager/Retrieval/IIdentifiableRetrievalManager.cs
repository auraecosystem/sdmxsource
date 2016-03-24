// -----------------------------------------------------------------------
// <copyright file="IIdentifiableRetrievalManager.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     Retrieves Identifiable structures from ICrossReference
    /// </summary>
    public interface IIdentifiableRetrievalManager
    {
        /// <summary>
        ///     Returns the agency with the given Id, if the Agency is a child of another Agency (other then SDMX), then it should
        ///     be a dot separated id, for
        ///     example DEMO.SUBDEMO
        /// </summary>
        /// <param name="id">The unique identifier.</param>
        /// <returns>agency, or null if none could be found with the supplied id</returns>
        IAgency GetAgency(string id);

        /// <summary>
        ///     Resolves an identifiable reference
        /// </summary>
        /// <param name="crossReference">
        ///     Cross-reference object
        /// </param>
        /// <returns>
        ///     The <see cref="IIdentifiableObject" /> .
        /// </returns>
        /// <exception cref="CrossReferenceException">
        ///     if the ICrossReference could not resolve to an IIdentifiableObject
        /// </exception>
        IIdentifiableObject GetIdentifiableObject(ICrossReference crossReference);

        /// <summary>
        ///     Resolves an reference to a Object of type T, this will return the Object of the given type, throwing an exception
        ///     if either the
        ///     Object can not be resolved or if it is not of type T
        /// </summary>
        /// <typeparam name="T"> Generic type parameter. </typeparam>
        /// <param name="crossReference">
        ///     Cross-reference object
        /// </param>
        /// <returns>
        ///     The <typeparamref name="T"/>
        /// </returns>
        /// <exception cref="CrossReferenceException">
        ///     if the ICrossReference could not resolve to an IIdentifiableObject
        /// </exception>
        T GetIdentifiableObject<T>(ICrossReference crossReference);

        /// <summary>
        ///     Resolves an reference to a Object of type T, this will return the Object of the given type, throwing an exception
        ///     if e
        ///     Object is not of type T
        /// </summary>
        /// <typeparam name="T">
        ///     Generic type parameter.
        /// </typeparam>
        /// <param name="crossReference">
        ///     Structure-reference object
        /// </param>
        /// <returns>
        ///     The <typeparamref name="T"/>
        /// </returns>
        /// <exception cref="SdmxReferenceException">
        ///     if the ICrossReference could not resolve to an IIdentifiableObject
        /// </exception>
        T GetIdentifiableObject<T>(IStructureReference crossReference);

        /// <summary>
        ///     Gets the identifiable objects.
        /// </summary>
        /// <typeparam name="T">The type of the identifiable objects to return.</typeparam>
        /// <param name="structureReference">The structure reference.</param>
        /// <returns>
        ///     Returns a set of identifiable objects that match the structure reference, which may be a full or partial
        ///     reference to a maintainable or identifiable
        /// </returns>
        ISet<T> GetIdentifiableObjects<T>(IStructureReference structureReference) where T : IIdentifiableObject;
    }
}