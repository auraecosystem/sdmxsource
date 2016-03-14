// -----------------------------------------------------------------------
// <copyright file="ComplexStructureQueryCore.cs" company="EUROSTAT">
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

    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex;

    #endregion

    /// <summary>
    ///     The complex structure query.
    /// </summary>
    [Serializable]
    public class ComplexStructureQueryCore : IComplexStructureQuery
    {
        /// <summary>
        ///     The query metadata.
        /// </summary>
        private readonly IComplexStructureQueryMetadata _queryMetadata;

        /// <summary>
        ///     The structure ref.
        /// </summary>
        private readonly IComplexStructureReferenceObject _structuRef;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ComplexStructureQueryCore" /> class.
        /// </summary>
        /// <param name="structureRef">
        ///     The structure ref.
        /// </param>
        /// <param name="queryMetadata">
        ///     The query metadata.
        /// </param>
        public ComplexStructureQueryCore(
            IComplexStructureReferenceObject structureRef, 
            IComplexStructureQueryMetadata queryMetadata)
        {
            if (structureRef == null)
            {
                throw new SdmxSemmanticException("StructureRefernce cannot be null");
            }

            this._structuRef = structureRef;

            if (queryMetadata == null)
            {
                throw new SdmxSemmanticException("StructureQueryMetadata cannot be null");
            }

            this._queryMetadata = queryMetadata;
        }

        /// <summary>
        ///     Gets the complex structure query metadata.
        /// </summary>
        public virtual IComplexStructureQueryMetadata StructureQueryMetadata
        {
            get
            {
                return this._queryMetadata;
            }
        }

        /// <summary>
        ///     Gets the complex structure reference object.
        /// </summary>
        public virtual IComplexStructureReferenceObject StructureReference
        {
            get
            {
                return this._structuRef;
            }
        }
    }
}