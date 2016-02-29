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
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Codelist;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Codelist
{
    /// <summary>
    /// CodeRefMutableSuperObject
    /// </summary>
    public class CodeRefMutableSuperObject:IdentifiableMutableObject, ICodeRefMutableSuperObject  {
        /// <summary>
        /// Initializes a new instance of the <see cref="CodeRefMutableSuperObject"/> class.
        /// </summary>
        public CodeRefMutableSuperObject() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="CodeRefMutableSuperObject"/> class.
        /// </summary>
        /// <param name="codeRefSuperBean">The code reference super bean.</param>
        public CodeRefMutableSuperObject(IHierarchicalCodeSuperObject codeRefSuperBean) :base(codeRefSuperBean){
            Code = new CodeMutableCore(codeRefSuperBean.Code);
            CodelistRef = codeRefSuperBean.Code.MaintainableParent.AsReference.MaintainableReference;
            CodeRefs = new List<ICodeRefMutableSuperObject>();
            foreach (var hierarchicalCodeSuperObject in codeRefSuperBean.CodeRefs)
            {
                CodeRefs.Add(new CodeRefMutableSuperObject(hierarchicalCodeSuperObject));
            }
        }

        /// <summary>
        /// Gets or sets the codelist reference.
        /// </summary>
        /// <value>
        /// The codelist reference.
        /// </value>
        public IMaintainableRefObject CodelistRef { get; set; }
        public ICodeMutableObject Code { get; set; }
        public IList<ICodeRefMutableSuperObject> CodeRefs { get; private set; }
    }
}
