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
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.Util.Objects;
using Org.Sdmxsource.Util.Extensions;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;
using Xml.Schema.Linq;

public class CodeRefSuperBeanImpl : IdentifiableSuperBeanImpl, IHierarchicalCodeSuperObject {
	private static long serialVersionUID = 328066827956232466L;
	private ICode codeBean;
	private List<IHierarchicalCodeSuperObject> codeRefs;
	
	public CodeRefSuperBeanImpl(IHierarchy hierarchyBean, IHierarchicalCode codeRef, List<ICodelistObject> codelists):base(codeRef) {
		codeBean = getCodeBean(hierarchyBean, codeRef, codelists);
		if(codeRef.CodeRefs != null) {
			codeRefs = new List<IHierarchicalCodeSuperObject>();
		    foreach (var hierarchicalCode in codeRef.CodeRefs)
		    {
		    codeRefs.Add(new CodeRefSuperBeanImpl(hierarchyBean, hierarchicalCode, codelists));    
		    }
		}
	}
	
	private ICode getCodeBean(IHierarchy hierarchyBean, IHierarchicalCode codeRef, List<ICodelistObject> codelists) {
		IStructureReference sRef = null;
		if(codeRef.CodeReference != null) {
			sRef = codeRef.CodeReference;
		} else {
			var hcl = hierarchyBean.MaintainableParent;
			var codelistRef = getCodelistRef(hcl.CodelistRef, codeRef.CodelistAliasRef);
			sRef = codelistRef.CodelistReference;
		}
		var codelist = (ICodelistObject) MaintainableUtil<ICodelistObject>.ResolveReference(codelists, sRef);
		if(codelist == null) {
			throw new ArgumentException("Codelist "+sRef.MaintainableUrn+" Not found");
		}
		return getCode(codelist, sRef.ChildReference.Id);		
	}
	

	private ICode getCode(ICodelistObject codelist, String codeId) {
	    foreach (var item in codelist.Items)
	    {
	        if(item.Id.Equals(codeId)) {
				return item;
			}
	    }
		throw new ArgumentException("Code "+codeId+" Not found in codelist : " + codelist.Urn);
	}
	
	private ICodelistRef getCodelistRef(IList<ICodelistRef> codelistRefs, String codelistaliasRef) {
	    foreach (var codelistRef in codelistRefs)
	    {
	        if(codelistRef.Alias.Equals(codelistaliasRef)) {
				return codelistRef;
			}
	    }
		throw new ArgumentException("Codelist Ref Not found with Alias : " + codelistaliasRef);
	}
	
	public ISet<IMaintainableObject> CompositeBeans {
	    get
	    {
            ISet<IMaintainableObject> returnSet = CompositeObjects;
	        returnSet.Add(codeBean.MaintainableParent);
	        if (codeRefs != null)
	        {
	            foreach (var hierarchicalCodeSuperObject in codeRefs)
	            {
	                returnSet.AddAll(hierarchicalCodeSuperObject.CompositeObjects);
	            }
	        }
	        return returnSet;
	    }
	}

	public ICode Code
    {
        get { return codeBean; }
    }

    public IList<IHierarchicalCodeSuperObject> CodeRefs
    {
        get
        {
            if (codeRefs == null)
            {
                return null;
            }
            return new List<IHierarchicalCodeSuperObject>();
        }
    }

    public IHierarchicalCode BuiltFrom
    {
        get
        {
            return (IHierarchicalCode) base.BuiltFrom;
        }
    }
}
