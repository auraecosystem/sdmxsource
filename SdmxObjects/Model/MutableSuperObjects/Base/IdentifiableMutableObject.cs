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
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base
{
    /// <summary>
    /// IdentifiableMutableObject
    /// </summary>
    public class IdentifiableMutableObject : AnnotableMutableSuperObject, IIdentifiableMutableSuperObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="IdentifiableMutableObject"/> class.
        /// </summary>
        /// <param name="identifiable">The identifiable.</param>
        public IdentifiableMutableObject(IIdentifiableSuperObject identifiable) : base(identifiable)
        {
            Id = identifiable.Id;
            Urn = identifiable.Urn;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="IdentifiableMutableObject"/> class.
        /// </summary>
        /// <param name="identifiable">The identifiable.</param>
        public IdentifiableMutableObject(IIdentifiableObject identifiable) : base(identifiable)
        {
            Id = identifiable.Id;
            Urn = identifiable.Urn;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="IdentifiableMutableObject"/> class.
        /// </summary>
        public IdentifiableMutableObject()
        {
        }

        public string Id { get; set; }
        public Uri Urn { get; set; }

        public override bool Equals(object obj)
        {
            if (obj.GetType() == typeof (IdentifiableMutableObject))
            {
                var that = (IdentifiableMutableObject) obj;
                if (Urn == null || that.Urn == null)
                {
                    return false;
                }
                return Urn.Equals(that.Urn);
            }
            return false;
        }

        public override int GetHashCode()
        {
            if (Urn == null)
            {
                return base.GetHashCode();
            }
            return Urn.GetHashCode();
        }
    }
}