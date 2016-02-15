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

public class HierarchicalCodelistSuperBeanImpl:MaintainableSuperBeanImpl,IHierarchicalCodelistSuperObject {
	private static long serialVersionUID = 8192545947210661996L;
	
	
	public HierarchicalCodelistSuperBeanImpl(IHierarchicalCodelistObject hcl, 
											 List<ICodelistObject> referencedCodelists) :base(hcl)
    {
        //Hierarchies = new HashSet<IHierarchicalCodelistSuperObject>();
	    foreach (var hierarchy in hcl.Hierarchies)
	    {
	        Hierarchies.Add(new HierarchySuperBeanImpl(hierarchy, this, referencedCodelists));
	    }
        
	}


    public ISet<IMaintainableObject> CompositeObjects
    {
        get
        {
            ISet<IMaintainableObject> returnSet = base.CompositeObjects;
            foreach (var hierarchySuperObject in Hierarchies)
            {
                returnSet.AddAll(hierarchySuperObject.CompositeObjects);
            }
            return returnSet;
        }
    }

    public  IHierarchySuperObjectSet<IHierarchicalCodelistSuperObject> Hierarchies { get; private set; }
}
