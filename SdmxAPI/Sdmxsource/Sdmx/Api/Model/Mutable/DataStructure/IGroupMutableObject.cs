// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IGroupMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The GroupMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The GroupMutableObject interface.
    /// </summary>
    public interface IGroupMutableObject : IIdentifiableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the attachment constraint ref.
        /// </summary>
        IStructureReference AttachmentConstraintRef { get; set; }

        /// <summary>
        ///     Gets the dimension ref.
        /// </summary>
        IList<string> DimensionRef { get; }

        #endregion
    }
}