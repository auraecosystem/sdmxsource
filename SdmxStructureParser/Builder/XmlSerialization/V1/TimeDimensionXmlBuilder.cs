// -----------------------------------------------------------------------
// <copyright file="TimeDimensionXmlBuilder.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxStructureParser.
//     SdmxStructureParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxStructureParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureParser.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V1
{
    using System;

    using log4net;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V10.Structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Util.Objects;

    /// <summary>
    ///     The time dimension xml bean builder.
    /// </summary>
    public class TimeDimensionXmlBuilder : AbstractBuilder, IBuilder<TimeDimensionType, IDimension>
    {
        /// <summary>
        ///     Initializes static members of the <see cref="TimeDimensionXmlBuilder" /> class.
        /// </summary>
        static TimeDimensionXmlBuilder()
        {
            Log = LogManager.GetLogger(typeof(TimeDimensionXmlBuilder));
        }

        /// <summary>
        /// Builds an object of type <see cref="TimeDimensionType" />
        /// </summary>
        /// <param name="buildFrom">The build from.</param>
        /// <returns>The <see cref="TimeDimensionType" />.</returns>
        /// <exception cref="System.ArgumentNullException">The <paramref name="buildFrom"/>   is null.</exception>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validation Exception
        /// </exception>
        public virtual TimeDimensionType Build(IDimension buildFrom)
        {
            if (buildFrom == null)
            {
                throw new ArgumentNullException("buildFrom");
            }

            var builtObj = new TimeDimensionType();

            if (buildFrom.HasCodedRepresentation())
            {
                builtObj.codelist = buildFrom.Representation.Representation.MaintainableReference.MaintainableId;
            }

            if (buildFrom.ConceptRef != null)
            {
                builtObj.concept = ConceptRefUtil.GetConceptId(buildFrom.ConceptRef);
            }

            if (buildFrom.Representation != null && buildFrom.Representation.TextFormat != null)
            {
                var textFormatType = new TextFormatType();
                this.PopulateTextFormatType(textFormatType, buildFrom.Representation.TextFormat);
                builtObj.TextFormat = textFormatType;
            }

            return builtObj;
        }
    }
}