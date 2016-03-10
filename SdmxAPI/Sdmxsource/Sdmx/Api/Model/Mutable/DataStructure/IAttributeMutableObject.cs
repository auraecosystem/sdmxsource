// -----------------------------------------------------------------------
// <copyright file="IAttributeMutableObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The AttributeMutableObject interface.
    /// </summary>
    public interface IAttributeMutableObject : IComponentMutableObject
    {
        /// <summary>
        ///     Gets or sets the assignment status.
        ///     The assignmentStatus attribute indicates whether a value must be provided for the attribute when sending
        ///     documentation along with the data.
        /// </summary>
        string AssignmentStatus { get; set; }

        /// <summary>
        ///     Gets or sets the attachment group.
        /// </summary>
        string AttachmentGroup { get; set; }

        /// <summary>
        ///     Gets or sets the attachment level.
        ///     Attributes with an attachment level of Group are only available if the data is organized in groups,
        ///     and should be used appropriately, as the values may not be communicated if the data is not grouped.
        /// </summary>
        AttributeAttachmentLevel AttachmentLevel { get; set; }

        /// <summary>
        ///     Gets the concept roles.
        /// </summary>
        IList<IStructureReference> ConceptRoles { get; }

        /// <summary>
        ///     Gets the dimension reference.
        /// </summary>
        IList<string> DimensionReferences { get; }

        /// <summary>
        ///     Gets or sets the primary measure reference.
        /// </summary>
        string PrimaryMeasureReference { get; set; }

        /// <summary>
        /// Adds a concept Role to the existing list of concept roles
        /// </summary>
        /// <param name="structureReference">The structure reference.</param>
        void AddConceptRole(IStructureReference structureReference);
    }
}