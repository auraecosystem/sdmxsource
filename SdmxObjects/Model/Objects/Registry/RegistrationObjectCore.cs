// -----------------------------------------------------------------------
// <copyright file="RegistrationObjectCore.cs" company="EUROSTAT">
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
using System.Collections.Generic;

using log4net;

using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Registry;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Registry;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Util;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using Org.Sdmxsource.Util;
using Org.Sdmxsource.Util.Random;

using RegistrationType = Org.Sdmx.Resources.SdmxMl.Schemas.V21.Registry.RegistrationType;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Registry
{
    /// <summary>
    ///     The registration dataStructureObject core.
    /// </summary>
    public class RegistrationObjectCore : MaintainableObjectCore<IMaintainableObject, IRegistrationMutableObject>, 
                                          IRegistrationObject
    {
        /// <summary>
        ///     The log.
        /// </summary>
        private static readonly ILog Log = LogManager.GetLogger(typeof(RegistrationObjectCore));

        /// <summary>
        ///     The _data source.
        /// </summary>
        private readonly IDataSource _dataSource;

        /// <summary>
        ///     The _index attribtues.
        /// </summary>
        private readonly TertiaryBool _indexAttribtues;

        /// <summary>
        ///     The _index dataset.
        /// </summary>
        private readonly TertiaryBool _indexDataset;

        /// <summary>
        ///     The _index reporting period.
        /// </summary>
        private readonly TertiaryBool _indexReportingPeriod;

        /// <summary>
        ///     The _provision agreement ref.
        /// </summary>
        private readonly ICrossReference _provisionAgreementRef;

        /// <summary>
        ///     The _valid from.
        /// </summary>
        private readonly ISdmxDate _validFrom;

        /// <summary>
        ///     The _valid to.
        /// </summary>
        private readonly ISdmxDate _validTo;

        /// <summary>
        ///     The _index time series.
        /// </summary>
        private readonly TertiaryBool _indexTimeseries;

        /// <summary>
        ///     The _last updated.
        /// </summary>
        private ISdmxDate _lastUpdated;

        /// <summary>
        ///     Initializes a new instance of the <see cref="RegistrationObjectCore" /> class.
        /// </summary>
        /// <param name="registrationMutable">
        ///     The registration mutable.
        /// </param>
        public RegistrationObjectCore(IRegistrationMutableObject registrationMutable)
            : base(registrationMutable)
        {
            _lastUpdated = new SdmxDateCore(DateTime.Now, TimeFormatEnumType.DateTime);
            _indexTimeseries = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            _indexDataset = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            _indexAttribtues = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            _indexReportingPeriod = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            Log.Debug("Building IRegistrationObject from Mutable Object");
            if (registrationMutable.LastUpdated != null)
            {
                _lastUpdated = new SdmxDateCore(registrationMutable.LastUpdated, TimeFormatEnumType.DateTime);
            }

            if (registrationMutable.ValidFrom != null)
            {
                _validFrom = new SdmxDateCore(registrationMutable.ValidFrom, TimeFormatEnumType.DateTime);
            }

            if (registrationMutable.ValidTo != null)
            {
                _validTo = new SdmxDateCore(registrationMutable.ValidTo, TimeFormatEnumType.DateTime);
            }

            if (registrationMutable.ProvisionAgreementRef != null)
            {
                _provisionAgreementRef = new CrossReferenceImpl(this, registrationMutable.ProvisionAgreementRef);
            }

            if (registrationMutable.IndexAttributes != null)
            {
                _indexAttribtues = registrationMutable.IndexAttributes;
            }

            if (registrationMutable.IndexDataset != null)
            {
                _indexDataset = registrationMutable.IndexDataset;
            }

            if (registrationMutable.IndexReportingPeriod != null)
            {
                _indexReportingPeriod = registrationMutable.IndexReportingPeriod;
            }

            if (registrationMutable.IndexTimeseries != null)
            {
                _indexTimeseries = registrationMutable.IndexTimeseries;
            }

            if (registrationMutable.DataSource != null)
            {
                _dataSource = new DataSourceCore(registrationMutable.DataSource, this);
            }

            Validate();
            if (Log.IsDebugEnabled)
            {
                Log.DebugFormat("IRegistrationObject Built {0}", Urn);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="RegistrationObjectCore" /> class.
        /// </summary>
        /// <param name="registrationType">
        ///     The registration type.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="registrationType"/> is <see langword="null" />.</exception>
        public RegistrationObjectCore(RegistrationType registrationType)
            : base(
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Registration), 
                endDate0: null, 
                startDate1: null, 
                version2: null, 
                isFinal3: TertiaryBool.GetFromEnum(TertiaryBoolEnumType.False), 
                agencyId4: "NA", 
                id: registrationType.id, 
                uri: null, 
                name: null, 
                description: null, 
                isExternalReference: TertiaryBool.GetFromEnum(TertiaryBoolEnumType.False), 
                annotationsType: null)
        {
            if (registrationType == null)
            {
                throw new ArgumentNullException("registrationType");
            }

            _lastUpdated = new SdmxDateCore(DateTime.Now, TimeFormatEnumType.DateTime);
            _indexTimeseries = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            _indexDataset = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            _indexAttribtues = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            _indexReportingPeriod = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            Log.Debug("Building IRegistrationObject from 2.1 SDMX");
            if (registrationType.validFrom != null)
            {
                _validFrom = new SdmxDateCore(registrationType.validFrom, TimeFormatEnumType.DateTime);
            }

            if (registrationType.lastUpdated != null)
            {
                _lastUpdated = new SdmxDateCore(registrationType.lastUpdated, TimeFormatEnumType.DateTime);
            }

            if (registrationType.validTo != null)
            {
                _validTo = new SdmxDateCore(registrationType.validTo, TimeFormatEnumType.DateTime);
            }

            if (registrationType.Datasource != null)
            {
                if (ObjectUtil.ValidCollection(registrationType.Datasource.QueryableDataSource))
                {
                    _dataSource = new DataSourceCore(registrationType.Datasource.QueryableDataSource[0], this);
                }
                else if (ObjectUtil.ValidCollection(registrationType.Datasource.SimpleDataSource))
                {
                    _dataSource = new DataSourceCore(
                        registrationType.Datasource.SimpleDataSource[0].ToString(), 
                        this);
                }
            }

            if (registrationType.ProvisionAgreement != null)
            {
                _provisionAgreementRef = RefUtil.CreateReference(this, registrationType.ProvisionAgreement);
            }

            if (registrationType.indexAttributes)
            {
                _indexAttribtues = TertiaryBool.ParseBoolean(registrationType.indexAttributes);
            }

            if (registrationType.indexDataSet)
            {
                _indexDataset = TertiaryBool.ParseBoolean(registrationType.indexDataSet);
            }

            if (registrationType.indexReportingPeriod)
            {
                _indexReportingPeriod = TertiaryBool.ParseBoolean(registrationType.indexReportingPeriod);
            }

            if (registrationType.indexTimeSeries)
            {
                _indexTimeseries = TertiaryBool.ParseBoolean(registrationType.indexTimeSeries);
            }

            Validate();
            if (Log.IsDebugEnabled)
            {
                Log.DebugFormat("IRegistrationObject Built {0}", Urn);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="RegistrationObjectCore" /> class.
        /// </summary>
        /// <param name="registrationType">
        ///     The registration type.
        /// </param>
        /// ///
        /// <exception cref="SdmxNotImplementedException">
        ///     Throws Unsupported Exception.
        /// </exception>
        public RegistrationObjectCore(Org.Sdmx.Resources.SdmxMl.Schemas.V20.Registry.RegistrationType registrationType)
            : base(
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Registration), 
                null, 
                null, 
                null, 
                TertiaryBool.GetFromEnum(TertiaryBoolEnumType.False), 
                "NA", 
                null, 
                null, 
                null, 
                null, 
                TertiaryBool.GetFromEnum(TertiaryBoolEnumType.False), 
                null)
        {
            if (registrationType == null)
            {
                throw new ArgumentNullException("registrationType");
            }

            _lastUpdated = new SdmxDateCore(DateTime.Now, TimeFormatEnumType.DateTime);
            _indexTimeseries = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            _indexDataset = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            _indexAttribtues = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            _indexReportingPeriod = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            Log.Debug("Building IRegistrationObject from 2.0 SDMX");
            if (registrationType.ValidFrom != null)
            {
                _validFrom = new SdmxDateCore(registrationType.ValidFrom.Value, TimeFormatEnumType.DateTime);
            }

            if (registrationType.LastUpdated != null)
            {
                _lastUpdated = new SdmxDateCore(registrationType.LastUpdated.Value, TimeFormatEnumType.DateTime);
            }

            if (registrationType.ValidTo != null)
            {
                _validTo = new SdmxDateCore(registrationType.ValidTo, TimeFormatEnumType.DateTime);
            }

            if (registrationType.Datasource != null)
            {
                _dataSource = new DataSourceCore(registrationType.Datasource, this);
            }

            if (registrationType.ProvisionAgreementRef != null)
            {
                ProvisionAgreementRefType provRef = registrationType.ProvisionAgreementRef;
                if (provRef.URN != null)
                {
                    _provisionAgreementRef = new CrossReferenceImpl(
                        this, 
                        registrationType.ProvisionAgreementRef.URN);
                }
                else if (ObjectUtil.ValidOneString(provRef.DataflowID, provRef.OrganisationSchemeID))
                {
                    throw new SdmxNotImplementedException(
                        "Registrations submitted in version 2.0 of SDMX must reference a "
                        + "Provision agreement by URN.  Note : The 2.1 URN syntax for provision agreements must be used; the 2.0 URN syntax for provision agreements is not longer supported");
                }
            }

            Validate();
            if (Log.IsDebugEnabled)
            {
                Log.DebugFormat("IRegistrationObject Built {0}", Urn);
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="RegistrationObjectCore" /> class.
        /// </summary>
        /// <param name="provRef">
        ///     The prov ref.
        /// </param>
        /// <param name="datasourceType">
        ///     The datasource type.
        /// </param>
        public RegistrationObjectCore(ProvisionAgreementRefType provRef, DatasourceType datasourceType)
            : base(
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Registration), 
                null, 
                null, 
                null, 
                TertiaryBool.GetFromEnum(TertiaryBoolEnumType.False), 
                "NA", 
                null, 
                null, 
                null, 
                null, 
                TertiaryBool.GetFromEnum(TertiaryBoolEnumType.False), 
                null)
        {
            _lastUpdated = new SdmxDateCore(DateTime.Now, TimeFormatEnumType.DateTime);
            _indexTimeseries = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            _indexDataset = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            _indexAttribtues = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            _indexReportingPeriod = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            Log.Debug("Building IRegistrationObject from Provision and Datasource");
            if (datasourceType != null)
            {
                _dataSource = new DataSourceCore(datasourceType, this);
            }

            if (provRef != null)
            {
                _provisionAgreementRef = new CrossReferenceImpl(this, provRef.URN);
            }

            Validate();
            if (Log.IsDebugEnabled)
            {
                Log.DebugFormat("IRegistrationObject Built {0}", Urn);
            }
        }

        /// <summary>
        ///     Gets the cross referenced constrainables.
        /// </summary>
        public virtual IList<ICrossReference> CrossReferencedConstrainables
        {
            get
            {
                IList<ICrossReference> returnList = new List<ICrossReference>();
                returnList.Add(ProvisionAgreementRef);
                return returnList;
            }
        }

        /// <summary>
        ///     Gets the data source.
        /// </summary>
        public virtual IDataSource DataSource
        {
            get
            {
                return _dataSource;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATE                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Gets the index attribtues.
        /// </summary>
        public virtual TertiaryBool IndexAttribtues
        {
            get
            {
                return _indexAttribtues;
            }
        }

        /// <summary>
        ///     Gets the index dataset.
        /// </summary>
        public virtual TertiaryBool IndexDataset
        {
            get
            {
                return _indexDataset;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether indexed.
        /// </summary>
        public virtual bool Indexed
        {
            get
            {
                return _indexAttribtues.IsTrue || _indexDataset.IsTrue || _indexReportingPeriod.IsTrue
                       || _indexTimeseries.IsTrue;
            }
        }

        /// <summary>
        ///     Gets the index reporting period.
        /// </summary>
        public virtual TertiaryBool IndexReportingPeriod
        {
            get
            {
                return _indexReportingPeriod;
            }
        }

        /// <summary>
        ///     Gets the index time series.
        /// </summary>
        public virtual TertiaryBool IndexTimeseries
        {
            get
            {
                return _indexTimeseries;
            }
        }

        /// <summary>
        ///     Gets the last updated.
        /// </summary>
        public virtual ISdmxDate LastUpdated
        {
            get
            {
                return _lastUpdated;
            }
        }

        /// <summary>
        ///     Gets the mutable instance.
        /// </summary>
        public override IRegistrationMutableObject MutableInstance
        {
            get
            {
                return new RegistrationMutableCore(this);
            }
        }

        /// <summary>
        ///     Gets the provision agreement ref.
        /// </summary>
        public virtual ICrossReference ProvisionAgreementRef
        {
            get
            {
                return _provisionAgreementRef;
            }
        }

        /// <summary>
        ///     Gets the Urn
        /// </summary>
        public override sealed Uri Urn
        {
            get
            {
                return base.Urn;
            }
        }

        /// <summary>
        ///     Gets the valid from.
        /// </summary>
        public virtual ISdmxDate ValidFrom
        {
            get
            {
                return _validFrom;
            }
        }

        /// <summary>
        ///     Gets the valid to.
        /// </summary>
        public virtual ISdmxDate ValidTo
        {
            get
            {
                return _validTo;
            }
        }

        /// <summary>
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">
        ///     The dataStructureObject.
        /// </param>
        /// <param name="includeFinalProperties">The include final properties flag.</param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        /// ///
        /// <exception cref="SdmxNotImplementedException">
        ///     Throws Unsupported Exception.
        /// </exception>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties)
        {
            throw new SdmxNotImplementedException("deepEquals on registration");
        }

        /// <summary>
        ///     The get stub.
        /// </summary>
        /// <param name="actualLocation">
        ///     The actual location.
        /// </param>
        /// <param name="isServiceUrl">
        ///     The is service url.
        /// </param>
        /// <returns>
        ///     The <see cref="IMaintainableObject" /> .
        /// </returns>
        public override IMaintainableObject GetStub(Uri actualLocation, bool isServiceUrl)
        {
            return this;
        }

        /// <summary>
        ///     The validate agency id.
        /// </summary>
        protected internal override void ValidateAgencyId()
        {
            // Do nothing yet, not yet fully built
        }

        /// <summary>
        ///     The validate id.
        /// </summary>
        /// <param name="startWithIntAllowed">
        ///     The start with int allowed.
        /// </param>
        protected internal override void ValidateId(bool startWithIntAllowed)
        {
            // Do nothing yet, not yet fully built
        }

        /// <summary>
        ///     The get composites internal.
        /// </summary>
        /// <returns>
        ///     The composites
        /// </returns>
        protected override ISet<ISdmxObject> GetCompositesInternal()
        {
            ISet<ISdmxObject> composites = base.GetCompositesInternal();
            AddToCompositeSet(_dataSource, composites);
            return composites;
        }

        /// <summary>
        ///     The generate id.
        /// </summary>
        /// <returns> The <see cref="string" /> . </returns>
        private string GenerateId()
        {
            return RandomUtil.GenerateRandomString();
        }

        /// <summary>
        ///     The validate.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        private void Validate()
        {
            if (_provisionAgreementRef == null)
            {
                throw new SdmxSemmanticException("Registration must reference a provision agreement");
            }

            if (_provisionAgreementRef.TargetReference
                != SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ProvisionAgreement))
            {
                throw new SdmxSemmanticException(
                    "Registration must reference a provision agreement, actual referenced structre supplied was "
                    + _provisionAgreementRef.TargetReference.GetType());
            }

            if (_dataSource == null)
            {
                throw new SdmxSemmanticException("Registration must have a datasource");
            }

            BaseAgencyId = _provisionAgreementRef.MaintainableReference.AgencyId;
            if (string.IsNullOrWhiteSpace(OriginalId))
            {
                // If an Id was not provided then generate one
                OriginalId = GenerateId();
            }

            if (_lastUpdated == null)
            {
                _lastUpdated = new SdmxDateCore(new DateTime(), TimeFormatEnumType.DateTime);
            }

            base.ValidateId(true);
            base.ValidateAgencyId();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM MUTABLE OBJECTS             //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
    }
}