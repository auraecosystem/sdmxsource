// -----------------------------------------------------------------------
// <copyright file="ProvisionAgreementObjectCore.cs" company="EUROSTAT">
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

using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Diff;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Registry;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Util;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using Org.Sdmxsource.Util.Extensions;

using DataflowRefType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.Registry.DataflowRefType;
using DataProviderRefType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.Registry.DataProviderRefType;
using DataProviderScheme = Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant.DataProviderScheme;
using MetadataflowRefType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.Registry.MetadataflowRefType;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Registry
{
    /// <summary>
    ///     The provision agreement object core.
    /// </summary>
    [Serializable]
    public class ProvisionAgreementObjectCore :
        MaintainableObjectCore<IProvisionAgreementObject, IProvisionAgreementMutableObject>, 
        IProvisionAgreementObject
    {
        /// <summary>
        ///     The log.
        /// </summary>
        private static readonly ILog LOG = LogManager.GetLogger(typeof(ProvisionAgreementObjectCore));

        /// <summary>
        ///     The _dataprovider ref.
        /// </summary>
        private readonly ICrossReference _dataproviderRef;

        /// <summary>
        ///     The _structure useage.
        /// </summary>
        private readonly ICrossReference _structureUseage;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ProvisionAgreementObjectCore" /> class.
        /// </summary>
        /// <param name="provisionAgreementMutable">
        ///     The provision agreement mutable.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws CategorisationStructure exception.
        /// </exception>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        public ProvisionAgreementObjectCore(IProvisionAgreementMutableObject provisionAgreementMutable)
            : base(provisionAgreementMutable)
        {
            LOG.Debug("Building IProvisionAgreementObject from Mutable Object");
            try
            {
                if (provisionAgreementMutable.StructureUsage != null)
                {
                    _structureUseage = new CrossReferenceImpl(this, provisionAgreementMutable.StructureUsage);
                }

                if (provisionAgreementMutable.DataproviderRef != null)
                {
                    _dataproviderRef = new CrossReferenceImpl(this, provisionAgreementMutable.DataproviderRef);
                }
            }
            catch (Exception th)
            {
                throw new SdmxSemmanticException(th, ExceptionCode.ObjectStructureConstructionError, this);
            }

            try
            {
                Validate();
            }
            catch (SdmxSemmanticException e)
            {
                throw new SdmxSemmanticException(e, ExceptionCode.FailValidation, this);
            }

            if (LOG.IsDebugEnabled)
            {
                LOG.DebugFormat("IProvisionAgreementObject Built {0}", SafeGenerateUrn());
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="ProvisionAgreementObjectCore" /> class.
        /// </summary>
        /// <param name="provisionAgreementType">
        ///     The provision agreement type.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws SdmxSemmanticException.
        /// </exception>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        public ProvisionAgreementObjectCore(ProvisionAgreementType provisionAgreementType)
            : base(provisionAgreementType, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ProvisionAgreement))
        {
            LOG.Debug("Building IProvisionAgreementObject from 2.1 SDMX");
            try
            {
                if (provisionAgreementType.StructureUsage != null)
                {
                    StructureUsageReferenceType structureUsage = provisionAgreementType.StructureUsage;
                    _structureUseage = RefUtil.CreateReference(this, structureUsage);
                }

                if (provisionAgreementType.DataProvider != null)
                {
                    DataProviderReferenceType dataProvider = provisionAgreementType.DataProvider;
                    _dataproviderRef = RefUtil.CreateReference(this, dataProvider);
                }
            }
            catch (Exception th)
            {
                throw new SdmxSemmanticException(th, ExceptionCode.ObjectStructureConstructionError, this);
            }

            try
            {
                Validate();
            }
            catch (SdmxSemmanticException e)
            {
                throw new SdmxSemmanticException(e, ExceptionCode.FailValidation, this);
            }

            if (LOG.IsDebugEnabled)
            {
                LOG.DebugFormat("IProvisionAgreementObject Built {0}", SafeGenerateUrn());
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="ProvisionAgreementObjectCore" /> class.
        /// </summary>
        /// <param name="provisionAgreementType">
        ///     The provision agreement type.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws SdmxSemmanticException.
        /// </exception>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        /// <exception cref="ArgumentNullException"><paramref name="provisionAgreementType"/> is <see langword="null" />.</exception>
        public ProvisionAgreementObjectCore(
            Org.Sdmx.Resources.SdmxMl.Schemas.V20.Registry.ProvisionAgreementType provisionAgreementType)
            : base(
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ProvisionAgreement), 
                provisionAgreementType.PassNoNull("provisionAgreementType").validTo, 
                provisionAgreementType.PassNoNull("provisionAgreementType").validFrom, 
                null, 
                null, 
                null, 
                provisionAgreementType.PassNoNull("provisionAgreementType").id, 
                provisionAgreementType.PassNoNull("provisionAgreementType").uri, 
                provisionAgreementType.PassNoNull("provisionAgreementType").Name, 
                provisionAgreementType.PassNoNull("provisionAgreementType").Description, 
                null, 
                provisionAgreementType.PassNoNull("provisionAgreementType").Annotations)
        {
            if (provisionAgreementType == null)
            {
                throw new ArgumentNullException("provisionAgreementType");
            }

            LOG.Debug("Building IProvisionAgreementObject from 2.0 SDMX");
            try
            {
                if (provisionAgreementType.DataflowRef != null)
                {
                    DataflowRefType dataflowRef = provisionAgreementType.DataflowRef;
                    if (dataflowRef.URN != null)
                    {
                        _structureUseage = new CrossReferenceImpl(this, dataflowRef.URN);
                    }
                    else
                    {
                        _structureUseage = new CrossReferenceImpl(
                            this, 
                            dataflowRef.AgencyID, 
                            dataflowRef.DataflowID, 
                            dataflowRef.Version, 
                            SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dataflow));
                    }
                }
                else if (provisionAgreementType.MetadataflowRef != null)
                {
                    MetadataflowRefType mdfRef = provisionAgreementType.MetadataflowRef;
                    if (mdfRef.URN != null)
                    {
                        _structureUseage = new CrossReferenceImpl(this, mdfRef.URN);
                    }
                    else
                    {
                        _structureUseage = new CrossReferenceImpl(this, mdfRef.AgencyID, mdfRef.MetadataflowID, mdfRef.Version, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MetadataFlow));
                    }
                }

                if (provisionAgreementType.DataProviderRef != null)
                {
                    DataProviderRefType dataProviderRef = provisionAgreementType.DataProviderRef;
                    if (dataProviderRef.URN != null)
                    {
                        _dataproviderRef = new CrossReferenceImpl(this, dataProviderRef.URN);
                    }
                    else
                    {
                        _dataproviderRef = new CrossReferenceImpl(
                            this, 
                            dataProviderRef.OrganisationSchemeAgencyID, 
                            dataProviderRef.OrganisationSchemeID, 
                            dataProviderRef.Version, 
                            SdmxStructureEnumType.DataProvider, 
                            dataProviderRef.DataProviderID);
                    }
                }

                // Set Agency ID, Id and Name
                BaseAgencyId = _structureUseage.MaintainableReference.AgencyId;

                if (OriginalId == null)
                {
                    OriginalId = Guid.NewGuid().ToString();
                }

                if (Names.Count == 0)
                {
                    AddNames(new TextTypeWrapperImpl("en", _dataproviderRef.ChildReference.Id + " provising for " + _structureUseage.MaintainableId, this));
                }
            }
            catch (Exception th)
            {
                throw new SdmxSemmanticException(th, ExceptionCode.ObjectStructureConstructionError, this);
            }

            try
            {
                Validate();
            }
            catch (SdmxSemmanticException e)
            {
                throw new SdmxSemmanticException(e, ExceptionCode.FailValidation, this);
            }

            if (LOG.IsDebugEnabled)
            {
                LOG.DebugFormat("IProvisionAgreementObject Built {0}", SafeGenerateUrn());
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
                returnList.Add(StructureUseage);
                returnList.Add(DataproviderRef);
                return returnList;
            }
        }

        /// <summary>
        ///     Gets the dataprovider ref.
        /// </summary>
        public virtual ICrossReference DataproviderRef
        {
            get
            {
                return _dataproviderRef;
            }
        }

        /// <summary>
        ///     Gets the mutable instance.
        /// </summary>
        public override IProvisionAgreementMutableObject MutableInstance
        {
            get
            {
                return new ProvisionAgreementMutableCore(this);
            }
        }

        /// <summary>
        ///     Gets the structure useage.
        /// </summary>
        public virtual ICrossReference StructureUseage
        {
            get
            {
                return _structureUseage;
            }
        }

        /// <summary>
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">
        ///     The agencyScheme.
        /// </param>
        /// <param name="includeFinalProperties">The include final properties flag.</param>
        /// <param name="diffReport"></param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties,IDiffReport diffReport)
        {
            if (sdmxObject == null)
            {
                return false;
            }

            if (sdmxObject.StructureType == StructureType)
            {
                var retValue = true;
                var that = (IProvisionAgreementObject)sdmxObject;
                if (!Equivalent(_structureUseage, that.StructureUseage, "StructureUseage", diffReport))
                {
                    retValue = false;
                }

                if (!Equivalent(_dataproviderRef, that.DataproviderRef, "DataproviderRef", diffReport))
                {
                    retValue = false;
                }

                return DeepEqualsMaintainable(that, includeFinalProperties,diffReport) && retValue;
            }

            return false;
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
        ///     The <see cref="IProvisionAgreementObject" /> .
        /// </returns>
        public override IProvisionAgreementObject GetStub(Uri actualLocation, bool isServiceUrl)
        {
            if (actualLocation == null)
            {
                return this;
            }

            IProvisionAgreementMutableObject mutable = MutableInstance;
            mutable.ExternalReference = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.True);
            if (isServiceUrl)
            {
                mutable.ServiceURL = actualLocation;
            }
            else
            {
                mutable.StructureURL = actualLocation;
            }

            mutable.StructureUsage = null;
            mutable.DataproviderRef = null;

            return mutable.ImmutableInstance;
        }

        /// <summary>
        ///     The validate agency id.
        /// </summary>
        protected internal override void ValidateAgencyId()
        {
            // Do nothing yet, not yet fully built
        }

        /// <summary>
        ///     The validate identifiable attributes.
        /// </summary>
        protected internal override void ValidateIdentifiableAttributes()
        {
            // Do nothing yet, not yet fully built
        }

        /// <summary>
        ///     The validate nameable attributes.
        /// </summary>
        protected override void ValidateNameableAttributes()
        {
            // Do nothing yet, not yet fully built
        }

        /// <summary>
        ///     The validate.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        private void Validate()
        {
            if (!IsExternalReference.IsTrue)
            {
                if (_dataproviderRef == null)
                {
                    throw new SdmxSemmanticException("Provision Agreement missing reference to a data provider");
                }

                if (!_dataproviderRef.MaintainableReference.Version.Equals(DataProviderScheme.FixedVersion))
                {
                    throw new SdmxSemmanticException(
                        "Version 2.0 Data Provider Scheme is no longer supported.  Data Provider Scheme has a fixed version of 1.0 in SDMX 2.1");
                }

                if (_structureUseage == null)
                {
                    throw new SdmxSemmanticException(
                        "Provision Agreement missing reference to a data/metadata flows");
                }
            }

            base.ValidateAgencyId();
            base.ValidateIdentifiableAttributes();
            base.ValidateNameableAttributes();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP EQUALS                             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM MUTABLE OBJECTS             //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
    }
}