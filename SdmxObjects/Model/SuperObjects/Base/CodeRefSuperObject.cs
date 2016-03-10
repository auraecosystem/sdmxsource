// -----------------------------------------------------------------------
// <copyright file="CodeRefSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
    using Org.Sdmxsource.Sdmx.Util.Objects;
    using Org.Sdmxsource.Util.Extensions;

    /// <summary>
    ///     CodeRefSuperObject
    /// </summary>
    public class CodeRefSuperObject : IdentifiableSuperObject, IHierarchicalCodeSuperObject
    {
        private readonly ICode _codeBean;

        private readonly List<IHierarchicalCodeSuperObject> _codeRefs;

        /// <summary>
        ///     Initializes a new instance of the <see cref="CodeRefSuperObject" /> class.
        /// </summary>
        /// <param name="hierarchyBean">The hierarchy bean.</param>
        /// <param name="codeRef">The code reference.</param>
        /// <param name="codelists">The codelists.</param>
        public CodeRefSuperObject(IHierarchy hierarchyBean, IHierarchicalCode codeRef, List<ICodelistObject> codelists)
            : base(codeRef)
        {
            _codeBean = GetCodeObject(hierarchyBean, codeRef, codelists);
            if (codeRef.CodeRefs != null)
            {
                _codeRefs = new List<IHierarchicalCodeSuperObject>();
                foreach (var hierarchicalCode in codeRef.CodeRefs)
                {
                    _codeRefs.Add(new CodeRefSuperObject(hierarchyBean, hierarchicalCode, codelists));
                }
            }
        }

        public IHierarchicalCode BuiltFrom
        {
            get
            {
                return (IHierarchicalCode)base.BuiltFrom;
            }
        }

        public ICode Code
        {
            get
            {
                return _codeBean;
            }
        }

        public IList<IHierarchicalCodeSuperObject> CodeRefs
        {
            get
            {
                if (_codeRefs == null)
                {
                    return null;
                }

                return new List<IHierarchicalCodeSuperObject>(_codeRefs);
            }
        }

        public ISet<IMaintainableObject> CompositeObjects
        {
            get
            {
                var returnSet = ((SuperObject)this).CompositeObjects;
                returnSet.Add(_codeBean.MaintainableParent);
                if (_codeRefs != null)
                {
                    foreach (var hierarchicalCodeSuperObject in _codeRefs)
                    {
                        returnSet.AddAll(hierarchicalCodeSuperObject.CompositeObjects);
                    }
                }

                return returnSet;
            }
        }

        private ICode GetCode(ICodelistObject codelist, string codeId)
        {
            foreach (var item in codelist.Items)
            {
                if (item.Id.Equals(codeId))
                {
                    return item;
                }
            }

            throw new ArgumentException("Code " + codeId + " Not found in codelist : " + codelist.Urn);
        }

        private ICodelistRef GetCodelistRef(IList<ICodelistRef> codelistRefs, string codelistaliasRef)
        {
            foreach (var codelistRef in codelistRefs)
            {
                if (codelistRef.Alias.Equals(codelistaliasRef))
                {
                    return codelistRef;
                }
            }

            throw new ArgumentException("Codelist Ref Not found with Alias : " + codelistaliasRef);
        }

        private ICode GetCodeObject(
            IHierarchy hierarchyBean, 
            IHierarchicalCode codeRef, 
            List<ICodelistObject> codelists)
        {
            IStructureReference sRef = null;
            if (codeRef.CodeReference != null)
            {
                sRef = codeRef.CodeReference;
            }
            else
            {
                var hcl = hierarchyBean.MaintainableParent;
                var codelistRef = GetCodelistRef(hcl.CodelistRef, codeRef.CodelistAliasRef);
                sRef = codelistRef.CodelistReference;
            }

            var codelist = (ICodelistObject)MaintainableUtil<ICodelistObject>.ResolveReference(codelists, sRef);
            if (codelist == null)
            {
                throw new ArgumentException("Codelist " + sRef.MaintainableUrn + " Not found");
            }

            return GetCode(codelist, sRef.ChildReference.Id);
        }
    }
}