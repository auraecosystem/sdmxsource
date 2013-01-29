// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IItemObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   An Item is an object which lives inside of an Item Scheme
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Base
{
    /// <summary>
    /// An Item is an object which lives inside of an Item Scheme
    /// </summary>
    /// <typeparam name="T">
    /// The parent item scheme
    /// </typeparam>
    public interface IItemObjectBase<out T> : INameableObjectBase
        where T : IMaintainableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the Item Scheme that this item lives inside
        /// </summary>
        T ItemScheme { get; }

        #endregion
    }
}