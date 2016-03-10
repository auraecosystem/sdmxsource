// -----------------------------------------------------------------------
// <copyright file="AttributeListMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.DataStructure
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///     The attribute list mutable core.
    /// </summary>
    [Serializable]
    public class AttributeListMutableCore : IdentifiableMutableCore, IAttributeListMutableObject
    {
        /// <summary>
        ///     The attributes.
        /// </summary>
        private readonly IList<IAttributeMutableObject> _attributes;

        /// <summary>
        ///     Initializes a new instance of the <see cref="AttributeListMutableCore" /> class.
        /// </summary>
        public AttributeListMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.AttributeDescriptor))
        {
            this._attributes = new List<IAttributeMutableObject>();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="AttributeListMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The agencySchemeMutable target.
        /// </param>
        public AttributeListMutableCore(IAttributeList objTarget)
            : base(objTarget)
        {
            this._attributes = new List<IAttributeMutableObject>();
            if (objTarget.Attributes != null)
            {
                foreach (IAttributeObject currentAttribute in objTarget.Attributes)
                {
                    this._attributes.Add(new AttributeMutableCore(currentAttribute));
                }
            }
        }

        /// <summary>
        ///     Gets the attributes.
        /// </summary>
        public IList<IAttributeMutableObject> Attributes
        {
            get
            {
                return this._attributes;
            }
        }

        /// <summary>
        ///     Adds the specifiedd attribute.
        /// </summary>
        /// <param name="attribute">
        ///     The attribute.
        /// </param>
        public void AddAttribute(IAttributeMutableObject attribute)
        {
            this._attributes.Add(attribute);
        }
    }
}