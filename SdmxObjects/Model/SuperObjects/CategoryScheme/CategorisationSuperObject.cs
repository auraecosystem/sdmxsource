// -----------------------------------------------------------------------
// <copyright file="CategorisationSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.CategoryScheme
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.CategoryScheme;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

    /// <summary>
    ///     CategorisationSuperObject class
    /// </summary>
    public class CategorisationSuperObject : MaintainableSuperObject, ICategorisationSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="CategorisationSuperObject" /> class.
        /// </summary>
        /// <param name="categorisation">The categorisation.</param>
        /// <param name="retMan">The ret man.</param>
        public CategorisationSuperObject(ICategorisationObject categorisation, IIdentifiableRetrievalManager retMan)
            : base(categorisation)
        {
            Category = retMan.GetIdentifiableObject<ICategoryObject>(categorisation.CategoryReference);
            Structure = retMan.GetIdentifiableObject(categorisation.StructureReference);

            if (Structure == null)
            {
                throw new CrossReferenceException(categorisation.StructureReference);
            }

            if (Category == null)
            {
                throw new CrossReferenceException(categorisation.CategoryReference);
            }
        }

        /// <summary>
        /// Gets the built from.
        /// </summary>
        /// <value>
        /// The built from.
        /// </value>
        public new ICategorisationObject BuiltFrom { get; private set; }

        /// <summary>
        /// Gets the category that is categorising the structure - this can not be null
        /// </summary>
        public ICategoryObject Category { get; private set; }

        /// <summary>
        /// Gets the composite objects that were used to build this object base.
        /// </summary>
        /// <value>
        /// The composite objects.
        /// </value>
        public new ISet<IMaintainableObject> CompositeObjects
        {
            get
            {
                var returnSet = base.CompositeObjects;
                returnSet.Add(BuiltFrom);
                returnSet.Add(Structure.MaintainableParent);
                returnSet.Add(Category.MaintainableParent);
                return returnSet;
            }
        }

        /// <summary>
        /// Gets a the structure that this is categorising - this can not be null
        /// </summary>
        public IIdentifiableObject Structure { get; private set; }
    }
}