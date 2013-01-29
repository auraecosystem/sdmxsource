// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IConstrainedDataKeyMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ConstrainedDataKeyMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The ConstrainedDataKeyMutableObject interface.
    /// </summary>
    public interface IConstrainedDataKeyMutableObject : IMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the key values.
        /// </summary>
        IList<IKeyValue> KeyValues { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Adds the specified key value.
        /// </summary>
        /// <param name="keyvalue">
        /// The key value.
        /// </param>
        void AddKeyValue(IKeyValue keyvalue);

        #endregion
    }
}