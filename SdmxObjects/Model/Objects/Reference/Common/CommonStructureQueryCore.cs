// -----------------------------------------------------------------------
// <copyright file="CommonStructureQueryCore.cs" company="EUROSTAT">
//   Date Created : 2022-05-20
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Common;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex;
using Org.Sdmxsource.Sdmx.Api.Model.Query;
using Org.Sdmxsource.Util;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference.Common
{
    /// <summary>
    /// Contains all properties needed for a structure query.
    /// Use this instead of <see cref="IRestStructureQuery"/> and <see cref="IComplexStructureQuery"/> interface.
    /// </summary>
    public class CommonStructureQueryCore : ICommonStructureQuery
    {
        private readonly bool _hasSpecificMaintainableId;
        private readonly IComplexTextReference _complexAgencyId;
        private readonly IComplexTextReference _complexMaintainableId;
        private readonly ComplexStructureQueryDetail _requestedDetail;
        private readonly ComplexMaintainableQueryDetail _referencedDetail;
        private readonly IComplexAnnotationReference _annotationReference;
        private readonly IList<IComplexIdentifiableReferenceObject> _childReferences;
        private readonly IList<IVersionRequest> _versionRequests;
        private readonly IList<string> _maintainableIds;
        private readonly IList<string> _agencyIds;
        private readonly IList<SdmxStructureType> _specificReferences;
        private readonly StructureReferenceDetail _references;
        private readonly StructureOutputFormat _requestedFormat;
        private readonly CommonStructureQueryType _requestSource;
        private readonly SdmxStructureType _maintainableTarget;
        private readonly bool _hasSpecificAgencyId;
        private readonly CascadeSelection _itemCascade;

        #region Interface implementation

        /// <inheritdoc/>
        public StructureOutputFormat StructureOutputFormat => _requestedFormat;

        /// <inheritdoc/>
        public CommonStructureQueryType QueryType => _requestSource;

        /// <inheritdoc/>
        public StructureReferenceDetail References => _references;

        /// <inheritdoc/>
        public IList<SdmxStructureType> SpecificReferences => _specificReferences;

        /// <inheritdoc/>
        public bool HasSpecificAgencyId => _hasSpecificAgencyId;

        /// <inheritdoc/>
        public bool HasSpecificMaintainableId => _hasSpecificMaintainableId;

        /// <inheritdoc/>
        public IList<string> AgencyIds => new ReadOnlyCollection<string>(_agencyIds);

        /// <inheritdoc/>
        public IList<string> MaintainableIds => new ReadOnlyCollection<string>(_maintainableIds);

        /// <inheritdoc/>
        public IList<IVersionRequest> VersionRequests => new ReadOnlyCollection<IVersionRequest>(_versionRequests);

        /// <inheritdoc/>
        public ComplexStructureQueryDetail RequestedDetail => _requestedDetail;

        /// <inheritdoc/>
        public IComplexAnnotationReference AnnotationReference => _annotationReference;

        /// <inheritdoc/>
        public IList<IComplexIdentifiableReferenceObject> SpecificItems => _childReferences;

        /// <inheritdoc/>
        public SdmxStructureType MaintainableTarget => _maintainableTarget;

        /// <inheritdoc/>
        public ComplexMaintainableQueryDetail ReferencedDetail => _referencedDetail;

        /// <inheritdoc/>
        public CascadeSelection ItemCascade => _itemCascade;

        #endregion Interface implementation

        #region constructors

        /// <summary>
        /// Initialize a new instance from a proxy object
        /// </summary>
        /// <param name="proxy"></param>
        public CommonStructureQueryCore(ICommonStructureQuery proxy)
        {
            _hasSpecificMaintainableId = proxy.HasSpecificMaintainableId;
            _requestedDetail = proxy.RequestedDetail;
            _referencedDetail = proxy.ReferencedDetail;
            _annotationReference = proxy.AnnotationReference;
            _childReferences = proxy.SpecificItems;
            _versionRequests = proxy.VersionRequests;
            _maintainableIds = proxy.MaintainableIds;
            _agencyIds = proxy.AgencyIds;
            _specificReferences = proxy.SpecificReferences;
            _references = proxy.References;
            _requestedFormat = proxy.StructureOutputFormat;
            _requestSource = proxy.QueryType;
            _maintainableTarget = proxy.MaintainableTarget;
            _hasSpecificAgencyId = proxy.HasSpecificAgencyId;
            _itemCascade = proxy.ItemCascade;
        }

        private CommonStructureQueryCore(Builder builder)
        {
            _hasSpecificMaintainableId = builder._hasSpecificMaintainableId;
            _complexAgencyId = builder._complexAgencyId;
            _complexMaintainableId = builder._complexMaintainableId;
            _requestedDetail = builder._requestedDetail;
            _referencedDetail = builder._referencedDetail;
            _annotationReference = builder._annotationReference;
            _childReferences = builder._childReferences;
            _versionRequests = builder._versionRequests;
            _maintainableIds = builder._maintainableIds;
            _agencyIds = builder._agencyIds;
            _specificReferences = builder._specificReferences;
            _references = builder._references;
            _requestedFormat = builder._requestedFormat;
            _requestSource = builder._requestSource;
            _maintainableTarget = builder._maintainableTarget;
            _hasSpecificAgencyId = builder._hasSpecificAgencyId;
            _itemCascade = builder._itemCascade;
        }

        #endregion

        /// <summary>
        /// A builder to help initialize a <see cref="CommonStructureQueryCore"/>.
        /// </summary>
        public class Builder
        {
            internal bool _hasSpecificMaintainableId;
            internal IComplexTextReference _complexAgencyId;
            internal IComplexTextReference _complexMaintainableId;
            internal ComplexStructureQueryDetail _requestedDetail;
            internal ComplexMaintainableQueryDetail _referencedDetail;
            internal IComplexAnnotationReference _annotationReference;
            internal IList<IComplexIdentifiableReferenceObject> _childReferences = new List<IComplexIdentifiableReferenceObject>();
            internal IList<IVersionRequest> _versionRequests = new List<IVersionRequest>();
            internal IList<string> _maintainableIds = new List<string>();
            internal IList<string> _agencyIds = new List<string>();
            internal IList<SdmxStructureType> _specificReferences = new List<SdmxStructureType>();
            internal StructureReferenceDetail _references;
            internal StructureOutputFormat _requestedFormat;
            internal CommonStructureQueryType _requestSource;
            internal SdmxStructureType _maintainableTarget;
            internal bool _hasSpecificAgencyId;
            internal CascadeSelection _itemCascade = CascadeSelection.False;

            private Builder(CommonStructureQueryType requestSource, StructureOutputFormat requestedFormat)
            {
                _requestSource = requestSource;
                _requestedFormat = requestedFormat;
            }

            /// <summary>
            /// Start building a new structure query.
            /// </summary>
            /// <param name="requestSource">i.e. REST or SOAP</param>
            /// <param name="requestedFormat">i.e. json or xml.</param>
            /// <returns>A new instance of the <see cref="Builder"/> class.</returns>
            public static Builder NewQuery(CommonStructureQueryType requestSource, StructureOutputFormat requestedFormat)
            {
                return new Builder(requestSource, requestedFormat);
            }

            /// <summary>
            /// Start building a new structure query.
            /// </summary>
            /// <param name="requestSource">i.e. REST or SOAP</param>
            /// <param name="requestedFormat">i.e. json or xml.</param>
            /// <returns>A new instance of the <see cref="Builder"/> class.</returns>
            public static Builder NewQuery(CommonStructureQueryType requestSource, StructureOutputFormatEnumType requestedFormat)
            {
                return new Builder(requestSource, StructureOutputFormat.GetFromEnum(requestedFormat));
            }

            /// <summary>
            /// Sets the common identification info for a structure, using a <see cref="IStructureReference"/>.
            /// i.e.: structure type, id, agency, version
            /// </summary>
            /// <param name="reference">The structure reference</param>
            /// <returns>A new instance of the <see cref="Builder"/> class.</returns>
            public Builder SetStructureIdentification(IStructureReference reference)
            {
                if (reference == null)
                {
                    throw new ArgumentNullException(nameof(reference));
                }

                SetMaintainableTarget(reference.MaintainableStructureEnumType.EnumType);
                if (reference.HasAgencyId())
                {
                    SetAgencyIds(reference.AgencyId.Split(','));
                }
                if (reference.HasMaintainableId())
                {
                    SetMaintainableIds(reference.MaintainableId.Split(','));
                }
                if (reference.HasVersion())
                {
                    SetVersionRequests(reference.Version.Split(',').Select(v => new VersionRequestCore(v)).ToArray());
                }

                return this;
            }

            /// <summary>
            /// Sets the common identification info for a structure from a <see cref="IMaintainableMutableObject"/>.
            /// i.e.: structure type, id, agency, version
            /// </summary>
            /// <param name="mutableObject">The structure mutableObject</param>
            /// <returns>A new instance of the <see cref="Builder"/> class.</returns>
            public Builder SetStructureIdentification(IMaintainableMutableObject mutableObject)
            {
                if (mutableObject == null)
                {
                    throw new ArgumentNullException(nameof(mutableObject));
                }

                SetMaintainableTarget(mutableObject.StructureType);
                if (ObjectUtil.ValidString(mutableObject.AgencyId))
                {
                    SetAgencyIds(mutableObject.AgencyId.Split(','));
                }
                if (ObjectUtil.ValidString(mutableObject.Id))
                {
                    SetMaintainableIds(mutableObject.Id.Split(','));
                }
                if (ObjectUtil.ValidString(mutableObject.Version))
                {
                    SetVersionRequests(mutableObject.Version.Split(',').Select(v => new VersionRequestCore(v)).ToArray());
                }

                return this;
            }

            /// <summary>
            /// Sets the <see cref="IComplexTextReference"/> for the agency Id
            /// </summary>
            /// <param name="complexAgencyId"></param>
            /// <returns></returns>
            public Builder SetComplexAgencyId(IComplexTextReference complexAgencyId)
            {
                _complexAgencyId = complexAgencyId;
                return this;
            }

            /// <summary>
            /// Sets the <see cref="IComplexTextReference"/> for the maintainable Id
            /// </summary>
            /// <param name="complexMaintainableId"></param>
            /// <returns></returns>
            public Builder SetComplexMaintainableId(IComplexTextReference complexMaintainableId)
            {
                _complexMaintainableId = complexMaintainableId;
                return this;
            }

            /// <summary>
            /// Sets the requested detaill level.
            /// </summary>
            /// <param name="requestedDetail"></param>
            /// <returns></returns>
            /// <exception cref="ArgumentNullException"></exception>
            public Builder SetRequestedDetail(ComplexStructureQueryDetail requestedDetail)
            {
                if (requestedDetail == null)
                {
                    throw new ArgumentNullException(nameof(requestedDetail));
                }
                _requestedDetail = requestedDetail;
                return this;
            }

            /// <summary>
            /// Sets the requested detail level, using the enum type.
            /// </summary>
            /// <param name="requestedDetail"></param>
            /// <returns></returns>
            public Builder SetRequestedDetail(ComplexStructureQueryDetailEnumType requestedDetail)
            {
                _requestedDetail = ComplexStructureQueryDetail.GetFromEnum(requestedDetail);
                return this;
            }

            /// <summary>
            /// Sets the referenced detail level.
            /// </summary>
            /// <param name="referencedDetail"></param>
            /// <returns></returns>
            /// <exception cref="ArgumentNullException"></exception>
            public Builder SetReferencedDetail(ComplexMaintainableQueryDetail referencedDetail)
            {
                if (referencedDetail == null)
                {
                    throw new ArgumentNullException(nameof(referencedDetail));
                }
                _referencedDetail = referencedDetail;
                return this;
            }

            /// <summary>
            /// Sets the referenced detail level, using the enum type
            /// </summary>
            /// <param name="referencedDetail"></param>
            /// <returns></returns>
            public Builder SetReferencedDetail(ComplexMaintainableQueryDetailEnumType referencedDetail)
            {
                _referencedDetail = ComplexMaintainableQueryDetail.GetFromEnum(referencedDetail);
                return this;
            }

            /// <summary>
            /// Sets the annotation reference
            /// </summary>
            /// <param name="annotationReference"></param>
            /// <returns></returns>
            public Builder SetAnnotationReference(IComplexAnnotationReference annotationReference)
            {
                _annotationReference = annotationReference;
                return this;
            }

            /// <summary>
            /// Sets the child reference
            /// </summary>
            /// <param name="childReferences"></param>
            /// <returns></returns>
            public Builder SetChildReferences(params IComplexIdentifiableReferenceObject[] childReferences)
            {
                _childReferences = childReferences;
                return this;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="versionRequests"></param>
            /// <returns></returns>
            /// <exception cref="ArgumentNullException"></exception>
            /// <exception cref="ArgumentException"></exception>
            public Builder SetVersionRequests(params IVersionRequest[] versionRequests)
            {
                if (versionRequests == null)
                {
                    throw new ArgumentNullException(nameof(versionRequests));
                }
                if (versionRequests.Length == 0)
                {
                    throw new ArgumentException("empty list not allowed");
                }
                _versionRequests = versionRequests;
                return this;
            }

            /// <summary>
            /// Sets the maintainable ids
            /// </summary>
            /// <param name="maintainableIds"></param>
            /// <returns></returns>
            /// <exception cref="ArgumentNullException"></exception>
            /// <exception cref="ArgumentException"></exception>
            public Builder SetMaintainableIds(params string[] maintainableIds)
            {
                if (maintainableIds == null)
                {
                    throw new ArgumentNullException(nameof(maintainableIds));
                }
                if (maintainableIds.Length == 0)
                {
                    throw new ArgumentException("empty list not allowed");
                }
                _maintainableIds = maintainableIds;
                return this;
            }

            /// <summary>
            /// Sets the agency Ids
            /// </summary>
            /// <param name="agencyIds"></param>
            /// <returns></returns>
            /// <exception cref="ArgumentNullException"></exception>
            /// <exception cref="ArgumentException"></exception>
            public Builder SetAgencyIds(params string[] agencyIds)
            {
                if (agencyIds == null)
                {
                    throw new ArgumentNullException(nameof(agencyIds));
                }
                if (agencyIds.Length == 0)
                {
                    throw new ArgumentException("empty list not allowed");
                }
                _agencyIds = agencyIds;
                return this;
            }

            /// <summary>
            /// Sets the specific references structure types
            /// </summary>
            /// <param name="specificReferences"></param>
            /// <returns></returns>
            /// <exception cref="ArgumentNullException"></exception>
            /// <exception cref="ArgumentException"></exception>
            public Builder SetSpecificReferences(params SdmxStructureType[] specificReferences)
            {
                if (specificReferences == null)
                {
                    throw new ArgumentNullException(nameof(specificReferences));
                }
                if (specificReferences.Length == 0)
                {
                    throw new ArgumentException("empty list not allowed");
                }
                _specificReferences = specificReferences;
                return this;
            }

            /// <summary>
            /// Sets the specific references structure types, using the enum type
            /// </summary>
            /// <param name="specificReferences"></param>
            /// <returns></returns>
            /// <exception cref="ArgumentNullException"></exception>
            /// <exception cref="ArgumentException"></exception>
            public Builder SetSpecificReferences(params SdmxStructureEnumType[] specificReferences)
            {
                if (specificReferences == null)
                {
                    throw new ArgumentNullException(nameof(specificReferences));
                }
                if (specificReferences.Length == 0)
                {
                    throw new ArgumentException("empty list not allowed");
                }
                _specificReferences = specificReferences.Select(r => SdmxStructureType.GetFromEnum(r)).ToList();
                return this;
            }

            /// <summary>
            /// Sets the reference detail level
            /// </summary>
            /// <param name="references"></param>
            /// <returns></returns>
            /// <exception cref="ArgumentNullException"></exception>
            public Builder SetReferences(StructureReferenceDetail references)
            {
                if (references == null)
                {
                    throw new ArgumentNullException(nameof(references));
                }
                _references = references;
                return this;
            }

            /// <summary>
            /// Sets the reference detail level, using the enum type.
            /// </summary>
            /// <param name="references"></param>
            /// <returns></returns>
            public Builder SetReferences(StructureReferenceDetailEnumType references)
            {
                _references = StructureReferenceDetail.GetFromEnum(references);
                return this;
            }

            /// <summary>
            /// Sets the structure type of the target maintainable
            /// </summary>
            /// <param name="maintainableTarget"></param>
            /// <returns></returns>
            /// <exception cref="ArgumentNullException"></exception>
            public Builder SetMaintainableTarget(SdmxStructureType maintainableTarget)
            {
                if (maintainableTarget == null)
                {
                    throw new ArgumentNullException(nameof(maintainableTarget));
                }
                _maintainableTarget = maintainableTarget;
                return this;
            }

            /// <summary>
            /// Sets the structure type of the target maintainable, using the enum type
            /// </summary>
            /// <param name="maintainableTarget"></param>
            /// <returns></returns>
            public Builder SetMaintainableTarget(SdmxStructureEnumType maintainableTarget)
            {
                _maintainableTarget = SdmxStructureType.GetFromEnum(maintainableTarget);
                return this;
            }

            /// <summary>
            /// Sets the cascade child values/codes action
            /// </summary>
            /// <param name="itemCascade"></param>
            /// <returns></returns>
            public Builder SetItemCascade(CascadeSelection itemCascade)
            {
                _itemCascade = itemCascade;
                return this;
            }

            /// <summary>
            /// Called as the last method to build the structure query object.
            /// </summary>
            /// <returns>The structure query.</returns>
            public ICommonStructureQuery Build()
            {
                // has specific must be calculated always regardless of the common structure query type
                // regardless also of whether it is built using complex or plain objects.
                _hasSpecificAgencyId = 
                    !(!_agencyIds.Any() || _agencyIds[0].Equals("*")) ||
                    !(_complexAgencyId == null || _complexAgencyId.SearchParameter == null || _complexAgencyId.SearchParameter.Equals("*"));
                _hasSpecificMaintainableId = 
                    !(!_maintainableIds.Any() || _maintainableIds[0].Equals("*")) ||
                    !(_complexMaintainableId == null || _complexMaintainableId.SearchParameter == null || _complexMaintainableId.SearchParameter.Equals("*"));

                // apply defaults based on the standard
                if (_referencedDetail == null) 
                {
                    _referencedDetail = ComplexMaintainableQueryDetail.GetFromEnum(ComplexMaintainableQueryDetailEnumType.Full);
                }

                if (_requestedDetail == null) 
                {
                    _requestedDetail = ComplexStructureQueryDetail.GetFromEnum(ComplexStructureQueryDetailEnumType.Full);
                }

                if (_references == null)
                {
                    _references = StructureReferenceDetail.GetFromEnum(StructureReferenceDetailEnumType.None);
                }


                ICommonStructureQuery commonStructureQuery = new CommonStructureQueryCore(this);

                return commonStructureQuery;
            }
        }
    }
}
