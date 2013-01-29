// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Listener.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   A class that can listen for actions and be invoked.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Util.Model
{
    /// <summary>
    /// A class that can listen for actions and be invoked.
    /// </summary>
    /// <typeparam name="T">
    /// The type to listen
    /// </typeparam>
    public interface IListener<in T>
    {
        #region Public Methods and Operators

        /// <summary>
        /// Listens for changes to object of type T and is notified on change and is passed in T.
        /// </summary>
        /// <param name="obj">
        /// The type of object to listen to.
        /// </param>
        void Invoke(T obj);

        #endregion
    }
}