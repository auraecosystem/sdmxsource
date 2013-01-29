// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICodeRefMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The CodeRefMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Reference
{
    #region Using directives

    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The CodeRefMutableObject interface.
    /// </summary>
    public interface ICodeRefMutableObject : IIdentifiableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the code id.
        /// </summary>
        string CodeId { get; set; }

        /// <summary>
        ///     Gets or sets the code reference.
        /// </summary>
        IStructureReference CodeReference { get; set; }

        /// <summary>
        ///     Gets the code refs.
        /// </summary>
        IList<ICodeRefMutableObject> CodeRefs { get; }

        /// <summary>
        ///     Gets or sets the codelist alias ref.
        /// </summary>
        string CodelistAliasRef { get; set; }

        /// <summary>
        ///     Gets or sets the level reference.
        /// </summary>
        string LevelReference { get; set; }

        /// <summary>
        ///     Gets or sets the valid from.
        /// </summary>
        DateTime ValidFrom { get; set; }

        /// <summary>
        ///     Gets or sets the valid to.
        /// </summary>
        DateTime ValidTo { get; set; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// The add code ref.
        /// </summary>
        /// <param name="codeRef">
        /// The code ref.
        /// </param>
        void AddCodeRef(ICodeRefMutableObject codeRef);

        #endregion
    }
}