// -----------------------------------------------------------------------
// <copyright file="MaintainableObjectCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Diff;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Date;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util;
    using Org.Sdmxsource.Util.Attributes;
    using Org.Sdmxsource.Util.Extensions;
    using TextType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.Common.TextType;

    /// <summary>
    ///     The other object core.
    /// </summary>
    /// <typeparam name="T">
    ///     Generic type parameter - IMaintainableObject
    /// </typeparam>
    /// <typeparam name="TK">
    ///     Generic type parameter - IMaintainableMutableObject
    /// </typeparam>
    public abstract class MaintainableObjectCore<T, TK> : NameableCore, IMaintainableObject
        where T : IMaintainableObject where TK : IMaintainableMutableObject
    {
        /// <summary>
        ///     The agency id.
        /// </summary>
        private string _agencyId;

        /// <summary>
        ///     The end date.
        /// </summary>
        private ISdmxDate _endDate;

        /// <summary>
        ///     The is external reference.
        /// </summary>
        private TertiaryBool _isExternalReference;

        /// <summary>
        ///     The is final.
        /// </summary>
        private TertiaryBool _isFinal;

        /// <summary>
        ///     The service url.
        /// </summary>
        private Uri _serviceUrl;

        /// <summary>
        ///     The start date.
        /// </summary>
        private ISdmxDate _startDate;

        /// <summary>
        ///     The structure url.
        /// </summary>
        private Uri _structureUrl;

        /// <summary>
        ///     The version.
        /// </summary>
        private string _version;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MaintainableObjectCore{T,TK}" /> class.
        /// </summary>
        /// <param name="agencyScheme">
        ///     The itemMutableObject.
        /// </param>
        /// <param name="actualLocation">
        ///     The actual location.
        /// </param>
        /// <param name="isServiceUrl">
        ///     The is service url.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        protected internal MaintainableObjectCore(
            [ValidatedNotNull] IMaintainableObject agencyScheme,
            Uri actualLocation,
            bool isServiceUrl)
            : base(agencyScheme)
        {
            this._isFinal = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            this._isExternalReference = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.True);
            this._endDate = agencyScheme.EndDate;
            this._startDate = agencyScheme.StartDate;
            this._version = agencyScheme.Version;
            this._agencyId = agencyScheme.AgencyId;
            this._serviceUrl = agencyScheme.ServiceUrl;
            this._structureUrl = agencyScheme.StructureUrl;
            //if (actualLocation == null)
            //{
            //    throw new SdmxSemmanticException(
            //        "Stub Objects require a Uri defining the actual service to obtain the full Sdmx artefact from");
            //}

            if (isServiceUrl)
            {
                this._serviceUrl = actualLocation;
            }
            else
            {
                this._structureUrl = actualLocation;
            }

            if (agencyScheme.IsFinal != null)
            {
                this._isFinal = agencyScheme.IsFinal;
            }

            this.ValidateMaintainableAttributes();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM MUTABLE OBJECT                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////    

        /// <summary>
        ///     Initializes a new instance of the <see cref="MaintainableObjectCore{T,TK}" /> class.
        /// </summary>
        /// <param name="itemMutableObject">
        ///     The itemMutableObject.
        /// </param>
        protected internal MaintainableObjectCore(IMaintainableMutableObject itemMutableObject)
            : base(itemMutableObject, null)
        {
            if (itemMutableObject == null)
            {
                throw new ArgumentNullException("itemMutableObject");
            }

            this._isExternalReference = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            this._agencyId = itemMutableObject.AgencyId;

            // missing fix from 0.9.9
            if (itemMutableObject.StartDate != null)
            {
                this._startDate = new SdmxDateCore(itemMutableObject.StartDate, TimeFormatEnumType.DateTime);
            }

            if (itemMutableObject.EndDate != null)
            {
                this._endDate = new SdmxDateCore(itemMutableObject.EndDate, TimeFormatEnumType.DateTime);
            }

            if (itemMutableObject.FinalStructure != null)
            {
                this._isFinal = itemMutableObject.FinalStructure;
            }
            else
            {
                // SDMX 3.0.0 ?
                this._isFinal = null;
            }

            if (itemMutableObject.ExternalReference != null)
            {
                this._isExternalReference = itemMutableObject.ExternalReference;
            }

            if (itemMutableObject.Stub)
            {
                this._isExternalReference = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.True);
            }

            if (itemMutableObject.ServiceURL != null)
            {
                this.ServiceUrl = itemMutableObject.ServiceURL;
            }

            if (itemMutableObject.StructureURL != null)
            {
                this.StructureUrl = itemMutableObject.StructureURL;
            }

            this._version = itemMutableObject.Version;
            this.SdmxVersion = itemMutableObject.SdmxVersion;
            this.ValidateMaintainableAttributes();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="MaintainableObjectCore{T,TK}" /> class.
        /// </summary>
        /// <param name="createdFrom">
        ///     The created from.
        /// </param>
        /// <param name="structureType">
        ///     The structure type.
        /// </param>
        protected internal MaintainableObjectCore(MaintainableType createdFrom, SdmxStructureType structureType)
            : base(createdFrom, structureType, null)
        {
            if (createdFrom == null)
            {
                throw new ArgumentNullException("createdFrom");
            }
            SdmxVersion = SdmxStandard.VersionTwoPointOne;

            this._isFinal = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            this._isExternalReference = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            this._agencyId = createdFrom.agencyID;
            if (createdFrom.validFrom != null)
            {
                this._startDate = new SdmxDateCore(createdFrom.validFrom.Value, TimeFormatEnumType.DateTime);
            }

            if (createdFrom.validTo != null)
            {
                this._endDate = new SdmxDateCore(createdFrom.validTo.Value, TimeFormatEnumType.DateTime);
            }

            // In .NET the isFinal from XML Schema classes is either false or true. 
            this._isFinal = CreateTertiary(createdFrom.isFinal, createdFrom.isFinal);
            this._version = createdFrom.version;
            this._isExternalReference = CreateTertiary(createdFrom.isExternalReference, createdFrom.isExternalReference);
            this.ServiceUrl = createdFrom.serviceURL;
            this.StructureUrl = createdFrom.structureURL;
            this.ValidateMaintainableAttributes();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="MaintainableObjectCore{T,TK}" /> class.
        /// </summary>
        /// <param name="structureType">
        ///     The structure type.
        /// </param>
        /// <param name="endDate0">
        ///     The end date 0.
        /// </param>
        /// <param name="startDate1">
        ///     The start date 1.
        /// </param>
        /// <param name="version2">
        ///     The version 2.
        /// </param>
        /// <param name="isFinal3">
        ///     The is final 3.
        /// </param>
        /// <param name="agencyId4">
        ///     The agency id 4.
        /// </param>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <param name="uri">
        ///     The uri.
        /// </param>
        /// <param name="name">
        ///     The name.
        /// </param>
        /// <param name="description">
        ///     The description.
        /// </param>
        /// <param name="isExternalReference">
        ///     The is external reference.
        /// </param>
        /// <param name="annotationsType">
        ///     The annotations type.
        /// </param>
        protected internal MaintainableObjectCore(
            SdmxStructureType structureType, 
            object endDate0, 
            object startDate1, 
            string version2, 
            TertiaryBool isFinal3, 
            string agencyId4, 
            string id, 
            Uri uri, 
            IList<TextType> name, 
            IList<TextType> description, 
            TertiaryBool isExternalReference, 
            AnnotationsType annotationsType)
            : base(structureType, id, uri, name, description, annotationsType, null)
        {
            this._isFinal = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            this._isExternalReference = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            this._agencyId = agencyId4;
            SdmxVersion = SdmxStandard.VersionTwo;
            if (startDate1 != null)
            {
                var norm = DateUtil.FormatDate(startDate1, true);
                this._startDate = new SdmxDateCore(norm, TimeFormatEnumType.DateTime);
            }

            if (endDate0 != null)
            {
                var norm = DateUtil.FormatDate(endDate0, false);
                this._endDate = new SdmxDateCore(norm, TimeFormatEnumType.DateTime);
            }

            if (isFinal3 != null)
            {
                this._isFinal = isFinal3;
            }

            this._version = version2;
            if (isExternalReference != null)
            {
                this._isExternalReference = isExternalReference;
            }

            if (this._isExternalReference.EnumType == TertiaryBoolEnumType.True)
            {
                this.StructureUrl = uri;
            }

            this.ValidateMaintainableAttributes();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="MaintainableObjectCore{T,TK}" /> class.
        /// </summary>
        /// <param name="structureType">
        ///     The structure type.
        /// </param>
        /// <param name="version0">
        ///     The version 0.
        /// </param>
        /// <param name="agencyId1">
        ///     The agency id 1.
        /// </param>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <param name="uri">
        ///     The uri.
        /// </param>
        /// <param name="name">
        ///     The name.
        /// </param>
        /// <param name="isExternalReference2">
        ///     The is external reference 2.
        /// </param>
        /// <param name="annotationsType">
        ///     The annotations type.
        /// </param>
        protected internal MaintainableObjectCore(
            SdmxStructureType structureType, 
            string version0, 
            string agencyId1, 
            string id, 
            Uri uri, 
            IList<Org.Sdmx.Resources.SdmxMl.Schemas.V10.Common.TextType> name, 
            TertiaryBool isExternalReference2, 
            Org.Sdmx.Resources.SdmxMl.Schemas.V10.Common.AnnotationsType annotationsType)
            : base(structureType, id, uri, name, null, annotationsType, null)
        {
            this._isFinal = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            this._isExternalReference = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            this._agencyId = agencyId1;
            this._version = version0;
            SdmxVersion = SdmxStandard.VersionOne;
            this._isExternalReference = isExternalReference2;
            if (this._isExternalReference == TertiaryBoolEnumType.True)
            {
                this.StructureUrl = uri;
            }

            this.ValidateMaintainableAttributes();
        }

        /// <summary>
        ///     Gets the agency id.
        /// </summary>
        public virtual string AgencyId
        {
            get
            {
                return this._agencyId;
            }
        }

        /// <summary>
        ///     Gets or sets the agency id.
        /// </summary>
        public string BaseAgencyId
        {
            get
            {
                return this._agencyId;
            }

            set
            {
                this._agencyId = value;

                this.ValidateAgencyId();
            }
        }

        /// <summary>
        ///     Gets or sets the end date.
        /// </summary>
        public ISdmxDate EndDate
        {
            get
            {
                return this._endDate;
            }

            set
            {
                this._endDate = value;

                this.ValidateStartAndEndDates();
            }
        }

        /// <summary>
        ///     Gets the is external reference.
        /// </summary>
        /// <returns> The <see cref="TertiaryBool" /> . </returns>
        public TertiaryBool IsExternalReference
        {
            get
            {
                return this._isExternalReference;
            }
        }

        /// <summary>
        ///     Gets or sets is final.
        /// </summary>
        public TertiaryBool IsFinal
        {
            get
            {
                return this._isFinal;
            }

            set
            {
                this._isFinal = value;
            }
        }

        /// <summary>
        ///     Gets the mutable instance.
        /// </summary>
        public abstract TK MutableInstance { get; }

        /// <summary>
        ///     Gets the service url.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        public Uri ServiceUrl
        {
            get
            {
                return this._serviceUrl;
            }

            private set
            {
                if (value == null)
                {
                    this._serviceUrl = null;
                    return;
                }

                try
                {
                    this._serviceUrl = value;
                }
                catch (Exception th)
                {
                    throw new SdmxSemmanticException(
                        "Could not create attribute 'serviceURL' with value '" + value + "'", 
                        th);
                }
            }
        }

        /// <summary>
        ///     Gets or sets the start date.
        /// </summary>
        public ISdmxDate StartDate
        {
            get
            {
                return this._startDate;
            }

            set
            {
                this._startDate = value;

                this.ValidateStartAndEndDates();
            }
        }

        /// <summary>
        ///     Gets the structure url.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        public Uri StructureUrl
        {
            get
            {
                return this._structureUrl;
            }

            private set
            {
                if (value == null)
                {
                    this._structureUrl = null;
                    return;
                }

                try
                {
                    this._structureUrl = value;
                }
                catch (Exception th)
                {
                    throw new SdmxSemmanticException(
                        "Could not create attribute 'structureURL' with value '" + value + "'", 
                        th);
                }
            }
        }

        /// <summary>
        ///     Gets the version.
        /// </summary>
        public virtual string Version
        {
            get
            {
                return this._version;
            }
        }

        /// <summary>
        /// Always returns false.
        /// </summary>
        public virtual bool IsFixedVersion => false;

        /// <summary>
        ///     Gets the mutable instance.
        /// </summary>
        IMaintainableMutableObject IMaintainableObject.MutableInstance
        {
            get
            {
                return this.MutableInstance;
            }
        }

        /// <summary>
        ///     The compare to.
        /// </summary>
        /// <param name="other">
        ///     The other.
        /// </param>
        /// <returns>
        ///     The <see cref="int" /> .
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null" />.</exception>
        public virtual int CompareTo(IMaintainableObject other)
        {
            if (other == null)
            {
                throw new ArgumentNullException("other");
            }

            return VersionableUtil.IsHigherVersion(this._version, other.Version) ? +1 : -1;
        }

        /// <summary>
        ///     from org.sdmxsource.sdmx.api.model.sdmxObjects.base.IMaintainableObject
        /// </summary>
        /// <param name="actualLocation">
        ///     The actual Location.
        /// </param>
        /// <param name="isServiceUrl">
        ///     The is Service Uri.
        /// </param>
        /// <summary>
        ///     from org.sdmxsource.sdmx.api.model.sdmxObjects.base.IMaintainableObject
        /// </summary>
        /// <returns>
        ///     The <typeparamref name="T"/>
        /// </returns>
        public abstract T GetStub(Uri actualLocation, bool isServiceUrl);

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
        IMaintainableObject IMaintainableObject.GetStub(Uri actualLocation, bool isServiceUrl)
        {
            return this.GetStub(actualLocation, isServiceUrl);
        }

        /// <summary>
        ///     Perform a deep equal comparison against <paramref name="maintainableObject" />
        /// </summary>
        /// <param name="maintainableObject">
        ///     The maintainable object to compare against
        /// </param>
        /// <param name="includeFinalProperties">
        ///     Set to true to compare final properties.
        ///     These are <see cref="StartDate" />, <see cref="EndDate" />, <see cref="IsExternalReference" />,
        ///     <see cref="ServiceUrl" />
        ///     and <see cref="StructureUrl" />. Otherwise those are ignored.
        /// </param>
        /// <param name="diffReport"></param>
        /// <returns>
        ///     True if the <paramref name="maintainableObject" /> deep equals this instance; otherwise false
        /// </returns>
        protected internal bool DeepEqualsMaintainable(IMaintainableObject maintainableObject, bool includeFinalProperties, IDiffReport diffReport)
        {
            if (maintainableObject == null)
            {
                return false;
            }
            var retValue = true;
            if (includeFinalProperties)
            {
                if (!this.Equivalent(this._startDate, maintainableObject.StartDate,"startDate",diffReport))
                {
                    retValue = false;
                }

                if (!this.Equivalent(this._endDate, maintainableObject.EndDate, "endDate", diffReport))
                {
                    retValue = false;
                }

                if (
                    !this.Equivalent(
                        this._isExternalReference.IsTrue, 
                        maintainableObject.IsExternalReference.IsTrue,"externalReference",diffReport))
                {
                    retValue = false;
                }

                if (!this.Equivalent(this._serviceUrl, maintainableObject.ServiceUrl,"serviceUrl",diffReport))
                {
                    retValue = false;
                }

                if (!this.Equivalent(this._structureUrl, maintainableObject.StructureUrl, "structureUrl", diffReport))
                {
                    retValue = false;
                }
            }

            if (!this.Equivalent(this._agencyId, maintainableObject.AgencyId, "agencyId", diffReport))
            {
                retValue = false;
            }

            if (!this.Equivalent(this._isFinal.IsTrue, maintainableObject.IsFinal.IsTrue,"isFinal",diffReport))
            {
                retValue = false;
            }

            return this.DeepEqualsNameable(maintainableObject, includeFinalProperties) && retValue;
        }

        /// <summary>
        ///     The validate agency id.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        protected internal virtual void ValidateAgencyId()
        {
            if (string.IsNullOrWhiteSpace(this.AgencyId))
            {
                throw new SdmxSemmanticException(ExceptionCode.StructureMaintainableMissingAgency, this.StructureType);
            }
        }

        /// <summary>
        ///     The validate start and end dates
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        protected internal virtual void ValidateStartAndEndDates()
        {
            if (this.EndDate != null && this._startDate != null)
            {
                if (this._startDate.IsLater(this.EndDate))
                {
                    throw new SdmxSemmanticException(ExceptionCode.EndDateBeforeStartDate);
                }
            }
        }

        /// <summary>
        ///     Validates the version and final flag values
        /// </summary>
        protected internal virtual void ValidateVersion()
        {
            if (string.IsNullOrWhiteSpace(this._version))
            {
                this._version = MaintainableObject.DefaultVersion;
            }

            if (!VersionableUtil.ValidVersion(this._version))
            {
                throw new SdmxSemmanticException(ExceptionCode.StructureInvalidVersion, this._version);
            }

            // check if version is valid for SDMX 3.0 and set/reset the flag.
            // Unset isFinal means it is not final 
            if (_isFinal == null)
            {
                // if it is not an old version of SDMX then isFinal depends on the version alone
                // we should not check for SDMX 3 because every version after SDMX 3 will most likely have the same behavior as SDMX 3
                // We also consider Null a possible SDMX 3 since it is create by Mutable
                if (!SdmxVersion.IsOneOf(SdmxStandard.VersionOne, SdmxStandard.VersionTwo, SdmxStandard.VersionTwoPointOne))
                {
                    // SDMX 3 or later
                    if (VersionableUtil.IsSemanticArtefactVersion(_version))
                    {
                        // semantic version so we check the draft
                        _isFinal = TertiaryBool.ParseBoolean(VersionableUtil.IsFinal(_version));
                    }
                    else
                    {
                        // either we don't know the sdmx version or we have non semantic versions in SDMX 3.0.0 
                        // which are considered non final
                        _isFinal = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
                    }
                }
                else
                {
                    _isFinal = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
                }
            }
            else if (!SdmxVersion.IsOneOf(SdmxStandard.VersionOne, SdmxStandard.VersionTwo, SdmxStandard.VersionTwoPointOne)
                    && _isFinal.IsUnset()
                    && !VersionableUtil.IsFinal(_version))
            {
                // normally Unset is equal to False but in some places it is not
                // so if is not 3.0.0 and contains '-' and is final is unset we set it to false.
                _isFinal = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.False);
            }

            // in many places in code we incorrectly assume tha semantic versions are 3.0.0 only 
            // but it is possible to have a non-final SDMX 2.x artefact with X.Y.Z version without extension
            // to avoid being treated as final we append the draft extension
            if (!_isFinal.IsTrue && VersionableUtil.IsSemanticArtefactVersion(_version) && VersionableUtil.IsFinal(_version))
            {
                _version += "-draft";
            }
            
            // validate that the final flag is set correctly
            if (!VersionableUtil.IsFinal(_version) && _isFinal.IsTrue)
            {
                throw new SdmxSemmanticException("Final flag is not compatible with the version of the artefact");
            }
        }

        /// <summary>
        ///     The validate other attributes.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        protected internal void ValidateMaintainableAttributes()
        {
            this.ValidateAgencyId();

            this.ValidateVersion();

            this.ValidateStartAndEndDates();

            if (this._isExternalReference == null)
            {
                this._isExternalReference = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);
            }

            if (this._isExternalReference.IsTrue)
            {
                if (this._structureUrl == null && this._serviceUrl == null)
                {
                    throw new SdmxSemmanticException(ExceptionCode.ExternalStructureMissingUri);
                }
            }

            if (!string.IsNullOrWhiteSpace(this.Id))
            {
                if (this.Id.Equals("ALL"))
                {
                    throw new SdmxSemmanticException("ALL is a reserved word and can not be used for an id");
                }
            }
        }

        /// <summary>
        ///     Gets the as reference.
        /// </summary>
        /// <value>
        ///     The structure reference.
        /// </value>
        public override IStructureReference AsReference
        {
            get
            {
                return new StructureReferenceImpl(this) { IsFinal = this._isFinal};
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public SdmxStandard SdmxVersion { get; set; }


        /*public IMaintainableObject GetStub(Uri actualLocation, bool isServiceUrl);
        public IMaintainableMutableObject MutableInstance { get; }*/

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP EQUALS                             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM ITSELF, CREATES STUB OBJECT //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////    
    }
}