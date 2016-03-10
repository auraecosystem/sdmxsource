// -----------------------------------------------------------------------
// <copyright file="HierarchyXmlBuilder.cs" company="EUROSTAT">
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
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///     The hierarchy xml hierarchicalCodelist builder.
    /// </summary>
    public class HierarchyXmlBuilder : AbstractBuilder, IBuilder<HierarchyType, IHierarchy>
    {
        /// <summary>
        ///     The code ref xml hierarchicalCodelist builder.
        /// </summary>
        private readonly CodeRefXmlBuilder _codeRefXmlBuilder = new CodeRefXmlBuilder();

        /// <summary>
        ///     The level xml hierarchicalCodelist builder.
        /// </summary>
        private readonly LevelXmlsBuilder _levelXmlBuilder = new LevelXmlsBuilder();

        /// <summary>
        ///     Build <see cref="HierarchyType" /> from <paramref name="buildFrom" />.
        /// </summary>
        /// <param name="buildFrom">
        ///     The build from.
        /// </param>
        /// <returns>
        ///     The <see cref="HierarchyType" /> from <paramref name="buildFrom" /> .
        /// </returns>
        public virtual HierarchyType Build(IHierarchy buildFrom)
        {
            var builtObj = new HierarchyType();
            string str0 = buildFrom.Id;
            if (!string.IsNullOrWhiteSpace(str0))
            {
                builtObj.id = buildFrom.Id;
            }

            builtObj.urn = buildFrom.Urn;

            ICollection<ITextTypeWrapper> collection = buildFrom.Names;
            if (ObjectUtil.ValidCollection(collection))
            {
                builtObj.Name = this.GetTextType(buildFrom.Names);
            }

            ICollection<ITextTypeWrapper> collection1 = buildFrom.Descriptions;
            if (ObjectUtil.ValidCollection(collection1))
            {
                builtObj.Description = this.GetTextType(buildFrom.Descriptions);
            }

            if (this.HasAnnotations(buildFrom))
            {
                builtObj.Annotations = this.GetAnnotationsType(buildFrom);
            }

            IList<IHierarchicalCode> hierarchicalCodeBeans = buildFrom.HierarchicalCodeObjects;
            if (ObjectUtil.ValidCollection(hierarchicalCodeBeans))
            {
                /* foreach */
                foreach (IHierarchicalCode currentCodeRef in hierarchicalCodeBeans)
                {
                    builtObj.CodeRef.Add(this._codeRefXmlBuilder.Build(currentCodeRef));
                }
            }

            if (buildFrom.Level != null)
            {
                this._levelXmlBuilder.BuildList(builtObj, buildFrom.Level);
            }

            return builtObj;
        }
    }
}