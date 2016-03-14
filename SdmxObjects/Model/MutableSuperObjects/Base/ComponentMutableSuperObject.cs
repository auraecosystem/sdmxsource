// -----------------------------------------------------------------------
// <copyright file="ComponentMutableSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base
{
    using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Codelist;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.ConceptScheme;

    /// <summary>
    /// The ComponentMutableSuperObject class
    /// </summary>
    public abstract class ComponentMutableSuperObject : IdentifiableMutableObject, IComponentMutableSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ComponentMutableSuperObject" /> class.
        /// </summary>
        /// <param name="componentBean">The component bean.</param>
        public ComponentMutableSuperObject(IComponentSuperObject componentBean)
            : base(componentBean)
        {
            if (componentBean.GetCodelist(false) != null)
            {
                CodelistObject = new CodelistMutableSuperObject(componentBean.GetCodelist(false));
            }

            if (componentBean.Concept != null)
            {
                ConceptSuperObject = new ConceptMutableSuperObject(componentBean.Concept);
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ComponentMutableSuperObject" /> class.
        /// </summary>
        public ComponentMutableSuperObject()
        {
        }

        /// <summary>
        /// Gets or sets the codelist object.
        /// </summary>
        public ICodelistMutableSuperObject CodelistObject { get; set; }

        /// <summary>
        /// Gets or sets the concept object base.
        /// </summary>
        public IConceptMutableSuperObject ConceptSuperObject { get; set; }
    }
}