// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ISchemeMapObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX Scheme Map
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     Represents an SDMX Scheme Map
    /// </summary>
    public interface ISchemeMapObject : INameableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the source ref.
        /// </summary>
        ICrossReference SourceRef { get; }

        /// <summary>
        ///     Gets the target ref.
        /// </summary>
        ICrossReference TargetRef { get; }

        #endregion
    }
}