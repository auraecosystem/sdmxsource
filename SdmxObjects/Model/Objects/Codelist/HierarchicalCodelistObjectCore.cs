// -----------------------------------------------------------------------
// <copyright file="HierarchicalCodelistObjectCore.cs" company="EUROSTAT">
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
    using System.Linq;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Diff;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Util.Extensions;

    /// <summary>
    ///     The hierarchical codelist object core.
    /// </summary>
    [Serializable]
    public class HierarchicalCodelistObjectCore :
        MaintainableObjectCore<IHierarchicalCodelistObject, IHierarchicalCodelistMutableObject>, 
        IHierarchicalCodelistObject
    {
        /// <summary>
        ///     The codelist ref.
        /// </summary>
        private readonly IList<ICodelistRef> _codelistRef;

        /// <summary>
        ///     The hierarchies.
        /// </summary>
        private readonly IList<IHierarchy> _hierarchies;

        /// <summary>
        ///     Initializes a new instance of the <see cref="HierarchicalCodelistObjectCore" /> class.
        /// </summary>
        /// <param name="itemMutableObject">
        ///     The agencyScheme.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws SdmxSemmanticException.
        /// </exception>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        public HierarchicalCodelistObjectCore(IHierarchicalCodelistMutableObject itemMutableObject)
            : base(itemMutableObject)
        {
            this._hierarchies = new List<IHierarchy>();
            this._codelistRef = new List<ICodelistRef>();
            try
            {
                if (itemMutableObject.CodelistRef != null)
                {
                    foreach (ICodelistRefMutableObject currentRef in itemMutableObject.CodelistRef)
                    {
                        this._codelistRef.Add(new CodelistRefCore(currentRef, this));
                    }
                }

                if (itemMutableObject.Hierarchies != null)
                {
                    foreach (IHierarchyMutableObject currentHierarchy in itemMutableObject.Hierarchies)
                    {
                        this._hierarchies.Add(new HierarchyCore(this, currentHierarchy));
                    }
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
        ///     Initializes a new instance of the <see cref="HierarchicalCodelistObjectCore" /> class.
        /// </summary>
        /// <param name="hierarchicalCodelist">
        ///     The agencyScheme.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws SdmxSemmanticException.
        /// </exception>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        public HierarchicalCodelistObjectCore(HierarchicalCodelistType hierarchicalCodelist)
            : base(hierarchicalCodelist, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.HierarchicalCodelist))
        {
            this._hierarchies = new List<IHierarchy>();
            this._codelistRef = new List<ICodelistRef>();

            try
            {
                if (hierarchicalCodelist.IncludedCodelist != null)
                {
                    foreach (IncludedCodelistReferenceType currentRef in hierarchicalCodelist.IncludedCodelist)
                    {
                        var codelistRefType = currentRef.GetTypedRef<CodelistRefType>();
                        if (codelistRefType == null)
                        {
                            this._codelistRef.Add(
                                new CodelistRefCore(currentRef.URN.FirstOrDefault(), currentRef.alias, this));
                        }
                        else
                        {
                            this._codelistRef.Add(
                                new CodelistRefCore(
                                    codelistRefType.agencyID, 
                                    codelistRefType.id, 
                                    codelistRefType.version, 
                                    currentRef.alias, 
                                    this));
                        }
                    }
                }

                if (hierarchicalCodelist.Hierarchy != null)
                {
                    foreach (HierarchyType currentValueHierarchy in hierarchicalCodelist.Hierarchy)
                    {
                        this._hierarchies.Add(new HierarchyCore(this, currentValueHierarchy));
                    }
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
        ///     Initializes a new instance of the <see cref="HierarchicalCodelistObjectCore" /> class.
        /// </summary>
        /// <param name="hierarchicalCodelist">
        ///     The agencyScheme.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws SdmxSemmanticException.
        /// </exception>
        public HierarchicalCodelistObjectCore(
            Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.HierarchicalCodelistType hierarchicalCodelist)
            : base(
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.HierarchicalCodelist), 
                hierarchicalCodelist.PassNoNull("hierarchicalCodelist").validTo, 
                hierarchicalCodelist.PassNoNull("hierarchicalCodelist").validFrom, 
                hierarchicalCodelist.PassNoNull("hierarchicalCodelist").version, 
                CreateTertiary(hierarchicalCodelist.PassNoNull("hierarchicalCodelist").isFinal), 
                hierarchicalCodelist.PassNoNull("hierarchicalCodelist").agencyID, 
                hierarchicalCodelist.PassNoNull("hierarchicalCodelist").id, 
                hierarchicalCodelist.PassNoNull("hierarchicalCodelist").uri, 
                hierarchicalCodelist.PassNoNull("hierarchicalCodelist").Name, 
                hierarchicalCodelist.PassNoNull("hierarchicalCodelist").Description, 
                CreateTertiary(hierarchicalCodelist.PassNoNull("hierarchicalCodelist").isExternalReference), 
                hierarchicalCodelist.PassNoNull("hierarchicalCodelist").Annotations)
        {
            if (hierarchicalCodelist == null)
            {
                throw new ArgumentNullException("hierarchicalCodelist");
            }

            this._hierarchies = new List<IHierarchy>();
            this._codelistRef = new List<ICodelistRef>();
            try
            {
                if (hierarchicalCodelist.CodelistRef != null)
                {
                    foreach (Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.CodelistRefType currentRef in
                        hierarchicalCodelist.CodelistRef)
                    {
                        if (currentRef.URN != null)
                        {
                            try
                            {
                                this._codelistRef.Add(new CodelistRefCore(currentRef.URN, currentRef.Alias, this));
                            }
                            catch (Exception th)
                            {
                                throw new SdmxSemmanticException(
                                    "IsError while trying to parse CodelistRef for "
                                    + SdmxStructureType.GetFromEnum(SdmxStructureEnumType.HierarchicalCodelist), 
                                    th);
                            }
                        }
                        else
                        {
                            try
                            {
                                this._codelistRef.Add(
                                    new CodelistRefCore(
                                        currentRef.AgencyID, 
                                        currentRef.CodelistID, 
                                        currentRef.Version, 
                                        currentRef.Alias, 
                                        this));
                            }
                            catch (Exception th0)
                            {
                                throw new SdmxSemmanticException(
                                    "IsError while trying to parse CodelistRef for "
                                    + SdmxStructureType.GetFromEnum(SdmxStructureEnumType.HierarchicalCodelist), 
                                    th0);
                            }
                        }
                    }
                }

                if (hierarchicalCodelist.Hierarchy != null)
                {
                    foreach (Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.HierarchyType currentHierarchy in
                        hierarchicalCodelist.Hierarchy)
                    {
                        this._hierarchies.Add(new HierarchyCore(this, currentHierarchy));
                    }
                }
            }
            catch (SdmxSemmanticException e)
            {
                throw new SdmxSemmanticException(e, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
            catch (Exception th1)
            {
                throw new SdmxException(th1, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }

            try
            {
                this.Validate();
            }
            catch (SdmxSemmanticException e2)
            {
                throw new SdmxSemmanticException(e2, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
            catch (Exception th2)
            {
                throw new SdmxException(th2, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="HierarchicalCodelistObjectCore" /> class.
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
        private HierarchicalCodelistObjectCore(
            IHierarchicalCodelistObject agencyScheme, 
            Uri actualLocation, 
            bool isServiceUrl)
            : base(agencyScheme, actualLocation, isServiceUrl)
        {
            this._hierarchies = new List<IHierarchy>();
            this._codelistRef = new List<ICodelistRef>();
        }

        /// <summary>
        ///     Gets the codelist ref.
        /// </summary>
        public virtual IList<ICodelistRef> CodelistRef
        {
            get
            {
                return new List<ICodelistRef>(this._codelistRef);
            }
        }

        /// <summary>
        ///     Gets the hierarchies.
        /// </summary>
        public virtual IList<IHierarchy> Hierarchies
        {
            get
            {
                return new List<IHierarchy>(this._hierarchies);
            }
        }

        /// <summary>
        ///     Gets the mutable instance.
        /// </summary>
        public override IHierarchicalCodelistMutableObject MutableInstance
        {
            get
            {
                return new HierarchicalCodelistMutableCore(this);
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
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">
        ///     The agencyScheme.
        /// </param>
        /// <param name="includeFinalProperties">The include final properties flag.</param>
        /// <param name="diffReport"></param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties, IDiffReport diffReport)
        {
            if (sdmxObject == null)
            {
                return false;
            }

            if (sdmxObject.StructureType == this.StructureType)
            {
                var retValue = true;
                var that = (IHierarchicalCodelistObject)sdmxObject;
                if (!this.Equivalent(this._hierarchies, that.Hierarchies, includeFinalProperties, "Hierarchies",diffReport))
                {
                    retValue = false;
                }

                if (!this.Equivalent(this._codelistRef, that.CodelistRef, includeFinalProperties,"CodelistRef",diffReport))
                {
                    retValue = false;
                }

                return this.DeepEqualsMaintainable(that, includeFinalProperties,diffReport) && retValue;
            }

            return false;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION                             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////GETTERS                                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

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
        ///     The <see cref="IHierarchicalCodelistObject" /> .
        /// </returns>
        public override IHierarchicalCodelistObject GetStub(Uri actualLocation, bool isServiceUrl)
        {
            return new HierarchicalCodelistObjectCore(this, actualLocation, isServiceUrl);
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
            this.AddToCompositeSet(this._hierarchies, composites);
            this.AddToCompositeSet(this._codelistRef, composites);
            return composites;
        }

        /// <summary>
        ///     The validate.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        private void Validate()
        {
            // Ensure codelist refs have unique aliases
            if (this._codelistRef != null)
            {
                ISet<string> codelisAlias = new HashSet<string>();

                foreach (ICodelistRef currentRef in this._codelistRef)
                {
                    if (!string.IsNullOrWhiteSpace(currentRef.Alias))
                    {
                        if (codelisAlias.Contains(currentRef.Alias))
                        {
                            throw new SdmxSemmanticException(ExceptionCode.DuplicateAlias, currentRef.Alias);
                        }

                        codelisAlias.Add(currentRef.Alias);
                    }
                }
            }

            // Ensure hierarchies and their levels have unique URNs
            if (this._hierarchies != null)
            {
                var hierarchyUrns = new HashSet<Uri>();

                foreach (IHierarchy currentHierarhy in this._hierarchies)
                {
                    try
                    {
                        if (hierarchyUrns.Contains(currentHierarhy.Urn))
                        {
                            throw new SdmxSemmanticException(ExceptionCode.DuplicateUrn, currentHierarhy);
                        }

                        hierarchyUrns.Add(currentHierarhy.Urn);
                    }
                    catch (SdmxSemmanticException ex)
                    {
                        throw new SdmxSemmanticException(ex, ExceptionCode.ObjectStructureConstructionError, this.Urn);
                    }
                    catch (Exception th)
                    {
                        throw new SdmxException(th, ExceptionCode.ObjectStructureConstructionError, this.Urn);
                    }
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM MUTABLE OBJECTS             //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////    

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP EQUALS                             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////

        ////////////BUILD FROM ITSELF, CREATES STUB OBJECT //////////////////////////////////////////////////
    }
}