// -----------------------------------------------------------------------
// <copyright file="QueryStructureResponseBuilder.cs" company="EUROSTAT">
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

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.Registry.Response.V2;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.Registry.Response.V21;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V1;

    using Xml.Schema.Linq;

    /// <summary>
    ///     Builds error and success responses for querying structures.
    /// </summary>
    public class QueryStructureResponseBuilder : XmlObjectBuilder, IQueryStructureResponseBuilder
    {
        /// <summary>
        ///     The error response builder 21.
        /// </summary>
        private readonly ErrorResponseBuilder _errorResponseBuilder21 = new ErrorResponseBuilder();

        /// <summary>
        ///     The Query structure request v 2 builder.
        /// </summary>
        private readonly QueryStructureResponseBuilderV2 _queryStructureResponseBuilderV2 =
            new QueryStructureResponseBuilderV2();

        /// <summary>
        ///     The structure 1 builder.
        /// </summary>
        private readonly StructureXmlBuilder _structv1Builder = new StructureXmlBuilder();

        /// <summary>
        ///     The structure v 21 builder.
        /// </summary>
        private readonly XmlSerialization.V21.StructureXmlBuilder _structV21Builder =
            new XmlSerialization.V21.StructureXmlBuilder();

        /// <summary>
        ///     The structure v2 builder.
        /// </summary>
        private readonly XmlSerialization.V2.StructureXmlBuilder _structv2Builder =
            new XmlSerialization.V2.StructureXmlBuilder();

        /// <summary>
        ///     Returns an error response based on the exception
        /// </summary>
        /// <param name="exception">
        ///     - the error
        /// </param>
        /// <param name="schemaVersion">
        ///     - the version of the schema to output the response in
        /// </param>
        /// <returns>
        ///     The <see cref="XTypedElement" />.
        /// </returns>
        public virtual XTypedElement BuildErrorResponse(Exception exception, SdmxSchemaEnumType schemaVersion)
        {
            XTypedElement response = null;
            switch (schemaVersion)
            {
                case SdmxSchemaEnumType.VersionTwoPointOne:
                    response = this._errorResponseBuilder21.BuildErrorResponse(exception);
                    break;
                case SdmxSchemaEnumType.VersionTwo:
                    response = this._queryStructureResponseBuilderV2.BuildErrorResponse(exception);
                    break;
                default:
                    throw new SdmxNotImplementedException(ExceptionCode.Unsupported, schemaVersion);
            }

            this.WriteSchemaLocation(response, schemaVersion);
            return response;
        }

        /// <summary>
        ///     Builds a success response along with the query results
        /// </summary>
        /// <param name="beans">
        ///     - the beans that were successfully returned from the query
        /// </param>
        /// <param name="schemaVersion">
        ///     - the version of the schema to output the response in
        /// </param>
        /// <param name="returnAsStructureMessage">
        ///     returns a structure message if true, otherwise returns as a query structure response
        /// </param>
        /// <returns>
        ///     The <see cref="XTypedElement" />.
        /// </returns>
        public virtual XTypedElement BuildSuccessResponse(
            ISdmxObjects beans, 
            SdmxSchemaEnumType schemaVersion, 
            bool returnAsStructureMessage)
        {
            XTypedElement response = null;
            switch (schemaVersion)
            {
                case SdmxSchemaEnumType.VersionTwoPointOne:
                    if (beans.GetAllMaintainables().Count == 0)
                    {
                        response = this._errorResponseBuilder21.BuildErrorResponse(SdmxErrorCodeEnumType.NoResultsFound);
                    }

                    response = this._structV21Builder.Build(beans);
                    break;
                case SdmxSchemaEnumType.VersionTwo:
                    if (returnAsStructureMessage)
                    {
                        response = this._structv2Builder.Build(beans);
                    }
                    else
                    {
                        response = this._queryStructureResponseBuilderV2.BuildSuccessResponse(beans);
                    }

                    break;
                case SdmxSchemaEnumType.VersionOne:
                    response = this._structv1Builder.Build(beans);
                    break;
                default:
                    throw new SdmxNotImplementedException(ExceptionCode.Unsupported, schemaVersion);
            }

            this.WriteSchemaLocation(response, schemaVersion);
            return response;
        }
    }
}