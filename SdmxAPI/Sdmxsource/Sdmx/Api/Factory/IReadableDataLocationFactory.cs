// -----------------------------------------------------------------------
// <copyright file="IReadableDataLocationFactory.cs" company="EUROSTAT">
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
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Util;

    /// <summary>
    ///     Used to create ReadableDataLocations from various sources of information
    /// </summary>
    public interface IReadableDataLocationFactory
    {
        /// <summary>
        /// Create a readable data location from a String, this may represent a URI (file or URL)
        /// </summary>
        /// <param name="uriStr">The URI string.</param>
        /// <returns>The readable data location</returns>
        IReadableDataLocation GetReadableDataLocation(string uriStr);

        /// <summary>
        /// Create a readable data location from a String, this may represent a URI (file or URL)
        /// </summary>
        /// <param name="bytes">The bytes.</param>
        /// <returns>The readable data location</returns>
        IReadableDataLocation GetReadableDataLocation(byte[] bytes);

        /// <summary>
        ///     Create a readable data location from a String, this may represent a URI (file or URL)
        /// </summary>
        /// <param name="file">The file.</param>
        /// <returns>The readable data location</returns>
        IReadableDataLocation GetReadableDataLocation(FileInfo file);

        /// <summary>
        /// Create a readable data location from a String, this may represent a URI (file or URL)
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>
        /// The readable data location
        /// </returns>
        IReadableDataLocation GetReadableDataLocation(Uri url);

        /// <summary>
        /// Create a readable data location from a String, this may represent a URI (file or URL)
        /// </summary>
        /// <param name="streamReader">The stream reader.</param>
        /// <returns>
        /// The readable data location
        /// </returns>
        IReadableDataLocation GetReadableDataLocation(Stream streamReader);
    }
}