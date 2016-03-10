// -----------------------------------------------------------------------
// <copyright file="ConceptRefUtil.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Util.Objects
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util;

    #endregion

    /// <summary>
    ///     The concept ref util.
    /// </summary>
    public class ConceptRefUtil
    {
        /// <summary>
        ///     The build concept ref.
        /// </summary>
        /// <param name="referencedFrom">
        ///     The referenced from.
        /// </param>
        /// <param name="conceptSchemeAgency">
        ///     The concept scheme agency.
        /// </param>
        /// <param name="conceptSchemeId">
        ///     The concept scheme id.
        /// </param>
        /// <param name="conceptSchemeVersion">
        ///     The concept scheme version1.
        /// </param>
        /// <param name="conceptAgency">
        ///     The concept agency.
        /// </param>
        /// <param name="conceptId">
        ///     The concept id.
        /// </param>
        /// <returns>
        ///     The <see cref="ICrossReference" />.
        /// </returns>
        /// <exception cref="ArgumentException">
        ///     Throws ArgumentOutOfRangeException
        /// </exception>
        public static ICrossReference BuildConceptRef(
            IIdentifiableObject referencedFrom, 
            string conceptSchemeAgency, 
            string conceptSchemeId, 
            string conceptSchemeVersion, 
            string conceptAgency, 
            string conceptId)
        {
            bool isFreeStanding = string.IsNullOrWhiteSpace(conceptSchemeId);

            if (ObjectUtil.ValidOneString(conceptId, conceptSchemeAgency, conceptSchemeId, conceptSchemeVersion))
            {
                if (string.IsNullOrWhiteSpace(conceptSchemeAgency))
                {
                    conceptSchemeAgency = conceptAgency;
                }

                if (isFreeStanding)
                {
                    return new CrossReferenceImpl(
                        referencedFrom, 
                        conceptSchemeAgency, 
                        ConceptSchemeObject.DefaultSchemeId, 
                        ConceptSchemeObject.DefaultSchemeVersion, 
                        SdmxStructureEnumType.Concept, 
                        conceptId);
                }

                return new CrossReferenceImpl(
                    referencedFrom, 
                    conceptSchemeAgency, 
                    conceptSchemeId, 
                    conceptSchemeVersion, 
                    SdmxStructureEnumType.Concept, 
                    conceptId);
            }

            // TODO Exception
            throw new ArgumentException("Concept Reference missing parameters");
        }

        /// <summary>
        ///     The get concept id.
        /// </summary>
        /// <param name="structureReference">
        ///     The s ref.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validation Exception
        /// </exception>
        public static string GetConceptId(IStructureReference structureReference)
        {
            if (structureReference.TargetReference.EnumType == SdmxStructureEnumType.Concept)
            {
                return structureReference.ChildReference.Id;
            }

            throw new SdmxSemmanticException(
                "Expecting a Concept Reference got : " + structureReference.TargetReference.GetType());
        }
    }
}