// -----------------------------------------------------------------------
// <copyright file="ISuperObjectsBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Builder
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects;

    #endregion

    /// <summary>
    ///     Builds a Super Objects container from the contents of the SdmxObjects container.
    /// </summary>
    public interface ISuperObjectsBuilder : IBuilder<ISuperObjects, ISdmxObjects>
    {
        /// <summary>
        ///     Builds super objects from the input objects, obtains any additional required objects from the retrieval manager
        /// </summary>
        /// <param name="buildFrom">
        ///     The source SDMX Object
        /// </param>
        /// <param name="existingObjects">
        ///     if any super objects exist then they should be passed in here in order to reuse - new objects will be added to this
        ///     container
        /// </param>
        /// <param name="retrievalManager">
        ///     The Retrieval Manager
        /// </param>
        /// <returns>
        ///     The <see cref="ISuperObjects" /> .
        /// </returns>
        /// <exception cref="SdmxException">
        ///     Could not build object
        /// </exception>
        ISuperObjects Build(
            ISdmxObjects buildFrom, 
            ISuperObjects existingObjects, 
            ISdmxObjectRetrievalManager retrievalManager);
    }
}