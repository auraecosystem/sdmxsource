// -----------------------------------------------------------------------
// <copyright file="OrganisationSchemeMapCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Mapping
{
    using System;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Util;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util.Attributes;
    using Org.Sdmxsource.Util.Extensions;

    using OrganisationMap = Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure.OrganisationMap;
    using OrganisationMapType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.OrganisationMapType;

    /// <summary>
    ///     The organisation scheme map core.
    /// </summary>
    [Serializable]
    public class OrganisationSchemeMapCore : ItemSchemeMapCore, IOrganisationSchemeMapObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="OrganisationSchemeMapCore" /> class.
        /// </summary>
        /// <param name="organisationSchemeMapMutableObject">
        ///     The iorg.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        public OrganisationSchemeMapCore(
            IOrganisationSchemeMapMutableObject organisationSchemeMapMutableObject, 
            IStructureSetObject parent)
            : base(
                organisationSchemeMapMutableObject, 
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.OrganisationSchemeMap), 
                parent)
        {
            try
            {
                this.Validate();
            }
            catch (SdmxSemmanticException e)
            {
                throw new SdmxSemmanticException(e, ExceptionCode.FailValidation, this);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="OrganisationSchemeMapCore" /> class.
        /// </summary>
        /// <param name="organisation">
        ///     The organisation.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        public OrganisationSchemeMapCore(OrganisationSchemeMapType organisation, IStructureSetObject parent)
            : base(organisation, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.OrganisationSchemeMap), parent)
        {
            this.SourceRef = RefUtil.CreateReference(this, organisation.GetTypedSource<OrganisationSchemeReferenceType>());
            this.TargetRef = RefUtil.CreateReference(this, organisation.GetTypedTarget<OrganisationSchemeReferenceType>());

            // get list of code maps
            if (organisation.ItemAssociation != null)
            {
                foreach (OrganisationMap orgMap in organisation.ItemAssociation)
                {
                    IItemMap item = new ItemMapCore(
                        orgMap.GetTypedSource<LocalOrganisationReferenceBaseType>().GetTypedRef<LocalOrganisationRefType>().id, 
                        orgMap.GetTypedTarget<LocalOrganisationReferenceBaseType>().GetTypedRef<LocalOrganisationRefType>().id, 
                        this);
                    this.AddInternalItem(item);
                }
            }

            try
            {
                this.Validate();
            }
            catch (SdmxSemmanticException e)
            {
                throw new SdmxSemmanticException(e, ExceptionCode.FailValidation, this);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="OrganisationSchemeMapCore" /> class.
        /// </summary>
        /// <param name="orgObject">
        ///     The org attachmentConstraint.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        public OrganisationSchemeMapCore(
            [ValidatedNotNull]Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.OrganisationSchemeMapType orgObject, 
            IStructureSetObject parent)
            : base(
                orgObject, 
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.OrganisationSchemeMap), 
                orgObject.PassNoNull("orgObject").id, 
                null, 
                orgObject.PassNoNull("orgObject").Name, 
                orgObject.PassNoNull("orgObject").Description, 
                orgObject.PassNoNull("orgObject").Annotations, 
                parent)
        {
            if (orgObject.OrganisationSchemeRef != null)
            {
                if (orgObject.OrganisationSchemeRef.URN != null)
                {
                    this.SourceRef = new CrossReferenceImpl(this, orgObject.OrganisationSchemeRef.URN);
                }
                else
                {
                    this.SourceRef = new CrossReferenceImpl(
                        this, 
                        orgObject.OrganisationSchemeRef.AgencyID, 
                        orgObject.OrganisationSchemeRef.OrganisationSchemeID, 
                        orgObject.OrganisationSchemeRef.Version, 
                        SdmxStructureType.GetFromEnum(SdmxStructureEnumType.OrganisationUnitScheme));
                }
            }

            if (orgObject.TargetOrganisationSchemeRef != null)
            {
                if (orgObject.TargetOrganisationSchemeRef.URN != null)
                {
                    this.SourceRef = new CrossReferenceImpl(this, orgObject.TargetOrganisationSchemeRef.URN);
                }
                else
                {
                    this.TargetRef = new CrossReferenceImpl(
                        this, 
                        orgObject.TargetOrganisationSchemeRef.AgencyID, 
                        orgObject.TargetOrganisationSchemeRef.OrganisationSchemeID, 
                        orgObject.TargetOrganisationSchemeRef.Version, 
                        SdmxStructureType.GetFromEnum(SdmxStructureEnumType.OrganisationUnitScheme));
                }
            }

            // get list of code maps
            if (orgObject.OrganisationMap != null)
            {
                foreach (OrganisationMapType orgMap in orgObject.OrganisationMap)
                {
                    IItemMap item = new ItemMapCore(
                        orgMap.organisationAlias, 
                        orgMap.OrganisationID, 
                        orgMap.TargetOrganisationID, 
                        this);
                    this.AddInternalItem(item);
                }
            }

            try
            {
                this.Validate();
            }
            catch (SdmxSemmanticException e)
            {
                throw new SdmxSemmanticException(e, ExceptionCode.FailValidation, this);
            }
        }

        /// <summary>
        ///     The validate.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        protected internal void Validate()
        {
            if (this.SourceRef == null)
            {
                throw new SdmxSemmanticException(
                    ExceptionCode.ObjectMissingRequiredElement, 
                    this.StructureType, 
                    "OrganisationSchemeRef");
            }

            if (this.TargetRef == null)
            {
                throw new SdmxSemmanticException(
                    ExceptionCode.ObjectMissingRequiredElement, 
                    this.StructureType, 
                    "TargetOrganisationSchemeRef");
            }

            if (this.Items == null)
            {
                throw new SdmxSemmanticException(
                    ExceptionCode.ObjectMissingRequiredElement, 
                    this.StructureType, 
                    "OrganisationMap");
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION                             //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM MUTABLE OBJECTS             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
    }
}