// -----------------------------------------------------------------------
// <copyright file="SubmitRegistrationBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21.RegistryRequest
{
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Registry;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.Registry.Response.V21;

    using SubmitRegistrationsRequestType = Org.Sdmx.Resources.SdmxMl.Schemas.V21.Registry.SubmitRegistrationsRequestType;

    /// <summary>
    ///     The submit registration builder.
    /// </summary>
    public class SubmitRegistrationBuilder
    {
        /// <summary>
        ///     The registration xml bean builder.
        /// </summary>
        private readonly RegistrationXmlBuilder _registrationXmlBuilder = new RegistrationXmlBuilder();

        /// <summary>
        ///     Build the registry interface document.
        /// </summary>
        /// <param name="buildFrom">
        ///     The build from.
        /// </param>
        /// <param name="action">
        ///     The action.
        /// </param>
        /// <returns>
        ///     The <see cref="RegistryInterface" />.
        /// </returns>
        public RegistryInterface BuildRegistryInterfaceDocument(
            ICollection<IRegistrationObject> buildFrom, 
            DatasetActionEnumType action)
        {
            var registryInterface = new RegistryInterface();
            RegistryInterfaceType interfaceType = registryInterface.Content;
            V21Helper.Header = interfaceType;
            var submitRegistrationRequest = new SubmitRegistrationsRequestType();
            interfaceType.SubmitRegistrationsRequest = submitRegistrationRequest;

            /* foreach */
            foreach (IRegistrationObject currentRegistration in buildFrom)
            {
                RegistrationType registrationType = this._registrationXmlBuilder.Build(currentRegistration);
                var registrationRequest = new RegistrationRequestType();
                submitRegistrationRequest.RegistrationRequest.Add(registrationRequest);
                registrationRequest.Registration = registrationType;
                switch (action)
                {
                    case DatasetActionEnumType.Append:
                        registrationRequest.action = ActionTypeConstants.Append;
                        break;
                    case DatasetActionEnumType.Replace:
                        registrationRequest.action = ActionTypeConstants.Replace;
                        break;
                    case DatasetActionEnumType.Delete:
                        registrationRequest.action = ActionTypeConstants.Delete;
                        break;
                    case DatasetActionEnumType.Information:
                        registrationRequest.action = ActionTypeConstants.Information;
                        break;
                }
            }

            return registryInterface;
        }
    }
}