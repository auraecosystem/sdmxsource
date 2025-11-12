// -----------------------------------------------------------------------
// <copyright file="IdentifiableCore.cs" company="EUROSTAT">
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
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Common;
using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Util.Objects;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using Org.Sdmxsource.Util;
using Org.Sdmxsource.Util.Attributes;
using Org.Sdmxsource.Util.Extensions;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base
{
    /// <summary>
    ///     The identifiable core.
    /// </summary>
    [Serializable]
    public abstract class IdentifiableCore : AnnotableCore, IIdentifiableObject
    {
        /// <summary>
        ///     The _id.
        /// </summary>
        private string _id;

        /// <summary>
        ///     The _uri.
        /// </summary>
        private Uri _uri;

        /// <summary>
        ///     The _urn.
        /// </summary>
        private Uri _urn;

        private readonly List<ILinkObject> _links = new List<ILinkObject>();

        /// <summary>
        /// Taken from sdmx-core
        /// </summary>
        private static readonly HashSet<string> ignoreRel = new HashSet<string>(StringComparer.Ordinal) { "metadata", "self" };

        /// <summary>
        ///     Initializes a new instance of the <see cref="IdentifiableCore" /> class.
        /// </summary>
        /// <param name="agencyScheme">
        ///     The agencySchemeMutable.
        /// </param>
        protected internal IdentifiableCore([ValidatedNotNull]IIdentifiableObject agencyScheme)
            : base(agencyScheme)
        {
            _id = agencyScheme.Id;
            _uri = agencyScheme.Uri;
            StructureType = agencyScheme.StructureType;
            _links = agencyScheme.Links.ToList();
            ValidateIdentifiableAttributes();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM MUTABLE OBJECT                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////    

        /// <summary>
        ///     Initializes a new instance of the <see cref="IdentifiableCore" /> class.
        /// </summary>
        /// <param name="itemMutableObject">
        ///     The agencySchemeMutable.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        protected internal IdentifiableCore([ValidatedNotNull]IIdentifiableMutableObject itemMutableObject, ISdmxStructure parent)
            : base(itemMutableObject, parent)
        {
            if (itemMutableObject == null)
            {
                throw new ArgumentNullException("itemMutableObject");
            }

            _id = itemMutableObject.Id;
            SetUri(itemMutableObject.Uri);
            if (ObjectUtil.ValidCollection(itemMutableObject.Links))
            {
                _links.AddRange(itemMutableObject.Links.Where(x => x != null && !ignoreRel.Contains(x.Rel)));
            }

            ValidateIdentifiableAttributes();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="IdentifiableCore" /> class.
        /// </summary>
        /// <param name="id0">
        ///     The id 0.
        /// </param>
        /// <param name="structureType">
        ///     The structure type.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        protected IdentifiableCore(string id0, SdmxStructureType structureType, ISdmxStructure parent)
            : base(structureType, parent)
        {
            _id = id0;
            ValidateIdentifiableAttributes();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM READER                    //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////    
        // public IdentifiableCore(SdmxStructureType structure, SdmxReader reader, ISdmxStructure parent) {
        // super(structure, reader, parent);
        // id = reader.getAttributeValue("id", true);
        // if(reader.getAttributeValue("uri", false) != null) {
        // setUri(reader.getAttributeValue("uri", false));
        // }
        // }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="IdentifiableCore" /> class.
        /// </summary>
        /// <param name="createdFrom">
        ///     The created from.
        /// </param>
        /// <param name="structureType">
        ///     The structure type.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="createdFrom"/> is <see langword="null" />.</exception>
        protected IdentifiableCore([ValidatedNotNull]IdentifiableType createdFrom, SdmxStructureType structureType, ISdmxStructure parent)
            : base(createdFrom, structureType, parent)
        {
            if (createdFrom == null)
            {
                throw new ArgumentNullException("createdFrom");
            }

            _id = createdFrom.id;
            Uri = createdFrom.uri;
            ValidateIdentifiableAttributes();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="IdentifiableCore" /> class.
        /// </summary>
        /// <param name="structureType">
        ///     The structure type.
        /// </param>
        /// <param name="id0">
        ///     The id 0.
        /// </param>
        /// <param name="uri1">
        ///     The uri 1.
        /// </param>
        /// <param name="annotationsType">
        ///     The annotations type.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        protected IdentifiableCore(
            SdmxStructureType structureType, 
            string id0, 
            Uri uri1, 
            AnnotationsType annotationsType, 
            ISdmxStructure parent)
            : base(annotationsType, structureType, parent)
        {
            _id = id0;
            Uri = uri1;
            ValidateIdentifiableAttributes();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="IdentifiableCore" /> class.
        /// </summary>
        /// <param name="structureType">
        ///     The structure type.
        /// </param>
        /// <param name="id0">
        ///     The id .
        /// </param>
        /// <param name="uri1">
        ///     The Uri.
        /// </param>
        /// <param name="annotationsType">
        ///     The annotations type.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        protected IdentifiableCore(
            SdmxStructureType structureType, 
            string id0, 
            Uri uri1, 
            Org.Sdmx.Resources.SdmxMl.Schemas.V10.Common.AnnotationsType annotationsType, 
            ISdmxStructure parent)
            : base(annotationsType, structureType, parent)
        {
            _id = id0;
            Uri = uri1;
            ValidateIdentifiableAttributes();
        }

        /// <summary>
        ///     Gets the all text types.
        /// </summary>
        public virtual IList<ITextTypeWrapper> AllTextTypes
        {
            get
            {
                IList<ITextTypeWrapper> returnList = new List<ITextTypeWrapper>();
                foreach (IAnnotation annotation in Annotations)
                {
                    annotation.Text.AddAll(returnList);
                }

                return returnList;
            }
        }

        /// <summary>
        ///     Gets the as reference.
        /// </summary>
        /// <value>
        ///     The structure reference.
        /// </value>
        public virtual IStructureReference AsReference
        {
            get
            {
                return new StructureReferenceImpl(this);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION                             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Gets the id.
        /// </summary>
        public virtual string Id
        {
            get
            {
                return _id;
            }
        }

        /// <summary>
        ///     Gets the uri.
        /// </summary>
        public Uri Uri
        {
            get
            {
                return _uri;
            }

            private set
            {
                _uri = value;
            }
        }

        /// <summary>
        ///     Gets the urn.
        /// </summary>
        public virtual Uri Urn
        {
            get
            {
                return _urn ?? (_urn = GenerateUrn());
            }
        }

        /// <inheritdoc/>
        public IList<ILinkObject> Links => _links;

        /// <summary>
        ///     Gets or sets the original id.
        /// </summary>
        protected string OriginalId
        {
            get
            {
                return _id;
            }

            set
            {
                _id = value;
            }
        }

        /// <summary>
        ///     The equals.
        /// </summary>
        /// <param name="obj">
        ///     The agencySchemeMutable.
        /// </param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool Equals(object obj)
        {
            var that = obj as IIdentifiableObject;
            if (that != null)
            {
                return that.Urn.Equals(Urn);
            }

            return false;
        }

        /// <summary>
        ///     The get full id path.
        /// </summary>
        /// <param name="includeDifferentTypes">
        ///     The include different types.
        /// </param>
        /// <returns>
        ///     The <see cref="string" /> .
        /// </returns>
        public string GetFullIdPath(bool includeDifferentTypes)
        {
            if (!StructureType.IsMaintainable)
            {
                IList<string> parentIds = GetParentIds(includeDifferentTypes);
                string returnId = string.Empty;
                string concat = string.Empty;
                foreach (string currentId in parentIds)
                {
                    returnId += concat + currentId;
                    concat = ".";
                }

                return returnId;
            }

            return null;
        }

        /// <summary>
        ///     The get hash code.
        /// </summary>
        /// <returns>
        ///     The <see cref="int" /> .
        /// </returns>
        public override int GetHashCode()
        {
            return Urn.GetHashCode();
        }

        /// <summary>
        ///     Sets the URI from <paramref name="value" />.
        /// </summary>
        /// <param name="value">
        ///     The value.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        ///     Cannot create a
        ///     <see cref="Uri" />
        ///     from
        ///     <paramref name="value" />
        /// </exception>
        public void SetUri(Uri value)
        {
            _uri = value;
        }

        /// <summary>
        ///     Sets the URI from <paramref name="value" />.
        /// </summary>
        /// <param name="value">
        ///     The value.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        ///     Cannot create a
        ///     <see cref="Uri" />
        ///     from
        ///     <paramref name="value" />
        /// </exception>
        public void SetUri(string value)
        {
            if (value == null)
            {
                _uri = null;
                return;
            }

            try
            {
                _uri = new Uri(value);
            }
            catch (Exception th)
            {
                throw new SdmxSemmanticException(
                    string.Format(
                        CultureInfo.InvariantCulture, 
                        "Could not create attribute 'uri' with value '{0}'", 
                        value), 
                    th);
            }
        }

        /// <summary>
        ///     The to string.
        /// </summary>
        /// <returns>
        ///     The <see cref="string" /> .
        /// </returns>
        public override string ToString()
        {
            return GenerateString();
        }

        /// <summary>
        ///     The deep equals internal.
        /// </summary>
        /// <param name="identifiableObject">
        ///     The agencySchemeMutable.
        /// </param>
        /// <param name="includeFinalProperties">The include final properties flag.</param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        protected internal bool DeepEqualsIdentifiable(IIdentifiableObject identifiableObject, bool includeFinalProperties)
        {
            if (identifiableObject == null)
            {
                return false;
            }

            if (!ObjectUtil.Equivalent(_id, identifiableObject.Id))
            {
                return false;
            }

            if (includeFinalProperties)
            {
                // If we don't want to test the final properties, then the URI can be ignored, as this can change
                if (!ObjectUtil.Equivalent(_uri, identifiableObject.Uri))
                {
                    return false;
                }
            }

            // TOOD change to use DiffReport when implemented in .NET
            //if (!EquivalentCollection(this, this._links, identifiableObject.Links, "links",diffReport))
            //{
            //    return false;
            //}

            if (!ObjectUtil.Equivalent(Urn, identifiableObject.Urn))
            {
                return false;
            }

            return DeepEqualsInternalAnnotable(identifiableObject, includeFinalProperties);
        }

        /// <summary>
        ///     Returns a list of ids for each identifiable (non-maintainable parent), starting from the top level (index 0 of
        ///     list) to this level (index 0+X)
        /// </summary>
        /// <param name="includeDifferentTypes">
        ///     The include Different Types.
        /// </param>
        /// <returns>
        ///     The parent id's.
        /// </returns>
        protected internal virtual IList<string> GetParentIds(bool includeDifferentTypes)
        {
            var parentIds = new List<string>();
            if (!StructureType.IsMaintainable)
            {
                parentIds.Add(Id);
                IIdentifiableObject currentParent = IdentifiableParent;
                while (currentParent != null)
                {
                    if (!includeDifferentTypes && StructureType != currentParent.StructureType)
                    {
                        break;
                    }

                    if (!currentParent.StructureType.IsMaintainable)
                    {
                        parentIds.Add(currentParent.Id);
                        currentParent = currentParent.IdentifiableParent;
                    }
                    else
                    {
                        break;
                    }
                }
            }

            parentIds.Reverse();

            return parentIds;
        }

        /// <summary>
        ///     The validate id.
        /// </summary>
        /// <param name="startWithIntAllowed">
        ///     The start with int allowed.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        protected internal virtual void ValidateId(bool startWithIntAllowed)
        {
            if (string.IsNullOrWhiteSpace(Id))
            {
                throw new SdmxSemmanticException(ExceptionCode.StructureIdentifiableMissingId, StructureType);
            }

            // $$$ No catch above
            _id = ValidationUtil.CleanAndValidateId(Id, startWithIntAllowed);
        }

        /// <summary>
        ///     The validate identifiable attributes.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        protected internal virtual void ValidateIdentifiableAttributes()
        {
            // FIXME Virtual method from ctor
            if (Parent == null && !StructureType.IsMaintainable)
            {
                throw new SdmxSemmanticException(ExceptionCode.ObjectNull, "parent");
            }

            ValidateId(true);
        }

        /// <summary>
        ///     Generate string.
        /// </summary>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        protected string GenerateString()
        {
            Uri urn = _urn ?? (_urn = GenerateUrn());
            if (urn != null)
            {
                return urn.OriginalString;
            }

            return string.Format(CultureInfo.InvariantCulture, "\nId:{0}", Id);
        }

        /// <summary>
        /// Safe URN generator to be used only for validation exception messages.
        /// </summary>
        /// <returns>The <see cref="Uri"/>.</returns>
        protected Uri SafeGenerateUrn()
        {
            IList<string> parentIds = GetParentIds(true);
            IMaintainableObject maintainableParent = MaintainableParent;
            string[] ids = parentIds.ToArray();

            if (!StructureType.IsMaintainable && !ObjectUtil.ValidArray(ids))
            {
                ids = new[] { "ERROR" };
            }

            return StructureType.GenerateUrn(
                maintainableParent.AgencyId ?? "ERROR", 
                maintainableParent.Id ?? "ERROR", 
                maintainableParent.Version, 
                ids);
        }

        /// <summary>
        ///     Generate urn.
        /// </summary>
        /// <returns>
        ///     The <see cref="Uri" />.
        /// </returns>
        private Uri GenerateUrn()
        {
            IList<string> parentIds = GetParentIds(true);
            IMaintainableObject maintainableParent = MaintainableParent;
            string[] ids = parentIds.ToArray();

            return StructureType.GenerateUrn(
                maintainableParent.AgencyId, 
                maintainableParent.Id, 
                maintainableParent.Version, 
                ids);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////    
        ////////////BUILD FROM ITSELF, CREATES STUB OBJECT //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM A NON-IDENTIFIABLE         //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
    }
}