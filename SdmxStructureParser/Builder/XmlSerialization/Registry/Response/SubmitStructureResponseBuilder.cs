// -----------------------------------------------------------------------
// <copyright file="SubmitStructureResponseBuilder.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.Registry.Response.V2;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.Registry.Response.V21;

    using Xml.Schema.Linq;

    /// <summary>
    ///     Builds error and success responses for structure submissions.
    /// </summary>
    public class SubmitStructureResponseBuilder : ISubmitStructureResponseBuilder
    {
        /// <summary>
        ///     The v 2 builder.
        /// </summary>
        private readonly SubmitStructureResponseBuilderV2 _submitStructureResponseBuilderV2 =
            new SubmitStructureResponseBuilderV2();

        /// <summary>
        ///     The v 21 builder.
        /// </summary>
        private readonly SubmitStructureResponseBuilderV21 _submitStructureResponseBuilderV21 =
            new SubmitStructureResponseBuilderV21();

        /// <summary>
        ///     Returns an error response based on the submitted beans and exception
        /// </summary>
        /// <param name="exception">
        ///     - the error
        /// </param>
        /// <param name="errorReference">
        ///     The error Reference.
        /// </param>
        /// <param name="schemaVersion">
        ///     - the version of the schema to output the response in
        /// </param>
        /// <returns>
        ///     The <see cref="XTypedElement" />.
        /// </returns>
        public virtual XTypedElement BuildErrorResponse(
            Exception exception, 
            IStructureReference errorReference, 
            SdmxSchemaEnumType schemaVersion)
        {
            switch (schemaVersion)
            {
                case SdmxSchemaEnumType.VersionTwo:
                    return this._submitStructureResponseBuilderV2.BuildErrorResponse(exception, errorReference);
                case SdmxSchemaEnumType.VersionTwoPointOne:
                    return this._submitStructureResponseBuilderV21.BuildErrorResponse(exception, errorReference);
                default:
                    throw new SdmxNotImplementedException(
                        ExceptionCode.Unsupported, 
                        "SubmitStructureResponseBuilder.buildErrorResponse" + schemaVersion);
            }
        }

        /// <summary>
        ///     Builds a success response based on the submitted beans
        /// </summary>
        /// <param name="beans">
        ///     - the beans that were successfully submitted
        /// </param>
        /// <param name="schemaVersion">
        ///     - the version of the schema to output the response in
        /// </param>
        /// <returns>
        ///     The <see cref="XTypedElement" />.
        /// </returns>
        public virtual XTypedElement BuildSuccessResponse(ISdmxObjects beans, SdmxSchemaEnumType schemaVersion)
        {
            switch (schemaVersion)
            {
                case SdmxSchemaEnumType.VersionTwo:
                    return this._submitStructureResponseBuilderV2.BuildSuccessResponse(beans);
                case SdmxSchemaEnumType.VersionTwoPointOne:
                    return this._submitStructureResponseBuilderV21.BuildSuccessResponse(beans);
                default:
                    throw new SdmxNotImplementedException(ExceptionCode.Unsupported, schemaVersion);
            }
        }
    }
}