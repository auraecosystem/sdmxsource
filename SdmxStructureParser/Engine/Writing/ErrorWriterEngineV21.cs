// -----------------------------------------------------------------------
// <copyright file="ErrorWriterEngineV21.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Engine.Writing
{
    using System;
    using System.Globalization;
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.Error;

    using Xml.Schema.Linq;

    public class ErrorWriterEngineV21 : IErrorWriterEngine
    {
        /// <summary>
        ///     The error response builder.
        /// </summary>
        private readonly ErrorResponseBuilder _errorResponseBuilder;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ErrorWriterEngineV21" /> class.
        /// </summary>
        public ErrorWriterEngineV21()
            : this(null)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ErrorWriterEngineV21" /> class.
        /// </summary>
        /// <param name="errorResponseBuilder">The error response builder.</param>
        public ErrorWriterEngineV21(ErrorResponseBuilder errorResponseBuilder)
        {
            this._errorResponseBuilder = errorResponseBuilder ?? new ErrorResponseBuilder();
        }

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
        public int WriteError(Exception ex, Stream outPutStream)
        {
            XTypedElement error;
            int statusCode;
            if (ex.GetType() == typeof(SdmxException))
            {
                SdmxException sdmxEx = (SdmxException)ex;
                statusCode = sdmxEx.HttpRestErrorCode;
                error = this._errorResponseBuilder.BuildErrorResponse(
                    ex, 
                    sdmxEx.SdmxErrorCode.ClientErrorCode.ToString(CultureInfo.InvariantCulture));
            }
            else
            {
                error = this._errorResponseBuilder.BuildErrorResponse(ex, "500");
                statusCode = 500;
            }

            error.Untyped.Save(outPutStream);

            return statusCode;
        }
    }
}