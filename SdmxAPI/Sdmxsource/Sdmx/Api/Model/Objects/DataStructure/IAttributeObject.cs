// -----------------------------------------------------------------------
// <copyright file="IAttributeObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     Attribute describes the definition of a data attribute, which is defined as a characteristic of an object or
    ///     entity.
    ///     <p />
    ///     This is an immutable Object - this Object can not be modified
    /// </summary>
    public interface IAttributeObject : IComponent
    {
        /// <summary>
        ///     Gets the assignmentStatus attribute indicates whether a
        ///     value must be provided for the attribute when sending documentation along with the data.
        /// </summary>
        /// <value> </value>
        string AssignmentStatus { get; }

        /// <summary>
        ///     Gets the AttachmentGroup value;
        ///     ATTRIBUTE_ATTACHMENT_LEVEL is GROUP then returns a reference to the Group id that this attribute is attached to.
        ///     Returns
        ///     null if ATTRIBUTE_ATTACHMENT_LEVEL is not GROUP
        /// </summary>
        /// <value> </value>
        string AttachmentGroup { get; }

        /// <summary>
        /// Gets the ATTRIBUTE_ATTACHMENT_LEVEL attribute indicating the level to which the attribute is attached in
        /// time-series formats
        /// (generic, compact, utility data formats).
        /// Attributes with an attachment level of Group are only available if the data is organized in groups,
        /// and should be used appropriately, as the values may not be communicated if the data is not grouped.
        /// </summary>
        /// <value>
        /// The attachment level.
        /// </value>
        AttributeAttachmentLevel AttachmentLevel { get; }

        /// <summary>
        ///     Gets a list of cross references to concepts that are used to define the role(s) of this attribute.
        ///     The returned list is a copy of the underlying list
        ///     <p />
        ///     Gets an empty list if this attribute does not reference any concept roles
        /// </summary>
        /// <value> </value>
        IList<ICrossReference> ConceptRoles { get; }

        /// <summary>
        ///     Gets the list of dimension ids that this attribute references, this is only relevant if ATTRIBUTE_ATTACHMENT_LEVEL
        ///     is
        ///     DIMENSION_GROUP.  The returned list is a copy of the underlying list
        ///     <p />
        ///     Gets an empty list if this attribute does not reference any dimensions
        /// </summary>
        /// <value> </value>
        IList<string> DimensionReferences { get; }

        /// <summary>
        ///     Gets a value indicating whether the getAssignmentStatus()==MANDATORY
        /// </summary>
        /// <value> </value>
        bool Mandatory { get; }

        /// <summary>
        ///     Gets the PrimaryMeasureReference value
        ///     ATTRIBUTE_ATTACHMENT_LEVEL is OBSERVATION then returns a reference to the Primary Measure id that this attribute is
        ///     attached to.  Returns
        ///     null if ATTRIBUTE_ATTACHMENT_LEVEL is not GROUP
        /// </summary>
        /// <value> </value>
        string PrimaryMeasureReference { get; }

        /// <summary>
        ///     Gets a value indicating whether this Id = TIME_FORMAT
        /// </summary>
        /// <value> </value>
        bool TimeFormat { get; }
    }
}