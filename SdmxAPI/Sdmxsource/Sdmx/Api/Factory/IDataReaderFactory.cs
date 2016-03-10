// -----------------------------------------------------------------------
// <copyright file="IDataReaderFactory.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Factory
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Util;

    /// <summary>
    ///     Creates <see cref="IDataReaderEngine" /> from Source data, DataStructure (or
    ///     <see cref="ISdmxObjectRetrievalManager" /> used to get DataStructure(s))
    /// </summary>
    public interface IDataReaderFactory
    {
        /// <summary>
        ///     Obtains a DataReaderEngine that is capable of reading the data which is exposed via the ReadableDataLocation
        /// </summary>
        /// <param name="sourceData">The source data, giving access to an InputStream of the data.</param>
        /// <param name="dsd">The Data Structure Definition, describes the data in terms of the dimensionality.</param>
        /// <param name="dataflow">The dataflow (optional). Provides further information about the data.</param>
        /// <returns>The <see cref="IDataReaderEngine" />; otherwise null if the <paramref name="sourceData" /> cannot be read.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="sourceData" /> is null -or- <paramref name="dsd" /> is null</exception>
        IDataReaderEngine GetDataReaderEngine(
            IReadableDataLocation sourceData, 
            IDataStructureObject dsd, 
            IDataflowObject dataflow);

        /// <summary>
        ///     Obtains a DataReaderEngine that is capable of reading the data which is exposed via the ReadableDataLocation
        /// </summary>
        /// <param name="sourceData">
        ///     The source data, giving access to an InputStream of the data.
        /// </param>
        /// <param name="retrievalManager">
        ///     The retrieval Manager. It is used to obtain the <see cref="IDataStructureObject" /> that describe the data.
        /// </param>
        /// <returns>
        ///     The <see cref="IDataReaderEngine" />; otherwise null if the <paramref name="sourceData" /> cannot be read.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="sourceData" /> is null -or- <paramref name="retrievalManager" /> is null
        /// </exception>
        IDataReaderEngine GetDataReaderEngine(
            IReadableDataLocation sourceData, 
            ISdmxObjectRetrievalManager retrievalManager);
    }
}