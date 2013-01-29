// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICodelistRef.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX Codelist Reference as referenced from a HierarchicalCodeist (includes alias)
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     Represents an SDMX Codelist Reference as referenced from a HierarchicalCodeist (includes alias)
    /// </summary>
    public interface ICodelistRef : ISdmxStructure
    {
        #region Public Properties

        /// <summary>
        ///     Gets the alias.
        /// </summary>
        string Alias { get; }

        /// <summary>
        ///     Gets the codelist reference.
        /// </summary>
        ICrossReference CodelistReference { get; }

        #endregion
    }
}