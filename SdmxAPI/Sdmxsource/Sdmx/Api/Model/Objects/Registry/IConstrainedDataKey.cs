// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IConstrainedDataKey.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ConstrainedDataKey interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The ConstrainedDataKey interface.
    /// </summary>
    public interface IConstrainedDataKey : ISdmxStructure
    {
        #region Public Properties

        /// <summary>
        ///     Gets the key values.
        /// </summary>
        IList<IKeyValue> KeyValues { get; }

        #endregion
    }
}