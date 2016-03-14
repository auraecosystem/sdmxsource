// -----------------------------------------------------------------------
// <copyright file="IAttachmentConstraintAttachment.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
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
        /// <summary>
        ///     Gets the id of that set if the target structure is a dataset or metadata set
        /// </summary>
        /// <value> </value>
        IList<IDataAndMetadataSetReference> DataOrMetadataSetReference { get; }

        /// <summary>
        ///     Gets the data sources.
        /// </summary>
        IList<IDataSource> Datasources { get; }

        /// <summary>
        ///     Gets the structure references that this constraint is referencing
        /// </summary>
        /// <value> </value>
        IList<ICrossReference> StructureReferences { get; }

        /// <summary>
        ///     Gets the target structure for this constraint attachment
        /// </summary>
        /// <value> </value>
        SdmxStructureType TargetStructureType { get; }
    }
}