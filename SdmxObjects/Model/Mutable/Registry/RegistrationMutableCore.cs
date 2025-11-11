// -----------------------------------------------------------------------
// <copyright file="RegistrationMutableCore.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxObjects.
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
using System;

using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Registry;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Registry
{
    /// <summary>
    ///     The registration mutable core.
    /// </summary>
    public class RegistrationMutableCore : MaintainableMutableCore<IRegistrationObject>, IRegistrationMutableObject
    {
        /// <summary>
        ///     The _datasource.
        /// </summary>
        private IDataSourceMutableObject _datasource;

        /// <summary>
        ///     The _index attribtues.
        /// </summary>
        private TertiaryBool _indexAttributes;

        /// <summary>
        ///     The _index dataset.
        /// </summary>
        private TertiaryBool _indexDataset;

        /// <summary>
        ///     The _index reporting period.
        /// </summary>
        private TertiaryBool _indexReportingPeriod;

        /// <summary>
        ///     The _last updated.
        /// </summary>
        private DateTime? _lastUpdated;

        /// <summary>
        ///     The _provision agreement ref.
        /// </summary>
        private IStructureReference _provisionAgreementRef;

        /// <summary>
        ///     The _valid from.
        /// </summary>
        private DateTime? _validFrom;

        /// <summary>
        ///     The _valid to.
        /// </summary>
        private DateTime? _validTo;

        /// <summary>
        ///     The _index time series.
        /// </summary>
        private TertiaryBool _indexTimeseries;

        /// <summary>
        ///     Initializes a new instance of the <see cref="RegistrationMutableCore" /> class.
        /// </summary>
        public RegistrationMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Registration))
        {
            _indexTimeseries = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            _indexDataset = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            _indexAttributes = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            _indexReportingPeriod = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="RegistrationMutableCore" /> class.
        /// </summary>
        /// <param name="registration">
        ///     The registration.
        /// </param>
        public RegistrationMutableCore(IRegistrationObject registration)
            : base(registration)
        {
            _indexTimeseries = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            _indexDataset = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            _indexAttributes = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            _indexReportingPeriod = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            if (registration.DataSource != null)
            {
                _datasource = new DataSourceMutableCore(registration.DataSource);
            }

            if (registration.LastUpdated != null)
            {
                _lastUpdated = registration.LastUpdated.Date;
            }

            if (registration.ValidFrom != null)
            {
                _validFrom = registration.ValidFrom.Date;
            }

            if (registration.ValidTo != null)
            {
                _validTo = registration.ValidTo.Date;
            }

            if (registration.ProvisionAgreementRef != null)
            {
                _provisionAgreementRef = registration.ProvisionAgreementRef.CreateMutableInstance();
            }

            _indexTimeseries = registration.IndexTimeseries;
            _indexDataset = registration.IndexDataset;
            _indexAttributes = registration.IndexAttribtues;
            _indexReportingPeriod = registration.IndexReportingPeriod;
        }

        /// <summary>
        ///     Gets or sets the data source.
        /// </summary>
        public virtual IDataSourceMutableObject DataSource
        {
            get
            {
                return _datasource;
            }

            set
            {
                _datasource = value;
            }
        }

        /// <summary>
        ///     Gets the immutable instance.
        /// </summary>
        public override IRegistrationObject ImmutableInstance
        {
            get
            {
                return new RegistrationObjectCore(this);
            }
        }

        /// <summary>
        ///     Gets or sets the index attribtues.
        /// </summary>
        public virtual TertiaryBool IndexAttributes
        {
            get
            {
                return _indexAttributes;
            }

            set
            {
                _indexAttributes = value;
            }
        }

        /// <summary>
        ///     Gets or sets the index dataset.
        /// </summary>
        public virtual TertiaryBool IndexDataset
        {
            get
            {
                return _indexDataset;
            }

            set
            {
                _indexDataset = value;
            }
        }

        /// <summary>
        ///     Gets or sets the index reporting period.
        /// </summary>
        public virtual TertiaryBool IndexReportingPeriod
        {
            get
            {
                return _indexReportingPeriod;
            }

            set
            {
                _indexReportingPeriod = value;
            }
        }

        /// <summary>
        ///     Gets or sets the index time series.
        /// </summary>
        public virtual TertiaryBool IndexTimeseries
        {
            get
            {
                return _indexTimeseries;
            }

            set
            {
                _indexTimeseries = value;
            }
        }

        /// <summary>
        ///     Gets or sets the last updated.
        /// </summary>
        public virtual DateTime? LastUpdated
        {
            get
            {
                return _lastUpdated;
            }

            set
            {
                _lastUpdated = value;
            }
        }

        /// <summary>
        ///     Gets or sets the provision agreement ref.
        /// </summary>
        public virtual IStructureReference ProvisionAgreementRef
        {
            get
            {
                return _provisionAgreementRef;
            }

            set
            {
                _provisionAgreementRef = value;
            }
        }

        /// <summary>
        ///     Gets or sets the valid from.
        /// </summary>
        public virtual DateTime? ValidFrom
        {
            get
            {
                return _validFrom;
            }

            set
            {
                _validFrom = value;
            }
        }

        /// <summary>
        ///     Gets or sets the valid to.
        /// </summary>
        public virtual DateTime? ValidTo
        {
            get
            {
                return _validTo;
            }

            set
            {
                _validTo = value;
            }
        }
    }
}