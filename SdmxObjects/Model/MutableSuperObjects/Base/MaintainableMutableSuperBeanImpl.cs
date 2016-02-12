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
using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;

public abstract class MaintainableMutableSuperBeanImpl : NameableMutableSuperObject , IMaintainableMutableSuperObject {
	private static long serialVersionUID = 1L;

	private String agencyId;
	private String version;
	private bool isFinal;
	private bool isStub;
	
	public MaintainableMutableSuperBeanImpl(IMaintainableSuperObject maintainable) {
		super(maintainable);
		this.agencyId = maintainable.getAgencyId();
		this.version = maintainable.getVersion();
		this.isFinal = maintainable.isFinal();	
	}
	
	public MaintainableMutableSuperBeanImpl(MaintainableObject maintainable) {
		super(maintainable);
		this.agencyId = maintainable.AgencyId;
		this.version = maintainable.getVersion();
		this.isFinal = maintainable.isFinal().isTrue();		
	}
	
	public MaintainableMutableSuperBeanImpl() {
	}

	@Override
	public String getAgencyId() {
		return agencyId;
	}

	@Override
	public void setAgencyId(String agencyId) {
		this.agencyId = agencyId;
	}

	@Override
	public String getVersion() {
		return version;
	}

	@Override
	public void setVersion(String version) {
		this.version = version;
	}

	@Override
	public boolean isFinal() {
		return isFinal;
	}
	
	public boolean getFinal() {
		return isFinal;
	}

	@Override
	public void setFinal(boolean isFinal) {
		this.isFinal = isFinal;
	}

	public boolean isStub() {
		return isStub;
	}

	public void setStub(boolean isStub) {
		this.isStub = isStub;
	}

}
