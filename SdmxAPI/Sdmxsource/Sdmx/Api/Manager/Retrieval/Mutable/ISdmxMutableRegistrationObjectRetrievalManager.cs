// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ISdmxMutableRegistrationObjectRetrievalManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Manages the retrieval of mutable registrations using simple reference of structures that directly reference a registration
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Mutable
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     Manages the retrieval of mutable registrations using simple reference of structures that directly reference a registration
    /// </summary>
    public interface ISdmxMutableRegistrationObjectRetrievalManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Gets a list of registrations that match the IStructureReference
        ///     <p/>
        ///     Gets an empty set if no registrations match the criteria
        /// </summary>
        /// <param name="xref">
        /// The structure reference.
        /// </param>
        /// <returns>
        /// The <see cref="ISet{IRegistrationMutableObject}"/> .
        /// </returns>
        ISet<IRegistrationMutableObject> GetRegistrations(IStructureReference xref);

        #endregion
    }
}