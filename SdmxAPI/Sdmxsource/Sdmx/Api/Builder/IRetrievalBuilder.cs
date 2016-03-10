// -----------------------------------------------------------------------
// <copyright file="IRetrievalBuilder.cs" company="EUROSTAT">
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

    #endregion

    /// <summary>
    ///     Any Classes implementing this interface are capable of building an object of one type <typeparamref name="TK" />
    ///     from an object of another type <typeparamref name="TV" />, using a given Object retrieval manager
    /// </summary>
    /// <typeparam name="TK">
    ///     - The type of object that gets built by the builder
    /// </typeparam>
    /// <typeparam name="TV">
    ///     - The type of object that the builder requires to build the object from
    /// </typeparam>
    public interface IRetrievalBuilder<out TK, in TV>
    {
        /// <summary>
        ///     Builds an object of type <typeparamref name="TK" /> from an Object of type <typeparamref name="TV" />, using a
        ///     given structure retrieval manager
        /// </summary>
        /// <param name="buildFrom">
        ///     An Object to build the output object from
        /// </param>
        /// <param name="sdmxObjectRetrievalManager">
        ///     to use to build Object references
        /// </param>
        /// <returns>
        ///     Object of type <typeparamref name="TK" />
        /// </returns>
        /// <exception cref="SdmxException">
        ///     - If anything goes wrong during the build process
        /// </exception>
        TK Build(TV buildFrom, ISdmxObjectRetrievalManager sdmxObjectRetrievalManager);
    }
}