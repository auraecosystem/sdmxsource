// -----------------------------------------------------------------------
// <copyright file="CodelistInheritanceRuleCore.cs" company="EUROSTAT">
//   Date Created : 2021-10-22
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

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Codelist
{
    using System;
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Diff;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Diff;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Xml.Schema.Linq;

    /// <summary>
    /// The base implementation of the <see cref="ICodelistInheritanceRule"/> interface
    /// </summary>
    public class CodelistInheritanceRuleCore : SdmxObjectCore, ICodelistInheritanceRule
    {
        private readonly ICrossReference _codelist;
        private readonly ICodeSelection _codeSelection;
        private readonly string _prefix;
        private readonly List<string> _inclusiveInheritenceIds;
        private readonly Set<string> _inclusiveInheritenceCascades;
        private readonly List<string> _exclusiveInheritenceIds;
        private readonly Set<string> _exclusiveInheritenceCascades;

        /// <summary>
        /// Initializes a new instance of the <see cref="CodelistInheritanceRuleCore"/> class,
        /// from a mutable object.
        /// </summary>
        /// <param name="mutableObject">The mutable object to initialize from.</param>
        /// <param name="parent">The SDMX object the codelist belongs into.</param>
        public CodelistInheritanceRuleCore(ICodelistInheritanceRuleMutableObject mutableObject, ISdmxObject parent) 
            : base(mutableObject, parent)
        {
            if (mutableObject == null)
            {
                throw new ArgumentNullException(nameof(mutableObject));
            }

            // following existing pattern but maybe it would be better to make
            // those checks with Objects?
            if (mutableObject.CodelistRef != null)
            {
                this._codelist = new CrossReferenceImpl(this, mutableObject.CodelistRef);
            }
            else
            {
                // TODO ExceptionCode
                throw new SdmxSemmanticException("Reference to extended codelist is missing");
            }
            if (mutableObject.CodeSelection != null)
            {
                this._codeSelection = new CodeSelectionCore(mutableObject.CodeSelection);
            }
            else
            {
                this._codeSelection = null;
            }
            this._prefix = mutableObject.Prefix;

            if (mutableObject.GetInclusiveInheritenceIds() != null)
            {
                this._inclusiveInheritenceIds = mutableObject.GetInclusiveInheritenceIds();
            }
            if (mutableObject.GetInclusiveInheritenceCascades() != null)
            {
                this._inclusiveInheritenceCascades = mutableObject.GetInclusiveInheritenceCascades();
            }
            if (mutableObject.GetExclusiveInheritenceIds() != null)
            {
                this._exclusiveInheritenceIds = mutableObject.GetExclusiveInheritenceIds();
            }
            if (mutableObject.GetExclusiveInheritenceCascades() != null)
            {
                this._exclusiveInheritenceCascades = mutableObject.GetExclusiveInheritenceCascades();
            }
        }

        /// <inheritdoc/>
        public ICrossReference CodelistRef => this._codelist;

        /// <inheritdoc/>
        public string Prefix => this._prefix;

        /// <inheritdoc/>
        public ICodeSelection CodeSelection => this._codeSelection;

        public ICollection<string> InclusiveInheritanceIds => _inclusiveInheritenceIds;

        public ICollection<string> InclusiveInheritanceCascades => _inclusiveInheritenceCascades;

        public ICollection<string> ExclusiveInheritanceIds => _exclusiveInheritenceIds;

        public ICollection<string> ExclusiveInheritanceCascades => _exclusiveInheritenceCascades;

        /// <summary>
        /// Returns an empty set.
        /// </summary>
        /// <returns>An empty <see cref="HashSet{T}"/>.</returns>
        protected override ISet<ISdmxObject> GetCompositesInternal()
        {
            return new HashSet<ISdmxObject>();
        }

        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties, IDiffReport diffReport)
        {
            if (sdmxObject == null)
            {
                return false;
            }

            if (sdmxObject.StructureType != this.StructureType)
            {
                return false;
            }

            bool returnVal = true;
            ICodelistInheritanceRule that = sdmxObject as ICodelistInheritanceRule;

            if (!EquivalentCollection(this, _inclusiveInheritenceIds, that.InclusiveInheritanceIds, "Inclusive Inheritance Ids", diffReport))
            {
                returnVal = false;
            }
            if (!EquivalentCollection(this, _inclusiveInheritenceCascades, that.InclusiveInheritanceCascades, "Inclusive Inheritance Cascades", diffReport))
            {
                returnVal = false;
            }
            if (!EquivalentCollection(this, _exclusiveInheritenceIds, that.ExclusiveInheritanceIds, "Exclusive Inheritance Ids", diffReport))
            {
                returnVal = false;
            }
            if (!EquivalentCollection(this, _exclusiveInheritenceCascades, that.ExclusiveInheritanceCascades, "Exclusive Inheritance Cascades", diffReport))
            {
                returnVal = false;
            }
            if (!base.Equivalent(_codelist, that.CodelistRef, diffReport))
            {
                returnVal = false;
            }
            if (!base.Equivalent(this._prefix, that.Prefix, "Codelist Inheritance Prefix", diffReport))
            {
                returnVal = false;
            }

            return returnVal;
        }

    }
}
