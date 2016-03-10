// -----------------------------------------------------------------------
// <copyright file="RegistrationSuperObject.cs" company="EUROSTAT">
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

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Registry;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;
    using Org.Sdmxsource.Util.Extensions;

    /// <summary>
    ///     RegistrationSuperObject
    /// </summary>
    public class RegistrationSuperObject : MaintainableSuperObject, IRegistrationSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="RegistrationSuperObject" /> class.
        /// </summary>
        /// <param name="reigstrationbean">The reigstrationbean.</param>
        /// <param name="provBean">The prov bean.</param>
        public RegistrationSuperObject(IRegistrationObject reigstrationbean, IProvisionAgreementSuperObject provBean)
            : base(reigstrationbean)
        {
            ProvisionAgreement = provBean;
            BuiltFrom = reigstrationbean;
        }

        public IRegistrationObject BuiltFrom { get; private set; }

        public ISet<IMaintainableObject> CompositeObjects
        {
            get
            {
                var returnSet = base.CompositeObjects;
                returnSet.Add(BuiltFrom);
                returnSet.AddAll(ProvisionAgreement.CompositeObjects);
                return returnSet;
            }
        }

        public IDataSource DataSource
        {
            get
            {
                return BuiltFrom.DataSource;
            }
        }

        public TertiaryBool IndexAttribtues
        {
            get
            {
                return BuiltFrom.IndexAttribtues;
            }
        }

        public TertiaryBool IndexDataset
        {
            get
            {
                return BuiltFrom.IndexDataset;
            }
        }

        public TertiaryBool IndexReportingPeriod
        {
            get
            {
                return BuiltFrom.IndexReportingPeriod;
            }
        }

        public TertiaryBool IndexTimeSeries
        {
            get
            {
                return BuiltFrom.IndexTimeseries;
            }
        }

        public ISdmxDate LastUpdated
        {
            get
            {
                return BuiltFrom.LastUpdated;
            }
        }

        public IProvisionAgreementSuperObject ProvisionAgreement { get; private set; }

        public ISdmxDate ValidFrom
        {
            get
            {
                return BuiltFrom.ValidFrom;
            }
        }

        public ISdmxDate ValidTo
        {
            get
            {
                return BuiltFrom.ValidTo;
            }
        }
    }
}