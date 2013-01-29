// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IComponentMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ComponentMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The ComponentMutableObject interface.
    /// </summary>
    public interface IComponentMutableObject : IIdentifiableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the concept ref.
        /// </summary>
        IStructureReference ConceptRef { get; set; }

        /// <summary>
        ///     Gets or sets the representation.
        /// </summary>
        IRepresentationMutableObject Representation { get; set; }

        #endregion
    }
}