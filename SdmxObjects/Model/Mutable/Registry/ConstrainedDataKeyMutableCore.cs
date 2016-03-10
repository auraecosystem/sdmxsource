// -----------------------------------------------------------------------
// <copyright file="ConstrainedDataKeyMutableCore.cs" company="EUROSTAT">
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
    using System.Collections.ObjectModel;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///     The constrained data key mutable core.
    /// </summary>
    [Serializable]
    public class ConstrainedDataKeyMutableCore : MutableCore, IConstrainedDataKeyMutableObject
    {
        /// <summary>
        ///     The key values.
        /// </summary>
        private readonly IList<IKeyValue> keyValues;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ConstrainedDataKeyMutableCore" /> class.
        /// </summary>
        public ConstrainedDataKeyMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ConstrainedDataKey))
        {
            this.keyValues = new List<IKeyValue>();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM IMMUTABLE OBJECT                 //////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="ConstrainedDataKeyMutableCore" /> class.
        /// </summary>
        /// <param name="immutable">
        ///     The immutable.
        /// </param>
        public ConstrainedDataKeyMutableCore(IConstrainedDataKey immutable)
            : base(immutable)
        {
            this.keyValues = new List<IKeyValue>();

            foreach (IKeyValue each in immutable.KeyValues)
            {
                this.keyValues.Add(new KeyValueImpl(each.Code, each.Concept));
            }
        }

        /// <summary>
        ///     Gets the key values.
        /// </summary>
        public virtual IList<IKeyValue> KeyValues
        {
            get
            {
                return new ReadOnlyCollection<IKeyValue>(this.keyValues);
            }
        }

        /// <summary>
        ///     The add key value.
        /// </summary>
        /// <param name="keyvalue">
        ///     The keyvalue.
        /// </param>
        public virtual void AddKeyValue(IKeyValue keyvalue)
        {
            if (keyvalue != null)
            {
                this.keyValues.Add(keyvalue);
            }
        }
    }
}