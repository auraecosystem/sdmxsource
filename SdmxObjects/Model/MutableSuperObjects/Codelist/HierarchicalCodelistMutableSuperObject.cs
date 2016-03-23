// -----------------------------------------------------------------------
// <copyright file="HierarchicalCodelistMutableSuperObject.cs" company="EUROSTAT">
//   Date Created : 2016-03-15
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxObjects.
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Codelist
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base;

    /// <summary>
    ///     HierarchicalCodelistMutableSuperObject class
    /// </summary>
    public class HierarchicalCodelistMutableSuperObject : MaintainableMutableSuperObject, 
                                                          IHierarchicalCodelistMutableSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="HierarchicalCodelistMutableSuperObject" /> class.
        /// </summary>
        public HierarchicalCodelistMutableSuperObject()
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="HierarchicalCodelistMutableSuperObject" /> class.
        /// </summary>
        /// <param name="hcodelist">The h codelist.</param>
        public HierarchicalCodelistMutableSuperObject(IHierarchicalCodelistSuperObject hcodelist)
            : base(hcodelist)
        {
            this.Hierarchies = new HashSet<IHierarchyMutableSuperObject>();
            foreach (var hierarchySuperObject in hcodelist.Hierarchies)
            {
                this.Hierarchies.Add(new HierarchyMutableSuperObject(hierarchySuperObject));
            }
        }

        /// <summary>
        ///     Gets the hierarchies.
        /// </summary>
        public ISet<IHierarchyMutableSuperObject> Hierarchies { get; private set; }
    }
}