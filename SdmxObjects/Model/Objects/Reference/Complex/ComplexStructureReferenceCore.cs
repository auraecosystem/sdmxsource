// -----------------------------------------------------------------------
// <copyright file="ComplexStructureReferenceCore.cs" company="EUROSTAT">
//   Date Created : 2013-05-31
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

using System.Collections.Generic;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference.Complex
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex;

    #endregion

    /// <summary>
    ///     The complex structure reference.
    /// </summary>
    [Serializable]
    public class ComplexStructureReferenceCore : ComplexNameableReferenceCore, IComplexStructureReferenceObject
    {
        /// <summary>
        ///     The agency id.
        /// </summary>
        private readonly IComplexTextReference _agencyId;

        /// <summary>
        ///     The child ref.
        /// </summary>
        private readonly IList<IComplexIdentifiableReferenceObject> _childRef;

        /// <summary>
        ///     The id.
        /// </summary>
        private readonly IComplexTextReference _id;

        /// <summary>
        ///     The version ref.
        /// </summary>
        private readonly IComplexVersionReference _versionRef;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ComplexStructureReferenceCore" /> class.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <param name="versionRef">
        ///     The version ref.
        /// </param>
        /// <param name="structureType">
        ///     The structure type.
        /// </param>
        /// <param name="annotationRef">
        ///     The annotation ref.
        /// </param>
        /// <param name="nameRef">
        ///     The name ref.
        /// </param>
        /// <param name="descriptionRef">
        ///     The description ref.
        /// </param>
        /// <param name="childRef">
        ///     The child ref.
        /// </param>
        public ComplexStructureReferenceCore(
            IComplexTextReference agencyId, 
            IComplexTextReference id, 
            IComplexVersionReference versionRef, 
            SdmxStructureType structureType, 
            IComplexAnnotationReference annotationRef, 
            IComplexTextReference nameRef, 
            IComplexTextReference descriptionRef, 
            List<IComplexIdentifiableReferenceObject> childRef)
            : base(structureType, annotationRef, nameRef, descriptionRef)
        {
            this._id = id;
            this._agencyId = agencyId;
            this._versionRef = versionRef;

            // TODO childRef defaults && null check...
            this._childRef = childRef;
        }

        /// <summary>
        ///     Gets the agency id.
        /// </summary>
        public virtual IComplexTextReference AgencyId
        {
            get
            {
                return this._agencyId;
            }
        }

        /// <summary>
        ///     Gets the child reference.
        /// </summary>
        public virtual IList<IComplexIdentifiableReferenceObject> ChildReference
        {
            get
            {
                return this._childRef;
            }
        }

        /// <summary>
        ///     Gets the id.
        /// </summary>
        public virtual IComplexTextReference Id
        {
            get
            {
                return this._id;
            }
        }

        /// <summary>
        ///     Gets the version reference.
        /// </summary>
        public virtual IComplexVersionReference VersionReference
        {
            get
            {
                return this._versionRef;
            }
        }
    }
}