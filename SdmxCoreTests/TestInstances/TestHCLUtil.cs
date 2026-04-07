// -----------------------------------------------------------------------
// <copyright file="TestHCLUtil.cs" company="EUROSTAT">
//   Date Created : 2026-04-07
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Reference;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Codelist;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Reference;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using SdmxCoreTests.TestUtils;

namespace SdmxCoreTests.TestInstances
{
    public static class TestHCLUtil
    {
        public static IHierarchyV30 GenerateHcl(params string[] codes)
        {
            return GenerateHcl(
                new MaintainableRefObjectImpl("ACY", "HCY", "1.0"),
                new MaintainableRefObjectImpl("SDMX", "CL_REF", "1.0"),
                codes);
        }

        public static IHierarchyV30 AddLevels(IHierarchyV30 h1, bool formalLevels, params string[] levelNames)
        {
            var h1Mut = h1.MutableInstance;
            ILevelMutableObject level = null;
            int i = 0;

            foreach (string levelName in levelNames)
            {
                i++;
                ILevelMutableObject currentLevel = new LevelMutableCore();
                currentLevel.Id = "L" + i;
                currentLevel.AddName("en", levelName);

                if (level == null)
                {
                    level = currentLevel;
                    h1Mut.SetLevel(level);
                }
                else
                {
                    level.ChildLevel = currentLevel;
                    level = currentLevel;
                }
            }

            h1Mut.SetFormalLevels(formalLevels);
            return h1Mut.ImmutableInstance;
        }

        public static IHierarchy AddStartEndPeiord(IHierarchyV30 hierarchy, ISdmxPeriod[] periods, params string[] codeRefs)
        {
            if (periods.Length != codeRefs.Length)
            {
                throw new ArgumentException("period array size must match code refs array size");
            }

            var mutable = hierarchy.MutableInstance;

            Dictionary<string, ICodeRefMutableObject> codeRefMap = new Dictionary<string, ICodeRefMutableObject>();

            PopulateHCodeMap(mutable.GetHierarchicalCodeBeans(), codeRefMap, null);

            int i = 0;
            foreach (string codeRef in codeRefs)
            {
                if (!codeRefMap.TryGetValue(codeRef, out var refBean) || refBean == null)
                {
                    throw new ArgumentException("Hierarchical Code not found: " + codeRef);
                }

                ISdmxPeriod period = periods[i];
                if (period.HasStartPeriod())
                {
                    refBean.ValidFrom = period.GetStartPeriod().Date;
                }

                if (period.HasEndPeriod())
                {
                    refBean.ValidTo = period.GetEndPeriod().Date;
                }

                i++;
            }

            return mutable.ImmutableInstance;
        }

        private static void PopulateHCodeMap(IList<ICodeRefMutableObject> codeRefs, IDictionary<string, ICodeRefMutableObject> map, string? parentId)
        {
            if (codeRefs == null)
            {
                return;
            }

            foreach (ICodeRefMutableObject currentRef in codeRefs)
            {
                string qualifiedId = parentId == null ? currentRef.Id : parentId + "." + currentRef.Id;
                map[qualifiedId] = currentRef;
                PopulateHCodeMap(currentRef.CodeRefs, map, qualifiedId);
            }
        }

        public static IHierarchyV30 GenerateHcl(IMaintainableRefObject identifiers, IMaintainableRefObject codelistRefs, params string[] codes)
        {
            List<IMaintainableRefObject> clRefs = new List<IMaintainableRefObject>();
            clRefs.Add(codelistRefs);
            return GenerateHcl(identifiers, clRefs, codes);
        }

        public static IHierarchyV30 GenerateHcl(IMaintainableRefObject identifiers, IList<IMaintainableRefObject> codelistRefs, params string[] codes)
        {
            var hierarchy = new HierarchyMutableCoreV30();
            TestMaintainableUtil.SetMaintainableProperties(hierarchy, identifiers);

            int i = 0;
            Dictionary<string, IStructureReference> clRefMap = new Dictionary<string, IStructureReference>();
            foreach (IMaintainableRefObject clMRef in codelistRefs)
            {
                i++;
                IStructureReference sRef = new StructureReferenceImpl(
                    clMRef,
                    SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CodeList));

                string alias = "CL" + i;
                clRefMap[alias] = sRef;
            }

            if (hierarchy.Id == null)
            {
                hierarchy.Id = "H1";
            }

            if (hierarchy.Names == null || hierarchy.Names.Count == 0)
            {
                hierarchy.AddName("en", "H1");
            }

            Dictionary<string, ICodeRefMutableObject> codeRefMap = new Dictionary<string, ICodeRefMutableObject>();

            foreach (string code in codes)
            {
                ICodeRefMutableObject codeRef = new CodeRefMutableCore();

                string[] splitEquals = code.Split('=');
                string hCodeIdFull = splitEquals.Length == 1 ? splitEquals[0] : splitEquals[1];
                string[] hCodeIdSplit = hCodeIdFull.Split(':');

                string hCodeId = hCodeIdSplit[0];
                hCodeId = hCodeId.Contains(".")
                    ? hCodeId.Substring(hCodeId.LastIndexOf(".") + 1)
                    : hCodeId;

                string codeId = hCodeIdSplit.Length > 1 ? hCodeIdSplit[1] : hCodeId;
                string codelistRef = splitEquals.Length == 1 ? "CL1" : code.Split('=')[0];
                IStructureReference clRef = clRefMap[codelistRef];

                codeRef.CodeReference = new StructureReferenceImpl(
                    clRef.MaintainableReference.AgencyId,
                    clRef.MaintainableReference.MaintainableId,
                    clRef.MaintainableReference.Version,
                    SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Code),
                    codeId);

                codeRef.Id = hCodeId;

                if (!code.Contains("."))
                {
                    hierarchy.AddHierarchicalCodeBean(codeRef);
                }
                else
                {
                    string parentId = code.Substring(0, code.LastIndexOf("."));
                    if (!codeRefMap.TryGetValue(parentId, out var parent) || parent == null)
                    {
                        throw new ArgumentException("Parent code not found: " + parentId);
                    }

                    parent.AddCodeRef(codeRef);
                }

                codeRefMap[code] = codeRef;
            }

            return hierarchy.ImmutableInstance;
        }
    }
}