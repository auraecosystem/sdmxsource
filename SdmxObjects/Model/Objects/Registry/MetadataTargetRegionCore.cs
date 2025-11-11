// -----------------------------------------------------------------------
// <copyright file="MetadataTargetRegionCore.cs" company="EUROSTAT">
//   Date Created : 2013-03-14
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

using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Util;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Registry
{
    /// <summary>
    ///     MetadataTargetRegionCore class
    /// </summary>
    public class MetadataTargetRegionCore : SdmxStructureCore, IMetadataTargetRegion
    {
        /// <summary>
        ///     The _attributes
        /// </summary>
        private readonly IList<IKeyValues> _attributes;

        /// <summary>
        ///     The _is include
        /// </summary>
        private readonly bool _isInclude;

        /// <summary>
        ///     The _key
        /// </summary>
        private readonly IList<IMetadataTargetKeyValues> _key;

        /// <summary>
        ///     The _metadata target
        /// </summary>
        private readonly string _metadataTarget;

        /// <summary>
        ///     The _report
        /// </summary>
        private readonly string _report;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MetadataTargetRegionCore" /> class.
        /// </summary>
        /// <param name="mutable">The mutable.</param>
        /// <param name="parent">The parent.</param>
        /// <exception cref="SdmxSemmanticException">Semantic exception</exception>
        public MetadataTargetRegionCore(IMetadataTargetRegionMutableObject mutable, IContentConstraintObject parent)
            : base(mutable, parent)
        {
            _key = new List<IMetadataTargetKeyValues>();
            _attributes = new List<IKeyValues>();

            _report = mutable.Report;
            _metadataTarget = mutable.MetadataTarget;
            if (mutable.Key != null)
            {
                foreach (IMetadataTargetKeyValuesMutable currentMetadataTarget in mutable.Key)
                {
                    _key.Add(new MetadataTargetKeyValuesCore(currentMetadataTarget, this));
                }
            }

            if (mutable.Attributes != null)
            {
                foreach (IKeyValuesMutable currentKeyValue in mutable.Attributes)
                {
                    _attributes.Add(new KeyValuesCore(currentKeyValue, this));
                }
            }

            try
            {
                Validate();
            }
            catch (SdmxSemmanticException e)
            {
                throw new SdmxSemmanticException(e, ExceptionCode.FailValidation, this);
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MetadataTargetRegionCore" /> class.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <param name="parent">The parent.</param>
        /// <exception cref="SdmxSemmanticException">Semantic exception</exception>
        public MetadataTargetRegionCore(MetadataTargetRegionType type, IContentConstraintObject parent)
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MetadataTargetRegion), parent)
        {
            if (type == null)
            {
                throw new ArgumentNullException("type");
            }

            _key = new List<IMetadataTargetKeyValues>();
            _attributes = new List<IKeyValues>();

            _isInclude = type.include;
            _report = type.Report;
            _metadataTarget = type.MetadataTarget;
            var metadataTargetRegionKeyTypes = type.GetTypedKeyValue<MetadataTargetRegionKeyType>();
            if (metadataTargetRegionKeyTypes != null)
            {
                foreach (MetadataTargetRegionKeyType cv in metadataTargetRegionKeyTypes)
                {
                    _key.Add(new MetadataTargetKeyValuesCore(cv, this));
                }
            }

            var metadataAttributeValueSetTypes = type.GetTypedAttribute<MetadataAttributeValueSetType>();
            if (metadataAttributeValueSetTypes != null)
            {
                foreach (var cv in metadataAttributeValueSetTypes)
                {
                    _attributes.Add(new KeyValuesCore(cv, this));
                }
            }

            try
            {
                Validate();
            }
            catch (SdmxSemmanticException e)
            {
                throw new SdmxSemmanticException(e, ExceptionCode.FailValidation, this);
            }
        }

        /// <summary>
        ///     Gets the attributes restrictions for the metadata target region
        /// </summary>
        public IList<IKeyValues> Attributes
        {
            get
            {
                return new List<IKeyValues>(_attributes);
            }
        }

        /// <summary>
        ///     Gets a value indicating whether the information reported is to be included or excluded
        /// </summary>
        public bool IsInclude
        {
            get
            {
                return _isInclude;
            }
        }

        /// <summary>
        ///     Gets the key values restrictions for the metadata target region
        /// </summary>
        public IList<IMetadataTargetKeyValues> Key
        {
            get
            {
                return new List<IMetadataTargetKeyValues>(_key);
            }
        }

        /// <summary>
        ///     Gets the metadata target
        /// </summary>
        public string MetadataTarget
        {
            get
            {
                return _metadataTarget;
            }
        }

        /// <summary>
        ///     Gets the report
        /// </summary>
        public string Report
        {
            get
            {
                return _report;
            }
        }

        /// <summary>
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">The sdmxObject.</param>
        /// <param name="includeFinalProperties">The include final properties flag.</param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties)
        {
            if (sdmxObject == null)
            {
                return false;
            }

            if (sdmxObject.StructureType == StructureType)
            {
                var that = (IMetadataTargetRegion)sdmxObject;

                if (!Equivalent(_attributes, that.Attributes, includeFinalProperties))
                {
                    return false;
                }

                if (!Equivalent(_key, that.Key, includeFinalProperties))
                {
                    return false;
                }

                if (!ObjectUtil.Equivalent(_metadataTarget, that.MetadataTarget))
                {
                    return false;
                }

                if (!ObjectUtil.Equivalent(_report, that.Report))
                {
                    return false;
                }

                if (_isInclude != that.IsInclude)
                {
                    return false;
                }
            }

            return false;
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
            AddToCompositeSet(_key, composites);
            AddToCompositeSet(_attributes, composites);
            return composites;
        }

        /// <summary>
        ///     Validates this instance.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">
        ///     Metadata Target Region missing mandatory 'report' identifier
        ///     or
        ///     Metadata Target Region missing mandatory 'metadata target' identifier
        /// </exception>
        private void Validate()
        {
            if (!ObjectUtil.ValidString(_report))
            {
                throw new SdmxSemmanticException("Metadata Target Region missing mandatory 'report' identifier");
            }

            if (!ObjectUtil.ValidString(_metadataTarget))
            {
                throw new SdmxSemmanticException(
                    "Metadata Target Region missing mandatory 'metadata target' identifier");
            }
        }
    }
}