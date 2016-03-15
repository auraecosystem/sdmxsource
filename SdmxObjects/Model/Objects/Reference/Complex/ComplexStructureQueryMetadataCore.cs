// -----------------------------------------------------------------------
// <copyright file="ComplexStructureQueryMetadataCore.cs" company="EUROSTAT">
//   Date Created : 2016-03-15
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference.Complex
{
    #region Using directives

    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex;

    #endregion

    /// <summary>
    ///     The complex structure query metadata.
    /// </summary>
    [Serializable]
    public class ComplexStructureQueryMetadataCore : IComplexStructureQueryMetadata
    {
        /// <summary>
        ///     The _process constraints
        /// </summary>
        private readonly bool _processConstraints;

        /// <summary>
        ///     The query detail.
        /// </summary>
        private readonly ComplexStructureQueryDetail _queryDetail =
            ComplexStructureQueryDetail.GetFromEnum(ComplexStructureQueryDetailEnumType.Full);

        /// <summary>
        ///     The reference detail.
        /// </summary>
        private readonly StructureReferenceDetail _referenceDetail;

        /// <summary>
        ///     The reference specific structures.
        /// </summary>
        private readonly IList<SdmxStructureType> _referenceSpecificStructures;

        /// <summary>
        ///     The references query detail.
        /// </summary>
        private readonly ComplexMaintainableQueryDetail _referencesQueryDetail =
            ComplexMaintainableQueryDetail.GetFromEnum(ComplexMaintainableQueryDetailEnumType.Full);

        /// <summary>
        ///     The return matched artefact.
        /// </summary>
        private readonly bool _returnMatchedArtefact;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ComplexStructureQueryMetadataCore" /> class.
        /// </summary>
        /// <param name="returnMatchedArtefact">The return matched artefatc.</param>
        /// <param name="queryDetail">The query detail.</param>
        /// <param name="referencesQueryDetail">The references query detail.</param>
        /// <param name="referenceDetail">The reference detail.</param>
        /// <param name="referenceSpecificStructures">The reference specific structures.</param>
        /// <exception cref="SdmxSemmanticException">Reference Detail cannot be null.</exception>
        public ComplexStructureQueryMetadataCore(
            bool returnMatchedArtefact, 
            ComplexStructureQueryDetail queryDetail, 
            ComplexMaintainableQueryDetail referencesQueryDetail, 
            StructureReferenceDetail referenceDetail, 
            IList<SdmxStructureType> referenceSpecificStructures)
        {
            this._returnMatchedArtefact = returnMatchedArtefact;
            if (queryDetail != null)
            {
                this._queryDetail = queryDetail;
            }

            if (referencesQueryDetail != null)
            {
                this._referencesQueryDetail = referencesQueryDetail;
            }

            if (referenceDetail == null)
            {
                throw new SdmxSemmanticException("Reference Detail cannot be null.");
            }

            this._referenceDetail = referenceDetail;
            this._referenceSpecificStructures = referenceSpecificStructures;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ComplexStructureQueryMetadataCore" /> class.
        /// </summary>
        /// <param name="returnMatchedArtefact">The return matched artefact.</param>
        /// <param name="processConstraints">if set to <c>true</c> [process constraints].</param>
        /// <param name="queryDetail">The query detail.</param>
        /// <param name="referencesQueryDetail">The references query detail.</param>
        /// <param name="referenceDetail">The reference detail.</param>
        /// <param name="referenceSpecificStructures">The reference specific structures.</param>
        public ComplexStructureQueryMetadataCore(
            bool returnMatchedArtefact, 
            bool processConstraints, 
            ComplexStructureQueryDetail queryDetail, 
            ComplexMaintainableQueryDetail referencesQueryDetail, 
            StructureReferenceDetail referenceDetail, 
            IList<SdmxStructureType> referenceSpecificStructures)
            : this(
                returnMatchedArtefact, 
                queryDetail, 
                referencesQueryDetail, 
                referenceDetail, 
                referenceSpecificStructures)
        {
            this._processConstraints = processConstraints;
        }

        /// <summary>
        ///     Gets a value indicating whether the attribute processConstraints is set to true. Triggers potential creation of
        ///     partial structures.
        /// </summary>
        /// <value><c>true</c> if the attribute processConstraints is set to true. otherwise, <c>false</c>.</value>
        public bool IsProcessConstraints
        {
            get
            {
                return this._processConstraints;
            }
        }

        /// <summary>
        ///     Gets the reference specific structures.
        /// </summary>
        public virtual IList<SdmxStructureType> ReferenceSpecificStructures
        {
            get
            {
                return this._referenceSpecificStructures;
            }
        }

        /// <summary>
        ///     Gets the references query detail.
        /// </summary>
        public virtual ComplexMaintainableQueryDetail ReferencesQueryDetail
        {
            get
            {
                return this._referencesQueryDetail;
            }
        }

        /// <summary>
        ///     Gets the structure query detail.
        /// </summary>
        public virtual ComplexStructureQueryDetail StructureQueryDetail
        {
            get
            {
                return this._queryDetail;
            }
        }

        /// <summary>
        ///     Gets the structure reference detail.
        /// </summary>
        public virtual StructureReferenceDetail StructureReferenceDetail
        {
            get
            {
                return this._referenceDetail;
            }
        }

        /// <summary>
        ///     The is returned matched artefact.
        /// </summary>
        /// <returns> The <see cref="bool" /> . </returns>
        public virtual bool IsReturnedMatchedArtefact()
        {
            return this._returnMatchedArtefact;
        }
    }
}