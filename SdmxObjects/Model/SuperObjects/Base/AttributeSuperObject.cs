// -----------------------------------------------------------------------
// <copyright file="AttributeSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;

    /// <summary>
    ///     AttributeSuperObject class
    /// </summary>
    public class AttributeSuperObject : ComponentSuperObject, IAttributeSuperObject
    {
        /// <summary>
        /// The _attribute bean
        /// </summary>
        private readonly IAttributeObject _attributeBean;

        /// <summary>
        ///     Initializes a new instance of the <see cref="AttributeSuperObject" /> class.
        /// </summary>
        /// <param name="attributeBean">The attribute bean.</param>
        /// <param name="codelistBean">The codelist bean.</param>
        /// <param name="conceptSuperBean">The concept super bean.</param>
        public AttributeSuperObject(
            IAttributeObject attributeBean, 
            ICodelistSuperObject codelistBean, 
            IConceptSuperObject conceptSuperBean)
            : base(attributeBean, codelistBean, conceptSuperBean)
        {
            _attributeBean = attributeBean;
        }

        /// <summary>
        /// Gets the assignmentStatus attribute indicates whether a
        /// value must be provided for the attribute when sending documentation along with the data.
        /// </summary>
        public string AssignmentStatus
        {
            get
            {
                return _attributeBean.AssignmentStatus;
            }
        }

        /// <summary>
        /// Gets the attachment group.
        /// </summary>
        public string AttachmentGroup
        {
            get
            {
                return _attributeBean.AttachmentGroup;
            }
        }

        /// <summary>
        /// Gets the ATTRIBUTE_ATTACHMENT_LEVEL attribute indicating the level to which the attribute is attached in
        /// time-series formats
        /// (generic, compact, utility data formats).
        /// Attributes with an attachment level of Group are only available if the data is organized in groups,
        /// and should be used appropriately, as the values may not be communicated if the data is not grouped.
        /// </summary>
        public AttributeAttachmentLevel AttachmentLevel
        {
            get
            {
                return _attributeBean.AttachmentLevel;
            }
        }

        /// <summary>
        /// Gets the built from.
        /// </summary>
        /// <value>
        /// The built from.
        /// </value>
        public IAttributeObject BuiltFrom
        {
            get
            {
                return _attributeBean;
            }
        }

        /// <summary>
        /// Gets the dimension reference.
        /// </summary>
        public IList<string> DimensionReferences
        {
            get
            {
                return _attributeBean.DimensionReferences;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the attribute is mandatory
        /// </summary>
        public bool Mandatory
        {
            get
            {
                return _attributeBean.Mandatory;
            }
        }

        /// <summary>
        /// Gets the primary measure reference.
        /// </summary>
        public string PrimaryMeasureReference
        {
            get
            {
                return _attributeBean.PrimaryMeasureReference;
            }
        }
    }
}