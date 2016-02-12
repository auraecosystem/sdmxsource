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
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Util.Extensions;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;
using Xml.Schema.Linq;

public abstract class ComponentSuperBeanImpl : IdentifiableSuperBeanImpl , IComponentSuperObject {
	private static long serialVersionUID = 1L;
	private ICodelistSuperObject codelistBean; 
	private IConceptSuperObject conceptSuperBean;
    private IComponent componentBean;

    public ComponentSuperBeanImpl(IComponent componentBean, ICodelistSuperObject codelistBean, IConceptSuperObject conceptSuperBean)
        : base(componentBean)
    {
		this.componentBean = componentBean;
		this.codelistBean = codelistBean;
		if(codelistBean == null) {
			this.codelistBean = conceptSuperBean.CoreRepresentation;
		}
		this.conceptSuperBean = conceptSuperBean;
	}
	
	/// <summary>
	/// Gets the codelist.
	/// </summary>
	/// <returns></returns>
	public ICodelistSuperObject GetCodelist() {
		return GetCodelist(true);
	}
	
	public ISet<IMaintainableObject> CompositeBeans {
	    get
	    {
            ISet<IMaintainableObject> returnSet = CompositeObjects;
	        returnSet.Add(componentBean.MaintainableParent);
	        if (codelistBean != null)
	        {
                returnSet.AddAll(codelistBean.CompositeObjects);
	        }
	        if (conceptSuperBean != null)
	        {
                returnSet.AddAll(conceptSuperBean.CompositeObjects);
	        }
	        return returnSet;
	    }
	}

	public IComponent BuiltFrom
    {
        get { return componentBean; }
    }

    public IConceptSuperObject Concept
    {
        get
        {
            return  conceptSuperBean;
        }
    }

    public ITextFormat TextFormat
    {
        get
        {
            if(componentBean.Representation != null) {
			return componentBean.Representation.TextFormat;
		}
		return null;
        }
    }

    public ICodelistSuperObject GetCodelist(bool useConceptIfRequired)
    {
        if(codelistBean == null) {
			return conceptSuperBean.CoreRepresentation;
		}
		return codelistBean;
    }
}
