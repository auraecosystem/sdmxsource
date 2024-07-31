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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Registry
{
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
                    this._structureUseage = new CrossReferenceImpl(this, provisionAgreementMutable.StructureUsage);
                }

                if (provisionAgreementMutable.DataproviderRef != null)
                {
                    this._dataproviderRef = new CrossReferenceImpl(this, provisionAgreementMutable.DataproviderRef);
                }
            }
            catch (Exception th)
            {
                throw new SdmxSemmanticException(th, ExceptionCode.ObjectStructureConstructionError, this);
            }

            try
            {
                this.Validate();
            }
            catch (SdmxSemmanticException e)
            {
                throw new SdmxSemmanticException(e, ExceptionCode.FailValidation, this);
            }

            if (LOG.IsDebugEnabled)
            {
                LOG.DebugFormat("IProvisionAgreementObject Built {0}", this.SafeGenerateUrn());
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
                    this._structureUseage = RefUtil.CreateReference(this, structureUsage);
                }

                if (provisionAgreementType.DataProvider != null)
                {
                    DataProviderReferenceType dataProvider = provisionAgreementType.DataProvider;
                    this._dataproviderRef = RefUtil.CreateReference(this, dataProvider);
                }
            }
            catch (Exception th)
            {
                throw new SdmxSemmanticException(th, ExceptionCode.ObjectStructureConstructionError, this);
            }

            try
            {
                this.Validate();
            }
            catch (SdmxSemmanticException e)
            {
                throw new SdmxSemmanticException(e, ExceptionCode.FailValidation, this);
            }

            if (LOG.IsDebugEnabled)
            {
                LOG.DebugFormat("IProvisionAgreementObject Built {0}", this.SafeGenerateUrn());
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
                        this._structureUseage = new CrossReferenceImpl(this, dataflowRef.URN);
                    }
                    else
                    {
                        this._structureUseage = new CrossReferenceImpl(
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
                        this._structureUseage = new CrossReferenceImpl(this, mdfRef.URN);
                    }
                    else
                    {
                        this._structureUseage = new CrossReferenceImpl(this, mdfRef.AgencyID, mdfRef.MetadataflowID, mdfRef.Version, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MetadataFlow));
                    }
                }

                if (provisionAgreementType.DataProviderRef != null)
                {
                    DataProviderRefType dataProviderRef = provisionAgreementType.DataProviderRef;
                    if (dataProviderRef.URN != null)
                    {
                        this._dataproviderRef = new CrossReferenceImpl(this, dataProviderRef.URN);
                    }
                    else
                    {
                        this._dataproviderRef = new CrossReferenceImpl(
                            this, 
                            dataProviderRef.OrganisationSchemeAgencyID, 
                            dataProviderRef.OrganisationSchemeID, 
                            dataProviderRef.Version, 
                            SdmxStructureEnumType.DataProvider, 
                            dataProviderRef.DataProviderID);
                    }
                }

                // Set Agency ID, Id and Name
                this.BaseAgencyId = this._structureUseage.MaintainableReference.AgencyId;

                if (this.OriginalId == null)
                {
                    this.OriginalId = Guid.NewGuid().ToString();
                }

                if (this.Names.Count == 0)
                {
                    this.AddNames(new TextTypeWrapperImpl("en", this._dataproviderRef.ChildReference.Id + " provising for " + this._structureUseage.MaintainableId, this));
                }
            }
            catch (Exception th)
            {
                throw new SdmxSemmanticException(th, ExceptionCode.ObjectStructureConstructionError, this);
            }

            try
            {
                this.Validate();
            }
            catch (SdmxSemmanticException e)
            {
                throw new SdmxSemmanticException(e, ExceptionCode.FailValidation, this);
            }

            if (LOG.IsDebugEnabled)
            {
                LOG.DebugFormat("IProvisionAgreementObject Built {0}", this.SafeGenerateUrn());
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
                returnList.Add(this.StructureUseage);
                returnList.Add(this.DataproviderRef);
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
                return this._dataproviderRef;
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
                return this._structureUseage;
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

            if (sdmxObject.StructureType == this.StructureType)
            {
                var retValue = true;
                var that = (IProvisionAgreementObject)sdmxObject;
                if (!this.Equivalent(this._structureUseage, that.StructureUseage, "StructureUseage", diffReport))
                {
                    retValue = false;
                }

                if (!this.Equivalent(this._dataproviderRef, that.DataproviderRef, "DataproviderRef", diffReport))
                {
                    retValue = false;
                }

                return this.DeepEqualsMaintainable(that, includeFinalProperties,diffReport) && retValue;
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

            IProvisionAgreementMutableObject mutable = this.MutableInstance;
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
            if (!this.IsExternalReference.IsTrue)
            {
                if (this._dataproviderRef == null)
                {
                    throw new SdmxSemmanticException("Provision Agreement missing reference to a data provider");
                }

                if (!this._dataproviderRef.MaintainableReference.Version.Equals(DataProviderScheme.FixedVersion))
                {
                    throw new SdmxSemmanticException(
                        "Version 2.0 Data Provider Scheme is no longer supported.  Data Provider Scheme has a fixed version of 1.0 in SDMX 2.1");
                }

                if (this._structureUseage == null)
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