// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IOrganisationMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The OrganisationMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    using System.Collections.Generic;

    /// <summary>
    ///     The OrganisationMutableObject interface.
    /// </summary>
    public interface IOrganisationMutableObject : IItemMutableObject
    {
        /**
 * Returns all the contacts for this organisation, this might reutrn null
 * @return
 */

        /// <summary>
        /// Gets all the contacts for this organisation, this might reutrn null
        /// </summary>
        IList<IContactMutableObject> Contacts { get; set; }

        /**
         * Add a new contact to the list
         * @param contact
         */
        /// <summary>
        /// Add a new contact to the list
        /// </summary>
        /// <param name="contact">The contact.</param>
        void AddContact(IContactMutableObject contact);
    }
}