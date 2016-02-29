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
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Process;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Process
{
    /// <summary>
    /// InputOutputSuperObject
    /// </summary>
    public class InputOutputSuperObject : AnnotableSuperObject, IInputOutputSuperObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InputOutputSuperObject"/> class.
        /// </summary>
        /// <param name="inputOutputBean">The input output bean.</param>
        /// <param name="structure">The structure.</param>
        public InputOutputSuperObject(IInputOutputObject inputOutputBean, IIdentifiableObject structure)
            : base(inputOutputBean)
        {
            BuiltFrom = inputOutputBean;
            LocalId = inputOutputBean.LocalId;
            Structure = structure;
        }

        /// <summary>
        /// Gets the built from.
        /// </summary>
        /// <value>
        /// The built from.
        /// </value>
        public IInputOutputObject BuiltFrom { get; private set; }
        public string LocalId { get; private set; }
        public IIdentifiableObject Structure { get; private set; }

        public override ISet<IMaintainableObject> CompositeObjects
        {
            get
            {
                var returnSet = base.CompositeObjects;
                if (Structure != null)
                {
                    returnSet.Add(Structure.MaintainableParent);
                }
                return returnSet;                
            }
        }
    }
}