// -----------------------------------------------------------------------
// <copyright file="HierarchicalCodelistSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
    using Org.Sdmxsource.Util.Extensions;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

    /// <summary>
    ///     HierarchicalCodelistSuperObject class
    /// </summary>
    public class HierarchicalCodelistSuperObject : MaintainableSuperObject, IHierarchicalCodelistSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="HierarchicalCodelistSuperObject" /> class.
        /// </summary>
        /// <param name="hcl">The HCL.</param>
        /// <param name="referencedCodelists">The referenced codelists.</param>
        public HierarchicalCodelistSuperObject(
            IHierarchicalCodelistObject hcl, 
            List<ICodelistObject> referencedCodelists)
            : base(hcl)
        {
            Hierarchies = new HashSet<IHierarchySuperObject<IHierarchicalCodelistSuperObject>>();
            foreach (var hierarchy in hcl.Hierarchies)
            {
                Hierarchies.Add(new HierarchySuperObject(hierarchy, this, referencedCodelists));
            }
        }

        /// <summary>
        /// Gets the composite objects that were used to build this object base.
        /// </summary>
        /// <value>
        /// The composite objects.
        /// </value>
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

        /// <summary>
        /// Gets the set of hierarchies that this hierarchical codelist
        /// has reference to
        /// </summary>
        public ISet<IHierarchySuperObject<IHierarchicalCodelistSuperObject>> Hierarchies { get; private set; }
    }
}