// -----------------------------------------------------------------------
// <copyright file="ReadableDataLocationExtension.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Util.Extension
{
    using System;
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Util.Io;

    /// <summary>
    ///     Utility extension methods for <see cref="IReadableDataLocation" /> and parsing SdmxObjecs in general.
    /// </summary>
    public static class ReadableDataLocationExtension
    {
        /// <summary>
        ///     The _data location factory
        /// </summary>
        private static readonly IReadableDataLocationFactory _dataLocationFactory;

        /// <summary>
        ///     Initializes static members of the <see cref="ReadableDataLocationExtension" /> class.
        /// </summary>
        static ReadableDataLocationExtension()
        {
            _dataLocationFactory = new ReadableDataLocationFactory();
        }

        /// <summary>
        ///     Gets the SDMX objects.
        /// </summary>
        /// <param name="dataLocation">The data location.</param>
        /// <param name="parsingManager">The parsing manager.</param>
        /// <returns>The <see cref="ISdmxObjects" />.</returns>
        public static ISdmxObjects GetSdmxObjects(
            this IReadableDataLocation dataLocation, 
            IStructureParsingManager parsingManager)
        {
            IStructureWorkspace structureWorkspace = parsingManager.ParseStructures(dataLocation);
            return structureWorkspace.GetStructureObjects(false);
        }

        /// <summary>
        ///     Gets the SDMX objects.
        /// </summary>
        /// <param name="stream">The stream.</param>
        /// <param name="parsingManager">The parsing manager.</param>
        /// <returns>The <see cref="ISdmxObjects" />.</returns>
        public static ISdmxObjects GetSdmxObjects(this Stream stream, IStructureParsingManager parsingManager)
        {
            using (IReadableDataLocation dataLocation = _dataLocationFactory.GetReadableDataLocation(stream))
            {
                return dataLocation.GetSdmxObjects(parsingManager);
            }
        }

        /// <summary>
        ///     Gets the SDMX objects.
        /// </summary>
        /// <param name="file">The file.</param>
        /// <param name="parsingManager">The parsing manager.</param>
        /// <returns>The <see cref="ISdmxObjects" />.</returns>
        public static ISdmxObjects GetSdmxObjects(this FileInfo file, IStructureParsingManager parsingManager)
        {
            using (IReadableDataLocation dataLocation = _dataLocationFactory.GetReadableDataLocation(file))
            {
                return dataLocation.GetSdmxObjects(parsingManager);
            }
        }

        /// <summary>
        ///     Gets the SDMX objects.
        /// </summary>
        /// <param name="url">The url.</param>
        /// <param name="parsingManager">The parsing manager.</param>
        /// <returns>The <see cref="ISdmxObjects" />.</returns>
        public static ISdmxObjects GetSdmxObjects(this Uri url, IStructureParsingManager parsingManager)
        {
            using (IReadableDataLocation dataLocation = _dataLocationFactory.GetReadableDataLocation(url))
            {
                return dataLocation.GetSdmxObjects(parsingManager);
            }
        }
    }
}