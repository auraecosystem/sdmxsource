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
using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Codelist
{
    /// <summary>
    /// CodelistMutableSuperObject
    /// </summary>
    public class CodelistMutableSuperObject: MaintainableMutableSuperObject, ICodelistMutableSuperObject {

        /// <summary>
        /// Initializes a new instance of the <see cref="CodelistMutableSuperObject"/> class.
        /// </summary>
        /// <param name="codelist">The codelist.</param>
        public CodelistMutableSuperObject(ICodelistSuperObject codelist) :base(codelist) {
            if(codelist.Codes != null) {
                Codes = new List<ICodeMutableSuperObject>();
                foreach (var codeSuperObject in codelist.Codes)
                {
                    Codes.Add(new CodeMutableSuperObject(this, codeSuperObject, null));
                }
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CodelistMutableSuperObject"/> class.
        /// </summary>
        public CodelistMutableSuperObject()
        {
        }

        public IList<ICodeMutableSuperObject> Codes { get; private set; }
    }
}
