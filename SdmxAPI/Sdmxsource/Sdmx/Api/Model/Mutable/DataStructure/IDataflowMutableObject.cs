// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataflowMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The DataflowMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The DataflowMutableObject interface.
    /// </summary>
    public interface IDataflowMutableObject : IMaintainableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the data structure ref.
        /// </summary>
        IStructureReference DataStructureRef { get; set; }

        /// <summary>
        ///     Gets a representation of itself in a Object which can not be modified, modifications to the mutable Object
        ///     are not reflected in the returned instance of the IMaintainableObject.
        /// </summary>
        /// <value> </value>
        new IDataflowObject ImmutableInstance { get; }

        #endregion
    }
}