// -----------------------------------------------------------------------
// <copyright file="SubmitProvisionResponseBuilder.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.Registry.Response.V2;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.Registry.Response.V21;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;

    using Xml.Schema.Linq;

    /// <summary>
    ///     Builds error and success responses for provision submissions.
    /// </summary>
    public class SubmitProvisionResponseBuilder : ISubmitProvisionResponseBuilder
    {
        /// <summary>
        ///     The submit Provision Response v2 builder.
        /// </summary>
        private readonly SubmitProvisionResponseBuilderV2 _submitProvisionResponseBuilderV2;

        /// <summary>
        ///     The submit Provision Response  v2.1 builder.
        /// </summary>
        private readonly SubmitStructureResponseBuilderV21 _v21Builder = new SubmitStructureResponseBuilderV21();

        /// <summary>
        ///     Initializes a new instance of the <see cref="SubmitProvisionResponseBuilder" /> class.
        /// </summary>
        public SubmitProvisionResponseBuilder()
        {
            this._submitProvisionResponseBuilderV2 = SubmitProvisionResponseBuilderV2.Instance;
        }

        /// <summary>
        ///     Build error response for submission of provisions..
        /// </summary>
        /// <param name="exception">
        ///     The exception.
        /// </param>
        /// <param name="structureReference">
        ///     The structure Reference.
        /// </param>
        /// <param name="schemaVersion">
        ///     The schema version.
        /// </param>
        /// <returns>
        ///     The error response for submission of provisions
        /// </returns>
        public virtual XTypedElement BuildErrorResponse(
            Exception exception, 
            IStructureReference structureReference, 
            SdmxSchemaEnumType schemaVersion)
        {
            switch (schemaVersion)
            {
                case SdmxSchemaEnumType.VersionTwo:
                    return this._submitProvisionResponseBuilderV2.BuildErrorResponse(exception);
                case SdmxSchemaEnumType.VersionTwoPointOne:
                    return this._v21Builder.BuildErrorResponse(exception, structureReference);
                default:
                    throw new SdmxNotImplementedException(ExceptionCode.Unsupported, schemaVersion);
            }
        }

        /// <summary>
        ///     Returns an response based on the submitted provision, if there is a Exception against the provision
        ///     then the error will be documented, and a status of failure will be put against it.
        /// </summary>
        /// <param name="response">
        ///     - a map of provision, and a error message (if there is one)
        /// </param>
        /// <param name="schemaVersion">
        ///     - the version of the schema to output the response in
        /// </param>
        /// <returns>
        ///     The <see cref="XTypedElement" />.
        /// </returns>
        public virtual XTypedElement BuildSuccessResponse(
            ICollection<IProvisionAgreementObject> response, 
            SdmxSchemaEnumType schemaVersion)
        {
            switch (schemaVersion)
            {
                case SdmxSchemaEnumType.VersionTwo:
                    return this._submitProvisionResponseBuilderV2.BuildResponse(response);
                case SdmxSchemaEnumType.VersionTwoPointOne:
                    ISdmxObjects beans = new SdmxObjectsImpl();
                    beans.AddIdentifiables(response);
                    return this._v21Builder.BuildSuccessResponse(beans);
                default:
                    throw new SdmxNotImplementedException(ExceptionCode.Unsupported, schemaVersion);
            }
        }
    }
}