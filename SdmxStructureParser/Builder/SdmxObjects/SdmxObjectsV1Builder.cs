// -----------------------------------------------------------------------
// <copyright file="SdmxObjectsV1Builder.cs" company="EUROSTAT">
//   Date Created : 2016-03-15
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.SdmxObjects
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V10.message;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V10.Structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;

    using StructureType = Org.Sdmx.Resources.SdmxMl.Schemas.V10.message.StructureType;

    /// <summary>
    ///     The sdmx beans v 1 builder.
    /// </summary>
    public class SdmxObjectsV1Builder : AbstractSdmxObjectsBuilder, IBuilder<ISdmxObjects, Structure>
    {
        /// <summary>
        ///     Builds an <see cref="ISdmxObjects" /> object from the specified <paramref name="structuresDoc" />
        /// </summary>
        /// <param name="structuresDoc">
        ///     An <see cref="Structure" /> to build the output object from
        /// </param>
        /// <returns>
        ///     an <see cref="ISdmxObjects" /> object from the specified <paramref name="structuresDoc" />
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="structuresDoc"/> is <see langword="null" />.</exception>
        /// <exception cref="MaintainableObjectException">Maintainable parsing error</exception>
        public virtual ISdmxObjects Build(Structure structuresDoc)
        {
            if (structuresDoc == null)
            {
                throw new ArgumentNullException("structuresDoc");
            }

            var urns = new HashSet<Uri>();
            StructureType structures = structuresDoc.Content;
            var beans = new SdmxObjectsImpl(new HeaderImpl(structures.Header));

            this.BuildCodelists(structures, beans, urns);

            this.BuildConcepts(structures, beans, urns);

            this.BuildKeyfamilies(structures, beans, urns);

            return beans;
        }

        /// <summary>
        /// Builds the key families.
        /// </summary>
        /// <param name="structures">The structures.</param>
        /// <param name="beans">The beans.</param>
        /// <param name="urns">The urns.</param>
        /// <exception cref="MaintainableObjectException">Maintainable parsing error</exception>
        private void BuildKeyfamilies(StructureType structures, ISdmxObjects beans, ISet<Uri> urns)
        {
            if (structures.KeyFamilies != null && structures.KeyFamilies.KeyFamily != null)
            {
                foreach (KeyFamilyType currentType2 in structures.KeyFamilies.KeyFamily)
                {
                    try
                    {
                        this.AddIfNotDuplicateURN(beans, urns, new DataStructureObjectCore(currentType2));
                    }
                    catch (Exception th3)
                    {
                        throw new MaintainableObjectException(th3, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dsd), currentType2.agency, currentType2.id, currentType2.version);
                    }
                }
            }
        }

        /// <summary>
        /// Builds the concepts.
        /// </summary>
        /// <param name="structures">The structures.</param>
        /// <param name="beans">The beans.</param>
        /// <param name="urns">The urns.</param>
        /// <exception cref="MaintainableObjectException">Maintainable parsing error</exception>
        private void BuildConcepts(StructureType structures, ISdmxObjects beans, ISet<Uri> urns)
        {
            IDictionary<string, IList<ConceptType>> conceptAgencyMap = new Dictionary<string, IList<ConceptType>>();
            if (structures.Concepts != null && structures.Concepts.Concept != null)
            {
                foreach (ConceptType currentType0 in structures.Concepts.Concept)
                {
                    IList<ConceptType> concepts;
                    if (!conceptAgencyMap.TryGetValue(currentType0.agency, out concepts))
                    {
                        concepts = new List<ConceptType>();
                        conceptAgencyMap.Add(currentType0.agency, concepts);
                    }

                    concepts.Add(currentType0);
                }
            }

            foreach (KeyValuePair<string, IList<ConceptType>> currentConceptAgency in conceptAgencyMap)
            {
                try
                {
                    this.AddIfNotDuplicateURN(beans, urns, new ConceptSchemeObjectCore(currentConceptAgency.Key, currentConceptAgency.Value));
                }
                catch (Exception th1)
                {
                    throw new MaintainableObjectException(
                        th1, 
                        SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ConceptScheme), 
                        currentConceptAgency.Key, 
                        ConceptSchemeObject.DefaultSchemeId, 
                        ConceptSchemeObject.DefaultSchemeVersion);
                }
            }
        }

        /// <summary>
        /// Builds the codelists.
        /// </summary>
        /// <param name="structures">The structures.</param>
        /// <param name="beans">The beans.</param>
        /// <param name="urns">The urns.</param>
        /// <exception cref="MaintainableObjectException">Maintainable parsing error</exception>
        private void BuildCodelists(StructureType structures, ISdmxObjects beans, ISet<Uri> urns)
        {
            if (structures.CodeLists != null && structures.CodeLists.CodeList != null)
            {
                foreach (CodeListType currentType in structures.CodeLists.CodeList)
                {
                    try
                    {
                        this.AddIfNotDuplicateURN(beans, urns, new CodelistObjectCore(currentType));
                    }
                    catch (Exception th)
                    {
                        throw new MaintainableObjectException(th, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CodeList), currentType.agency, currentType.id, currentType.version);
                    }
                }
            }
        }
    }
}