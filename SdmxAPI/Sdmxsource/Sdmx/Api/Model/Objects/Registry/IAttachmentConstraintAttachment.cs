// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IAttachmentConstraintAttachment.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The AttachmentConstraintAttachment interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The AttachmentConstraintAttachment interface.
    /// </summary>
    public interface IAttachmentConstraintAttachment : ISdmxStructure
    {
        #region Public Properties

        /// <summary>
        ///   Gets the id of that set if the target structure is a dataset or metadata set
        /// </summary>
        /// <value> </value>
        IList<IDataAndMetadataSetReference> DataOrMetadataSetReference { get; }

        /// <summary>
        ///     Gets the datasources.
        /// </summary>
        IList<IDataSource> Datasources { get; }

        /// <summary>
        ///     Gets the structure references that this contstraint is referencing
        /// </summary>
        /// <value> </value>
        IList<ICrossReference> StructureReferences { get; }

        /// <summary>
        ///     Gets the target structure for this constraint attachment
        /// </summary>
        /// <value> </value>
        SdmxStructureType TargetStructureType { get; }

        #endregion
    }
}