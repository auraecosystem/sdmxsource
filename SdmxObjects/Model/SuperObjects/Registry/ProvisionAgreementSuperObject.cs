// -----------------------------------------------------------------------
// <copyright file="ProvisionAgreementSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Registry
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Registry;
    using Org.Sdmxsource.Util.Extensions;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

    /// <summary>
    ///     ProvisionAgreementSuperObject class
    /// </summary>
    public class ProvisionAgreementSuperObject : MaintainableSuperObject, IProvisionAgreementSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ProvisionAgreementSuperObject" /> class.
        /// </summary>
        /// <param name="provisionAgreement">The provision agreement.</param>
        /// <param name="dataflowSuperBean">The dataflow super bean.</param>
        /// <param name="dataProviderBean">The data provider bean.</param>
        /// <exception cref="SdmxSemmanticException">Error creating provision agreement super bean :  + provisionAgreement.Urn</exception>
        public ProvisionAgreementSuperObject(
            IProvisionAgreementObject provisionAgreement, 
            IDataflowSuperObject dataflowSuperBean, 
            IDataProvider dataProviderBean)
            : base(provisionAgreement)
        {
            BuiltFrom = provisionAgreement;
            DataflowSuperObject = dataflowSuperBean;
            DataProvider = dataProviderBean;
            try
            {
                Validate();
            }
            catch (SdmxSemmanticException e)
            {
                throw new SdmxSemmanticException(
                    "Error creating provision agreement super bean : " + provisionAgreement.Urn, 
                    e);
            }
        }

        /// <summary>
        /// Gets the built from.
        /// </summary>
        /// <value>
        /// The built from.
        /// </value>
        public IProvisionAgreementObject BuiltFrom { get; private set; }

        /// <summary>
        /// Gets the composite objects that were used to build this object base.
        /// </summary>
        /// <value>
        /// The composite objects.
        /// </value>
        public ISet<IMaintainableObject> CompositeObjects
        {
            get
            {
                var returnSet = base.CompositeObjects;
                returnSet.Add(BuiltFrom);
                returnSet.AddAll(DataflowSuperObject.CompositeObjects);
                returnSet.Add(DataProvider.MaintainableParent);
                return returnSet;
            }
        }

        /// <summary>
        /// Gets the dataflow super @object that this provision agreement references
        /// </summary>
        public IDataflowSuperObject DataflowSuperObject { get; private set; }

        /// <summary>
        /// Gets the data provider @object that this provision agreement references
        /// </summary>
        public IDataProvider DataProvider { get; private set; }

        /// <summary>
        /// Validates this instance.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">
        /// Madatory Dataflow not provided
        /// or
        /// Madatory Dataflow not provided
        /// </exception>
        private void Validate()
        {
            if (DataflowSuperObject == null)
            {
                throw new SdmxSemmanticException("Madatory Dataflow not provided");
            }

            if (DataProvider == null)
            {
                throw new SdmxSemmanticException("Madatory Dataflow not provided");
            }
        }
    }
}