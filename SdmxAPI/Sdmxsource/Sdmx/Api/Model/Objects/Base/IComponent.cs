// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IComponent.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The Component interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The Component interface.
    /// </summary>
    public interface IComponent : IIdentifiableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the concept reference, this method will not return null as concept reference is mandatory
        /// </summary>
        /// <value> </value>
        ICrossReference ConceptRef { get; }

        /// <summary>
        ///     Gets the representation for this component, returns null if there is no representation
        /// </summary>
        /// <value> </value>
        IRepresentation Representation { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        ///     Gets a value indicating whether the identifier component has coded representation
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        bool HasCodedRepresentation();

        #endregion
    }
}