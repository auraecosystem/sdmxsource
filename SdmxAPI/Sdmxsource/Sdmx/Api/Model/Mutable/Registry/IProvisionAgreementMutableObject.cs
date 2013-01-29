// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IProvisionAgreementMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ProvisionAgreementMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;

    #endregion

    /// <summary>
    ///     The ProvisionAgreementMutableObject interface.
    /// </summary>
    public interface IProvisionAgreementMutableObject : IMaintainableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the dataprovider ref.
        /// </summary>
        IStructureReference DataproviderRef { get; set; }

        /// <summary>
        ///     Gets a representation of itself in a @object which can not be modified, modifications to the mutable @object
        ///     are not reflected in the returned instance of the IMaintainableObject.
        /// </summary>
        /// <value> </value>
        new IProvisionAgreementObject ImmutableInstance { get; }

        /// <summary>
        ///     Gets or sets the structure usage.
        /// </summary>
        IStructureReference StructureUsage { get; set; }

        #endregion
    }
}