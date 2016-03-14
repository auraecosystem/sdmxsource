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
    using Org.Sdmxsource.Util.Extensions;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

    /// <summary>
    ///     RegistrationSuperObject class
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

        /// <summary>
        /// Gets the built from.
        /// </summary>
        /// <value>
        /// The built from.
        /// </value>
        public IRegistrationObject BuiltFrom { get; private set; }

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
                returnSet.AddAll(ProvisionAgreement.CompositeObjects);
                return returnSet;
            }
        }

        /// <summary>
        /// Gets the data source.
        /// </summary>
        public IDataSource DataSource
        {
            get
            {
                return BuiltFrom.DataSource;
            }
        }

        /// <summary>
        /// Gets the index attributes.
        /// </summary>
        public TertiaryBool IndexAttribtues
        {
            get
            {
                return BuiltFrom.IndexAttribtues;
            }
        }

        /// <summary>
        /// Gets the index dataset.
        /// </summary>
        public TertiaryBool IndexDataset
        {
            get
            {
                return BuiltFrom.IndexDataset;
            }
        }

        /// <summary>
        /// Gets the index reporting period.
        /// </summary>
        public TertiaryBool IndexReportingPeriod
        {
            get
            {
                return BuiltFrom.IndexReportingPeriod;
            }
        }

        /// <summary>
        /// Gets the index time series.
        /// </summary>
        public TertiaryBool IndexTimeSeries
        {
            get
            {
                return BuiltFrom.IndexTimeseries;
            }
        }

        /// <summary>
        /// Gets the last updated.
        /// </summary>
        public ISdmxDate LastUpdated
        {
            get
            {
                return BuiltFrom.LastUpdated;
            }
        }

        /// <summary>
        /// Gets the provision agreement that this registration is referencing
        /// </summary>
        public IProvisionAgreementSuperObject ProvisionAgreement { get; private set; }

        /// <summary>
        /// Gets the valid from.
        /// </summary>
        public ISdmxDate ValidFrom
        {
            get
            {
                return BuiltFrom.ValidFrom;
            }
        }

        /// <summary>
        /// Gets the valid to.
        /// </summary>
        public ISdmxDate ValidTo
        {
            get
            {
                return BuiltFrom.ValidTo;
            }
        }
    }
}