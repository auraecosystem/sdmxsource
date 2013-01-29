// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICode.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX Code
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     Represents an SDMX Code
    /// </summary>
    public interface ICode : IItemObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the Id of the parent Code
        /// </summary>
        /// <value> </value>
        string ParentCode { get; }

        #endregion
    }
}