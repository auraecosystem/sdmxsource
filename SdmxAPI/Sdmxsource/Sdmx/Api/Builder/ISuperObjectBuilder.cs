// -----------------------------------------------------------------------
// <copyright file="ISuperObjectBuilder.cs" company="EUROSTAT">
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

    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;

    #endregion

    /// <summary>
    ///     Super Object interface for specific super object builder classes, to be built from corresponding plain objects.
    /// </summary>
    /// <typeparam name="TOutput">
    ///     structure super object (to)
    /// </typeparam>
    /// <typeparam name="TInput">
    ///     corresponding object (from)
    /// </typeparam>
    public interface ISuperObjectBuilder<out TOutput, in TInput>
        where TOutput : ISuperObject where TInput : ISdmxObject
    {
        /// <summary>
        ///     Build a super object from a SdmxObject and a corresponding SdmxObjectRetrievalManager (optional) to resolve any
        ///     cross referenced artifacts
        /// </summary>
        /// <param name="buildFrom">
        ///     - the SdmxObject to build from
        /// </param>
        /// <param name="objectRetrievalManager">
        ///     - to resolve any cross referenced artifacts declared by V - the buildFrom argument
        /// </param>
        /// <param name="exitingObjects">
        ///     - can be null if none already exit
        /// </param>
        /// <returns>
        ///     K - the Sdmx super object representation of the SdmxObject argument
        /// </returns>
        TOutput Build(
            TInput buildFrom, 
            ISdmxObjectRetrievalManager objectRetrievalManager, 
            ISuperObjects exitingObjects);
    }
}