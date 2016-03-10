// -----------------------------------------------------------------------
// <copyright file="IErrorWriterEngine.cs" company="EUROSTAT">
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
    using System.IO;

    #endregion

    /// <summary>
    ///     Writes Throw messages to the output stream, in the format defined by the implementation
    /// </summary>
    public interface IErrorWriterEngine
    {
        /// <summary>
        ///     Writes an error to the output stream
        /// </summary>
        /// <param name="ex">
        ///     The error to write
        /// </param>
        /// <param name="outPutStream">
        ///     The output stream to write to
        /// </param>
        /// <returns>
        ///     The HTTP Status code
        /// </returns>
        int WriteError(Exception ex, Stream outPutStream);
    }
}