// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ILevelMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The LevelMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The LevelMutableObject interface.
    /// </summary>
    public interface ILevelMutableObject : INameableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the child level.
        /// </summary>
        ILevelMutableObject ChildLevel { get; set; }

        /// <summary>
        ///     Gets or sets the coding format.
        /// </summary>
        ITextFormatMutableObject CodingFormat { get; set; }

        #endregion
    }
}