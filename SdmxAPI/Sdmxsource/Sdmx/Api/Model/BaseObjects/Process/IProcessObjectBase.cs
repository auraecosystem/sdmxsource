// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IProcessObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ProcessObjectBase interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Process
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;

    #endregion

    /// <summary>
    ///     The ProcessObjectBase interface.
    /// </summary>
    public interface IProcessObjectBase : IMaintainableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the process.
        /// </summary>
        IProcessObject Process { get; }

        /// <summary>
        ///     Gets the process steps.
        /// </summary>
        IList<IProcessStepObjectBase> ProcessSteps { get; }

        #endregion
    }
}