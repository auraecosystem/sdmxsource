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
using Xml.Schema.Linq;

public class ConceptSchemeMutableSuperBeanImpl : MaintainableMutableSuperBeanImpl, ConceptSchemeMutableSuperBean {

	private static long serialVersionUID = 1L;

	private Set<ConceptMutableSuperBean> concepts;
	
	public ConceptSchemeMutableSuperBeanImpl(ConceptSchemeSuperBean conceptSchemeType) {
		super(conceptSchemeType);
		
		if(conceptSchemeType.getConcepts() != null) {
			concepts = new HashSet<ConceptMutableSuperBean>();
			for(ConceptSuperBean currentBean : conceptSchemeType.getConcepts()) {
				concepts.add(new ConceptMutableSuperBeanImpl(currentBean));
			}
		}
	}
	
	public ConceptSchemeMutableSuperBeanImpl() {
	}

	@Override
	public Set<ConceptMutableSuperBean> getConcepts() {
		return concepts;
	}

	@Override
	public void setConcepts(Set<ConceptMutableSuperBean> concepts) {
		this.concepts = concepts;
	}
}
