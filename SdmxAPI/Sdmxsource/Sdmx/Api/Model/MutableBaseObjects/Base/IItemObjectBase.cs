// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IItemObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   An Item is an object which lives inside of an Item Scheme
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.Base
{
    /// <summary>
    /// An Item is an object which lives inside of an Item Scheme
    /// </summary>
    /// <typeparam name="T">
    /// The parent ItemScheme
    /// </typeparam>
    public interface IItemObjectBase<out T> : INameableMutableObjectBase
        where T : IMaintainableMutableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the Item Scheme that this item lives inside
        /// </summary>
        T ItemScheme { get; }

        #endregion
    }
}