// -----------------------------------------------------------------------
// <copyright file="GroupXmlsBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V1
{
    using System.Collections.Generic;

    using log4net;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V10.Structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///     The group xml beans builder.
    /// </summary>
    public class GroupXmlsBuilder : AbstractBuilder, IBuilder<GroupType, IGroup>
    {
        /// <summary>
        ///     Initializes static members of the <see cref="GroupXmlsBuilder" /> class.
        /// </summary>
        static GroupXmlsBuilder()
        {
            Log = LogManager.GetLogger(typeof(GroupXmlsBuilder));
        }

        /// <summary>
        ///     The build.
        /// </summary>
        /// <param name="buildFrom">
        ///     The build from.
        /// </param>
        /// <returns>
        ///     The <see cref="GroupType" />.
        /// </returns>
        public virtual GroupType Build(IGroup buildFrom)
        {
            var builtObj = new GroupType();
            string str0 = buildFrom.Id;
            if (!string.IsNullOrWhiteSpace(str0))
            {
                builtObj.id = buildFrom.Id;
            }

            if (this.HasAnnotations(buildFrom))
            {
                builtObj.Annotations = this.GetAnnotationsType(buildFrom);
            }

            IList<string> dimensionRefs = buildFrom.DimensionRefs;
            if (ObjectUtil.ValidCollection(dimensionRefs))
            {
                foreach (string dimensionRef in dimensionRefs)
                {
                    builtObj.DimensionRef.Add(dimensionRef);
                }
            }

            return builtObj;
        }
    }
}