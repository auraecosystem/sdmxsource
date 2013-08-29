// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IIdentifiableRetrievalManager.cs" company="Eurostat">
//   Date Created : 2013-04-01
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   // 
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     Retrieves Identifiable structures from ICrossReference
    /// </summary>
    public interface IIdentifiableRetrievalManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Resolves an identifiable reference
        /// </summary>
        /// <param name="crossReference"> Crossreference object
        /// </param>
        /// <returns>
        /// The <see cref="IIdentifiableObject"/> .
        /// </returns>
        /// <exception cref="CrossReferenceException">
        /// if the ICrossReference could not resolve to an IIdentifiableObject
        /// </exception>
        IIdentifiableObject GetIdentifiableObject(ICrossReference crossReference);

        /// <summary>
        /// Resolves an reference to a Object of type T, this will return the Object of the given type, throwing an exception if either the
        ///     Object can not be resolved or if it is not of type T
        /// </summary>
        /// <typeparam name="T"> Generic type prameter. </typeparam>
        /// <param name="crossReference">
        /// Crossreference object
        /// </param>
        /// <param name="structureType">
        /// The structure Type.
        /// </param>
        /// <returns>
        /// The <see cref="T"/> .
        /// </returns>
        /// <exception cref="CrossReferenceException">
        /// if the ICrossReference could not resolve to an IIdentifiableObject
        /// </exception>
        T GetIdentifiableObject<T>(ICrossReference crossReference, Type structureType);

        /// <summary>
        /// Resolves an reference to a Object of type T, this will return the Object of the given type, throwing an exception if e
        ///     Object is not of type T
        /// </summary>
        /// <typeparam name="T">Generic type prameter.
        /// </typeparam>
        /// <param name="crossReference">Structurereference object
        /// </param>
        /// <param name="structureType">
        /// The structure Type.
        /// </param>
        /// <returns>
        /// The <see cref="T"/> .
        /// </returns>
        /// <exception cref="CrossReferenceException">
        /// </exception>
        T GetIdentifiableObject<T>(IStructureReference crossReference, Type structureType);

        #endregion
    }
}