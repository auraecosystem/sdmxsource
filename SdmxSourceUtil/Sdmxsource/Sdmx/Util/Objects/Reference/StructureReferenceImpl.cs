// -----------------------------------------------------------------------
// <copyright file="StructureReferenceImpl.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxSourceUtil.
//     SdmxSourceUtil is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxSourceUtil is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxSourceUtil.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------


using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Util;

namespace Org.Sdmxsource.Sdmx.Util.Objects.Reference
{
    /// <summary>
    ///     This bean guarantees that agencyId, MaintainableId and Version will always be non null.
    ///     <p />
    ///     If this bean is constructed with no version information then version 1.0 is assumed
    /// </summary>
    public class StructureReferenceImpl : IStructureReference
    {
        /// <summary>
        ///     The agency id.
        /// </summary>
        private string _agencyId;

        /// <summary>
        ///     The child reference.
        /// </summary>
        private IIdentifiableRefObject _childReference;

        /// <summary>
        ///     The hash code.
        /// </summary>
        private int _hashcode;

        /// <summary>
        ///     The maintainable id.
        /// </summary>
        private string _maintainableId;

        /// <summary>
        ///     The structure type.
        /// </summary>
        private SdmxStructureType _structureEnumType;

        /// <summary>
        ///     The target structure type.
        /// </summary>
        private SdmxStructureType _targetStructureType;

