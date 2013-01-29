// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDimensionListMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The DimensionListMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The DimensionListMutableObject interface.
    /// </summary>
    public interface IDimensionListMutableObject : IIdentifiableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the dimensions.
        /// </summary>
        IList<IDimensionMutableObject> Dimensions { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// The add dimension.
        /// </summary>
        /// <param name="dimension">
        /// The dimension.
        /// </param>
        void AddDimension(IDimensionMutableObject dimension);

        #endregion
    }
}