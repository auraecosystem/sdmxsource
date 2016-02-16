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
using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.ConceptScheme;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Codelist;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.ConceptScheme;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base
{
    /// <summary>
    /// ComponentMutableSuperObject
    /// </summary>
    public abstract class ComponentMutableSuperObject : IdentifiableMutableSuperBeanImpl, IComponentMutableSuperObject {

        /// <summary>
        /// Initializes a new instance of the <see cref="ComponentMutableSuperObject"/> class.
        /// </summary>
        /// <param name="componentBean">The component bean.</param>
        public ComponentMutableSuperObject(IComponentSuperObject componentBean) : base(componentBean){
		
            if(componentBean.GetCodelist(false) != null) {
                CodelistObject = new CodelistMutableSuperObject(componentBean.GetCodelist(false));
            }
            if(componentBean.Concept != null) {
                ConceptSuperObject = new ConceptMutableSuperObject(componentBean.Concept);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ComponentMutableSuperObject"/> class.
        /// </summary>
        public ComponentMutableSuperObject() {
        }
        public ICodelistMutableSuperObject CodelistObject { get; set; }
        public IConceptMutableSuperObject ConceptSuperObject { get; set; }
    }
}
