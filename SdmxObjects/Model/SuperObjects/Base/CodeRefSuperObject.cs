/*******************************************************************************
 * Copyright (c) 2013 Metadata Technology Ltd.
 *  
 * All rights reserved. This program and the accompanying materials are made 
 * available under the terms of the GNU Lesser General Public License v 3.0 
 * which accompanies this distribution, and is available at
 * http://www.gnu.org/licenses/lgpl.html
 * 
 * This file is part of the SDMX Component Library.
 * 
 * The SDMX Component Library is free software: you can redistribute it and/or 
 * modify it under the terms of the GNU Lesser General Public License as
 * published by the Free Software Foundation, either version 3 of the License,
 * or (at your option) any later version.
 * 
 * The SDMX Component Library is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of 
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the GNU Lesser 
 * General Public License for more details.
 * 
 * You should have received a copy of the GNU Lesser General Public License 
 * along with The SDMX Component Library If not, see 
 * http://www.gnu.org/licenses/lgpl.
 * 
 * Contributors:
 * Metadata Technology - initial API and implementation
 ******************************************************************************/

using System;
using System.Collections.Generic;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.Util.Objects;
using Org.Sdmxsource.Util.Extensions;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base
{
    /// <summary>
    ///     CodeRefSuperObject
    /// </summary>
    public class CodeRefSuperObject : IdentifiableSuperObject, IHierarchicalCodeSuperObject
    {
        private readonly ICode _codeBean;
        private readonly List<IHierarchicalCodeSuperObject> _codeRefs;

        /// <summary>
        ///     Initializes a new instance of the <see cref="CodeRefSuperObject" /> class.
        /// </summary>
        /// <param name="hierarchyBean">The hierarchy bean.</param>
        /// <param name="codeRef">The code reference.</param>
        /// <param name="codelists">The codelists.</param>
        public CodeRefSuperObject(IHierarchy hierarchyBean, IHierarchicalCode codeRef, List<ICodelistObject> codelists)
            : base(codeRef)
        {
            _codeBean = GetCodeObject(hierarchyBean, codeRef, codelists);
            if (codeRef.CodeRefs != null)
            {
                _codeRefs = new List<IHierarchicalCodeSuperObject>();
                foreach (var hierarchicalCode in codeRef.CodeRefs)
                {
                    _codeRefs.Add(new CodeRefSuperObject(hierarchyBean, hierarchicalCode, codelists));
                }
            }
        }

        public ISet<IMaintainableObject> CompositeObjects
        {
            get
            {
                var returnSet = ((SuperObject) this).CompositeObjects;
                returnSet.Add(_codeBean.MaintainableParent);
                if (_codeRefs != null)
                {
                    foreach (var hierarchicalCodeSuperObject in _codeRefs)
                    {
                        returnSet.AddAll(hierarchicalCodeSuperObject.CompositeObjects);
                    }
                }
                return returnSet;
            }
        }

        public ICode Code
        {
            get { return _codeBean; }
        }

        public IList<IHierarchicalCodeSuperObject> CodeRefs
        {
            get
            {
                if (_codeRefs == null)
                {
                    return null;
                }
                return new List<IHierarchicalCodeSuperObject>(_codeRefs);
            }
        }

        public IHierarchicalCode BuiltFrom
        {
            get { return (IHierarchicalCode) base.BuiltFrom; }
        }

        private ICode GetCodeObject(IHierarchy hierarchyBean, IHierarchicalCode codeRef, List<ICodelistObject> codelists)
        {
            IStructureReference sRef = null;
            if (codeRef.CodeReference != null)
            {
                sRef = codeRef.CodeReference;
            }
            else
            {
                var hcl = hierarchyBean.MaintainableParent;
                var codelistRef = GetCodelistRef(hcl.CodelistRef, codeRef.CodelistAliasRef);
                sRef = codelistRef.CodelistReference;
            }
            var codelist = (ICodelistObject) MaintainableUtil<ICodelistObject>.ResolveReference(codelists, sRef);
            if (codelist == null)
            {
                throw new ArgumentException("Codelist " + sRef.MaintainableUrn + " Not found");
            }
            return GetCode(codelist, sRef.ChildReference.Id);
        }


        private ICode GetCode(ICodelistObject codelist, string codeId)
        {
            foreach (var item in codelist.Items)
            {
                if (item.Id.Equals(codeId))
                {
                    return item;
                }
            }
            throw new ArgumentException("Code " + codeId + " Not found in codelist : " + codelist.Urn);
        }

        private ICodelistRef GetCodelistRef(IList<ICodelistRef> codelistRefs, string codelistaliasRef)
        {
            foreach (var codelistRef in codelistRefs)
            {
                if (codelistRef.Alias.Equals(codelistaliasRef))
                {
                    return codelistRef;
                }
            }
            throw new ArgumentException("Codelist Ref Not found with Alias : " + codelistaliasRef);
        }
    }
}