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
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Util.Extensions;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist
{
    /// <summary>
    ///     HierarchicalCodelistSuperObject
    /// </summary>
    public class HierarchicalCodelistSuperObject : MaintainableSuperObject, IHierarchicalCodelistSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="HierarchicalCodelistSuperObject" /> class.
        /// </summary>
        /// <param name="hcl">The HCL.</param>
        /// <param name="referencedCodelists">The referenced codelists.</param>
        public HierarchicalCodelistSuperObject(IHierarchicalCodelistObject hcl,
            List<ICodelistObject> referencedCodelists) : base(hcl)
        {
            Hierarchies = new HashSet<IHierarchySuperObject<IHierarchicalCodelistSuperObject>>();
            foreach (var hierarchy in hcl.Hierarchies)
            {
                Hierarchies.Add(new HierarchySuperObject(hierarchy, this, referencedCodelists));
            }
        }


        public ISet<IMaintainableObject> CompositeObjects
        {
            get
            {
                var returnSet = base.CompositeObjects;
                foreach (var hierarchySuperObject in Hierarchies)
                {
                    returnSet.AddAll(hierarchySuperObject.CompositeObjects);
                }
                return returnSet;
            }
        }

        public ISet<IHierarchySuperObject<IHierarchicalCodelistSuperObject>> Hierarchies { get; private set; }
    }
}