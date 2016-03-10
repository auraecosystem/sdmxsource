// -----------------------------------------------------------------------
// <copyright file="ComplexStructureQueryMetadataCore.cs" company="EUROSTAT">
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
        ///     Initializes a new instance of the <see cref="ComplexAnnotationReferenceCore" /> class.
        /// </summary>
        /// <param name="returnMatchedArtefact">
        ///     The return matched artefatc.
        /// </param>
        /// <param name="queryDetail">
        ///     The query detail.
        /// </param>
        /// <param name="referencesQueryDetail">
        ///     The references query detail.
        /// </param>
        /// <param name="referenceDetail">
        ///     The reference detail.
        /// </param>
        /// <param name="referenceSpecificStructures">
        ///     The reference specific structures.
        /// </param>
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
        ///     Initializes a new instance of the <see cref="ComplexAnnotationReferenceCore" /> class.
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
                return _referenceSpecificStructures;
            }
        }

        /// <summary>
        ///     Gets the references query detail.
        /// </summary>
        public virtual ComplexMaintainableQueryDetail ReferencesQueryDetail
        {
            get
            {
                return _referencesQueryDetail;
            }
        }

        /// <summary>
        ///     Gets the structure query detail.
        /// </summary>
        public virtual ComplexStructureQueryDetail StructureQueryDetail
        {
            get
            {
                return _queryDetail;
            }
        }

        /// <summary>
        ///     Gets the structure reference detail.
        /// </summary>
        public virtual StructureReferenceDetail StructureReferenceDetail
        {
            get
            {
                return _referenceDetail;
            }
        }

        /// <summary>
        ///     The is returned matched artefact.
        /// </summary>
        /// <returns> The <see cref="bool" /> . </returns>
        public virtual bool IsReturnedMatchedArtefact()
        {
            return _returnMatchedArtefact;
        }
    }
}