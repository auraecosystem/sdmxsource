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
    ///     CodeMutableSuperObject
    /// </summary>
    public class CodeMutableSuperObject : ItemMutableSuperObject<CodelistMutableSuperObject, ICodelistSuperObject>,
        ICodeMutableSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="CodeMutableSuperObject" /> class.
        /// </summary>
        /// <param name="codelist">The codelist.</param>
        /// <param name="code">The code.</param>
        /// <param name="parent">The parent.</param>
        public CodeMutableSuperObject(CodelistMutableSuperObject codelist, ICodeSuperObject code,
            CodeMutableSuperObject parent) : base(codelist, code)
        {
            if (code.HasChildren())
            {
                Children = new List<ICodeMutableSuperObject>();

                foreach (var codeSuperObject in code.Children)
                {
                    Children.Add(new CodeMutableSuperObject(codelist, codeSuperObject, this));
                }
            }
            Parent = parent;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CodeMutableSuperObject" /> class.
        /// </summary>
        public CodeMutableSuperObject()
        {
        }

        public IList<ICodeMutableSuperObject> Children { get; private set; }
        public ICodeMutableSuperObject Parent { get; set; }
        public string Value { get; set; }
    }
}