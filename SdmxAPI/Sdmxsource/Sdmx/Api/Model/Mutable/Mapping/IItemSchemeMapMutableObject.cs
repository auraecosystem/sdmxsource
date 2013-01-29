// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IItemSchemeMapMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ItemSchemeMapMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The ItemSchemeMapMutableObject interface.
    /// </summary>
    public interface IItemSchemeMapMutableObject : ISchemeMapMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the items.
        /// </summary>
        IList<IItemMapMutableObject> Items { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// The add item.
        /// </summary>
        /// <param name="item">
        /// The item.
        /// </param>
        void AddItem(IItemMapMutableObject item);

        #endregion
    }
}