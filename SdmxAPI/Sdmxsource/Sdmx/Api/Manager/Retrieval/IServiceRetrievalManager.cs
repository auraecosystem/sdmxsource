// -----------------------------------------------------------------------
// <copyright file="IServiceRetrievalManager.cs" company="EUROSTAT">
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

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     Gives the ability to retrieve the structure, or the service Uri for the application, allowing Objects to be built
    ///     as a stub
    /// </summary>
    public interface IServiceRetrievalManager
    {
        /// <summary>
        ///     Creates a stub @object from the given maintainable artefact
        /// </summary>
        /// <param name="maintainableObject">
        ///     Maintainable Object
        /// </param>
        /// <returns>
        ///     The <see cref="IMaintainableObject" /> .
        /// </returns>
        IMaintainableObject CreateStub(IMaintainableObject maintainableObject);

        /// <summary>
        ///     Gets the Uri to obtain structures from, this will be either a service Uri
        /// </summary>
        /// <param name="maintainableObject">
        ///     The maintainableObject.
        /// </param>
        /// <returns>
        ///     The <see cref="ArtefactUrl" /> .
        /// </returns>
        ArtefactUrl GetStructureOrServiceUrl(IMaintainableObject maintainableObject);
    }
}