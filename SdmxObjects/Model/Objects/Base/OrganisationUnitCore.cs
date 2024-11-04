// -----------------------------------------------------------------------
// <copyright file="OrganisationUnitCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base
{
    using System;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Diff;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///     The organisation unit core.
    /// </summary>
    [Serializable]
    public class OrganisationUnitCore : OrganisationCore<IOrganisationUnit>, IOrganisationUnit
    {
        /// <summary>
        ///     The _parent identifier
        /// </summary>
        private readonly string _parentId;

        /// <summary>
        ///     Initializes a new instance of the <see cref="OrganisationUnitCore" /> class.
        /// </summary>
        /// <param name="organisationUnitMutableObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public OrganisationUnitCore(
            IOrganisationUnitMutableObject organisationUnitMutableObject, 
            IOrganisationUnitSchemeObject parent)
            : base(organisationUnitMutableObject, parent)
        {
            this._parentId = !string.IsNullOrWhiteSpace(organisationUnitMutableObject.ParentUnit)
                                 ? organisationUnitMutableObject.ParentUnit
                                 : null;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="OrganisationUnitCore" /> class.
        /// </summary>
        /// <param name="type">
        ///     The type.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public OrganisationUnitCore(OrganisationUnitType type, IOrganisationUnitSchemeObject parent)
            : base(type, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.OrganisationUnit), parent)
        {
            var parentItem = type.GetTypedParent<LocalOrganisationUnitReferenceType>();
            this._parentId = (parentItem != null) ? parentItem.GetTypedRef<LocalOrganisationUnitRefType>().id : null;
        }

        /// <summary>
        ///     Gets a value indicating whether getParentUnit returns a not null object
        /// </summary>
        public bool HasParentUnit
        {
            get
            {
                return this.ParentUnit != null;
            }
        }

        /// <summary>
        ///     Gets the parent organisation unit
        /// </summary>
        public string ParentUnit
        {
            get
            {
                return this._parentId;
            }
        }

        /// <summary>
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="includeFinalProperties">The include final properties flag.</param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties)
        {
            if (sdmxObject == null)
            {
                return false;
            }

            if (sdmxObject.StructureType == this.StructureType)
            {
                var that = (IOrganisationUnit)sdmxObject;
                if (!ObjectUtil.Equivalent(this._parentId, that.ParentUnit))
                {
                    return false;
                }

                return this.DeepEqualsInternal(that, includeFinalProperties);
            }

            return false;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP VALIDATION                         //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///   The deep equals.
        /// </summary>
        /// <param name="sdmxObject"></param>
        /// <param name="includeFinalProperties"></param>
        /// <param name="diff"></param>
        /// <returns></returns>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties, IDiffReport diff)
        {
            if (sdmxObject == null)
            {
                return false;
            }
            if (sdmxObject.StructureType == this.StructureType)
            {
                bool returnVal = true;
                OrganisationUnitCore that = (OrganisationUnitCore)sdmxObject;
                if (!base.Equivalent(_parentId, that.ParentUnit, "Parent Id", diff))
                {
                    returnVal = false;
                }
                return base.DeepEqualsInternal((OrganisationUnitCore)sdmxObject, includeFinalProperties, diff) && returnVal;
            }
            return false;
        }
    }
}