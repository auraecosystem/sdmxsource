// -----------------------------------------------------------------------
// <copyright file="CodelistObjectCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Codelist
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Linq;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V10.Structure;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Diff;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Util;

    using Org.Sdmxsource.Util.Extensions;

    using CodeType = Org.Sdmx.Resources.SdmxMl.Schemas.V10.Structure.CodeType;

    /// <summary>
    ///     The codelist object core.
    /// </summary>
    [Serializable]
    public class CodelistObjectCore :
        ItemSchemeObjectCore<ICode, ICodelistObject, ICodelistMutableObject, ICodeMutableObject>, 
        ICodelistObject
    {
        /// <summary>
        /// The _code set. Note this does not exist in Java but included in .NET for performance reasons.
        /// </summary>
        private IDictionary<string, ICode> _codeSet;

        /// <summary>
        /// The codelist extensions field.
        /// Introduced in SDMX 3.0.0 schema
        /// </summary>
        private readonly List<ICodelistInheritanceRule> _codelistExtensions = new List<ICodelistInheritanceRule>();

        /// <summary>
        ///     Initializes a new instance of the <see cref="CodelistObjectCore" /> class.
        /// </summary>
        /// <param name="codelist">
        ///     The codelist.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws SdmxSemmanticException.
        /// </exception>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        public CodelistObjectCore(ICodelistMutableObject codelist)
            : base(codelist)
        {
            try
            {
                if (codelist.Items != null)
                {
                    foreach (ICodeMutableObject code in codelist.Items)
                    {
                        this.AddInternalItem(new CodeCore(this, code));
                    }
                }
                if (codelist.CodelistExtensions != null)
                {
                    this._codelistExtensions.AddRange(codelist.CodelistExtensions
                        .Select(e => new CodelistInheritanceRuleCore(e, this)));
                }
            }
            catch (SdmxSemmanticException ex)
            {
                throw new SdmxSemmanticException(ex, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
            catch (Exception th)
            {
                throw new SdmxException(th, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }

            try
            {
                this.Validate();
            }
            catch (SdmxSemmanticException ex1)
            {
                throw new SdmxSemmanticException(ex1, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
            catch (Exception th1)
            {
                throw new SdmxException(th1, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM READER                    //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////    
        // public CodelistObjectCore(SdmxReader reader) {
        // super(validateRootElement(reader), reader);
        // if(reader.moveToElement("Code", "Codelist")) {
        // items.add(new CodeCore(this, reader));
        // if(reader.peek().equals("Code")) {
        // reader.moveNextElement();
        // while(reader.getCurrentElement().equals("Code")) {
        // items.add(new CodeCore(this, reader));
        // }
        // }
        // }
        // }

        // private static SdmxStructureType validateRootElement(SdmxReader reader) {
        // if(!reader.getCurrentElement().equals("Codelist")) {
        // throw new SdmxSemmanticException("Can not construct codelist - expecting 'Codelist' Element in SDMX, actual element:" + reader.getCurrentElementValue());
        // }
        // return SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CodeList);
        // }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="CodelistObjectCore" /> class.
        /// </summary>
        /// <param name="codeList">
        ///     The agencyScheme.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws SdmxSemmanticException.
        /// </exception>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        public CodelistObjectCore(CodeListType codeList)
            : base(
                codeList, 
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CodeList), 
                codeList.PassNoNull("codeList").version, 
                codeList.PassNoNull("codeList").agency, 
                codeList.PassNoNull("codeList").id, 
                codeList.PassNoNull("codeList").uri, 
                codeList.PassNoNull("codeList").Name, 
                CreateTertiary(codeList.PassNoNull("codeList").isExternalReference), 
                codeList.PassNoNull("codeList").Annotations)
        {
            try
            {
                foreach (CodeType currentCode in codeList.Code)
                {
                    this.AddInternalItem(new CodeCore(this, currentCode));
                }
            }
            catch (SdmxSemmanticException ex)
            {
                throw new SdmxSemmanticException(ex, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
            catch (Exception th)
            {
                throw new SdmxException(th, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }

            try
            {
                this.Validate();
            }
            catch (SdmxSemmanticException ex1)
            {
                throw new SdmxSemmanticException(ex1, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
            catch (Exception th1)
            {
                throw new SdmxException(th1, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="CodelistObjectCore" /> class.
        /// </summary>
        /// <param name="codeList">
        ///     The agencyScheme.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws SdmxSemmanticException.
        /// </exception>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        public CodelistObjectCore(Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.CodeListType codeList)
            : base(
                codeList, 
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CodeList), 
                codeList.PassNoNull("codeList").validTo, 
                codeList.PassNoNull("codeList").validFrom, 
                codeList.PassNoNull("codeList").version, 
                CreateTertiary(codeList.PassNoNull("codeList").isFinal), 
                codeList.PassNoNull("codeList").agencyID, 
                codeList.PassNoNull("codeList").id, 
                codeList.PassNoNull("codeList").uri, 
                codeList.PassNoNull("codeList").Name, 
                codeList.PassNoNull("codeList").Description, 
                CreateTertiary(codeList.PassNoNull("codeList").isExternalReference), 
                codeList.PassNoNull("codeList").Annotations)
        {
            try
            {
                foreach (Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.CodeType currentCode in codeList.Code)
                {
                    this.AddInternalItem(new CodeCore(this, currentCode));
                }
            }
            catch (SdmxSemmanticException ex)
            {
                throw new SdmxSemmanticException(ex, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
            catch (Exception th)
            {
                throw new SdmxException(th, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }

            try
            {
                this.Validate();
            }
            catch (SdmxSemmanticException ex1)
            {
                throw new SdmxSemmanticException(ex1, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
            catch (Exception th1)
            {
                throw new SdmxException(th1, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="CodelistObjectCore" /> class.
        /// </summary>
        /// <param name="codelist">
        ///     The agencyScheme.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws SdmxSemmanticException.
        /// </exception>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        public CodelistObjectCore(CodelistType codelist)
            : base(codelist, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CodeList))
        {
            try
            {
                foreach (Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure.Code currentCode in codelist.Item)
                {
                    this.AddInternalItem(new CodeCore(this, currentCode.Content));
                }
            }
            catch (SdmxSemmanticException ex)
            {
                throw new SdmxSemmanticException(ex, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
            catch (Exception th)
            {
                throw new SdmxException(th, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }

            try
            {
                this.Validate();
            }
            catch (SdmxSemmanticException ex1)
            {
                throw new SdmxSemmanticException(ex1, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
            catch (Exception th1)
            {
                throw new SdmxException(th1, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CodelistObjectCore" /> class.
        /// </summary>
        /// <param name="agencyScheme">
        ///     The agencyScheme.
        /// </param>
        /// <param name="actualLocation">
        ///     The actual location.
        /// </param>
        /// <param name="isServiceUrl">
        ///     The is service url.
        /// </param>
        private CodelistObjectCore(ICodelistObject agencyScheme, Uri actualLocation, bool isServiceUrl)
            : base(agencyScheme, actualLocation, isServiceUrl)
        {
        }

        /// <summary>
        ///     Gets the mutable instance.
        /// </summary>
        public override ICodelistMutableObject MutableInstance
        {
            get
            {
                return new CodelistMutableCore(this);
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
        public bool IsGeoCodelist => false;

        /// <inheritdoc/>
        public IList<ICodelistInheritanceRule> CodelistExtensions => new ReadOnlyCollection<ICodelistInheritanceRule>(this._codelistExtensions);

        /// <summary>
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">
        ///     The agencyScheme.
        /// </param>
        /// <param name="includeFinalProperties">The include final properties flag.</param>
        /// <param name="diff"></param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties, IDiffReport diff)
        {
            if (sdmxObject == null)
            {
                return false;
            }

            bool returnVal = true;
            if (sdmxObject.StructureType == this.StructureType)
            {
                if (!this.Equivalent((sdmxObject as ICodelistObject).CodelistExtensions, this.CodelistExtensions, includeFinalProperties, "CodelistExtension", diff))
                {
                    returnVal = false;
                }

                return this.DeepEqualsInternal((ICodelistObject)sdmxObject, includeFinalProperties,"Code", diff) && returnVal;
            }

            return false;
        }

        /// <summary>
        ///     The get code by id.
        /// </summary>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <returns>
        ///     The <see cref="ICode" /> .
        /// </returns>
        public virtual ICode GetCodeById(string id)
        {
            ICode currentCode;
            if (id != null && this._codeSet.TryGetValue(id, out currentCode))
            {
                return currentCode;
            }

            return null;
        }

        /// <summary>
        ///     The get stub.
        /// </summary>
        /// <param name="actualLocation">
        ///     The actual location.
        /// </param>
        /// <param name="isServiceUrl">
        ///     The is service url.
        /// </param>
        /// <returns>
        ///     The <see cref="ICodelistObject" /> .
        /// </returns>
        public override ICodelistObject GetStub(Uri actualLocation, bool isServiceUrl)
        {
            return new CodelistObjectCore(this, actualLocation, isServiceUrl);
        }

        /// <summary>
        /// Adds the <see cref="CodelistExtensions"/> to the collection of composites.
        /// </summary>
        /// <returns>The entire set of composites.</returns>
        protected override ISet<ISdmxObject> GetCompositesInternal()
        {
            ISet<ISdmxObject> composites = base.GetCompositesInternal();
            base.AddToCompositeSet(this._codelistExtensions, composites);
            return composites;
        }

        /// <summary>
        ///     The validate id.
        /// </summary>
        /// <param name="startWithIntAllowed">
        ///     The start with int allowed.
        /// </param>
        protected internal override void ValidateId(bool startWithIntAllowed)
        {
            // Not allowed to start with an integer
            base.ValidateId(false);
        }

        /// <summary>
        ///     The get code.
        /// </summary>
        /// <param name="codes">
        ///     The codes.
        /// </param>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <returns>
        ///     The <see cref="ICode" /> .
        /// </returns>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        private static ICode GetCode(IDictionary<string, ICode> codes, string id)
        {
            // NOT in Java. Added for performance reasons in .NET do not replace blindly in the next sync
            ICode code;
            if (codes.TryGetValue(id, out code))
            {
                return code;
            }

            throw new SdmxSemmanticException(ExceptionCode.CannotResolveParent, id);
        }

        /// <summary>
        ///     Iterates the map checking the children of each child, if one of the children is the parent code, then an exception
        ///     is thrown
        /// </summary>
        /// <param name="children">
        ///     The children.
        /// </param>
        /// <param name="parentCode">
        ///     The parent Code.
        /// </param>
        /// <param name="parentChildMap">
        ///     The parent Child Map.
        /// </param>
        private static void IterateParentMap(
            ISet<ICode> children, 
            ICode parentCode, 
            IDictionary<ICode, HashSet<ICode>> parentChildMap)
        {
            if (children == null)
            {
                return;
            }

            var stack = new Stack<ISet<ICode>>();
            stack.Push(children);
            while (stack.Count > 0)
            {
                children = stack.Pop();

                // If the child is also a parent
                if (children.Contains(parentCode))
                {
                    throw new SdmxSemmanticException(ExceptionCode.ParentRecursiveLoop, parentCode.Id);
                }

                foreach (ICode currentChild in children)
                {
                    HashSet<ICode> codeChildren;
                    if (parentChildMap.TryGetValue(currentChild, out codeChildren) && codeChildren != null)
                    {
                        stack.Push(codeChildren);
                    }
                }
            }
        }

        /// <summary>
        ///     The validate.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        private void Validate()
        {
            if (!ValidationContext.ShouldValidate())
            {
                // skip expensive validation 
                return;
            }

            if (this.InternalItems != null)
            {

                // CHECK FOR DUPLICATION and build a dictionary
                // NOT in Java. Added for performance reasons in .NET do not replace blindly in the next sync
                CreateIdCodeDict();

                var parentChildMap = new Dictionary<ICode, HashSet<ICode>>();
                // partial codelist might not have parent
                if (this.Partial)
                {
                    return;
                }

                // CHECK FOR DUPLICATION OF URN & ILLEGAL PARENTING
                foreach (ICode code in this.InternalItems)
                {
                    if (!string.IsNullOrWhiteSpace(code.ParentCode))
                    {
                        ICode parentCode = GetCode(this._codeSet, code.ParentCode);
                        HashSet<ICode> children;

                        if (!parentChildMap.TryGetValue(parentCode, out children))
                        {
                            children = new HashSet<ICode>();
                            parentChildMap.Add(parentCode, children);
                        }

                        children.Add(code);

                        // Check that the parent code is not directly or indirectly a child of the code it is parenting
                        HashSet<ICode> codeChildren;
                        if (parentChildMap.TryGetValue(code, out codeChildren))
                        {
                            IterateParentMap(codeChildren, parentCode, parentChildMap);
                        }
                    }
                }
            }
        }

        private void CreateIdCodeDict()
        {
            this._codeSet = new Dictionary<string, ICode>(Items.Count, StringComparer.Ordinal);
            var items = this.InternalItems;
            for (int i = 0; i < items.Count; i++)
            {
                var code = this.InternalItems[i];
                // Check for duplication
                if (_codeSet.ContainsKey(code.Id))
                {
                    throw new SdmxSemmanticException(ExceptionCode.DuplicateUrn, code.Urn);
                }
                _codeSet.Add(code.Id, code);
            }
        }

        ////////////BUILD FROM MUTABLE OBJECTS             //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////    
        ////////////BUILD FROM ITSELF, CREATES STUB OBJECT //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////GETTERS                               //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION                             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP VALIDATION                         //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

    }
}