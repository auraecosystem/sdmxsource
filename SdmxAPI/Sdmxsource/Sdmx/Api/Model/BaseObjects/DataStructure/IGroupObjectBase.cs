// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IGroupObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   A group is a subset of the dimensionality of the full key.  It is purely to attach attributes.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.DataStructure
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     A group is a subset of the dimensionality of the full key.  It is purely to attach attributes.
    /// </summary>
    public interface IGroupObjectBase : IIdentifiableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the attachment constraint ref.
        /// </summary>
        ICrossReference AttachmentConstraintRef { get; }

        /// <summary>
        ///     Gets the dimension.
        /// </summary>
        IList<IDimensionObjectBase> Dimensions { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// The get dimension by id.
        /// </summary>
        /// <param name="conceptId">
        /// The concept id.
        /// </param>
        /// <returns>
        /// The <see cref="IDimensionObjectBase"/> .
        /// </returns>
        IDimensionObjectBase GetDimensionById(string conceptId);

        #endregion
    }
}