// -----------------------------------------------------------------------
// <copyright file="CodelistInheritanceRuleMutableCore.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Codelist;
    using Xml.Schema.Linq;

    /// <summary>
    /// The base implementation of the <see cref="ICodelistInheritanceRuleMutableObject"/> interface
    /// </summary>
    public class CodelistInheritanceRuleMutableCore : MutableCore, ICodelistInheritanceRuleMutableObject
    {
        private IStructureReference _codelist;
        private ICodeSelectionMutableObject _codeSelection;
        private string _prefix;
        private List<string> _inclusiveInheritenceIds;
        private Set<string> _inclusiveInheritenceCascades;
        private List<string> _exclusiveInheritenceIds;
        private Set<string> _exclusiveInheritenceCascades;

        /// <summary>
        /// Initializes a new instance of the <see cref="CodelistInheritanceRuleMutableCore"/> class,
        /// from the corresponding structure type.
        /// </summary>
        public CodelistInheritanceRuleMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CodelistExtension))
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CodelistInheritanceRuleMutableCore"/> class,
        /// from an immutable object.
        /// </summary>
        /// <param name="immutableObject">The immutable object to initialize from.</param>
        public CodelistInheritanceRuleMutableCore(ICodelistInheritanceRule immutableObject) 
            : base(immutableObject)
        {
            if (immutableObject == null)
            {
                throw new ArgumentNullException(nameof(immutableObject));
            }

            // following existing pattern but maybe it would be better to make
            // those checks with Objects?
            if (immutableObject.CodelistRef != null)
            {
                this._codelist = immutableObject.CodelistRef.CreateMutableInstance();
            }
            else
            {
                // TODO ExceptionCode
                throw new SdmxSemmanticException("Reference to extended codelist is missing");
            }
            if (immutableObject.CodeSelection != null)
            {
                this._codeSelection = new CodeSelectionMutableCore(immutableObject.CodeSelection);
            }
            else
            {
                this._codeSelection = null;
            }
            this._prefix = immutableObject.Prefix;
        }

        /// <inheritdoc/>
        public IStructureReference CodelistRef
        {
            get => this._codelist;
            set => this._codelist = value;
        }

        /// <inheritdoc/>
        public string Prefix
        {
            get => this._prefix;
            set => this._prefix = value;
        }

        /// <inheritdoc/>
        public ICodeSelectionMutableObject CodeSelection
        {
            get => this._codeSelection;
            set => this._codeSelection = value;
        }

        public ICodelistInheritanceRuleMutableObject AddExclusiveInheritenceCascades(string codeId)
        {
            if (_exclusiveInheritenceCascades == null)
                _exclusiveInheritenceCascades = new Set<string>();
            _exclusiveInheritenceCascades.Add(codeId);
            return this;
        }

        public ICodelistInheritanceRuleMutableObject AddExclusiveInheritenceId(string id)
        {
            if (_exclusiveInheritenceIds == null)
                _exclusiveInheritenceIds = new List<string>();
            _exclusiveInheritenceIds.Add(id);
            return this;
        }

        public ICodelistInheritanceRuleMutableObject AddInclusiveInheritenceCascades(string codeId)
        {
            if (_inclusiveInheritenceCascades == null)
                _inclusiveInheritenceCascades = new Set<string>();
            _inclusiveInheritenceCascades.Add(codeId);
            return this;
        }

        public ICodelistInheritanceRuleMutableObject AddInclusiveInheritenceId(string id)
        {
            if (_inclusiveInheritenceIds == null)
                _inclusiveInheritenceIds = new List<string>();
            _inclusiveInheritenceIds.Add(id);
            return this;
        }

        public Set<string> GetExclusiveInheritenceCascades()
        {
            return _exclusiveInheritenceCascades;
        }

        public List<string> GetExclusiveInheritenceIds()
        {
            return _exclusiveInheritenceIds;
        }

        public Set<string> GetInclusiveInheritenceCascades()
        {
            return this._inclusiveInheritenceCascades;
        }

        public List<string> GetInclusiveInheritenceIds()
        {
            return _inclusiveInheritenceIds;
        }

        public ICodelistInheritanceRuleMutableObject SetExclusiveInheritenceCascades(Set<string> codes)
        {
            _exclusiveInheritenceCascades = codes;
            return this;
        }

        public ICodelistInheritanceRuleMutableObject SetExclusiveInheritenceIds(List<string> ids)
        {
            _exclusiveInheritenceIds = ids;
            return this;
        }

        public ICodelistInheritanceRuleMutableObject SetInclusiveInheritenceCascades(Set<string> codes)
        {
            this._inclusiveInheritenceCascades = codes;
            return this;
        }

        public ICodelistInheritanceRuleMutableObject SetInclusiveInheritenceIds(List<string> ids)
        {
            this._inclusiveInheritenceIds = ids;
            return this;
        }


    }
}
