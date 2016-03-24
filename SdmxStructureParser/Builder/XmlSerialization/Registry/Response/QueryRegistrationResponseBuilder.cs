// -----------------------------------------------------------------------
// <copyright file="QueryRegistrationResponseBuilder.cs" company="EUROSTAT">
//   Date Created : 2016-03-15
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxStructureParser.
//     SdmxStructureParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxStructureParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureParser.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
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
        /// <exception cref="ArgumentNullException"><paramref name="registrations"/> is <see langword="null" />.</exception>
        public virtual XTypedElement BuildSuccessResponse(
            ICollection<IRegistrationObject> registrations, 
            SdmxSchemaEnumType schemaVersion)
        {
            if (registrations == null)
            {
                throw new ArgumentNullException("registrations");
            }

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