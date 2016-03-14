// -----------------------------------------------------------------------
// <copyright file="ConstraintMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Registry
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    /// The constraint mutable core.
    /// </summary>
    /// <typeparam name="T">The generic type</typeparam>
    /// <seealso cref="Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base.MaintainableMutableCore{T}" />
    /// <seealso cref="Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry.IConstraintMutableObject" />
    [Serializable]
    public abstract class ConstraintMutableCore<T> : MaintainableMutableCore<T>, IConstraintMutableObject
        where T : IConstraintObject
    {
        /// <summary>
        ///     The _content constraint attachment.
        /// </summary>
        private IConstraintAttachmentMutableObject _contentConstraintAttachment;

        /// <summary>
        /// The _excluded metadata keys
        /// </summary>
        private IConstraintDataKeySetMutableObject _excludedMetadataKeys;

        /// <summary>
        ///     The _excluded series keys.
        /// </summary>
        private IConstraintDataKeySetMutableObject _excludedSeriesKeys;

        /// <summary>
        /// The _included metadata keys
        /// </summary>
        private IConstraintDataKeySetMutableObject _includedMetadataKeys;

        /// <summary>
        ///     The _included series keys.
        /// </summary>
        private IConstraintDataKeySetMutableObject _includedSeriesKeys;

        /// <summary>
        /// Initializes a new instance of the <see cref="ConstraintMutableCore{T}"/> class.
        /// </summary>
        /// <param name="objTarget">The object target.</param>
        public ConstraintMutableCore(IConstraintObject objTarget)
            : base(objTarget)
        {
            this._contentConstraintAttachment = null;
            if (objTarget.ConstraintAttachment != null)
            {
                this._contentConstraintAttachment = objTarget.ConstraintAttachment.CreateMutableInstance();
            }

            if (objTarget.IncludedSeriesKeys != null)
            {
                this._includedSeriesKeys = new ConstraintDataKeySetMutableCore(objTarget.IncludedSeriesKeys);
            }

            if (objTarget.ExcludedSeriesKeys != null)
            {
                this._excludedSeriesKeys = new ConstraintDataKeySetMutableCore(objTarget.ExcludedSeriesKeys);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConstraintMutableCore{T}" /> class.
        /// </summary>
        /// <param name="structureType">The structure type.</param>
        public ConstraintMutableCore(SdmxStructureType structureType)
            : base(structureType)
        {
            this._contentConstraintAttachment = null;
        }

        /// <summary>
        ///     Gets or sets the constraint attachment.
        /// </summary>
        public virtual IConstraintAttachmentMutableObject ConstraintAttachment
        {
            get
            {
                return this._contentConstraintAttachment;
            }

            set
            {
                this._contentConstraintAttachment = value;
            }
        }

        /// <summary>
        /// Gets or sets the metadata keys that this constraint defines at ones that either do not have data, or are not
        /// allowed to have data (depending on IsDefiningActualDataPresent value)
        /// </summary>
        public IConstraintDataKeySetMutableObject ExcludedMetadataKeys
        {
            get
            {
                return this._excludedMetadataKeys;
            }

            set
            {
                this._excludedMetadataKeys = value;
            }
        }

        /// <summary>
        ///     Gets or sets the excluded series keys.
        /// </summary>
        public virtual IConstraintDataKeySetMutableObject ExcludedSeriesKeys
        {
            get
            {
                return this._excludedSeriesKeys;
            }

            set
            {
                this._excludedSeriesKeys = value;
            }
        }

        /// <summary>
        /// Gets or sets the metadata keys that this constraint defines at ones that either have data, or are allowed to have
        /// data (depending on IsDefiningActualDataPresent value)
        /// </summary>
        public IConstraintDataKeySetMutableObject IncludedMetadataKeys
        {
            get
            {
                return this._includedMetadataKeys;
            }

            set
            {
                this._includedMetadataKeys = value;
            }
        }

        /// <summary>
        ///     Gets or sets the included series keys.
        /// </summary>
        public virtual IConstraintDataKeySetMutableObject IncludedSeriesKeys
        {
            get
            {
                return this._includedSeriesKeys;
            }

            set
            {
                this._includedSeriesKeys = value;
            }
        }
    }
}