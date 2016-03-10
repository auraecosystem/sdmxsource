// -----------------------------------------------------------------------
// <copyright file="QueryRegistrationResponseBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.Registry.Response
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.Registry.Response.V2;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.Registry.Response.V21;

    using Xml.Schema.Linq;

    /// <summary>
    ///     Builds error and success responses for querying registrations.
    /// </summary>
    public class QueryRegistrationResponseBuilder : XmlObjectBuilder, IQueryRegistrationResponseBuilder
    {
        /// <summary>
        ///     The error response builder.
        /// </summary>
        private readonly ErrorResponseBuilder _errorResponseBuilder = new ErrorResponseBuilder();

        /// <summary>
        ///     The v 2 builder.
        /// </summary>
        private readonly QueryRegistrationResponseBuilderV2 _queryRegistrationResponseBuilderV2;

        /// <summary>
        ///     The v 21 builder.
        /// </summary>
        private readonly QueryRegistrationResponseBuilderV21 _v21Builder = new QueryRegistrationResponseBuilderV21();

        /// <summary>
        ///     Initializes a new instance of the <see cref="QueryRegistrationResponseBuilder" /> class.
        /// </summary>
        public QueryRegistrationResponseBuilder()
        {
            this._queryRegistrationResponseBuilderV2 = QueryRegistrationResponseBuilderV2.Instance;
        }

        /// <summary>
        ///     Returns a QueryRegistrationResponse with a failure status along with an
        ///     error message generated from the <paramref name="exception" />
        /// </summary>
        /// <param name="exception">
        ///     The exception
        /// </param>
        /// <param name="schemaVersion">
        ///     The schema Version.
        /// </param>
        /// <returns>
        ///     The <see cref="XTypedElement" />.
        /// </returns>
        public virtual XTypedElement BuildErrorResponse(Exception exception, SdmxSchemaEnumType schemaVersion)
        {
            XTypedElement response = null;
            switch (schemaVersion)
            {
                case SdmxSchemaEnumType.VersionTwo:
                    response = this._queryRegistrationResponseBuilderV2.BuildErrorResponse(exception);
                    break;
                case SdmxSchemaEnumType.VersionTwoPointOne:
                    response = this._v21Builder.BuildErrorResponse(exception);
                    break;
                default:
                    throw new SdmxNotImplementedException(ExceptionCode.Unsupported, schemaVersion);
            }

            this.WriteSchemaLocation(response, schemaVersion);
            return response;
        }

        /// <summary>
        ///     Builds a QueryRegistrationResponse based on the registrations supplied.
        /// </summary>
        /// <param name="registrations">
        ///     - the registration to be output in the response XML
        /// </param>
        /// <param name="schemaVersion">
        ///     - the schema version to output the response in
        /// </param>
        /// <returns>
        ///     The <see cref="XTypedElement" />.
        /// </returns>
        public virtual XTypedElement BuildSuccessResponse(
            ICollection<IRegistrationObject> registrations, 
            SdmxSchemaEnumType schemaVersion)
        {
            XTypedElement response = null;
            switch (schemaVersion)
            {
                case SdmxSchemaEnumType.VersionTwo:
                    response = this._queryRegistrationResponseBuilderV2.BuildSuccessResponse(registrations);
                    break;
                case SdmxSchemaEnumType.VersionTwoPointOne:
                    if (registrations.Count == 0)
                    {
                        response = this._errorResponseBuilder.BuildErrorResponse(SdmxErrorCodeEnumType.NoResultsFound);
                    }

                    response = this._v21Builder.BuildSuccessResponse(registrations);
                    break;
                default:
                    throw new SdmxNotImplementedException(ExceptionCode.Unsupported, schemaVersion);
            }

            this.WriteSchemaLocation(response, schemaVersion);
            return response;
        }
    }
}