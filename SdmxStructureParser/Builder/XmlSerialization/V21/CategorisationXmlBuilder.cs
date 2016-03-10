// -----------------------------------------------------------------------
// <copyright file="CategorisationXmlBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21
{
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21.Assemblers;

    /// <summary>
    ///     The categorisation xml bean builder.
    /// </summary>
    public class CategorisationXmlBuilder : MaintainableAssembler, IBuilder<CategorisationType, ICategorisationObject>
    {
        /// <summary>
        ///     The build.
        /// </summary>
        /// <param name="buildFrom">
        ///     The build from.
        /// </param>
        /// <returns>
        ///     The <see cref="CategorisationType" />.
        /// </returns>
        public virtual CategorisationType Build(ICategorisationObject buildFrom)
        {
            var returnType = new CategorisationType();

            this.AssembleMaintainable(returnType, buildFrom);
            if (buildFrom.StructureReference != null)
            {
                var objRefType = new ObjectReferenceType();
                returnType.Source = objRefType;
                var objectRefType = new ObjectRefType();
                objRefType.SetTypedRef(objectRefType);
                this.SetReference(objectRefType, buildFrom.StructureReference);
            }

            if (buildFrom.CategoryReference != null)
            {
                var catRefType = new CategoryReferenceType();
                returnType.Target = catRefType;
                var categoryRefType = new CategoryRefType();
                catRefType.SetTypedRef(categoryRefType);
                this.SetReference(categoryRefType, buildFrom.CategoryReference);
            }

            return returnType;
        }
    }
}