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
    ///     CodeRefSuperObject class
    /// </summary>
    public class CodeRefSuperObject : IdentifiableSuperObject, IHierarchicalCodeSuperObject
    {
        /// <summary>
        /// The _code bean
        /// </summary>
        private readonly ICode _codeBean;

        /// <summary>
        /// The _code refs
        /// </summary>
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

        /// <summary>
        /// Gets the built from.
        /// </summary>
        /// <value>
        /// The built from.
        /// </value>
        public IHierarchicalCode BuiltFrom
        {
            get
            {
                return (IHierarchicalCode)base.BuiltFrom;
            }
        }

        /// <summary>
        /// Gets the code.
        /// </summary>
        public ICode Code
        {
            get
            {
                return _codeBean;
            }
        }

        /// <summary>
        /// Gets the code refs.
        /// </summary>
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

        /// <summary>
        /// Gets the composite objects.
        /// </summary>
        /// <value>
        /// The composite objects.
        /// </value>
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

        /// <summary>
        /// Gets the code.
        /// </summary>
        /// <param name="codelist">The codelist.</param>
        /// <param name="codeId">The code identifier.</param>
        /// <returns>The code.</returns>
        /// <exception cref="ArgumentException">Code  + codeId +  Not found in codelist :  + codelist.Urn</exception>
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

        /// <summary>
        /// Gets the codelist reference.
        /// </summary>
        /// <param name="codelistRefs">The codelist refs.</param>
        /// <param name="codelistaliasRef">The codelistalias reference.</param>
        /// <returns>The code list reference</returns>
        /// <exception cref="ArgumentException">Codelist Ref Not found with Alias :  + codelistaliasRef</exception>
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

        /// <summary>
        /// Gets the code object.
        /// </summary>
        /// <param name="hierarchyBean">The hierarchy bean.</param>
        /// <param name="codeRef">The code reference.</param>
        /// <param name="codelists">The codelists.</param>
        /// <returns>The code object</returns>
        /// <exception cref="ArgumentException">Codelist  + sRef.MaintainableUrn +  Not found</exception>
        private ICode GetCodeObject(
            IHierarchy hierarchyBean, 
            IHierarchicalCode codeRef, 
            List<ICodelistObject> codelists)
        {
            IStructureReference sref = null;
            if (codeRef.CodeReference != null)
            {
                sref = codeRef.CodeReference;
            }
            else
            {
                var hcl = hierarchyBean.MaintainableParent;
                var codelistRef = GetCodelistRef(hcl.CodelistRef, codeRef.CodelistAliasRef);
                sref = codelistRef.CodelistReference;
            }

            var codelist = (ICodelistObject)MaintainableUtil<ICodelistObject>.ResolveReference(codelists, sref);
            if (codelist == null)
            {
                throw new ArgumentException("Codelist " + sref.MaintainableUrn + " Not found");
            }

            return GetCode(codelist, sref.ChildReference.Id);
        }
    }
}