// -----------------------------------------------------------------------
// <copyright file="RegistrationSuperObjectBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.SuperObjects
{
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Registry;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Registry;
    using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;

    /// <summary>
    ///     RegistrationSuperObjectBuilder
    /// </summary>
    public class RegistrationSuperObjectBuilder : StructureBuilder<IRegistrationSuperObject, IRegistrationObject>
    {
        // @Autowired 
        private readonly ProvisionSuperObjectBuilder _provisionSuperObjectBuilder;

        /// <summary>
        ///     Initializes a new instance of the <see cref="RegistrationSuperObjectBuilder" /> class.
        /// </summary>
        /// <param name="provisionSuperObjectBuilder">The provision super object builder.</param>
        public RegistrationSuperObjectBuilder(ProvisionSuperObjectBuilder provisionSuperObjectBuilder)
        {
            _provisionSuperObjectBuilder = provisionSuperObjectBuilder;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="RegistrationSuperObjectBuilder" /> class.
        /// </summary>
        public RegistrationSuperObjectBuilder()
            : this(new ProvisionSuperObjectBuilder())
        {
        }

        // @Override
        /// <summary>
        ///     Builds the specified build from.
        /// </summary>
        /// <param name="buildFrom">The build from.</param>
        /// <param name="retrievalManager">The retrieval manager.</param>
        /// <param name="existingBeans">The existing beans.</param>
        /// <returns></returns>
        /// <exception cref="CrossReferenceException"></exception>
        public IRegistrationSuperObject Build(
            IRegistrationObject buildFrom, 
            ISdmxObjectRetrievalManager retrievalManager, 
            ISuperObjects existingBeans)
        {
            if (existingBeans == null)
            {
                existingBeans = new SuperObjects();
            }

            var superBeanRetrievalManager = new InMemorySdmxSuperObjectRetrievalManager(existingBeans);

            var provRef = buildFrom.ProvisionAgreementRef;
            IProvisionAgreementSuperObject provisionSuperBean = null;

            provisionSuperBean = superBeanRetrievalManager.GetProvisionAgreementSuperBean(provRef);

            if (provisionSuperBean == null)
            {
                var provision = retrievalManager.GetIdentifiableObject<IProvisionAgreementObject>(provRef);
                if (provision == null)
                {
                    throw new CrossReferenceException(buildFrom.ProvisionAgreementRef);
                }

                provisionSuperBean = _provisionSuperObjectBuilder.Build(provision, retrievalManager, existingBeans);
                existingBeans.AddProvision(provisionSuperBean);
            }

            return new RegistrationSuperObject(buildFrom, provisionSuperBean);
        }
    }
}