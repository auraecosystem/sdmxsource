// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IMetadataTargetMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The MetadataTargetMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.MetadataStructure
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The MetadataTargetMutableObject interface.
    /// </summary>
    public interface IMetadataTargetMutableObject : IIdentifiableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the constraint content target.
        /// </summary>
        IConstraintContentTargetMutableObject ConstraintContentTarget { get; set; }

        /// <summary>
        ///     Gets or sets the data set target.
        /// </summary>
        IDataSetTargetMutableObject DataSetTarget { get; set; }

        /// <summary>
        ///     Gets the identifiable target.
        /// </summary>
        IList<IIdentifiableTargetMutableObject> IdentifiableTarget { get; }

        /// <summary>
        ///     Gets or sets the key descriptor values target.
        /// </summary>
        IKeyDescriptorValuesTargetMutableObject KeyDescriptorValuesTarget { get; set; }

        /// <summary>
        ///     Gets or sets the report period target.
        /// </summary>
        IReportPeriodTargetMutableObject ReportPeriodTarget { get; set; }

        #endregion
    }
}