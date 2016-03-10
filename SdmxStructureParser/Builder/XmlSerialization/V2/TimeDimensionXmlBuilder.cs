// -----------------------------------------------------------------------
// <copyright file="TimeDimensionXmlBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V2
{
    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    ///     The time dimension xml bean builder.
    /// </summary>
    public class TimeDimensionXmlBuilder : AbstractBuilder, IBuilder<TimeDimensionType, IDimension>
    {
        /// <summary>
        ///     Build <see cref="StructureSetType" /> from <paramref name="buildFrom" />.
        /// </summary>
        /// <param name="buildFrom">
        ///     The source SDMX Object.
        /// </param>
        /// <returns>
        ///     The <see cref="StructureSetType" /> from <paramref name="buildFrom" /> .
        /// </returns>
        public virtual TimeDimensionType Build(IDimension buildFrom)
        {
            var builtObj = new TimeDimensionType();

            if (this.HasAnnotations(buildFrom))
            {
                builtObj.Annotations = this.GetAnnotationsType(buildFrom);
            }

            if (buildFrom.HasCodedRepresentation())
            {
                IMaintainableRefObject maintRef = buildFrom.Representation.Representation.MaintainableReference;
                string value2 = maintRef.MaintainableId;
                if (!string.IsNullOrWhiteSpace(value2))
                {
                    builtObj.codelist = maintRef.MaintainableId;
                }

                string value1 = maintRef.AgencyId;
                if (!string.IsNullOrWhiteSpace(value1))
                {
                    builtObj.codelistAgency = maintRef.AgencyId;
                }

                string value = maintRef.Version;
                if (!string.IsNullOrWhiteSpace(value))
                {
                    builtObj.codelistVersion = maintRef.Version;
                }
            }

            if (buildFrom.ConceptRef != null)
            {
                IMaintainableRefObject maintRef0 = buildFrom.ConceptRef.MaintainableReference;

                string value3 = maintRef0.AgencyId;
                if (!string.IsNullOrWhiteSpace(value3))
                {
                    builtObj.conceptSchemeAgency = maintRef0.AgencyId;
                }

                string value1 = maintRef0.MaintainableId;
                if (!string.IsNullOrWhiteSpace(value1))
                {
                    builtObj.conceptSchemeRef = maintRef0.MaintainableId;
                }

                string value = buildFrom.ConceptRef.ChildReference.Id;
                if (!string.IsNullOrWhiteSpace(value))
                {
                    builtObj.conceptRef = buildFrom.ConceptRef.ChildReference.Id;
                }

                string value2 = maintRef0.Version;
                if (!string.IsNullOrWhiteSpace(value2))
                {
                    builtObj.conceptVersion = maintRef0.Version;
                }

                if (buildFrom.Representation != null && buildFrom.Representation.TextFormat != null)
                {
                    var textFormatType = new TextFormatType();
                    this.PopulateTextFormatType(textFormatType, buildFrom.Representation.TextFormat);
                    builtObj.TextFormat = textFormatType;
                }
            }

            return builtObj;
        }
    }
}