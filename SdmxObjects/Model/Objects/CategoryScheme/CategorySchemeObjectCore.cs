// -----------------------------------------------------------------------
// <copyright file="CategorySchemeObjectCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.CategoryScheme
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Diff;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.CategoryScheme;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Util.Extensions;

    using CategoryType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.CategoryType;

    /// <summary>
    ///     The category scheme object core.
    /// </summary>
    [Serializable]
    public class CategorySchemeObjectCore :
        ItemSchemeObjectCore<ICategoryObject, ICategorySchemeObject, ICategorySchemeMutableObject, ICategoryMutableObject>, 
        ICategorySchemeObject
    {
        /// <summary>
        ///     The _sdmx structure.
        /// </summary>
        private static readonly SdmxStructureType _sdmxStructure =
            SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CategoryScheme);

        /// <summary>
        ///     Initializes a new instance of the <see cref="CategorySchemeObjectCore" /> class.
        /// </summary>
        /// <param name="categoryScheme">
        ///     The category scheme.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws SdmxSemmanticException.
        /// </exception>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        public CategorySchemeObjectCore(ICategorySchemeMutableObject categoryScheme)
            : base(categoryScheme)
        {
            try
            {
                if (categoryScheme.Items != null)
                {
                    foreach (ICategoryMutableObject currentcategory in categoryScheme.Items)
                    {
                        this.AddInternalItem(new CategoryCore(this, currentcategory));
                    }
                }
            }
            catch (SdmxSemmanticException ex)
            {
                throw new SdmxSemmanticException(ex, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
            catch (Exception th)
            {
                throw new SdmxException(th, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }

            try
            {
                this.Validate();
            }
            catch (SdmxSemmanticException ex1)
            {
                throw new SdmxSemmanticException(ex1, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
            catch (Exception th1)
            {
                throw new SdmxException(th1, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="CategorySchemeObjectCore" /> class.
        /// </summary>
        /// <param name="categoryScheme">
        ///     The category scheme.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws SdmxSemmanticException.
        /// </exception>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        public CategorySchemeObjectCore(CategorySchemeType categoryScheme)
            : base(categoryScheme, _sdmxStructure)
        {
            // base(categoryScheme, _sdmxStructure, categoryScheme.validTo, categoryScheme.validFrom, categoryScheme.version, Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base.SdmxStructureCore.CreateTertiary(categoryScheme.IsSetIsFinal(),categoryScheme.IsFinal), categoryScheme.agencyID, categoryScheme.Id, categoryScheme.uri.ToString(), categoryScheme.Name, categoryScheme.Description, Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base.SdmxStructureCore.CreateTertiary(categoryScheme.IsSetIsExternalReference(),categoryScheme.isExternalReference), categoryScheme.Annotations) {
            try
            {
                foreach (Category currentcategory in categoryScheme.Item)
                {
                    this.AddInternalItem(new CategoryCore(this, currentcategory.Content));
                }
            }
            catch (SdmxSemmanticException ex)
            {
                throw new SdmxSemmanticException(ex, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
            catch (Exception th)
            {
                throw new SdmxException(th, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }

            try
            {
                this.Validate();
            }
            catch (SdmxSemmanticException ex)
            {
                throw new SdmxSemmanticException(ex, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
            catch (Exception th)
            {
                throw new SdmxException(th, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="CategorySchemeObjectCore" /> class.
        /// </summary>
        /// <param name="categoryScheme">
        ///     The category scheme.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws SdmxSemmanticException.
        /// </exception>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        public CategorySchemeObjectCore(
            Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.CategorySchemeType categoryScheme)
            : base(
                categoryScheme, 
                _sdmxStructure, 
                categoryScheme.PassNoNull("categoryScheme").validTo, 
                categoryScheme.PassNoNull("categoryScheme").validFrom, 
                categoryScheme.PassNoNull("categoryScheme").version, 
                CreateTertiary(categoryScheme.PassNoNull("categoryScheme").isFinal), 
                categoryScheme.PassNoNull("categoryScheme").agencyID, 
                categoryScheme.PassNoNull("categoryScheme").id, 
                categoryScheme.PassNoNull("categoryScheme").uri, 
                categoryScheme.PassNoNull("categoryScheme").Name, 
                categoryScheme.PassNoNull("categoryScheme").Description, 
                CreateTertiary(categoryScheme.PassNoNull("categoryScheme").isExternalReference), 
                categoryScheme.PassNoNull("categoryScheme").Annotations)
        {
            try
            {
                foreach (CategoryType currentcategory in categoryScheme.Category)
                {
                    this.AddInternalItem(new CategoryCore(this, currentcategory));
                }
            }
            catch (SdmxSemmanticException ex)
            {
                throw new SdmxSemmanticException(ex, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
            catch (Exception th)
            {
                throw new SdmxException(th, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }

            try
            {
                this.Validate();
            }
            catch (SdmxSemmanticException ex1)
            {
                throw new SdmxSemmanticException(ex1, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
            catch (Exception th1)
            {
                throw new SdmxException(th1, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CategorySchemeObjectCore" /> class.
        /// </summary>
        /// <param name="agencyScheme">
        ///     The agencyScheme.
        /// </param>
        /// <param name="actualLocation">
        ///     The actual location.
        /// </param>
        /// <param name="isServiceUrl">
        ///     The is service url.
        /// </param>
        private CategorySchemeObjectCore(ICategorySchemeObject agencyScheme, Uri actualLocation, bool isServiceUrl)
            : base(agencyScheme, actualLocation, isServiceUrl)
        {
        }

        /// <summary>
        ///     Gets the mutable instance.
        /// </summary>
        public override ICategorySchemeMutableObject MutableInstance
        {
            get
            {
                return new CategorySchemeMutableCore(this);
            }
        }

        /// <summary>
        ///     Gets the Urn
        /// </summary>
        public override sealed Uri Urn
        {
            get
            {
                return base.Urn;
            }
        }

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
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">
        ///     The agencyScheme.
        /// </param>
        /// <param name="includeFinalProperties">The include final properties flag.</param>
        /// <param name="diff"></param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties, IDiffReport diff)
        {
            if (sdmxObject == null)
            {
                return false;
            }

            if (sdmxObject.StructureType == this.StructureType)
            {
                return this.DeepEqualsInternal((ICategorySchemeObject)sdmxObject, includeFinalProperties,"Category",diff);
            }

            return false;
        }

        /// <summary>
        ///     The get category.
        /// </summary>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <returns>
        ///     The <see cref="ICategoryObject" /> .
        /// </returns>
        public virtual ICategoryObject GetCategory(params string[] id)
        {
            return this.GetCategory(this.Items, id, 0);
        }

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
        ///     The <see cref="ICategorySchemeObject" /> .
        /// </returns>
        public override ICategorySchemeObject GetStub(Uri actualLocation, bool isServiceUrl)
        {
            return new CategorySchemeObjectCore(this, actualLocation, isServiceUrl);
        }

        /// <summary>
        ///     The validate id.
        /// </summary>
        /// <param name="startWithIntAllowed">
        ///     The start with int allowed.
        /// </param>
        protected internal override void ValidateId(bool startWithIntAllowed)
        {
            base.ValidateId(false);
        }

        /// <summary>
        ///     The get category.
        /// </summary>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <param name="categories">
        ///     The categories.
        /// </param>
        /// <returns>
        ///     The <see cref="ICategoryObject" /> .
        /// </returns>
        private ICategoryObject GetCategory(string id, IEnumerable<ICategoryObject> categories)
        {
            foreach (ICategoryObject currentCategory in categories)
            {
                if (currentCategory.Id.Equals(id))
                {
                    return currentCategory;
                }
            }

            return null;
        }

        /// <summary>
        ///     The get category.
        /// </summary>
        /// <param name="categories">
        ///     The categories.
        /// </param>
        /// <param name="ids">
        ///     The ids.
        /// </param>
        /// <param name="position">
        ///     The position.
        /// </param>
        /// <returns>
        ///     The <see cref="ICategoryObject" /> .
        /// </returns>
        private ICategoryObject GetCategory(IEnumerable<ICategoryObject> categories, string[] ids, int position)
        {
            string categoryId = ids[position];

            ICategoryObject cat = this.GetCategory(categoryId, categories);
            if (cat == null)
            {
                return null;
            }

            int newPos = ++position;
            if (ids.Length > newPos)
            {
                return this.GetCategory(cat.Items, ids, newPos);
            }

            return cat;
        }

        /// <summary>
        ///     The validate.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        private void Validate()
        {
            var urns = new HashSet<Uri>();
            if (this.Items != null)
            {
                foreach (ICategoryObject category in this.Items)
                {
                    if (urns.Contains(category.Urn))
                    {
                        throw new SdmxSemmanticException(ExceptionCode.DuplicateUrn, category.Urn);
                    }

                    urns.Add(category.Urn);
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM MUTABLE OBJECTS             //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////    
        ////////////BUILD FROM ITSELF, CREATES STUB OBJECT //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP VALIDATION                         //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
    }
}