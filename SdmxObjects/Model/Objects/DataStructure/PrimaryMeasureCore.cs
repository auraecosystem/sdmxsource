// -----------------------------------------------------------------------
// <copyright file="PrimaryMeasureCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.DataStructure
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Util.Extensions;

    using PrimaryMeasure = Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant.PrimaryMeasure;

    /// <summary>
    ///     The primary measure core.
    ///     Obsolete in SDMX v3.0.0 schema
    /// </summary>
    [Serializable]
    public class PrimaryMeasureCore : ComponentCore, IPrimaryMeasure
    {
        /// <summary>
        ///     The _primary measure type.
        /// </summary>
        private static readonly SdmxStructureType _primaryMeasureType =
            SdmxStructureType.GetFromEnum(SdmxStructureEnumType.PrimaryMeasure);

        /// <summary>
        ///     Initializes a new instance of the <see cref="PrimaryMeasureCore" /> class.
        /// </summary>
        /// <param name="itemMutableObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public PrimaryMeasureCore(IPrimaryMeasureMutableObject itemMutableObject, IMeasureList parent)
            : base(itemMutableObject, parent)
        {
            this.Validate();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="PrimaryMeasureCore" /> class.
        /// </summary>
        /// <param name="primaryMeasure">
        ///     The primary measure.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public PrimaryMeasureCore(PrimaryMeasureType primaryMeasure, IMeasureList parent)
            : base(primaryMeasure, _primaryMeasureType, parent)
        {
            this.Validate();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="PrimaryMeasureCore" /> class.
        /// </summary>
        /// <param name="primaryMeasure">
        ///     The primary measure.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public PrimaryMeasureCore(
            Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.PrimaryMeasureType primaryMeasure, 
            IMeasureList parent)
            : base(
                primaryMeasure, 
                _primaryMeasureType, 
                primaryMeasure.PassNoNull("primaryMeasure").Annotations, 
                primaryMeasure.PassNoNull("primaryMeasure").TextFormat, 
                primaryMeasure.PassNoNull("primaryMeasure").codelistAgency, 
                primaryMeasure.PassNoNull("primaryMeasure").codelist, 
                primaryMeasure.PassNoNull("primaryMeasure").codelistVersion, 
                primaryMeasure.PassNoNull("primaryMeasure").conceptSchemeAgency, 
                primaryMeasure.PassNoNull("primaryMeasure").conceptSchemeRef, 
                GetConceptSchemeVersion(primaryMeasure), 
                primaryMeasure.PassNoNull("primaryMeasure").codelistAgency, 
                primaryMeasure.PassNoNull("primaryMeasure").conceptRef, 
                parent)
        {
            this.Validate();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="PrimaryMeasureCore" /> class.
        /// </summary>
        /// <param name="primaryMeasure">
        ///     The primary measure.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public PrimaryMeasureCore(
            Org.Sdmx.Resources.SdmxMl.Schemas.V10.Structure.PrimaryMeasureType primaryMeasure, 
            IMeasureList parent)
            : base(primaryMeasure, _primaryMeasureType, primaryMeasure.PassNoNull("primaryMeasure").Annotations, null, primaryMeasure.PassNoNull("primaryMeasure").concept, parent)
        {
            this.Validate();
        }

        /// <summary>
        ///     Gets the id.
        /// </summary>
        public override string Id
        {
            get
            {
                return PrimaryMeasure.FixedId;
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
                return this.DeepEqualsComponent((IPrimaryMeasure)sdmxObject, includeFinalProperties);
            }

            return false;
        }

        /// <summary>
        ///     The get parent ids.
        /// </summary>
        /// <param name="includeDifferentTypes">
        ///     The include different types.
        /// </param>
        /// <returns>
        ///     The <see cref="IList{T}" /> .
        /// </returns>
        protected internal override IList<string> GetParentIds(bool includeDifferentTypes)
        {
            IList<string> returnList = new List<string>();
            returnList.Add(this.Id);
            return returnList;
        }

        /// <summary>
        ///     Returns concept scheme version. It tries to detect various conventions
        /// </summary>
        /// <param name="primaryMeasure">
        ///     The primaryMeasure.
        /// </param>
        /// <returns>
        ///     The concept scheme version; otherwise null
        /// </returns>
        private static string GetConceptSchemeVersion(
            Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.PrimaryMeasureType primaryMeasure)
        {
            if (!string.IsNullOrWhiteSpace(primaryMeasure.conceptVersion))
            {
                return primaryMeasure.conceptVersion;
            }

            if (!string.IsNullOrWhiteSpace(primaryMeasure.ConceptSchemeVersionEstat))
            {
                return primaryMeasure.ConceptSchemeVersionEstat;
            }

            var extDimension =
                primaryMeasure as Org.Sdmx.Resources.SdmxMl.Schemas.V20.extension.structure.PrimaryMeasureType;
            if (extDimension != null && !string.IsNullOrWhiteSpace(extDimension.conceptSchemeVersion))
            {
                return extDimension.conceptSchemeVersion;
            }

            return null;
        }

        /// <summary>
        ///     The validate.
        /// </summary>
        private void Validate()
        {
            this.OriginalId = PrimaryMeasure.FixedId;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM MUTABLE OBJECTS              //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
    }
}