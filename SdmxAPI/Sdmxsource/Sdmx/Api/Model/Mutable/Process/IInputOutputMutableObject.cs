// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IInputOutputMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The InputOutputMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Process
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The InputOutputMutableObject interface.
    /// </summary>
    public interface IInputOutputMutableObject : IAnnotableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the local id.
        /// </summary>
        string LocalId { get; set; }

        /// <summary>
        ///     Gets or sets the structure reference.
        /// </summary>
        IStructureReference StructureReference { get; set; }

        #endregion
    }
}