// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IINputOutputObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The InputOutputObjectBase interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Process
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;

    #endregion

    /// <summary>
    ///     The InputOutputObjectBase interface.
    /// </summary>
    public interface IInputOutputObjectBase : IAnnotableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the input output object.
        /// </summary>
        IInputOutputObject InputOutputObject { get; }

        /// <summary>
        ///     Gets the localID attribute is an optional identification for the input or output within the process.
        /// </summary>
        /// <value> </value>
        string LocalId { get; }

        /// <summary>
        ///     Gets the structure.
        /// </summary>
        IIdentifiableObject Structure { get; }

        #endregion
    }
}