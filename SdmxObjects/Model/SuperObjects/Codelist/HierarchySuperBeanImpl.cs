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

using System.Collections.Generic;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Util.Extensions;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;
using Xml.Schema.Linq;

public class HierarchySuperBeanImpl: ItemSuperBeanImpl<IHierarchicalCodelistSuperObject> ,IHierarchySuperObject<IHierarchicalCodelistSuperObject> {
	private static long serialVersionUID = 6722781540214953382L;
	private List<IHierarchicalCodeSuperObject> codeRefs = new List<IHierarchicalCodeSuperObject>();
	private IHierarchy hierarchyBean;
	
	public HierarchySuperBeanImpl(IHierarchy hierarchyBean, 
								  IHierarchicalCodelistSuperObject itemScheme,
								  List<ICodelistObject> codelists) :base(hierarchyBean, itemScheme){
		this.hierarchyBean = hierarchyBean;
	    foreach (var hierarchicalCodeObject in hierarchyBean.HierarchicalCodeObjects)
	    {
	        codeRefs.Add(new CodeRefSuperBeanImpl(hierarchyBean, hierarchicalCodeObject, codelists));
	    }
		
	}

	public ISet<IMaintainableObject> getCompositeBeans() {
		ISet<IMaintainableObject> returnSet = base.CompositeObjects;
		returnSet.Add(hierarchyBean.MaintainableParent);
	    foreach (var item in codeRefs)
	    {
	        returnSet.AddAll(item.CompositeObjects);
	    }
		
		return returnSet;
	}

    public IList<IHierarchicalCodeSuperObject> Codes
    {
        get
        {
            return new List<IHierarchicalCodeSuperObject>(codeRefs);
        }
    }

    public ILevelObject Level
    {
        get
        {
            return hierarchyBean.Level;
        }
    }

    public ILevelObject GetLevelAtPosition(int levelPos)
    {
        return hierarchyBean.GetLevelAtPosition(levelPos);
    }

    public bool HasFormalLevels()
    {
       return hierarchyBean.HasFormalLevels();
    }
}
