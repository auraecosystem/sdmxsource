// -----------------------------------------------------------------------
// <copyright file="HierarchyMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Codelist
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Reference;

    /// <summary>
    ///     The hierarchy mutable core.
    /// </summary>
    [Serializable]
    public class HierarchyMutableCore : NameableMutableCore, IHierarchyMutableObject
    {
        /// <summary>
        ///     The _code refs.
        /// </summary>
        private readonly IList<ICodeRefMutableObject> _codeRefs;

        /// <summary>
        ///     The _has formal levels.
        /// </summary>
        private bool _hasFormalLevels;

        /// <summary>
        ///     The _level.
        /// </summary>
        private ILevelMutableObject _level;

        /// <summary>
        ///     Initializes a new instance of the <see cref="HierarchyMutableCore" /> class.
        /// </summary>
        public HierarchyMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Hierarchy))
        {
            this._codeRefs = new List<ICodeRefMutableObject>();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="HierarchyMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The obj target.
        /// </param>
        public HierarchyMutableCore(IHierarchy objTarget)
            : base(objTarget)
        {
            this._codeRefs = new List<ICodeRefMutableObject>();
            if (objTarget.HierarchicalCodeObjects != null)
            {
                foreach (IHierarchicalCode hierarchicalCode in objTarget.HierarchicalCodeObjects)
                {
                    this.AddHierarchicalCode(new CodeRefMutableCore(hierarchicalCode));
                }
            }

            if (objTarget.Level != null)
            {
                this._level = new LevelMutableCore(objTarget.Level);
            }

            this._hasFormalLevels = objTarget.HasFormalLevels();
        }

        /// <summary>
        ///     Gets or sets the child level.
        /// </summary>
        public ILevelMutableObject ChildLevel
        {
            get
            {
                return this._level;
            }

            set
            {
                this._level = value;
            }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether formal levels.
        /// </summary>
        public bool FormalLevels
        {
            get
            {
                return this._hasFormalLevels;
            }

            set
            {
                this._hasFormalLevels = value;
            }
        }

        /// <summary>
        ///     Gets the hierarchical code objects.
        /// </summary>
        public IList<ICodeRefMutableObject> HierarchicalCodeObjects
        {
            get
            {
                return this._codeRefs;
            }
        }

        /// <summary>
        ///     The add hierarchical code.
        /// </summary>
        /// <param name="codeRef">
        ///     The code ref.
        /// </param>
        public void AddHierarchicalCode(ICodeRefMutableObject codeRef)
        {
            this._codeRefs.Add(codeRef);
        }
    }
}