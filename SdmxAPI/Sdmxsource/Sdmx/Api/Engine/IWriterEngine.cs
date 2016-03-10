// -----------------------------------------------------------------------
// <copyright file="IWriterEngine.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Engine
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Model.Header;

    #endregion

    /// <summary>
    ///     A WriterEngine is capable of writing messages
    /// </summary>
    public interface IWriterEngine : IDisposable
    {
        /// <summary>
        ///     (Optional) Writes a header to the message, any missing mandatory attributes are defaulted.  If a header is required
        ///     for a message, then this
        ///     call should be the first call on a WriterEngine
        ///     <p />
        ///     If this method is not called, and a message requires a header, a default header will be generated.
        /// </summary>
        /// <param name="header">
        ///     The header.
        /// </param>
        void WriteHeader(IHeader header);
    }
}