// -----------------------------------------------------------------------
// <copyright file="IOrganisationSchemeObject.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public interface IOrganisationScheme<out T> : IItemSchemeObject<T>
        where T : IOrganisation
        //where TMaintMutable : IOrganisationMutableObject
    {
        /// <summary>
        /// Gets a representation of itself in a bean which can be modified, modifications to the mutable bean
	    /// are not reflected in the instance of the MaintainableObject.
        /// </summary>
        new IOrganisationSchemeMutableObject<IOrganisationMutableObject> MutableInstance { get; }
    }
    
}
