// -----------------------------------------------------------------------
// <copyright file="SubmitStructureReponseBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization
{
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.SubmissionResponse;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21.Response;

    /// <summary>
    ///     The submit structure response builder.
    /// </summary>
    public class SubmitStructureReponseBuilder : AbstractResponseBuilder<ISubmitStructureResponse>
    {
        /// <summary>
        ///     The _registry message type.
        /// </summary>
        private static readonly RegistryMessageType _registryMessageType =
            RegistryMessageType.GetFromEnum(RegistryMessageEnumType.SubmitStructureResponse);

        /// <summary>
        ///     The response builder v 21.
        /// </summary>
        private readonly SubmitStructureResponseBuilderV21 _responseBuilderV21 = new SubmitStructureResponseBuilderV21();

        /// <summary>
        ///     Gets the expected message type.
        /// </summary>
        internal override RegistryMessageType ExpectedMessageType
        {
            get
            {
                return _registryMessageType;
            }
        }

        /// <summary>
        ///     Build <see cref="SubmitStructureResponse" /> list from the specified <paramref name="registryInterface" />
        /// </summary>
        /// <param name="registryInterface">
        ///     The registry Interface message
        /// </param>
        /// <returns>
        ///     The <see cref="SubmitStructureResponse" /> list from the specified <paramref name="registryInterface" />
        /// </returns>
        internal override IList<ISubmitStructureResponse> BuildInternal(RegistryInterface registryInterface)
        {
            return this._responseBuilderV21.Build(registryInterface);
        }
    }
}