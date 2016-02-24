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
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base
{
    /// <summary>
    /// AttributeSuperObject
    /// </summary>
    public class AttributeSuperObject : ComponentSuperObject, IAttributeSuperObject
    {
        private readonly IAttributeObject _attributeBean;

        /// <summary>
        ///     Initializes a new instance of the <see cref="AttributeSuperObject" /> class.
        /// </summary>
        /// <param name="attributeBean">The attribute bean.</param>
        /// <param name="codelistBean">The codelist bean.</param>
        /// <param name="conceptSuperBean">The concept super bean.</param>
        public AttributeSuperObject(IAttributeObject attributeBean, ICodelistSuperObject codelistBean,
            IConceptSuperObject conceptSuperBean) : base(attributeBean, codelistBean, conceptSuperBean)
        {
            _attributeBean = attributeBean;
        }

        public string AssignmentStatus
        {
            get { return _attributeBean.AssignmentStatus; }
        }

        public string AttachmentGroup
        {
            get { return _attributeBean.AttachmentGroup; }
        }

        public AttributeAttachmentLevel AttachmentLevel
        {
            get { return _attributeBean.AttachmentLevel; }
        }

        public IAttributeObject BuiltFrom
        {
            get { return _attributeBean; }
        }

        public IList<string> DimensionReferences
        {
            get { return _attributeBean.DimensionReferences; }
        }

        public bool Mandatory
        {
            get { return _attributeBean.Mandatory; }
        }

        public string PrimaryMeasureReference
        {
            get { return _attributeBean.PrimaryMeasureReference; }
        }
    }
}