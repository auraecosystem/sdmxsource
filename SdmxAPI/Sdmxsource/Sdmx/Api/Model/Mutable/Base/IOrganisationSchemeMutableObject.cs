// -----------------------------------------------------------------------
// <copyright file="IOrganisationSchemeMutableObject.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public interface IOrganisationSchemeMutableObject<TItem, out TImmutable, TMutable> : IItemSchemeMutableObject<TMutable>
        where TItem : IOrganisation
        where TImmutable : IOrganisationScheme<TItem>
        where TMutable : IOrganisationMutableObject
    {
        /// <summary>
        /// Returns a representation of itself in a bean which can not be modified, modifications to the mutable bean
        /// after this point will not be reflected in the returned instance of the MaintainableObject.
        /// </summary>
        new TImmutable ImmutableInstance { get; }
    }
}
