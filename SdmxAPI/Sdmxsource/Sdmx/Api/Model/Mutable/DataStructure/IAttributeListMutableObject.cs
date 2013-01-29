// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IAttributeListMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The AttributeListMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The AttributeListMutableObject interface.
    /// </summary>
    public interface IAttributeListMutableObject : IIdentifiableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the attributes.
        /// </summary>
        IList<IAttributeMutableObject> Attributes { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// The add attribute.
        /// </summary>
        /// <param name="attribute">
        /// The attribute.
        /// </param>
        void AddAttribute(IAttributeMutableObject attribute);

        #endregion
    }
}