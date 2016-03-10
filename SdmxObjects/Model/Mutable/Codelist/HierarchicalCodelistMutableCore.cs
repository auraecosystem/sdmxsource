// -----------------------------------------------------------------------
// <copyright file="HierarchicalCodelistMutableCore.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Codelist;

    /// <summary>
    ///     The hierarchical codelist mutable core.
    /// </summary>
    [Serializable]
    public class HierarchicalCodelistMutableCore : MaintainableMutableCore<IHierarchicalCodelistObject>, 
                                                   IHierarchicalCodelistMutableObject
    {
        /// <summary>
        ///     The codelist ref.
        /// </summary>
        private readonly IList<ICodelistRefMutableObject> _codelistRef;

        /// <summary>
        ///     The hierarchies.
        /// </summary>
        private readonly IList<IHierarchyMutableObject> _hierarchies;

        /// <summary>
        ///     Initializes a new instance of the <see cref="HierarchicalCodelistMutableCore" /> class.
        /// </summary>
        public HierarchicalCodelistMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.HierarchicalCodelist))
        {
            this._hierarchies = new List<IHierarchyMutableObject>();
            this._codelistRef = new List<ICodelistRefMutableObject>();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="HierarchicalCodelistMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The obj target.
        /// </param>
        public HierarchicalCodelistMutableCore(IHierarchicalCodelistObject objTarget)
            : base(objTarget)
        {
            this._hierarchies = new List<IHierarchyMutableObject>();
            this._codelistRef = new List<ICodelistRefMutableObject>();

            // Convert the lists into mutable objTarget lists
            if (objTarget.Hierarchies != null)
            {
                foreach (IHierarchy hierarchy in objTarget.Hierarchies)
                {
                    this.AddHierarchies(new HierarchyMutableCore(hierarchy));
                }
            }

            if (objTarget.CodelistRef != null)
            {
                foreach (ICodelistRef c in objTarget.CodelistRef)
                {
                    this.AddCodelistRef(new CodelistRefMutableCore(c));
                }
            }
        }

        /// <summary>
        ///     Gets the codelist ref.
        /// </summary>
        public IList<ICodelistRefMutableObject> CodelistRef
        {
            get
            {
                return this._codelistRef;
            }
        }

        /// <summary>
        ///     Gets the hierarchies.
        /// </summary>
        public IList<IHierarchyMutableObject> Hierarchies
        {
            get
            {
                return this._hierarchies;
            }
        }

        /// <summary>
        ///     Gets the immutable instance.
        /// </summary>
        public override IHierarchicalCodelistObject ImmutableInstance
        {
            get
            {
                return new HierarchicalCodelistObjectCore(this);
            }
        }

        /// <summary>
        ///     The add codelist ref.
        /// </summary>
        /// <param name="codeListReference">
        ///     The codelist ref 0.
        /// </param>
        public void AddCodelistRef(ICodelistRefMutableObject codeListReference)
        {
            this._codelistRef.Add(codeListReference);
        }

        /// <summary>
        ///     The add hierarchies.
        /// </summary>
        /// <param name="hierarchy">
        ///     The hierarchy.
        /// </param>
        public void AddHierarchies(IHierarchyMutableObject hierarchy)
        {
            this._hierarchies.Add(hierarchy);
        }
    }
}