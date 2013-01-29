// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ISchemeMapMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The SchemeMapMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The SchemeMapMutableObject interface.
    /// </summary>
    public interface ISchemeMapMutableObject : INameableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the source ref.
        /// </summary>
        IStructureReference SourceRef { get; set; }

        /// <summary>
        ///     Gets or sets the target ref.
        /// </summary>
        IStructureReference TargetRef { get; set; }

        #endregion
    }
}