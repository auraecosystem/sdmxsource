// -----------------------------------------------------------------------
// <copyright file="HierarchicalCodeCore.cs" company="EUROSTAT">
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
using System.Globalization;
using System.Linq;

using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Reference;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Util;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using Org.Sdmxsource.Util;

using CodeRefType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.CodeRefType;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Codelist
{
    /// <summary>
    ///     ICodeRef represents a Codelist item in a IHierarchicalCodelistObject, named from the 2.0 SDMX Schema (in 2.1 it is
    ///     called a HierarchicalCode).
    ///     It can have child CodeRefObjects.
    /// </summary>
    [Serializable]
    public class HierarchicalCodeCore : IdentifiableCore, IHierarchicalCode
    {
        /// <summary>
        ///     The codelist alias ref.
        /// </summary>
        private readonly string _codelistAliasRef;

        /// <summary>
        ///     The code refs.
        /// </summary>
        private readonly List<IHierarchicalCode> _codeRefs;

        /// <summary>
        ///     The level ref.
        /// </summary>
        private readonly string _levelRef;

        /// <summary>
        ///     The valid from.
        /// </summary>
        private readonly SdmxDateCore _validFrom;

        /// <summary>
        ///     The valid to.
        /// </summary>
        private readonly ISdmxDate _validTo;

        /// <summary>
        ///     The code id.
        /// </summary>
        private string _codeId;

        /// <summary>
        ///     The code reference.
        /// </summary>
        private ICrossReference _codeReference;

        /// <summary>
        ///     The level.
        /// </summary>
        private ILevelObject _level;

        /// <summary>
        ///     Initializes a new instance of the <see cref="HierarchicalCodeCore" /> class.
        /// </summary>
        /// <param name="codeRefMutableObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        /// <exception cref="ArgumentNullException"><paramref name="codeRefMutableObject"/> is <see langword="null" />.</exception>
        public HierarchicalCodeCore(ICodeRefMutableObject codeRefMutableObject, IHierarchy parent)
            : base(GenerateId(codeRefMutableObject, parent), parent)
        {
            if (codeRefMutableObject == null)
            {
                throw new ArgumentNullException("codeRefMutableObject");
            }

            _codeRefs = new List<IHierarchicalCode>();
            try
            {
                if (codeRefMutableObject.CodeReference != null)
                {
                    _codeReference = new CrossReferenceImpl(this, codeRefMutableObject.CodeReference);
                }

                _codelistAliasRef = codeRefMutableObject.CodelistAliasRef;
                _codeId = codeRefMutableObject.CodeId;
                _levelRef = codeRefMutableObject.LevelReference;

                BuildCodeReferences(
                    codeRefMutableObject, 
                    o => o.CodeRefs, 
                    (o, code) => new HierarchicalCodeCore(o, code));
            }
            catch (SdmxException th)
            {
                throw new SdmxSemmanticException("IsError creating structure: " + this, th);
            }

            try
            {
                Validate();
            }
            catch (SdmxSemmanticException ex)
            {
                throw new SdmxSemmanticException(ex, ExceptionCode.ObjectStructureConstructionError, SafeGenerateUrn());
            }
            catch (Exception th)
            {
                throw new SdmxException(th, ExceptionCode.ObjectStructureConstructionError, SafeGenerateUrn());
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="HierarchicalCodeCore" /> class.
        /// </summary>
        /// <param name="codeRef">
        ///     The code ref.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        public HierarchicalCodeCore(HierarchicalCodeType codeRef, IHierarchy parent)
            : base(codeRef, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.HierarchicalCode), parent)
        {
            _codeRefs = new List<IHierarchicalCode>();

            // Either a Code ref is local or not
            if (codeRef.CodeID != null)
            {
                var refBaseType = codeRef.CodeID.GetTypedRef<LocalCodeRefType>();
                if (refBaseType != null && codeRef.CodelistAliasRef != null)
                {
                    // Local - has CodelistAliasRef and CodeID
                    _codeId = refBaseType.id;
                    _codelistAliasRef = codeRef.CodelistAliasRef;
                }
            }

            if (codeRef.Level != null)
            {
                _levelRef = RefUtil.CreateLocalIdReference(codeRef.Level);
            }

            if (codeRef.Code != null)
            {
                _codeReference = RefUtil.CreateReference(this, codeRef.Code);
            }

            if (codeRef.validFrom != null)
            {
                _validFrom = new SdmxDateCore(codeRef.validFrom.Value, TimeFormatEnumType.DateTime);
            }

            if (codeRef.validTo != null)
            {
                _validTo = new SdmxDateCore(codeRef.validTo.Value, TimeFormatEnumType.DateTime);
            }

            // Children
            if (codeRef.HierarchicalCode != null)
            {
                BuildCodeReferences(
                    codeRef, 
                    type => type.HierarchicalCode, 
                    (type, code) => new HierarchicalCodeCore(type, code));
            }

            try
            {
                Validate();
            }
            catch (SdmxSemmanticException ex)
            {
                throw new SdmxSemmanticException(ex, ExceptionCode.ObjectStructureConstructionError, SafeGenerateUrn());
            }
            catch (Exception th)
            {
                throw new SdmxException(th, ExceptionCode.ObjectStructureConstructionError, SafeGenerateUrn());
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="HierarchicalCodeCore" /> class.
        /// </summary>
        /// <param name="codeRef">
        ///     The code ref.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        /// <exception cref="ArgumentNullException"><paramref name="codeRef"/> is <see langword="null" />.</exception>
        public HierarchicalCodeCore(CodeRefType codeRef, IHierarchy parent)
            : base(
                GenerateId(codeRef, parent), 
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.HierarchicalCode), 
                parent)
        {
            if (codeRef == null)
            {
                throw new ArgumentNullException("codeRef");
            }

            _codeRefs = new List<IHierarchicalCode>();
            if (codeRef.URN != null)
            {
                _codeReference = new CrossReferenceImpl(this, codeRef.URN);
            }

            _codeId = codeRef.CodeID;
            _codelistAliasRef = codeRef.CodelistAliasRef;

            BuildCodeReferences(
                codeRef, 
                type => type.CodeRef, 
                (type, code) => new HierarchicalCodeCore(type, code));

            if (codeRef.ValidFrom != null)
            {
                _validFrom = new SdmxDateCore(codeRef.ValidFrom);
            }

            if (codeRef.ValidTo != null)
            {
                _validTo = new SdmxDateCore(codeRef.ValidTo);
            }

            if (codeRef.LevelRef != null)
            {
                _levelRef = string.Join(".", BuildLevelRef(codeRef));
            }

            try
            {
                Validate();
            }
            catch (SdmxSemmanticException ex)
            {
                throw new SdmxSemmanticException(ex, ExceptionCode.ObjectStructureConstructionError, SafeGenerateUrn());
            }
            catch (Exception th)
            {
                throw new SdmxException(th, ExceptionCode.ObjectStructureConstructionError, SafeGenerateUrn());
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="HierarchicalCodeCore" /> class.
        /// </summary>
        /// <param name="codeRefMutableObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        private HierarchicalCodeCore(ICodeRefMutableObject codeRefMutableObject, ISdmxStructure parent)
            : base(GenerateId(codeRefMutableObject, parent), parent)
        {
            _codeRefs = new List<IHierarchicalCode>();
            try
            {
                if (codeRefMutableObject.CodeReference != null)
                {
                    _codeReference = new CrossReferenceImpl(this, codeRefMutableObject.CodeReference);
                }

                _codelistAliasRef = codeRefMutableObject.CodelistAliasRef;
                _codeId = codeRefMutableObject.CodeId;
                _levelRef = codeRefMutableObject.LevelReference;
            }
            catch (Exception th)
            {
                throw new SdmxSemmanticException("IsError creating structure: " + this, th);
            }

            try
            {
                Validate();
            }
            catch (SdmxSemmanticException ex)
            {
                throw new SdmxSemmanticException(ex, ExceptionCode.ObjectStructureConstructionError, SafeGenerateUrn());
            }
            catch (Exception th)
            {
                throw new SdmxException(th, ExceptionCode.ObjectStructureConstructionError, SafeGenerateUrn());
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="HierarchicalCodeCore" /> class.
        /// </summary>
        /// <param name="codeRef">
        ///     The code ref.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        private HierarchicalCodeCore(HierarchicalCodeType codeRef, ISdmxStructure parent)
            : base(codeRef, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.HierarchicalCode), parent)
        {
            _codeRefs = new List<IHierarchicalCode>();

            // Either a Code ref is local or not
            if (codeRef.CodeID != null)
            {
                var refBaseType = codeRef.CodeID.GetTypedRef<LocalCodeRefType>();
                if (refBaseType != null && codeRef.CodelistAliasRef != null)
                {
                    // Local - has CodelistAliasRef and CodeID
                    _codeId = refBaseType.id;
                    _codelistAliasRef = codeRef.CodelistAliasRef;
                }
            }

            if (codeRef.Level != null)
            {
                _levelRef = RefUtil.CreateLocalIdReference(codeRef.Level);
            }

            if (codeRef.Code != null)
            {
                _codeReference = RefUtil.CreateReference(this, codeRef.Code);
            }

            if (codeRef.validFrom != null)
            {
                _validFrom = new SdmxDateCore(codeRef.validFrom.Value, TimeFormatEnumType.DateTime);
            }

            if (codeRef.validTo != null)
            {
                _validTo = new SdmxDateCore(codeRef.validTo.Value, TimeFormatEnumType.DateTime);
            }

            try
            {
                Validate();
            }
            catch (SdmxSemmanticException ex)
            {
                throw new SdmxSemmanticException(ex, ExceptionCode.ObjectStructureConstructionError, SafeGenerateUrn());
            }
            catch (Exception th)
            {
                throw new SdmxException(th, ExceptionCode.ObjectStructureConstructionError, SafeGenerateUrn());
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="HierarchicalCodeCore" /> class.
        /// </summary>
        /// <param name="codeRef">
        ///     The code ref.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        private HierarchicalCodeCore(CodeRefType codeRef, ISdmxStructure parent)
            : base(
                GenerateId(codeRef, parent), 
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.HierarchicalCode), 
                parent)
        {
            _codeRefs = new List<IHierarchicalCode>();
            if (codeRef.URN != null)
            {
                _codeReference = new CrossReferenceImpl(this, codeRef.URN);
            }

            _codeId = codeRef.CodeID;
            _codelistAliasRef = codeRef.CodelistAliasRef;

            if (codeRef.ValidFrom != null)
            {
                _validFrom = new SdmxDateCore(codeRef.ValidFrom);
            }

            if (codeRef.ValidTo != null)
            {
                _validTo = new SdmxDateCore(codeRef.ValidTo);
            }

            if (codeRef.LevelRef != null)
            {
                _levelRef = string.Join(".", BuildLevelRef(codeRef));
            }

            try
            {
                Validate();
            }
            catch (SdmxSemmanticException ex)
            {
                throw new SdmxSemmanticException(ex, ExceptionCode.ObjectStructureConstructionError, SafeGenerateUrn());
            }
            catch (Exception th)
            {
                throw new SdmxException(th, ExceptionCode.ObjectStructureConstructionError, SafeGenerateUrn());
            }
        }

        /// <summary>
        ///     Gets the code id.
        /// </summary>
        public string CodeId
        {
            get
            {
                return _codeId;
            }
        }

        /// <summary>
        ///     Gets the codelist alias ref.
        /// </summary>
        public string CodelistAliasRef
        {
            get
            {
                return _codelistAliasRef;
            }
        }

        /// <summary>
        ///     Gets the code reference.
        /// </summary>
        public ICrossReference CodeReference
        {
            get
            {
                return _codeReference ?? (_codeReference = GenerateCodelistReference());
            }
        }

        /// <summary>
        ///     Gets the code refs.
        /// </summary>
        public IList<IHierarchicalCode> CodeRefs
        {
            get
            {
                return new List<IHierarchicalCode>(_codeRefs);
            }
        }

        /// <summary>
        ///     Gets the level in hierarchy.
        /// </summary>
        public int LevelInHierarchy
        {
            get
            {
                return GetFullIdPath(false).Split('.').Length;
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

        /// <summary>
        ///     Gets the valid from.
        /// </summary>
        public ISdmxDate ValidFrom
        {
            get
            {
                return _validFrom;
            }
        }

        /// <summary>
        ///     Gets the valid to.
        /// </summary>
        public ISdmxDate ValidTo
        {
            get
            {
                return _validTo;
            }
        }

        /// <summary>
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="includeFinalProperties"> Set to true to compare also final properties.</param>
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
                var that = (IHierarchicalCode)sdmxObject;
                if (!Equivalent(_codeRefs, that.CodeRefs, includeFinalProperties))
                {
                    return false;
                }

                if (!Equivalent(_codeReference, that.CodeReference))
                {
                    return false;
                }

                if (!ObjectUtil.Equivalent(_codeId, that.CodeId))
                {
                    return false;
                }

                if (!ObjectUtil.Equivalent(_validFrom, that.ValidFrom))
                {
                    return false;
                }

                if (!ObjectUtil.Equivalent(_validTo, that.ValidTo))
                {
                    return false;
                }

                var levelObject = GetLevel(true);

                var thatLevelObject = that.GetLevel(true);
                if (!ObjectUtil.Equivalent(levelObject, thatLevelObject))
                {
                    return false;
                }

                if (LevelInHierarchy != that.LevelInHierarchy)
                {
                    return false;
                }

                return DeepEqualsIdentifiable(that, includeFinalProperties);
            }

            return false;
        }

        /// <summary>
        ///     The get level.
        /// </summary>
        /// <param name="acceptDefault">
        ///     The accept default.
        /// </param>
        /// <returns>
        ///     The <see cref="ILevelObject" /> .
        /// </returns>
        public ILevelObject GetLevel(bool acceptDefault)
        {
            if (string.IsNullOrWhiteSpace(_levelRef))
            {
                if (!acceptDefault)
                {
                    return null;
                }

                if (_level == null)
                {
                    var hb = GetParent<IHierarchy>(false);
                    _level = hb.GetLevelAtPosition(LevelInHierarchy);
                }
            }

            return _level;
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
            return composites;
        }

        /// <summary>
        ///     Generate a code id, this is either the code alias (2.0 attribute not in 2.1) if this is not present then will use
        ///     the
        ///     code id of the referenced code - if this id is the same as another id in the hierarchical level, then will postfix
        ///     with an underscore
        ///     followed by an integer, starting at 2 (working it's way up until a unique id is found).
        /// </summary>
        /// <param name="codeRef">
        ///     Coderef object
        /// </param>
        /// <param name="parent">
        ///     Sdmx object
        /// </param>
        /// <returns>
        ///     The <see cref="string" /> .
        /// </returns>
        private static string GenerateId(CodeRefType codeRef, ISdmxObject parent)
        {
            if (!string.IsNullOrWhiteSpace(codeRef.NodeAliasID))
            {
                return codeRef.NodeAliasID;
            }

            IList<IHierarchicalCode> currentChildren = null;
            if (parent.StructureType == SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Hierarchy))
            {
                currentChildren = ((IHierarchy)parent).HierarchicalCodeObjects;
            }

            string codeId0;
            if (!string.IsNullOrWhiteSpace(codeRef.CodeID))
            {
                codeId0 = codeRef.CodeID;
            }
            else
            {
                StructureReferenceImpl localXsRef;
                if (codeRef.URN != null)
                {
                    localXsRef = new StructureReferenceImpl(codeRef.URN);
                }
                else
                {
                    throw new SdmxSemmanticException(
                        "Could not generate Hierarchical Code Id - no NodeAlias Id, Code ID, or Code URN found");
                }

                if (localXsRef.TargetReference.EnumType != SdmxStructureEnumType.Code)
                {
                    throw new SdmxSemmanticException(
                        ExceptionCode.ReferenceErrorUnexpectedStructure, 
                        SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Code).StructureType, 
                        localXsRef.TargetReference.GetType());
                }

                codeId0 = localXsRef.ChildReference.Id;
            }

            // Check CodeId is unique 
            string inputId = codeId0;
            int i = 2;
            while (!IsCodeIdUnique(currentChildren, codeId0))
            {
                codeId0 = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", inputId, string.Empty, i);
                i++;
            }

            return codeId0;
        }

        /// <summary>
        ///     Generate a code id, this is either the code alias (2.0 attribute not in 2.1) if this is not present then will use
        ///     the
        ///     code id of the referenced code - if this id is the same as another id in the hierarchical level, then will postfix
        ///     with an underscore
        ///     followed by an integer, starting at 2 (working it's way up until a unique id is found).
        /// </summary>
        /// <param name="codeRef">
        ///     Coderef object
        /// </param>
        /// <param name="parent">
        ///     Sdmx object
        /// </param>
        /// <returns>
        ///     The <see cref="string" /> .
        /// </returns>
        private static ICodeRefMutableObject GenerateId(ICodeRefMutableObject codeRef, ISdmxObject parent)
        {
            if (codeRef == null)
            {
                throw new ArgumentNullException("codeRef");
            }

            if (!string.IsNullOrWhiteSpace(codeRef.Id))
            {
                return codeRef;
            }

            IList<IHierarchicalCode> currentChildren = null;
            if (parent.StructureType == SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Hierarchy))
            {
                currentChildren = ((IHierarchy)parent).HierarchicalCodeObjects;
            }

            string codeId0;
            if (!string.IsNullOrWhiteSpace(codeRef.CodeId))
            {
                codeId0 = codeRef.CodeId;
            }
            else
            {
                StructureReferenceImpl localXsRef;
                if (codeRef.Urn != null)
                {
                    localXsRef = new StructureReferenceImpl(codeRef.Urn);
                }
                else
                {
                    throw new SdmxSemmanticException(
                        "Could not generate Hierarchical Code Id - no NodeAlias Id, Code ID, or Code URN found");
                }

                if (localXsRef.TargetReference.EnumType != SdmxStructureEnumType.Code)
                {
                    throw new SdmxSemmanticException(
                        ExceptionCode.ReferenceErrorUnexpectedStructure, 
                        SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Code).StructureType, 
                        localXsRef.TargetReference.GetType());
                }

                codeId0 = localXsRef.ChildReference.Id;
            }

            // Check CodeId is unique 
            string inputId = codeId0;
            int i = 2;
            while (!IsCodeIdUnique(currentChildren, codeId0))
            {
                codeId0 = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", inputId, string.Empty, i);
                i++;
            }

            codeRef.Id = codeId0;

            return codeRef;
        }

        /// <summary>
        ///     The is code id unique.
        /// </summary>
        /// <param name="currentChildren">
        ///     The current children.
        /// </param>
        /// <param name="codeId0">
        ///     The code id 0.
        /// </param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        private static bool IsCodeIdUnique(IEnumerable<IHierarchicalCode> currentChildren, string codeId0)
        {
            if (currentChildren != null)
            {
                foreach (IHierarchicalCode currentChild in currentChildren)
                {
                    if (currentChild.Id.Equals(codeId0))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        ///     Build code references
        /// </summary>
        /// <param name="codeRef">
        ///     The code reference.
        /// </param>
        /// <param name="childRefs">The method to get child references</param>
        /// <param name="ctor">The method to create new <see cref="HierarchicalCodeCore" /></param>
        /// <typeparam name="T">The type of input code reference.</typeparam>
        private void BuildCodeReferences<T>(
            T codeRef, 
            Func<T, IEnumerable<T>> childRefs, 
            Func<T, HierarchicalCodeCore, HierarchicalCodeCore> ctor)
        {
            var stack =
                new Queue<KeyValuePair<T, HierarchicalCodeCore>>(
                    childRefs(codeRef).Select(type => new KeyValuePair<T, HierarchicalCodeCore>(type, this)));
            while (stack.Count > 0)
            {
                var current = stack.Dequeue();
                var newCode = ctor(current.Key, current.Value);
                current.Value._codeRefs.Add(newCode);
                foreach (var hierarchicalCode in childRefs(current.Key))
                {
                    stack.Enqueue(new KeyValuePair<T, HierarchicalCodeCore>(hierarchicalCode, newCode));
                }
            }
        }

        /// <summary>
        ///     Build level ref.
        /// </summary>
        /// <param name="codeRef">
        ///     The code ref.
        /// </param>
        /// <returns>
        ///     The <see cref="IEnumerable{String}" />.
        /// </returns>
        private IEnumerable<string> BuildLevelRef(CodeRefType codeRef)
        {
            var hierarchy = GetParent<IHierarchy>(false);
            ILevelObject level = hierarchy.Level;
            while (!level.Id.Equals(codeRef.LevelRef))
            {
                yield return level.Id;
                level = level.ChildLevel;
            }

            yield return level.Id;
        }

        /// <summary>
        ///     The generate codelist reference.
        /// </summary>
        /// <returns> The <see cref="CrossReferenceImpl" /> . </returns>
        private CrossReferenceImpl GenerateCodelistReference()
        {
            var hcl = (IHierarchicalCodelistObject)MaintainableParent;
            if (hcl.CodelistRef != null)
            {
                foreach (ICodelistRef currentCodelistRef in hcl.CodelistRef)
                {
                    if (currentCodelistRef.Alias.Equals(CodelistAliasRef))
                    {
                        IMaintainableRefObject codelistRef = currentCodelistRef.CodelistReference.MaintainableReference;
                        return new CrossReferenceImpl(
                            this, 
                            codelistRef.AgencyId, 
                            codelistRef.MaintainableId, 
                            codelistRef.Version, 
                            SdmxStructureEnumType.Code, 
                            _codeId);
                    }
                }
            }

            return null;
        }

        /// <summary>
        ///     The validate.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        private void Validate()
        {
            // Each hierarchy's coderef must have an AliasRef with CodeId, OR a URN alone.
            if (!string.IsNullOrWhiteSpace(_codelistAliasRef))
            {
                if (string.IsNullOrWhiteSpace(_codeId))
                {
                    throw new SdmxSemmanticException(ExceptionCode.CodeRefMissingCodeId, ToString());
                }

                if (_codeReference != null)
                {
                    CrossReferenceImpl generatedReference = GenerateCodelistReference();
                    if (!generatedReference.TargetUrn.Equals(_codeReference.TargetUrn))
                    {
                        throw new SdmxSemmanticException(
                            "Code reference was supplied both by a codelist alias ('" + _codelistAliasRef
                            + "') and code Id ('" + _codeId + "'), and by a code URN ('"
                            + _codeReference.TargetUrn + "') - " + "the two references contradict each other");
                    }
                }
                else
                {
                    _codeReference = CodeReference;
                    if (_codeReference == null)
                    {
                        throw new SdmxSemmanticException(
                            "Could not resolve reference to codelist with alias : " + _codelistAliasRef);
                    }
                }
            }
            else if (_codeReference != null)
            {
                if (!string.IsNullOrWhiteSpace(_codeId))
                {
                    if (!_codeReference.ChildReference.Id.Equals(_codeId))
                    {
                        throw new SdmxSemmanticException(
                            "Code id was supplied both by a code Id ('" + _codeId + "'), and by a code URN ('"
                            + _codeReference.TargetUrn + "') - " + "the two references contradict each other");
                    }
                }

                if (_codeReference.TargetReference.EnumType != SdmxStructureEnumType.Code)
                {
                    throw new SdmxSemmanticException(
                        ExceptionCode.ReferenceErrorUnexpectedStructure, 
                        SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Code).StructureType, 
                        _codeReference.TargetReference.GetType());
                }

                _codeId = _codeReference.ChildReference.Id;
            }
            else
            {
                throw new SdmxSemmanticException(ExceptionCode.CodeRefMissingCodeReference, ToString());
            }

            if (_validFrom != null && _validTo != null)
            {
                if (_validFrom.IsLater(_validTo))
                {
                    throw new SdmxSemmanticException("Hierarchical Code IsError - Valid from can not be after valid to");
                }
            }

            if (!string.IsNullOrWhiteSpace(_levelRef))
            {
                var hierarchy = GetParent<IHierarchy>(false);

                ////we need the part after the codelist identifier(i.e. after ').' in the value 'urn:sdmx:org.sdmx.infomodel.codelist.Level=EXAMPLE:HCL_AGE(1.0.0-draft).LEV1')
                //string[] split = _levelRef.Split(new[] { ")." }, 2, StringSplitOptions.None);

                //string[] levelSplit = split.Length == 2
                //? split[1].Split(new[] { '.' }, StringSplitOptions.RemoveEmptyEntries)
                //: Array.Empty<string>();


                string[] levelSplit = _levelRef.Split(['.'],StringSplitOptions.RemoveEmptyEntries);

                _level = hierarchy.GetLevelById(_levelRef);

                if (_level == null && levelSplit.Length > 1)
                {
                    _level = hierarchy.GetLevelAtPosition(levelSplit.Length);
                }

                if (_level == null)
                {
                    throw new SdmxSemmanticException(
                        "Hierarchical Code IsError - Could not find level with id '" + _levelRef
                        + "', ensure the Level Reference is dot '.' seperated e.g. L1.L2.L3 (where L1 is the Id of the first level, L2 is the Id of the second level and L3 is the id of the third level) ");
                }

                string levelFullId = _level.GetFullIdPath(false);
            }
            else
            {
                var heirarchy0 = GetParent<IHierarchy>(false);
                if (heirarchy0.HasFormalLevels())
                {
                    int depthOfHierarchy = LevelInHierarchy;
                    _level = heirarchy0.GetLevelAtPosition(depthOfHierarchy);
                    if (_level == null)
                    {
                        throw new SdmxSemmanticException(
                            "Hierarchical Code IsError - Hierarchy states that there are formal levels, but there is no level defined for a hierarchy of depth '"
                            + depthOfHierarchy + 1 + "'");
                    }
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM MUTABLE OBJECT                 //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////    
    }
}