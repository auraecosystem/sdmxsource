// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IAttributable.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   An Attributable artifact has the ability to contain attribute values
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Data
{
    #region Using directives

    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     An Attributable artifact has the ability to contain attribute values
    /// </summary>
    public interface IAttributable
    {
        #region Public Properties

        /// <summary>
        ///     Gets a list of all the attribute values
        /// </summary>
        /// <value> </value>
        IList<IKeyValue> Attributes { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Gets an attribtue for the given concept/attribute id
        /// </summary>
        /// <param name="concept">
        /// The concept.
        /// </param>
        /// <returns>
        /// The <see cref="IKeyValue"/> .
        /// </returns>
        IKeyValue GetAttribute(string concept);

        #endregion
    }
}