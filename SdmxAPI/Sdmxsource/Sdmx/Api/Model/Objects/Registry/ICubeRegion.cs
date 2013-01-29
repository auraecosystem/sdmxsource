// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICubeRegion.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The CubeRegion interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The CubeRegion interface.
    /// </summary>
    public interface ICubeRegion : ISdmxStructure
    {
        #region Public Properties

        /// <summary>
        ///     Gets the attribute values.
        /// </summary>
        IList<IKeyValues> AttributeValues { get; }

        /// <summary>
        ///     Gets the key values.
        /// </summary>
        IList<IKeyValues> KeyValues { get; }

        #endregion
    }
}