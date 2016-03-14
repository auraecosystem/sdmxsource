// -----------------------------------------------------------------------
// <copyright file="ConceptMutableSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.ConceptScheme
{
    using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base;

    /// <summary>
    /// The ConceptMutableSuperObject class
    /// </summary>
    /// <seealso cref="Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base.NameableMutableSuperObject" />
    /// <seealso cref="Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.ConceptScheme.IConceptMutableSuperObject" />
    public class ConceptMutableSuperObject : NameableMutableSuperObject, IConceptMutableSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ConceptMutableSuperObject" /> class.
        /// </summary>
        /// <param name="concept">The concept.</param>
        public ConceptMutableSuperObject(IConceptSuperObject concept)
            : base(concept)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ConceptMutableSuperObject" /> class.
        /// </summary>
        public ConceptMutableSuperObject()
        {
        }
    }
}