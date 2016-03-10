// -----------------------------------------------------------------------
// <copyright file="IReadableDataLocation.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Util
{
    #region Using directives

    using System;
    using System.IO;

    #endregion

    /// <summary>
    ///     ReadableDataLocation is capable of reading and re-reading the same source of data many times
    /// </summary>
    /// <example>
    ///     A sample implementation in C# of <see cref="IReadableDataLocation" />
    ///     <code source="..\ReUsingExamples\DataQuery\ReUsingDataQueryParsingManager.cs" lang="cs" />
    /// </example>
    public interface IReadableDataLocation : IDisposable
    {
        /// <summary>
        ///     Gets a new stream. This method is guaranteed to return a new input stream on each method call.
        ///     The input stream will be reading the same underlying data source.
        /// </summary>
        Stream InputStream { get; }

        /// <summary>
        ///     Gets the name. If this ReadableDataLocation originated from a file, then this will be the original file name,
        ///     regardless of where the stream is held.
        ///     This may return null if it is not relevant.
        /// </summary>
        /// <value>
        ///     The name.
        /// </value>
        string Name { get; }

        /// <summary>
        ///     Closes (and removes if appropriate) any resources that are held open
        /// </summary>
        void Close();
    }
}