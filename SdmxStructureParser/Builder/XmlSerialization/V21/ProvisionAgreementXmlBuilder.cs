// -----------------------------------------------------------------------
// <copyright file="ProvisionAgreementXmlBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21
{
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21.Assemblers;

    /// <summary>
    ///     The provision agreement xml bean builder.
    /// </summary>
    public class ProvisionAgreementXmlBuilder : MaintainableAssembler, 
                                                IBuilder<ProvisionAgreementType, IProvisionAgreementObject>
    {
        /// <summary>
        ///     Build a <see cref="ProvisionAgreementType" /> from <paramref name="buildFrom" /> and return it
        /// </summary>
        /// <param name="buildFrom">
        ///     The <see cref="IProvisionAgreementObject" />
        /// </param>
        /// <returns>
        ///     The <see cref="ProvisionAgreementType" />.
        /// </returns>
        public virtual ProvisionAgreementType Build(IProvisionAgreementObject buildFrom)
        {
            // Create outgoing build
            var builtObj = new ProvisionAgreementType();

            // Populate it from inherited super
            this.AssembleMaintainable(builtObj, buildFrom);
            if (buildFrom.StructureUseage != null)
            {
                var structureUSeageType = new StructureUsageReferenceType();
                builtObj.StructureUsage = structureUSeageType;
                var structureUsageRefType = new StructureUsageRefType();
                structureUSeageType.SetTypedRef(structureUsageRefType);
                this.SetReference(structureUsageRefType, buildFrom.StructureUseage);
            }

            if (buildFrom.DataproviderRef != null)
            {
                var dataProviderRef = new DataProviderReferenceType();
                builtObj.DataProvider = dataProviderRef;
                var dataProviderRefType = new DataProviderRefType();
                dataProviderRef.SetTypedRef(dataProviderRefType);
                this.SetReference(dataProviderRefType, buildFrom.DataproviderRef);
            }

            return builtObj;
        }
    }
}