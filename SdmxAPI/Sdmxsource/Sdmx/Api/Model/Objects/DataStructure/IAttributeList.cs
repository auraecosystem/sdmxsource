// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IAttributeList.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX Attribute List
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Datastructure
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     Represents an SDMX Attribute List
    /// </summary>
    public interface IAttributeList : IIdentifiableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the list of attributes that this attribute list is holding.
        ///     <p />
        ///     The returned list will be a copy of the underlying list, and is expected to have at least one AttributeObject
        /// </summary>
        /// <value> </value>
        IList<IAttributeObject> Attribtues { get; }

        #endregion
    }
}