// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICubeRegionMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The CubeRegionMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The CubeRegionMutableObject interface.
    /// </summary>
    public interface ICubeRegionMutableObject : IMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the attribute values.
        /// </summary>
        IList<IKeyValuesMutable> AttributeValues { get; }

        /// <summary>
        ///     Gets the key values.
        /// </summary>
        IList<IKeyValuesMutable> KeyValues { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// The add attribute value.
        /// </summary>
        /// <param name="attvalue">
        /// The attvalue.
        /// </param>
        void AddAttributeValue(IKeyValuesMutable attvalue);

        /// <summary>
        /// The add key value.
        /// </summary>
        /// <param name="keyvalue">
        /// The keyvalue.
        /// </param>
        void AddKeyValue(IKeyValuesMutable keyvalue);

        #endregion
    }
}