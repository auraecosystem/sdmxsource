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

using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;

public abstract class MaintainableMutableSuperBeanImpl : NameableMutableSuperBeanImpl, IMaintainableMutableSuperObject
{
    public MaintainableMutableSuperBeanImpl(IMaintainableSuperObject maintainable) : base(maintainable)
    {
        AgencyId = maintainable.AgencyId;
        Version = maintainable.Version;
        Final = maintainable.Final;
    }

    public MaintainableMutableSuperBeanImpl(IMaintainableObject maintainable) : base(maintainable)
    {
        AgencyId = maintainable.AgencyId;
        Version = maintainable.Version;
        Final = maintainable.IsFinal.IsTrue;
    }

    public MaintainableMutableSuperBeanImpl()
    {
    }

    /// <summary>
    ///     Gets or sets a value indicating whether this instance is stub.
    /// </summary>
    /// <value>
    ///     <c>true</c> if this instance is stub; otherwise, <c>false</c>.
    /// </value>
    public bool IsStub { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether this <see cref="MaintainableMutableSuperBeanImpl" /> is final.
    /// </summary>
    /// <value>
    ///     <c>true</c> if final; otherwise, <c>false</c>.
    /// </value>
    public bool Final { get; set; }

    public string AgencyId { get; set; }
    public bool IsFinal { get; set; }
    public string Version { get; set; }
}