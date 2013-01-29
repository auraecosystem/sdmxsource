// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ConceptRefUtil.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The concept ref util.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Util.Objects
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Conceptscheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util;

    /// <summary>
    /// The concept ref util.
    /// </summary>
    public class ConceptRefUtil
    {
        #region Public Methods and Operators

        /// <summary>
        /// The build concept ref.
        /// </summary>
        /// <param name="referencedFrom">
        /// The referenced from.
        /// </param>
        /// <param name="conceptSchemeAgency">
        /// The concept scheme agency.
        /// </param>
        /// <param name="conceptSchemeId">
        /// The concept scheme id.
        /// </param>
        /// <param name="conceptSchemeVersion">
        /// The concept scheme version1.
        /// </param>
        /// <param name="conceptAgency">
        /// The concept agency.
        /// </param>
        /// <param name="conceptId">
        /// The concept id.
        /// </param>
        /// <returns>
        /// The <see cref="ICrossReference"/>.
        /// </returns>
        /// <exception cref="ArgumentException">Throws ArgumentOutOfRangeException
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
                else
                {
                    return new CrossReferenceImpl(
                        referencedFrom, 
                        conceptSchemeAgency, 
                        conceptSchemeId, 
                        conceptSchemeVersion, 
                        SdmxStructureEnumType.Concept, 
                        conceptId);
                }
            }

            // TODO Exception
            throw new ArgumentException("Concept Reference missing parameters");
        }

        /// <summary>
        /// The get concept id.
        /// </summary>
        /// <param name="structureReference">
        /// The s ref.
        /// </param>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        /// <exception cref="ValidationException">Throws ValidationException
        /// </exception>
        public static string GetConceptId(IStructureReference structureReference)
        {
            if (structureReference.TargetReference.EnumType == SdmxStructureEnumType.Concept)
            {
                return structureReference.ChildReference.Id;
            }

            throw new ValidationException("Expecting a Concept Reference got : " + structureReference.TargetReference.GetType());
        }

        #endregion
    }
}