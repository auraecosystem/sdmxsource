// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IMaintainableObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   A Maintainable Object is one that is maintainable by a maintenance agency
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Base
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     A Maintainable Object is one that is maintainable by a maintenance agency
    /// </summary>
    public interface IMaintainableObjectBase : INameableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the agency id of the agency maintaining this object
        /// </summary>
        /// <value> </value>
        string AgencyId { get; }

        /// <summary>
        ///     Gets the built from.
        /// </summary>
        new IMaintainableObject BuiltFrom { get; }

        /// <summary>
        ///     Gets a value indicating whether the maintainable is final
        /// </summary>
        /// <value> </value>
        bool Final { get; }

        /// <summary>
        ///     Gets a value indicating whether stub.
        /// </summary>
        bool Stub { get; }

        /// <summary>
        ///     Gets the version of this maintainable object
        /// </summary>
        /// <value> </value>
        string Version { get; }

        #endregion
    }
}