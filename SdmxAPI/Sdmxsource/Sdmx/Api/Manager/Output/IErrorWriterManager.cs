// -----------------------------------------------------------------------
// <copyright file="IErrorWriterManager.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Manager.Output
{
    #region Using directives

    using System;
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Model;

    #endregion

    /// <summary>
    ///     Responsible for writing error messages in the format given
    /// </summary>
    public interface IErrorWriterManager
    {
        /// <summary>
        ///     Writes the exception to the output stream
        /// </summary>
        /// <param name="ex">
        ///     The exception
        /// </param>
        /// <param name="outPutStream">
        ///     The stream to write the error response to
        /// </param>
        /// <param name="outputFormat">
        ///     The format to write the error message in
        /// </param>
        /// <returns>
        ///     The HTTP status code based on the error type
        /// </returns>
        int WriteError(Exception ex, Stream outPutStream, IErrorFormat outputFormat);
    }
}