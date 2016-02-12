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

using System;
using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.Base;

public class IdentifiableMutableSuperBeanImpl : AnnotableMutableSuperObject, IIdentifiableMutableSuperObject {
	private static long serialVersionUID = 1L;
	private String id;
	private String urn;
	
	public IdentifiableMutableSuperBeanImpl(IdentifiableSuperObject identifiable) {
		super(identifiable);
		this.id = identifiable.getId();
		this.urn = identifiable.getUrn();		
	}
	
	public IdentifiableMutableSuperBeanImpl(IdentifiableBean identifiable) {
		super(identifiable);
		this.id = identifiable.getId();
		this.urn = identifiable.getUrn();		
	}
	
	public IdentifiableMutableSuperBeanImpl() {
	}

	@Override
	public String getId() {
		return id;
	}

	@Override
	public void setId(String id) {
		this.id = id;
	}

	@Override
	public String getUrn() {
		return urn;
	}

	@Override
	public void setUrn(String urn) {
		this.urn = urn;
	}

	@Override
	public boolean equals(Object obj) {
		if(obj instanceof IdentifiableMutableSuperBeanImpl) {
			IdentifiableMutableSuperBeanImpl that = (IdentifiableMutableSuperBeanImpl)obj;
			if(this.getUrn() == null || that.getUrn() == null) {
				return false;
			}
			return this.getUrn().equals(that.getUrn());
		}
		return false;
	}

	@Override
	public int hashCode() {
		if(getUrn() == null) {
			return super.hashCode();
		}
		return this.getUrn().hashCode();
	}
}
