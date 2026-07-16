// -----------------------------------------------------------------------
// <copyright file="HierarchyCore.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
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
using System;
using System.Collections.Generic;

using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure;
using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Reference;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Util;
using Org.Sdmxsource.Util.Extensions;

using HierarchyType = Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure.HierarchyType;
using LevelType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.LevelType;
using TextType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.Common.TextType;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Codelist
{
    /// <summary>
    ///     The hierarchy core.
    /// </summary>
    [Serializable]
    public class HierarchyCore : NameableCore, IHierarchy
    {
        /// <summary>
        ///     The _code refs.
        /// </summary>
        private readonly List<IHierarchicalCode> _codeRefs;

        /// <summary>
        ///     The _has formal levels.
        /// </summary>
        private readonly bool _hasFormalLevels;

        /// <summary>
        ///     The _level.
        /// </summary>
        private readonly ILevelObject _level;

        /// <summary>
        ///     Initializes a new instance of the <see cref="HierarchyCore" /> class.
        /// </summary>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <param name="hierarchy">
        ///     The hierarchy.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        public HierarchyCore(IHierarchicalCodelistObject parent, IHierarchyMutableObject hierarchy)
            : base(hierarchy, parent)
        {
            // LEVELS MUST BE SET BEFORE ANYTHING ELSE
            _hasFormalLevels = hierarchy.FormalLevels;
            if (hierarchy.ChildLevel != null)
            {
                _level = new LevelCore(this, hierarchy.ChildLevel);
            }

            _codeRefs = new List<IHierarchicalCode>();

            if (hierarchy.HierarchicalCodeObjects != null)
            {
                foreach (ICodeRefMutableObject currentCoderef in hierarchy.HierarchicalCodeObjects)
                {
                    _codeRefs.Add(new HierarchicalCodeCore(currentCoderef, this));
                }
            }

            try
            {
                Validate();
            }
            catch (SdmxSemmanticException ex)
            {
                throw new SdmxSemmanticException(ex, ExceptionCode.ObjectStructureConstructionError, Urn);
            }
            catch (Exception th)
            {
                throw new SdmxException(th, ExceptionCode.ObjectStructureConstructionError, Urn);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="HierarchyCore" /> class.
        /// </summary>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <param name="hierarchy">
        ///     The hierarchy.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        public HierarchyCore(IHierarchicalCodelistObject parent, HierarchyType hierarchy)
            : base(hierarchy, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Hierarchy), parent)
        {
            _codeRefs = new List<IHierarchicalCode>();

            // LEVELS MUST BE SET BEFORE ANYTHING ELSE
            _hasFormalLevels = hierarchy.leveled;

            if (hierarchy.Level != null)
            {
                _level = new LevelCore(this, hierarchy.Level);
            }

            if (hierarchy.HierarchicalCode != null)
            {
                foreach (HierarchicalCodeType currentCoderef in hierarchy.HierarchicalCode)
                {
                    _codeRefs.Add(new HierarchicalCodeCore(currentCoderef, this));
                }
            }

            try
            {
                if (hierarchy.leveled)
                {
                    if (_level == null)
                    {
                        throw new SdmxSemmanticException(
                            "Hierarchy declares itself as levelled, but does not define any levels");
                    }
                }

                Validate();
            }
            catch (SdmxSemmanticException ex)
            {
                throw new SdmxSemmanticException(ex, ExceptionCode.ObjectStructureConstructionError, Urn);
            }
            catch (Exception th)
            {
                throw new SdmxException(th, ExceptionCode.ObjectStructureConstructionError, Urn);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="HierarchyCore" /> class.
        /// </summary>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <param name="hierarchy">
        ///     The hierarchy.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        public HierarchyCore(
            IHierarchicalCodelistObject parent, 
            Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.HierarchyType hierarchy)
            : base(
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Hierarchy), 
                hierarchy.PassNoNull("hierarchy").id, 
                null, 
                hierarchy.PassNoNull("hierarchy").Name, 
                hierarchy.PassNoNull("hierarchy").Description, 
                hierarchy.PassNoNull("hierarchy").Annotations, 
                parent)
        {
            // LEVELS MUST BE SET BEFORE ANYTHING ELSE
            _codeRefs = new List<IHierarchicalCode>();

            if (ObjectUtil.ValidCollection(hierarchy.Level))
            {
                var levelMap = new SortedList<int, LevelType>();
                foreach (LevelType levl in hierarchy.Level)
                {
                    levelMap.Add(Convert.ToInt32(levl.Order), levl);
                }

                var levelList = new List<LevelType>();

                for (int i = 1; i <= levelMap.Count; i++)
                {
                    LevelType val;
                    if (levelMap.TryGetValue(i, out val))
                    {
                        levelList.Add(val);
                    }
                    else
                    {
                        // %%% .Factory.NewInstance();
                        var defaultLevel = new LevelType();

                        // %%% defaultLevel.AddNewName().SetStringValue("Default");
                        defaultLevel.id = "DEFAULT";
                        var t = new TextType();
                        t.TypedValue = "Default";
                        defaultLevel.Name.Add(t);
                        levelList.Add(defaultLevel);
                    }
                }

                _level = new LevelCore(this, levelList, 0);
                _hasFormalLevels = true;
            }

            if (hierarchy.CodeRef != null)
            {
                foreach (CodeRefType currentCoderef in hierarchy.CodeRef)
                {
                    _codeRefs.Add(new HierarchicalCodeCore(currentCoderef, this));
                }
            }

            try
            {
                Validate();
            }
            catch (SdmxSemmanticException ex)
            {
                throw new SdmxSemmanticException(ex, ExceptionCode.ObjectStructureConstructionError, Urn);
            }
            catch (Exception th)
            {
                throw new SdmxException(th, ExceptionCode.ObjectStructureConstructionError, Urn);
            }
        }

        /// <summary>
        ///     Gets the hierarchical code objects.
        /// </summary>
        public virtual IList<IHierarchicalCode> HierarchicalCodeObjects
        {
            get
            {
                return new List<IHierarchicalCode>(_codeRefs);
            }
        }

        /// <summary>
        ///     Gets the level.
        /// </summary>
        public virtual ILevelObject Level
        {
            get
            {
                return _level;
            }
        }

        /// <summary>
        ///     Gets the maintainable parent.
        /// </summary>
        public new IHierarchicalCodelistObject MaintainableParent
        {
            get
            {
                return (IHierarchicalCodelistObject)base.MaintainableParent;
            }
        }

        /// <summary>
        ///     Gets the Urn
        /// </summary>
        public override sealed Uri Urn
        {
            get
            {
                return base.Urn;
            }
        }

        /// <inheritdoc/>
        public string ItemValue => null;

        /// <summary>
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="includeFinalProperties">The include final properties flag.</param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties)
        {
            if (sdmxObject == null)
            {
                return false;
            }

            if (sdmxObject.StructureType == StructureType)
            {
                var that = (IHierarchy)sdmxObject;
                if (!Equivalent(_codeRefs, that.HierarchicalCodeObjects, includeFinalProperties))
                {
                    return false;
                }

                if (!Equivalent(_level, that.Level, includeFinalProperties))
                {
                    return false;
                }

                if (_hasFormalLevels != that.HasFormalLevels())
                {
                    return false;
                }

                return DeepEqualsNameable(that, includeFinalProperties);
            }

            return false;
        }

        /// <summary>
        ///     The get level at position.
        /// </summary>
        /// <param name="levelPos">
        ///     The level pos.
        /// </param>
        /// <returns>
        ///     The <see cref="ILevelObject" /> .
        /// </returns>
        public virtual ILevelObject GetLevelAtPosition(int levelPos)
        {
            ILevelObject currentLevel = _level;
            for (int i = 1; i <= levelPos; i++)
            {
                if (currentLevel == null)
                {
                    return null;
                }

                if (i == levelPos)
                {
                    return currentLevel;
                }

                currentLevel = currentLevel.ChildLevel;
            }

            return null;
        }


        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="levelId"></param>
        /// <returns></returns>
        public ILevelObject GetLevelById(string levelId)
        {
            ILevelObject currentLevel = _level;

            while (currentLevel != null)
            {
                if (currentLevel.GetFullIdPath(false).Equals(levelId))
                {
                    return currentLevel;
                }

                currentLevel = currentLevel.ChildLevel;
            }

            currentLevel = _level;

            while (currentLevel != null)
            {
                if (currentLevel.Id.Equals(levelId))
                {
                    return currentLevel;
                }

                currentLevel = currentLevel.ChildLevel;
            }

            return null;
        }
        /// <summary>
        ///     The has formal levels.
        /// </summary>
        /// <returns> The <see cref="bool" /> . </returns>
        public virtual bool HasFormalLevels()
        {
            return _hasFormalLevels;
        }

        /// <summary>
        ///     The get composites internal.
        /// </summary>
        /// <returns>
        ///     The composites
        /// </returns>
        protected override ISet<ISdmxObject> GetCompositesInternal()
        {
            ISet<ISdmxObject> composites = base.GetCompositesInternal();
            AddToCompositeSet(_codeRefs, composites);
            AddToCompositeSet(_level, composites);
            return composites;
        }

        /// <summary>
        ///     The validate.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        private void Validate()
        {
            if (!ObjectUtil.ValidCollection<IHierarchicalCode>(_codeRefs))
            {
                throw new SdmxSemmanticException("Hierarchy must contain at least one hierarchical code");
            }

            if (_hasFormalLevels)
            {
                ValidateHasLevel(_codeRefs);
            }
        }

        /// <summary>
        ///     The validate has level.
        /// </summary>
        /// <param name="codeRefs0">
        ///     The code refs 0.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        private static void ValidateHasLevel(IList<IHierarchicalCode> codeRefs0)
        {
            if (codeRefs0 != null)
            {
                foreach (IHierarchicalCode currentHCode in codeRefs0)
                {
                    ValidateHasLevel(currentHCode.CodeRefs);
                    if (currentHCode.GetLevel(true) == null)
                    {
                        throw new SdmxSemmanticException(
                            "Hierarchy indicates formal levels, but Hierarchical Code '" + currentHCode.Urn
                            + "' is missing a level reference and there is no default level for it's depth in the hierarchy");
                    }
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP EQUALS                             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM MUTABLE OBJECT                 //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
    }
}