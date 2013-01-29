// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICodelistRefMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The CodelistRefMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Reference
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The CodelistRefMutableObject interface.
    /// </summary>
    public interface ICodelistRefMutableObject : IMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the alias.
        /// </summary>
        string Alias { get; set; }

        /// <summary>
        ///     Gets or sets the codelist reference.
        /// </summary>
        IStructureReference CodelistReference { get; set; }

        #endregion
    }
}