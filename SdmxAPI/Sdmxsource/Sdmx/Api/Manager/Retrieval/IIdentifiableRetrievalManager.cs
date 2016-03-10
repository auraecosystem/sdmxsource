// -----------------------------------------------------------------------
// <copyright file="IIdentifiableRetrievalManager.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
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
        ///     The <see cref="T" /> .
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
        ///     The <see cref="T" /> .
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