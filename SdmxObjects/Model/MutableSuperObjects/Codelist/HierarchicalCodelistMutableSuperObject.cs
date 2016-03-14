// -----------------------------------------------------------------------
// <copyright file="HierarchicalCodelistMutableSuperObject.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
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
            Hierarchies = new HashSet<IHierarchyMutableSuperObject>();
            foreach (var hierarchySuperObject in hcodelist.Hierarchies)
            {
                Hierarchies.Add(new HierarchyMutableSuperObject(hierarchySuperObject));
            }
        }

        /// <summary>
        /// Gets the hierarchies.
        /// </summary>
        public ISet<IHierarchyMutableSuperObject> Hierarchies { get; private set; }
    }
}