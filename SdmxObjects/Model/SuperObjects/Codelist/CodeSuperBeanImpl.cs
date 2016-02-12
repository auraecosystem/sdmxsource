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
/**
 * 
 */

using System.Collections.Generic;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

public class CodeSuperBeanImpl: ItemSuperBeanImpl<ICodelistSuperObject>, ICodeSuperObject {
	private static long serialVersionUID = 1L;


	public CodeSuperBeanImpl(ICodelistSuperObject codelist, 
			ICode code, 
			Dictionary<ICode, List<ICode>> codeChildMap,
			ICodeSuperObject parent) :base(code, codelist){

		List<ICode> childCodes = codeChildMap[code];
        Children = new List<ICodeSuperObject>();
		if(childCodes != null) {
		    foreach (var childCode in childCodes)
		    {
		        var child = new CodeSuperBeanImpl(codelist, childCode, codeChildMap, this);
                Children.Add(child);
		    }
			
		}
		this.Parent = parent;
	}

	public IList<ICodeSuperObject> Children { get; private set; }
    public ICodeSuperObject Parent { get; private set; }
    public bool HasChildren()
    {
        return this.Children != null && this.Children.Count > 0;
    }

    public bool HasParent()
    {
        return this.Parent != null;
    }

    public ICode BuiltFrom
    {
        get
        {
            return (ICode)base.BuiltFrom;
        }
    }
}