        /// <summary>
        ///     The version.
        /// </summary>
        private string _version;
        /// <summary>
        /// Structure is final
        /// </summary>
        private TertiaryBool _isFinal;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureReferenceImpl" /> class.
        /// </summary>
        public StructureReferenceImpl()
        {
            _hashcode = -1;

            // Default Constructor
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureReferenceImpl" /> class.
        /// </summary>
        /// <param name="urn">
        ///     The urn.
        /// </param>
        public StructureReferenceImpl(string urn)
            : this(new Uri(urn))
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureReferenceImpl" /> class.
        /// </summary>
        /// <param name="urn">
        ///     The urn.
        /// </param>
        public StructureReferenceImpl(Uri urn)
        {
            if (urn == null)
            {
                throw new ArgumentNullException("urn");
            }

            // TODO make UrnUtil work with Uri
            string urnvalue = urn.ToString();
            _hashcode = -1;
            SdmxStructureType targetStructureEnum = UrnUtil.GetIdentifiableType(urnvalue);
            UrnUtil.ValidateURN(urnvalue, targetStructureEnum);
            string[] components = UrnUtil.GetUrnComponents(urnvalue);
            _agencyId = components[0].Length == 0 || components[0].Equals("*") ? null : components[0];         
            _maintainableId = components[1].Length == 0 || components[1].Equals("*") ? null : components[1];
            var tempVersion = UrnUtil.GetVersionFromUrn(urnvalue);
            _version = tempVersion != null && (tempVersion.Length == 0 || tempVersion.Equals("*")) ? null : tempVersion;   
            //if (string.IsNullOrEmpty(this._version))
            //{
            //    this._version = MaintainableObject.DefaultVersion;
            //}

            _targetStructureType = targetStructureEnum;

            if (!targetStructureEnum.IsMaintainable && targetStructureEnum.IsIdentifiable)
            {
                var identfiableIds = new string[components.Length - 2];

                // $$$ String[] identfiableIds = Arrays.copyOfRange(components, 2, components.length);
                Array.ConstrainedCopy(components, 2, identfiableIds, 0, components.Length - 2);
                _childReference = new IdentifiableRefObjetcImpl(this, identfiableIds, targetStructureEnum);
                while (true)
                {
                    targetStructureEnum = targetStructureEnum.ParentStructureType;
                    if (targetStructureEnum.IsMaintainable)
                    {
                        _structureEnumType = targetStructureEnum;
                        break;
                    }
                }
                if (_childReference.Id.Length == 0 || _childReference.Id.Equals("*"))
                {
                    _childReference = null;
                }
            }
            else
            {
                _structureEnumType = targetStructureEnum;
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureReferenceImpl" /> class.
        /// </summary>
        /// <param name="xref">
        ///     The cross-reference <see cref="IMaintainableObject" /> .
        /// </param>
        /// <param name="structureEnumType">
        ///     The structure type.
        /// </param>
        public StructureReferenceImpl(IMaintainableRefObject xref, SdmxStructureType structureEnumType)
        {
            _hashcode = -1;
            if (xref != null)
            {
                SetInformation(xref.AgencyId, xref.MaintainableId, xref.Version, structureEnumType);
            }
            else
            {
                SetInformation(null, null, null, structureEnumType);
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureReferenceImpl" /> class.
        /// </summary>
        /// <param name="structureEnumType">
        ///     The structure type.
        /// </param>
        public StructureReferenceImpl(SdmxStructureType structureEnumType)
            : this(null, structureEnumType)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureReferenceImpl" /> class.
        /// </summary>
        /// <param name="identifiable">
        ///     The <see cref="IIdentifiableObject" /> to reference
        /// </param>
        public StructureReferenceImpl(IIdentifiableObject identifiable)
            : this(identifiable != null ? identifiable.Urn : null)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureReferenceImpl" /> class.
        /// </summary>
        /// <param name="parentMaint">
        ///     The maintainable parent
        /// </param>
        /// <param name="targetStructure">
        ///     The structure type.
        /// </param>
        /// <param name="identfiableIds">
        ///     The identifiable ids.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="parentMaint"/> is <see langword="null" />.</exception>
        public StructureReferenceImpl(
            IMaintainableObject parentMaint, 
            SdmxStructureType targetStructure, 
            IList<string> identfiableIds)
        {
            if (parentMaint == null)
            {
                throw new ArgumentNullException("parentMaint");
            }

            SetInformationFromList(
                parentMaint.AgencyId, 
                parentMaint.Id, 
                parentMaint.Version, 
                targetStructure, 
                identfiableIds);
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureReferenceImpl" /> class.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <param name="maintainableId">
        ///     The maintainable id.
        /// </param>
        /// <param name="version">
        ///     The version.
        /// </param>
        /// <param name="targetStructureEnum">
        ///     The target structure type.
        /// </param>
        /// <param name="identfiableIds">
        ///     The identifiable ids.
        /// </param>
        public StructureReferenceImpl(
            string agencyId, 
            string maintainableId, 
            string version, 
            SdmxStructureType targetStructureEnum, 
            IList<string> identfiableIds)
        {
            _hashcode = -1;
            SetInformationFromList(agencyId, maintainableId, version, targetStructureEnum, identfiableIds);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StructureReferenceImpl"/> class.
        /// this constructor creates a copy of the structure reference
        /// </summary>
        /// <param name="structureReference">The structure reference.</param>
        /// <exception cref="ArgumentNullException"><paramref name="structureReference"/> is <see langword="null" />.</exception>
        public StructureReferenceImpl(IStructureReference structureReference)
        {
            if (structureReference == null)
            {
                throw new ArgumentNullException("structureReference");
            }

            _hashcode = -1;
            SetInformationFromList(
                structureReference.MaintainableReference.AgencyId, 
                structureReference.MaintainableReference.MaintainableId, 
                structureReference.MaintainableReference.Version, 
                structureReference.TargetReference, 
                structureReference.IdentifiableIds);
        } 

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureReferenceImpl" /> class.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <param name="maintainableId">
        ///     The maintainable id.
        /// </param>
        /// <param name="version">
        ///     The version.
        /// </param>
        /// <param name="targetStructureEnum">
        ///     The target structure type.
        /// </param>
        /// <param name="identfiableIds">
        ///     The identifiable ids.
        /// </param>
        public StructureReferenceImpl(
            string agencyId, 
            string maintainableId, 
            string version, 
            SdmxStructureType targetStructureEnum, 
            params string[] identfiableIds)
        {
            _hashcode = -1;
            SetInformation(agencyId, maintainableId, version, targetStructureEnum, identfiableIds);
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureReferenceImpl" /> class.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <param name="maintainableId">
        ///     The maintainable id.
        /// </param>
        /// <param name="version">
        ///     The version.
        /// </param>
        /// <param name="targetStructureEnum">
        ///     The target structure type.
        /// </param>
        /// <param name="identfiableIds">
        ///     The identifiable ids.
        /// </param>
        public StructureReferenceImpl(
            string agencyId, 
            string maintainableId, 
            string version, 
            SdmxStructureEnumType targetStructureEnum, 
            params string[] identfiableIds)
            : this(agencyId, maintainableId, version, SdmxStructureType.GetFromEnum(targetStructureEnum), identfiableIds)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureReferenceImpl" /> class.
        /// </summary>
        /// <param name="crossReference">
        ///     The cross reference.
        /// </param>
        /// <param name="structureEnumType">
        ///     The structure type.
        /// </param>
        public StructureReferenceImpl(IMaintainableRefObject crossReference, SdmxStructureEnumType structureEnumType)
            : this(crossReference, SdmxStructureType.GetFromEnum(structureEnumType))
        {
        }

        /// <summary>
        ///     Gets or sets the agency id.
        /// </summary>
        public virtual string AgencyId
        {
            get
            {
                return _agencyId;
            }

            set
            {
                _agencyId = !string.IsNullOrWhiteSpace(value) ? value : null;
            }
        }

        /// <summary>
        ///     Gets or sets the child reference.
        /// </summary>
        public IIdentifiableRefObject ChildReference
        {
            get
            {
                return _childReference;
            }
            set
            {
                _childReference = value;
            }
        }

        /// <summary>
        ///     Gets the full id.
        /// </summary>
        public string FullId
        {
            get
            {
                if (_childReference == null)
                {
                    return null;
                }

                string returnString = string.Empty;

                string concat = string.Empty;

                foreach (string currentId in IdentifiableIds)
                {
                    returnString += concat + currentId;
                    concat = ".";
                }

                if (_targetStructureType.EnumType == SdmxStructureEnumType.Agency)
                {
                    if (_agencyId != null && !_agencyId.Equals(AgencyScheme.DefaultScheme))
                    {
                        returnString = _agencyId + "." + returnString;
                    }
                }

                return returnString;
            }
        }

        /// <summary>
        ///     Gets the identifiable ids.
        /// </summary>
        public virtual IList<string> IdentifiableIds
        {
            get
            {
                if (_childReference == null)
                {
                    return Array.Empty<string>();
                }

                var ids = new List<string>();
                IIdentifiableRefObject currentRef = _childReference;
                while (currentRef != null)
                {
                    ids.Add(currentRef.Id);

                    currentRef = currentRef.ChildReference;
                }

                return ids.ToArray();
            }
        }

        /// <summary>
        ///     Gets or sets the maintainable id.
        /// </summary>
        public virtual string MaintainableId
        {
            get
            {
                return _maintainableId;
            }

            set
            {
                _maintainableId = !string.IsNullOrWhiteSpace(value) ? value : null;
            }
        }

        /// <summary>
        ///     Gets the maintainable reference.
        /// </summary>
        public IMaintainableRefObject MaintainableReference
        {
            get
            {
                return new MaintainableRefObjectImpl(_agencyId, _maintainableId, _version);
            }
        }

        /// <summary>
        ///     Gets or sets the maintainable structure type.
        /// </summary>
        /// <exception cref="ArgumentNullException" accessor="set"><paramref name="value"/> is <see langword="null" />.</exception>
        public virtual SdmxStructureType MaintainableStructureEnumType
        {
            get
            {
                return _structureEnumType;
            }

            set
            {
                if (value != null)
                {
                    _structureEnumType = value;
                    if (!value.IsIdentifiable)
                    {
                        throw new SdmxException("Can not set maintainable structure type to '" + value + "' as it is not identifiable or maintainable ");
                    }

                    if (!value.IsMaintainable)
                    {
                        SdmxStructureType targetStructureEnum = value;
                        while (true)
                        {
                            targetStructureEnum = targetStructureEnum.ParentStructureType;
                            if (targetStructureEnum.IsMaintainable)
                            {
                                _structureEnumType = targetStructureEnum;
                                break;
                            }
                        }
                    }
                }
                else
                {
                    throw new ArgumentNullException("value");
                }
            }
        }

        /// <summary>
        ///     Gets the maintainable urn.
        /// </summary>
        public virtual Uri MaintainableUrn
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_agencyId) && !string.IsNullOrWhiteSpace(_maintainableId)
                    && !string.IsNullOrWhiteSpace(_version))
                {
                    return _structureEnumType.GenerateUrn(_agencyId, _maintainableId, _version);
                }

                return null;
            }
        }

        /// <summary>
        ///     Gets the target reference.
        /// </summary>
        public SdmxStructureType TargetReference
        {
            get
            {
                return _targetStructureType;
            }
        }

        /// <summary>
        ///     Gets or sets the target structure type.
        /// </summary>
        //// TODO Check is we need to have <see cref="SdmxStructureType "/> or SdmxStructureEnumType
        public virtual SdmxStructureType TargetStructureType
        {
            get
            {
                return _targetStructureType;
            }

            set
            {
                _targetStructureType = value;
                MaintainableStructureEnumType = value;
            }
        }

        /// <summary>
        ///     Gets the target urn.
        /// </summary>
        public virtual Uri TargetUrn
        {
            get
            {
                if (_targetStructureType == SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Agency)
                    && _childReference != null && !string.IsNullOrWhiteSpace(_childReference.Id))
                {
                    if (_agencyId.Equals(AgencyScheme.DefaultScheme))
                    {
                        return new Uri(_targetStructureType.UrnPrefix + _childReference.Id);
                    }

                    return new Uri(_targetStructureType.UrnPrefix + _agencyId + "." + _childReference.Id);
                }

                if (!string.IsNullOrWhiteSpace(_agencyId) && !string.IsNullOrWhiteSpace(_maintainableId)
                    && !string.IsNullOrWhiteSpace(_version))
                {
                    var ids = new List<string>();
                    if (_childReference != null)
                    {
                        IIdentifiableRefObject currentRef = _childReference;
                        while (currentRef != null)
                        {
                            // Ignore identifiable targets that do no have the ids in the URN
                            switch (currentRef.StructureEnumType.EnumType)
                            {
                                case SdmxStructureEnumType.AttributeDescriptor:
                                case SdmxStructureEnumType.DimensionDescriptor:
                                case SdmxStructureEnumType.MeasureDescriptor:
                                    if (_targetStructureType == currentRef.StructureEnumType)
                                    {
                                        ids.Add(currentRef.Id);
                                    }

                                    break;

                                default:
                                    ids.Add(currentRef.Id);
                                    break;
                            }

                            currentRef = currentRef.ChildReference;
                        }
                    }

                    return _targetStructureType.GenerateUrn(
                        _agencyId, 
                        _maintainableId, 
                        _version, 
                        ids.ToArray());
                }

                return null;
            }
        }

        

        /// <summary>
        /// Get/Set IsFinal for the structure reference
        /// </summary>
        public TertiaryBool IsFinal {  get; set; }

        /// <inheritdoc/>
        public string GetTargetUrn(bool includeWildcards)
        {
            string targetUrn = TargetUrn?.AbsoluteUri;

            if (targetUrn != null)
            {
                return targetUrn;
            }
            else if (includeWildcards)
            {
                StringBuilder sb = new StringBuilder();
                bool isIdentifiable = false;

                if (TargetReference == null || TargetReference == SdmxStructureEnumType.Any || TargetReference.UrnPrefix == null)
                {
                    sb.Append(SdmxStructureType.UrnInfomodelPrefix + "base.Any=");
                }
                else
                {
                    isIdentifiable = !TargetReference.IsMaintainable;
                    sb.Append(TargetReference.UrnPrefix);
                }

                if (AgencyId == null)
                {
                    sb.Append("*");
                }
                else
                {
                    sb.Append(AgencyId);
                }

                sb.Append(":");

                if (MaintainableId == null)
                {
                    sb.Append("*");
                }
                else
                {
                    sb.Append(MaintainableId);
                }

                sb.Append("(");

                if (Version == null)
                {
                    sb.Append("*");
                }
                else
                {
                    sb.Append(Version);
                }

                sb.Append(")");

                if (isIdentifiable)
                {
                    sb.Append(".");

                    if (FullId == null)
                    {
                        sb.Append("*");
                    }
                    else
                    {
                        sb.Append(FullId);
                    }
                }

                targetUrn = sb.ToString();
            }

            return targetUrn;
        }

        /// <summary>
        ///     Gets or sets the version.
        /// </summary>
        public virtual string Version
        {
            get
            {
                return _version;
            }

            set
            {
                _version = !string.IsNullOrWhiteSpace(value) ? VersionableUtil.FormatWildcardVersion(value) : null;
            }
        }

        /// <summary>
        ///     The create copy.
        /// </summary>
        /// <returns> The <see cref="IStructureReference" /> . </returns>
        public virtual IStructureReference CreateCopy()
        {
            return new StructureReferenceImpl(
                _agencyId, 
                _maintainableId, 
                _version, 
                _targetStructureType, 
                IdentifiableIds);
        }

        /// <summary>
        ///     Determines whether the specified <see cref="StructureReferenceImpl" /> is equal to the current
        ///     <see cref="StructureReferenceImpl" />.
        /// </summary>
        /// <returns>
        ///     true if the specified <see cref="T:System.Object" /> is equal to the current <see cref="StructureReferenceImpl" />
        ///     ; otherwise, false.
        /// </returns>
        /// <param name="obj">
        ///     The <see cref="T:System.Object" /> to compare with the current <see cref="StructureReferenceImpl" /> .
        /// </param>
        /// <filterpriority>2</filterpriority>
        public override bool Equals(object obj)
        {
            var that = obj as IStructureReference;
            if (that != null)
            {
                IMaintainableRefObject thatMRef = that.MaintainableReference;
                IMaintainableRefObject thisMRef = MaintainableReference;

                return ObjectUtil.Equivalent(thatMRef.MaintainableId, thisMRef.MaintainableId)
                       && ObjectUtil.Equivalent(thatMRef.AgencyId, thisMRef.AgencyId)
                       && ObjectUtil.Equivalent(thatMRef.Version, thisMRef.Version)
                       && ObjectUtil.Equivalent(ChildReference, that.ChildReference);
            }

            return false;
        }

        /// <summary>
        ///     Serves as a hash function for a particular type.
        /// </summary>
        /// <returns> A hash code for the current <see cref="StructureReferenceImpl" /> . </returns>
        /// <filterpriority>2</filterpriority>
        public override int GetHashCode()
        {
            // TODO _hashcode & _childReference need to be read-only
            // TODO Need to check if this is used
            if (_hashcode < 0)
            {
                string concat = string.Empty;
                if (_childReference != null)
                {
                    concat = " - Identifiable Reference " + _childReference;
                }

                IMaintainableRefObject maintainableReference = MaintainableReference;
                string str = "Target: " + TargetReference + "Agency Id: " + maintainableReference.AgencyId + " - "
                             + "Maintainable Id: " + maintainableReference.MaintainableId + " - " + "Version: "
                             + maintainableReference.Version + concat;

                _hashcode = str.GetHashCode();
            }

            return _hashcode;
        }

        /// <summary>
        ///     The get match.
        /// </summary>
        /// <param name="maintainableObject">
        ///     The maintainable bean.
        /// </param>
        /// <returns>
        ///     The <see cref="IIdentifiableObject" /> .
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="maintainableObject"/> is <see langword="null" />.</exception>
        public virtual IIdentifiableObject GetMatch(IMaintainableObject maintainableObject)
        {
            if (maintainableObject == null)
            {
                throw new ArgumentNullException("maintainableObject");
            }

            if (MaintainableStructureEnumType == maintainableObject.StructureType)
            {
                if (ObjectUtil.ValidString(AgencyId))
                {
                    // If the AgencyId has the wildcard character then we will use Java's matches method to see if the value matches
                    // otherwise just use the equals method. Only use 'matches' when the wildcard is present to avoid any other side-effects
                    // of RegEx (e.g. the dot character)
                    if (AgencyId.Contains("*"))
                    {
                        string y = Regex.Replace(AgencyId, "\\*", ".*");
                        if (!Regex.IsMatch(maintainableObject.AgencyId, y))
                        {
                            return null;
                        }
                    }
                    else
                    {
                        if (!AgencyId.Equals(maintainableObject.AgencyId))
                        {
                            return null;
                        }
                    }
                }

                if (ObjectUtil.ValidString(MaintainableId))
                {
                    if (MaintainableId.Contains("*"))
                    {
                        string y = Regex.Replace(MaintainableId, "\\*", ".*");
                        if (!Regex.IsMatch(maintainableObject.Id, y))
                        {
                            return null;
                        }
                    }
                    else
                    {
                        if (!MaintainableId.Equals(maintainableObject.Id))
                        {
                            return null;
                        }
                    }
                }

                if (ObjectUtil.ValidString(Version))
                {
                    if (!WildcardHelper.IsWildcard(Version) )
                    {
                        if (!VersionableUtil.IsMatch(Version, maintainableObject.Version))
                        {
                            return null;
                        }
                    }
                }

                if (ChildReference != null)
                {
                    foreach (IIdentifiableObject currentComposite in maintainableObject.IdentifiableComposites)
                    {
                        IIdentifiableObject matchedIdentifiable = ChildReference.GetMatch(currentComposite);
                        if (matchedIdentifiable != null)
                        {
                            return matchedIdentifiable;
                        }
                    }
                }
                else
                {
                    return maintainableObject;
                }
            }

            return null;
        }

        /// <summary>
        ///     Gets a value indicating whether the there is an agency Id set
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public bool HasAgencyId()
        {
            return ObjectUtil.ValidString(_agencyId);
        }

        /// <summary>
        ///     The has child reference.
        /// </summary>
        /// <returns> The <see cref="bool" /> . </returns>
        public virtual bool HasChildReference()
        {
            return ChildReference != null;
        }

        /// <summary>
        ///     Gets a value indicating whether the there is a maintainable id set
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public bool HasMaintainableId()
        {
            return ObjectUtil.ValidString(_maintainableId);
        }

        /// <summary>
        ///     The has maintainable urn.
        /// </summary>
        /// <returns> The <see cref="bool" /> . </returns>
        public virtual bool HasMaintainableUrn()
        {
            return TargetUrn != null;
        }

        /// <summary>
        ///     The has target urn.
        /// </summary>
        /// <returns> The <see cref="bool" /> . </returns>
        public virtual bool HasTargetUrn()
        {
            return TargetUrn != null;
        }

        /// <summary>
        ///     Gets a value indicating whether the there is a value for version set
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public bool HasVersion()
        {
            return ObjectUtil.ValidString(_version);
        }

        /// <summary>
        ///     The is match.
        /// </summary>
        /// <param name="maintainbleBean">
        ///     The maintainable bean.
        /// </param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public virtual bool IsMatch(IMaintainableObject maintainbleBean)
        {
            return GetMatch(maintainbleBean) != null;
        }

        /// <summary>
        ///     The to string.
        /// </summary>
        /// <returns> The <see cref="string" /> . </returns>
        public override string ToString()
        {
            string concat = string.Empty;
            if (_childReference != null)
            {
                concat = " - Identifiable Reference: " + _childReference;
            }

            IMaintainableRefObject maintainableReference = MaintainableReference;
            return "Target :" + TargetReference + " - " + "Agency Id: " + maintainableReference.AgencyId + " - "
                   + "Maintainable Id: " + maintainableReference.MaintainableId + " - " + "Version: "
                   + maintainableReference.Version + concat;
        }

        /// <summary>
        /// Updates the version.
        /// </summary>
        /// <param name="version">The version.</param>
        protected void UpdateVersion(string version)
        {
            _version = version;
        }

        /// <summary>
        ///     Sets the information.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <param name="maintainableId">
        ///     The maintainable id.
        /// </param>
        /// <param name="version">
        ///     The version.
        /// </param>
        /// <param name="targetStructureEnum">
        ///     The target structure.
        /// </param>
        /// <param name="identfiableIds">
        ///     The identifiable ids.
        /// </param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="targetStructureEnum" />
        ///     is null
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     Can not create reference, target structure is not maintainable, and no identifiable reference parameters present
        /// </exception>
        private void SetInformation(
            string agencyId, 
            string maintainableId, 
            string version, 
            SdmxStructureType targetStructureEnum, 
            params string[] identfiableIds)
        {
            SetInformationFromList(agencyId, maintainableId, version, targetStructureEnum, identfiableIds);
        }

        /// <summary>
        ///     Sets the information.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <param name="maintainableId">
        ///     The maintainable id.
        /// </param>
        /// <param name="version">
        ///     The version.
        /// </param>
        /// <param name="targetStructureEnum">
        ///     The target structure.
        /// </param>
        /// <param name="identfiableIds">
        ///     The identifiable ids.
        /// </param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="targetStructureEnum" />
        ///     is null
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     Can not create reference, target structure is not maintainable, and no identifiable reference parameters present
        /// </exception>
        private void SetInformationFromList(
            string agencyId, 
            string maintainableId, 
            string version, 
            SdmxStructureType targetStructureEnum, 
            IList<string> identfiableIds)
        {
            _agencyId = agencyId;
            _maintainableId = maintainableId;

            if (!string.IsNullOrWhiteSpace(version))
            {
                _version = VersionableUtil.FormatWildcardVersion(version);
            }

            if (targetStructureEnum == null)
            {
                targetStructureEnum = SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Any);
                //throw new ArgumentNullException("targetStructureEnum");
            }

            //if (!ObjectUtil.ValidCollection(identfiableIds) && !targetStructureEnum.IsMaintainable
            //    && targetStructureEnum.EnumType != SdmxStructureEnumType.Any)
            //{
            //    throw new ArgumentException(
            //        "Can not create reference, target structure is not maintainable, and no identifiable reference parameters present");
            //}

            _targetStructureType = targetStructureEnum;

            if (!targetStructureEnum.IsMaintainable && targetStructureEnum.IsIdentifiable)
            {
                if (identfiableIds != null && identfiableIds.Count > 0)
                {
                    //// TODO set this._childReference only on ctor to make it read-only for hash method
                    _childReference = new IdentifiableRefObjetcImpl(this, identfiableIds, targetStructureEnum);
                }

                while (true)
                {
                    targetStructureEnum = targetStructureEnum.ParentStructureType;
                    if (targetStructureEnum.IsMaintainable)
                    {
                        _structureEnumType = targetStructureEnum;
                        break;
                    }
                }
            }
            else
            {
                _structureEnumType = targetStructureEnum;
            }

            switch(_structureEnumType.EnumType)
            {
                case SdmxStructureEnumType.AgencyScheme:
                case SdmxStructureEnumType.Agency:
                    _maintainableId = AgencyScheme.FixedId;
                    _version = AgencyScheme.FixedVersion;
                    break;
                case SdmxStructureEnumType.DataProviderScheme:
                case SdmxStructureEnumType.DataProvider:
                    _maintainableId = DataProviderScheme.FixedId;
                    _version = DataProviderScheme.FixedVersion;
                    break;
                case SdmxStructureEnumType.DataConsumerScheme:
                case SdmxStructureEnumType.DataConsumer:
                    _maintainableId = DataConsumerScheme.FixedId;
                    _version = DataConsumerScheme.FixedVersion;
                    break;
                case SdmxStructureEnumType.MetadataProviderScheme:
                case SdmxStructureEnumType.MetadataProvider:
                    _maintainableId = MetaDataProviderScheme.FixedId;
                    _version = MetaDataProviderScheme.FixedVersion;
                    break;
            }
        }

        /// <summary> 
        /// Builds a Reference from a URN and verifies it corresponds to one of the selected types 
        /// 
        /// </summary>
        /// <param name=" urn"> 
        /// </param>
        /// <param name=" expectedTypes"> optional, ensures it is referencing a structure which matches one of the expected type 
        /// </param> 
        public static IStructureReference BuildAndVerify(string urn, params SdmxStructureEnumType[] expectedTypes)
        {
            IStructureReference sRef = new StructureReferenceImpl(urn);
            if (expectedTypes != null && expectedTypes.Length > 0)
            {
                bool isExpectedType = false;
                StringBuilder sb = new StringBuilder();

                string concat = "";
                foreach (SdmxStructureEnumType expectedType in expectedTypes)
                {
                    if (sRef.TargetReference == expectedType || expectedType == SdmxStructureEnumType.Any)
                    {
                        isExpectedType = true;
                        break;
                    }
                    sb.Append(concat + expectedType.GetType());
                    concat = " or ";
                }
                if (!isExpectedType)
                {
                    throw new SdmxSemmanticException("URN '" + urn + "' is not referencing structure of expected type: " + sb.ToString());
                }
            }
            return sRef;
        }

        //// Maintainable Reference Parameters

        // Child Reference (If Applicable)
    }
}