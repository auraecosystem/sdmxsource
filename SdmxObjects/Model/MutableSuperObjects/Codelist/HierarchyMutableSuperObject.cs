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
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Codelist;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Codelist
{
    /// <summary>
    ///     HierarchyMutableSuperObject
    /// </summary>
    public class HierarchyMutableSuperObject : NameableMutableSuperObject, IHierarchyMutableSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="HierarchyMutableSuperObject" /> class.
        /// </summary>
        public HierarchyMutableSuperObject()
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="HierarchyMutableSuperObject" /> class.
        /// </summary>
        /// <param name="hSuperBean">The h super bean.</param>
        public HierarchyMutableSuperObject(IHierarchySuperObject<IHierarchicalCodelistSuperObject> hSuperBean)
            : base(hSuperBean)
        {
            CodeRefs = new List<ICodeRefMutableSuperObject>();
            foreach (var hierarchicalCodeSuperObject in hSuperBean.Codes)
            {
                CodeRefs.Add(new CodeRefMutableSuperObject(hierarchicalCodeSuperObject));
            }
            if (hSuperBean.Level != null)
            {
                ChildLevel = new LevelMutableCore(hSuperBean.Level);
            }
            FormalLevels = hSuperBean.HasFormalLevels();
        }

        public ILevelMutableObject ChildLevel { get; set; }
        public IList<ICodeRefMutableSuperObject> CodeRefs { get; private set; }
        public bool FormalLevels { get; set; }

        public bool HasFormalLevels()
        {
            return FormalLevels;
        }
    }
}