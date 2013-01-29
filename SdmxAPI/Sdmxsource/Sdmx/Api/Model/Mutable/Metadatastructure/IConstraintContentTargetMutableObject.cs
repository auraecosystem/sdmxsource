// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IConstraintContentTargetMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ConstraintContentTargetMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Metadatastructure
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The ConstraintContentTargetMutableObject interface.
    /// </summary>
    public interface IConstraintContentTargetMutableObject : IIdentifiableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the text type.
        /// </summary>
        TextType TextType { get; set; }

        #endregion
    }
}