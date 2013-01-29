// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IRetrievalBuilder.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Any Classes implementing this interface are capable of building an object of one type <typeparamref name="TK" />
//   from an object of another type <typeparamref name="TV" />, using a given Object retrieval manager
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Builder
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;

    #endregion

    /// <summary>
    /// Any Classes implementing this interface are capable of building an object of one type <typeparamref name="TK"/>
    ///     from an object of another type <typeparamref name="TV"/>, using a given Object retrieval manager
    /// </summary>
    /// <typeparam name="TK">
    /// - The type of object that gets built by the builder
    /// </typeparam>
    /// <typeparam name="TV">
    /// - The type of object that the builder requires to build the object from
    /// </typeparam>
    public interface IRetrievalBuilder<out TK, in TV>
    {
        #region Public Methods and Operators

        /// <summary>
        /// Builds an object of type <typeparamref name="TK"/> from an Object of type <typeparamref name="TV"/>, using a given structure retrieval manager
        /// </summary>
        /// <param name="buildFrom">
        /// An Object to build the output object from
        /// </param>
        /// <param name="sdmxObjectRetrievalManager">
        /// to use to build Object references
        /// </param>
        /// <returns>
        /// Object of type <typeparamref name="TK"/>
        /// </returns>
        /// <exception cref="BuilderException">
        /// - If anything goes wrong during the build process
        /// </exception>
        TK Build(TV buildFrom, ISdmxObjectRetrievalManager sdmxObjectRetrievalManager);

        #endregion
    }
}