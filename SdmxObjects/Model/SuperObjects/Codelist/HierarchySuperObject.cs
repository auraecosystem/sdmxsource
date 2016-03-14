// -----------------------------------------------------------------------
// <copyright file="HierarchySuperObject.cs" company="EUROSTAT">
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
    ///     HierarchySuperObject class
    /// </summary>
    public class HierarchySuperObject : ItemSuperObject<IHierarchicalCodelistSuperObject>, 
                                        IHierarchySuperObject<IHierarchicalCodelistSuperObject>
    {
        /// <summary>
        /// The _code refs
        /// </summary>
        private readonly List<IHierarchicalCodeSuperObject> _codeRefs = new List<IHierarchicalCodeSuperObject>();

        /// <summary>
        /// The _hierarchy bean
        /// </summary>
        private readonly IHierarchy _hierarchyBean;

        /// <summary>
        /// Initializes a new instance of the <see cref="HierarchySuperObject"/> class.
        /// </summary>
        /// <param name="hierarchyBean">The hierarchy bean.</param>
        /// <param name="itemScheme">The item scheme.</param>
        /// <param name="codelists">The codelists.</param>
        public HierarchySuperObject(
            IHierarchy hierarchyBean, 
            IHierarchicalCodelistSuperObject itemScheme, 
            List<ICodelistObject> codelists)
            : base(hierarchyBean, itemScheme)
        {
            _hierarchyBean = hierarchyBean;
            foreach (var hierarchicalCodeObject in hierarchyBean.HierarchicalCodeObjects)
            {
                _codeRefs.Add(new CodeRefSuperObject(hierarchyBean, hierarchicalCodeObject, codelists));
            }
        }

        /// <summary>
        /// Gets the codes in this codelist
        /// </summary>
        public IList<IHierarchicalCodeSuperObject> Codes
        {
            get
            {
                return new List<IHierarchicalCodeSuperObject>(_codeRefs);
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
                returnSet.Add(_hierarchyBean.MaintainableParent);
                foreach (var item in _codeRefs)
                {
                    returnSet.AddAll(item.CompositeObjects);
                }

                return returnSet;
            }
        }

        /// <summary>
        /// Gets the level.
        /// </summary>
        /// <value>
        /// the level for this hierarchy, returns null if there is no level
        /// </value>
        public ILevelObject Level
        {
            get
            {
                return _hierarchyBean.Level;
            }
        }

        /// <summary>
        /// Gets the ILevelObject at the position indicated, by walking the ILevelObject hierarchy of this Hierarchy Object,
        /// returns null if there is no level
        /// </summary>
        /// <param name="levelPos">The level position</param>
        /// <returns>
        /// the level at the given hierarchical position (0 indexed) - returns null if there is no level at that position
        /// </returns>
        public ILevelObject GetLevelAtPosition(int levelPos)
        {
            return _hierarchyBean.GetLevelAtPosition(levelPos);
        }

        /// <summary>
        /// If true this indicates that the hierarchy has formal levels. In this case, every code should have a level
        /// associated with it.
        /// If false this does not have formal levels.  This hierarchy may still have levels, getLevel() may still return a
        /// value, the levels are not formal and the call to a code for its level may return null.
        /// </summary>
        /// <returns>
        /// The <see cref="bool" /> .
        /// </returns>
        public bool HasFormalLevels()
        {
            return _hierarchyBean.HasFormalLevels();
        }
    }
}