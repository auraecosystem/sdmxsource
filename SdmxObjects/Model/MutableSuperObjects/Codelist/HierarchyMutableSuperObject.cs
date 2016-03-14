// -----------------------------------------------------------------------
// <copyright file="HierarchyMutableSuperObject.cs" company="EUROSTAT">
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

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Codelist;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base;

    /// <summary>
    ///     HierarchyMutableSuperObject class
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
        /// <param name="hsuperBean">The h super bean.</param>
        public HierarchyMutableSuperObject(IHierarchySuperObject<IHierarchicalCodelistSuperObject> hsuperBean)
            : base(hsuperBean)
        {
            CodeRefs = new List<ICodeRefMutableSuperObject>();
            foreach (var hierarchicalCodeSuperObject in hsuperBean.Codes)
            {
                CodeRefs.Add(new CodeRefMutableSuperObject(hierarchicalCodeSuperObject));
            }

            if (hsuperBean.Level != null)
            {
                ChildLevel = new LevelMutableCore(hsuperBean.Level);
            }

            FormalLevels = hsuperBean.HasFormalLevels();
        }

        /// <summary>
        /// Gets or sets the child level.
        /// </summary>
        public ILevelMutableObject ChildLevel { get; set; }

        /// <summary>
        /// Gets the code refs.
        /// </summary>
        public IList<ICodeRefMutableSuperObject> CodeRefs { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the formal levels are set.
        /// </summary>
        public bool FormalLevels { get; set; }

        /// <summary>
        /// The has formal levels.
        /// </summary>
        /// <returns>
        /// The <see cref="bool" /> .
        /// </returns>
        public bool HasFormalLevels()
        {
            return FormalLevels;
        }
    }
}