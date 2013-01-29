// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The MutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Constants;

    #endregion

    /// <summary>
    ///     The MutableObject interface.
    /// </summary>
    public interface IMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the structure type of this component.
        /// </summary>
        /// <value> </value>
        SdmxStructureType StructureType { get; }

        #endregion
    }
}