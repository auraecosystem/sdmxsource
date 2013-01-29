// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IMetadataAttributeObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   A IMetadataAttributeObject is used in a <c>IReportStructure</c> and is similar to a <c>IDimension</c>
//   in that it contains reference to a semantic (<c>IConceptObject</c>) and representation (codelists/free text)
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     A IMetadataAttributeObject is used in a <c>IReportStructure</c> and is similar to a <c>IDimension</c>
    ///     in that it contains reference to a semantic (<c>IConceptObject</c>) and representation (codelists/free text)
    /// </summary>
    public interface IMetadataAttributeObject : IComponent
    {
        #region Public Properties

        /// <summary>
        ///     Gets the max occurs.
        /// </summary>
        int? MaxOccurs { get; }

        /// <summary>
        ///     Gets any child metadata attributes
        ///     <p />
        ///     <b>NOTE</b>The list is a copy so modifying the returned list will not
        ///     be reflected in the IMetadataAttributeObject instance
        /// </summary>
        IList<IMetadataAttributeObject> MetadataAttributes { get; }

        /// <summary>
        ///     Gets the min occurs.
        /// </summary>
        int? MinOccurs { get; }

        /// <summary>
        ///     Gets the presentational.
        /// </summary>
        TertiaryBool Presentational { get; }

        #endregion
    }
}