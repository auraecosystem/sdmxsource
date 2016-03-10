// -----------------------------------------------------------------------
// <copyright file="IEdiParseManager.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.EdiParser.Manager
{
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.EdiParser.Model;

    /// <summary>
    ///     The EdiParseManager interface.
    /// </summary>
    public interface IEdiParseManager
    {
        /// <summary>
        ///     Processes an EDI message and returns a workspace containing the SDMX structures and data that were contained in the
        ///     message
        /// </summary>
        /// <param name="ediMessageLocation">
        ///     The EDI message location.
        /// </param>
        /// <returns>
        ///     The <see cref="IEdiWorkspace" />.
        /// </returns>
        IEdiWorkspace ParseEdiMessage(IReadableDataLocation ediMessageLocation);

        /// <summary>
        ///     Writes the <paramref name="objects" /> contents out as EDI-TS to the <paramref name="output" />
        /// </summary>
        /// <param name="objects">The objects.</param>
        /// <param name="output">The output.</param>
        void WriteToEdi(ISdmxObjects objects, Stream output);
    }
}