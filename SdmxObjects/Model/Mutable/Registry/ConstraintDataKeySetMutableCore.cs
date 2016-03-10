// -----------------------------------------------------------------------
// <copyright file="ConstraintDataKeySetMutableCore.cs" company="EUROSTAT">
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
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///     The constraint data key set mutable core.
    /// </summary>
    [Serializable]
    public class ConstraintDataKeySetMutableCore : MutableCore, IConstraintDataKeySetMutableObject
    {
        /// <summary>
        ///     The constrained keys.
        /// </summary>
        private IList<IConstrainedDataKeyMutableObject> constrainedKeys;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ConstraintDataKeySetMutableCore" /> class.
        /// </summary>
        public ConstraintDataKeySetMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ConstrainedDataKeyset))
        {
            this.constrainedKeys = new List<IConstrainedDataKeyMutableObject>();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM IMMUTABLE OBJECT                 //////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="ConstraintDataKeySetMutableCore" /> class.
        /// </summary>
        /// <param name="immutable">
        ///     The immutable.
        /// </param>
        public ConstraintDataKeySetMutableCore(IConstraintDataKeySet immutable)
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ConstrainedDataKeyset))
        {
            this.constrainedKeys = new List<IConstrainedDataKeyMutableObject>();

            foreach (IConstrainedDataKey each in immutable.ConstrainedDataKeys)
            {
                this.constrainedKeys.Add(new ConstrainedDataKeyMutableCore(each));
            }
        }

        /// <summary>
        ///     Gets the constrained data keys.
        /// </summary>
        public virtual IList<IConstrainedDataKeyMutableObject> ConstrainedDataKeys
        {
            get
            {
                return this.constrainedKeys;
            }
        }

        /// <summary>
        ///     The add constrained data key.
        /// </summary>
        /// <param name="key">
        ///     The key.
        /// </param>
        public virtual void AddConstrainedDataKey(IConstrainedDataKeyMutableObject key)
        {
            if (key == null)
            {
                this.constrainedKeys = new List<IConstrainedDataKeyMutableObject>();
            }

            this.constrainedKeys.Add(key);
        }
    }
}