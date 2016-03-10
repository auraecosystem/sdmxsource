// -----------------------------------------------------------------------
// <copyright file="AttributeListCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.DataStructure
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;

    using Attribute = Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure.Attribute;
    using AttributeType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.AttributeType;

    /// <summary>
    ///     The attributeObject list core.
    /// </summary>
    [Serializable]
    public class AttributeListCore : IdentifiableCore, IAttributeList
    {
        /// <summary>
        ///     The attributes.
        /// </summary>
        private readonly IList<IAttributeObject> attributes;

        /// <summary>
        ///     Initializes a new instance of the <see cref="AttributeListCore" /> class.
        /// </summary>
        /// <param name="itemMutableObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public AttributeListCore(IAttributeListMutableObject itemMutableObject, IDataStructureObject parent)
            : base(itemMutableObject, parent)
        {
            this.attributes = new List<IAttributeObject>();
            if (itemMutableObject.Attributes != null)
            {
                foreach (IAttributeMutableObject currentAttribute in itemMutableObject.Attributes)
                {
                    this.attributes.Add(new AttributeObjectCore(currentAttribute, this));
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="AttributeListCore" /> class.
        /// </summary>
        /// <param name="attributeList">
        ///     The attributeObject list.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public AttributeListCore(AttributeListType attributeList, IMaintainableObject parent)
            : base(attributeList, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.AttributeDescriptor), parent)
        {
            this.attributes = new List<IAttributeObject>();
            if (attributeList.Attribute != null)
            {
                foreach (Attribute currentAttribute in attributeList.Attribute)
                {
                    this.attributes.Add(new AttributeObjectCore(currentAttribute.Content, this));
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.0 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="AttributeListCore" /> class.
        /// </summary>
        /// <param name="keyFamily">
        ///     The sdmxObject.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public AttributeListCore(KeyFamilyType keyFamily, IMaintainableObject parent)
            : base(
                AttributeListObject.FixedId, 
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.AttributeDescriptor), 
                parent)
        {
            this.attributes = new List<IAttributeObject>();
            if (keyFamily.Components != null && keyFamily.Components.Attribute != null)
            {
                foreach (AttributeType currentAttribute in keyFamily.Components.Attribute)
                {
                    this.attributes.Add(new AttributeObjectCore(currentAttribute, this));
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V1.0 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="AttributeListCore" /> class.
        /// </summary>
        /// <param name="keyFamily">
        ///     The sdmxObject.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public AttributeListCore(
            Org.Sdmx.Resources.SdmxMl.Schemas.V10.Structure.KeyFamilyType keyFamily, 
            IMaintainableObject parent)
            : base(
                AttributeListObject.FixedId, 
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.AttributeDescriptor), 
                parent)
        {
            this.attributes = new List<IAttributeObject>();
            if (keyFamily.Components != null && keyFamily.Components.Attribute != null)
            {
                foreach (Org.Sdmx.Resources.SdmxMl.Schemas.V10.Structure.AttributeType currentAttribute in
                    keyFamily.Components.Attribute)
                {
                    this.attributes.Add(new AttributeObjectCore(currentAttribute, this));
                }
            }
        }

        /// <summary>
        ///     Gets the attribtues.
        /// </summary>
        public virtual IList<IAttributeObject> Attributes
        {
            get
            {
                return new List<IAttributeObject>(this.attributes);
            }
        }

        /// <summary>
        ///     Gets the id.
        /// </summary>
        public override string Id
        {
            get
            {
                return AttributeListObject.FixedId;
            }
        }

        /// <summary>
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="includeFinalProperties"> </param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties)
        {
            if (sdmxObject == null)
            {
                return false;
            }

            if (sdmxObject.StructureType == this.StructureType)
            {
                var that = (IAttributeList)sdmxObject;
                if (!this.Equivalent(this.attributes, that.Attributes, includeFinalProperties))
                {
                    return false;
                }

                return this.DeepEqualsInternal(that, includeFinalProperties);
            }

            return false;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////COMPOSITES				 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     The get composites internal.
        /// </summary>
        protected override ISet<ISdmxObject> GetCompositesInternal()
        {
            ISet<ISdmxObject> composites = base.GetCompositesInternal();
            this.AddToCompositeSet(this.attributes, composites);
            return composites;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP EQUALS                             //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM MUTABLE OBJECTS              //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
    }
}