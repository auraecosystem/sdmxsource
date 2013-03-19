// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IServiceRetrievalManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Gives the ability to retrieve the structure, or the service Uri for the application, allowing Objects to be built as a stub
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     Gives the ability to retrieve the structure, or the service Uri for the application, allowing Objects to be built as a stub
    /// </summary>
    public interface IServiceRetrievalManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Creates a stub @object from the given maintainable artefact
        /// </summary>
        /// <param name="maintainableObject"> Maintainable Object
        /// </param>
        /// <returns>
        /// The <see cref="IMaintainableObject"/> .
        /// </returns>
        IMaintainableObject CreateStub(IMaintainableObject maintainableObject);

        /// <summary>
        /// Gets the Uri to obtain structures from, this will be either a service Uri
        /// </summary>
        /// <param name="maintainableObject">
        /// The maintainableObject.
        /// </param>
        /// <returns>
        /// The <see cref="ArtefactUrl"/> .
        /// </returns>
        ArtefactUrl GetStructureOrServiceUrl(IMaintainableObject maintainableObject);

        #endregion
    }
}