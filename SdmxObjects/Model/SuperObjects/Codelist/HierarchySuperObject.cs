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
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;
    using Org.Sdmxsource.Util.Extensions;

    /// <summary>
    ///     HierarchySuperObject
    /// </summary>
    public class HierarchySuperObject : ItemSuperObject<IHierarchicalCodelistSuperObject>, 
                                        IHierarchySuperObject<IHierarchicalCodelistSuperObject>
    {
        private readonly List<IHierarchicalCodeSuperObject> _codeRefs = new List<IHierarchicalCodeSuperObject>();

        private readonly IHierarchy _hierarchyBean;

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

        public IList<IHierarchicalCodeSuperObject> Codes
        {
            get
            {
                return new List<IHierarchicalCodeSuperObject>(_codeRefs);
            }
        }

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

        public ILevelObject Level
        {
            get
            {
                return _hierarchyBean.Level;
            }
        }

        public ILevelObject GetLevelAtPosition(int levelPos)
        {
            return _hierarchyBean.GetLevelAtPosition(levelPos);
        }

        public bool HasFormalLevels()
        {
            return _hierarchyBean.HasFormalLevels();
        }
    }
}