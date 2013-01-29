// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IConceptBaseObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   To be extended by concept or standalone concept.
//   <p />
//   Concept base contains the common methods and inheritance tree for both concepts maintained within schcmes (<c>IConceptObject</c>),
//   and those maintained outside of schemes (<c>StandAloneConceptObject</c>)
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    /// <summary>
    ///     To be extended by concept or standalone concept.
    ///     <p />
    ///     Concept base contains the common methods and inheritance tree for both concepts maintained within schcmes (<c>IConceptObject</c>),
    ///     and those maintained outside of schemes (<c>StandAloneConceptObject</c>)
    /// </summary>
    public interface IConceptBaseObject : INameableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets a value indicating whether the concept is maintained outside of a scheme, if this is true then
        ///     the concept will be a <c>IMaintainableObject</c>
        /// </summary>
        /// <value> </value>
        bool StandAloneConcept { get; }

        #endregion
    }
}