// -----------------------------------------------------------------------
// <copyright file="PrimaryMeasureSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.DataStructure
{
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

    /// <summary>
    ///     PrimaryMeasureSuperObject class
    /// </summary>
    public class PrimaryMeasureSuperObject : ComponentSuperObject, IPrimaryMeasureSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="PrimaryMeasureSuperObject" /> class.
        /// </summary>
        /// <param name="primaryMeasureBean">The primary measure bean.</param>
        /// <param name="codelistBean">The codelist bean.</param>
        /// <param name="conceptSuperBean">The concept super bean.</param>
        public PrimaryMeasureSuperObject(
            IPrimaryMeasure primaryMeasureBean, 
            ICodelistSuperObject codelistBean, 
            IConceptSuperObject conceptSuperBean)
            : base(primaryMeasureBean, codelistBean, conceptSuperBean)
        {
        }
    }
}