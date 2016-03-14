// -----------------------------------------------------------------------
// <copyright file="AttributeMutableSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.DataStructure
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base;

    /// <summary>
    ///     AttributeMutableSuperObject class
    /// </summary>
    public class AttributeMutableSuperObject : ComponentMutableSuperObject, IAttributeMutableSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="AttributeMutableSuperObject" /> class.
        /// </summary>
        /// <param name="attributeBean">The attribute bean.</param>
        public AttributeMutableSuperObject(IAttributeSuperObject attributeBean)
            : base(attributeBean)
        {
            // TODO Implement
            this.AssignmentStatus = attributeBean.AssignmentStatus;
            this.AttachmantLevel = attributeBean.AttachmentLevel;
            this.IsMandatory = attributeBean.Mandatory;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="AttributeMutableSuperObject" /> class.
        /// </summary>
        public AttributeMutableSuperObject()
        {
        }

        /// <summary>
        ///     Gets or sets the assignment status.
        /// </summary>
        /// <value>
        ///     The assignment status.
        /// </value>
        public string AssignmentStatus { get; set; }

        /// <summary>
        ///     Gets or sets the attachmant level.
        /// </summary>
        /// <value>
        ///     The attachmant level.
        /// </value>
        public AttributeAttachmentLevel AttachmantLevel { get; set; }

        /// <summary>
        ///     Gets or sets the attachment group.
        /// </summary>
        /// <value>
        ///     The attachment group.
        /// </value>
        public string AttachmentGroup { get; set; }

        /// <summary>
        ///     Gets or sets the attachment measure.
        /// </summary>
        /// <value>
        ///     The attachment measure.
        /// </value>
        public List<string> AttachmentMeasure { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether [count attribute].
        /// </summary>
        /// <value>
        ///     <c>true</c> if [count attribute]; otherwise, <c>false</c>.
        /// </value>
        public bool CountAttribute { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether [entity attribute].
        /// </summary>
        /// <value>
        ///     <c>true</c> if [entity attribute]; otherwise, <c>false</c>.
        /// </value>
        public bool EntityAttribute { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether [frequency attribute].
        /// </summary>
        /// <value>
        ///     <c>true</c> if [frequency attribute]; otherwise, <c>false</c>.
        /// </value>
        public bool FrequencyAttribute { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether [identity attribute].
        /// </summary>
        /// <value>
        ///     <c>true</c> if [identity attribute]; otherwise, <c>false</c>.
        /// </value>
        public bool IdentityAttribute { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether this instance is mandatory.
        /// </summary>
        /// <value>
        ///     <c>true</c> if this instance is mandatory; otherwise, <c>false</c>.
        /// </value>
        public bool IsMandatory { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether this <see cref="AttributeMutableSuperObject" /> is mandatory.
        /// </summary>
        /// <value>
        ///     <c>true</c> if mandatory; otherwise, <c>false</c>.
        /// </value>
        public bool Mandatory { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether [non observation time attribute].
        /// </summary>
        /// <value>
        ///     <c>true</c> if [non observation time attribute]; otherwise, <c>false</c>.
        /// </value>
        public bool NonObservationTimeAttribute { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether [time format].
        /// </summary>
        /// <value>
        ///     <c>true</c> if [time format]; otherwise, <c>false</c>.
        /// </value>
        public bool TimeFormat { get; set; }
    }
}