// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataKey.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The DataKey interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Metadata
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The DataKey interface.
    /// </summary>
    public interface IDataKey : ISdmxObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets a value indicating whether included.
        /// </summary>
        bool Included { get; }

        /// <summary>
        ///     Gets the key value.
        /// </summary>
        IKeyValue KeyValue { get; }

        #endregion
    }
}