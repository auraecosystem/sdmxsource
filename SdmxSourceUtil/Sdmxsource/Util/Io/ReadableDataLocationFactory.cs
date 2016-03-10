// -----------------------------------------------------------------------
// <copyright file="ReadableDataLocationFactory.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Util.Io
{
    using System;
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Util;

    public class ReadableDataLocationFactory : IReadableDataLocationFactory
    {
        /// <summary>
        ///     Create a readable data location from a String, this may represent a URI (file or URL)
        /// </summary>
        /// <param name="uriStr"></param>
        /// <returns></returns>
        public IReadableDataLocation GetReadableDataLocation(string uriStr)
        {
            return new ReadableDataLocationTmp(uriStr);
        }

        /// <summary>
        ///     Create a readable data location from a String, this may represent a URI (file or URL)
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        public IReadableDataLocation GetReadableDataLocation(byte[] bytes)
        {
            return new MemoryReadableLocation(bytes);
        }

        /// <summary>
        ///     Create a readable data location from a String, this may represent a URI (file or URL)
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public IReadableDataLocation GetReadableDataLocation(FileInfo file)
        {
            return new FileReadableDataLocation(file);
        }

        /// <summary>
        ///     Create a readable data location from a String, this may represent a URI (file or URL)
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public IReadableDataLocation GetReadableDataLocation(Uri url)
        {
            return new ReadableDataLocationTmp(url);
        }

        /// <summary>
        ///     Create a readable data location from a String, this may represent a URI (file or URL)
        /// </summary>
        /// <param name="streamReader"></param>
        /// <returns></returns>
        public IReadableDataLocation GetReadableDataLocation(Stream streamReader)
        {
            return new ReadableDataLocationTmp(streamReader);
        }
    }
}