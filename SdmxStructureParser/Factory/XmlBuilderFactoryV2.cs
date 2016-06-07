// -----------------------------------------------------------------------
// <copyright file="XmlBuilderFactoryV2.cs" company="EUROSTAT">
//   Date Created : 2016-06-02
//   Copyright (c) 2012, 2016 by the European Union. 
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxStructureParser.
// 
//     SdmxStructureParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxStructureParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureParser.  If not, see <http://www.gnu.org/licenses/>.
//     
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Structureparser.Factory
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Message;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V2;

    /// <summary>
    /// A factory for SDMX v2.0 SdmxSource Objects to <c>LINQ2XSD</c> objects
    /// </summary>
    /// <seealso cref="Org.Sdmxsource.Sdmx.Structureparser.Factory.IBuilderFactory" />
    public class XmlBuilderFactoryV2 : IBuilderFactory
    {
        /// <summary>
        /// The _categorised map
        /// </summary>
        private readonly IDictionary<Tuple<Type, Type>, Func<IBuilderFactory, object>> _categorisedMap;

        /// <summary>
        /// The _map
        /// </summary>
        private readonly IDictionary<Tuple<Type, Type>, Func<IBuilderFactory, object>> _map;

        /// <summary>
        /// Initializes a new instance of the <see cref="XmlBuilderFactoryV2"/> class.
        /// </summary>
        public XmlBuilderFactoryV2()
        {
            // To use a proper container or not. At one hand it may clean up the code and another hand it is a library and 
            // will add some dependency that will conflict with user dependencies like log4net does.
            this._map = new Dictionary<Tuple<Type, Type>, Func<IBuilderFactory, object>>
                            {
                                { Tuple.Create(typeof(AttributeType), typeof(IAttributeObject)), builderFactory => new AttributeXmlBuilder() },
                                { Tuple.Create(typeof(CrossSectionalMeasureType), typeof(ICrossSectionalMeasure)), builderFactory => new CrossSectionalMeasureXmlBuilder() },
                                { Tuple.Create(typeof(DimensionType), typeof(IDimension)), builderFactory => new DimensionXmlBuilder() },
                                { Tuple.Create(typeof(GroupType), typeof(IGroup)), builderFactory => new GroupXmlsBuilder() },
                                { Tuple.Create(typeof(PrimaryMeasureType), typeof(IPrimaryMeasure)), builderFactory => new PrimaryMeasureXmlBuilder() },
                                { Tuple.Create(typeof(TimeDimensionType), typeof(IDimension)), builderFactory => new TimeDimensionXmlBuilder() },
                                { Tuple.Create(typeof(OrganisationSchemeType), typeof(IAgencyScheme)), builderFactory => new OrganisationSchemeXmlBuilder(builderFactory.GetBuilder<OrganisationType, IOrganisation>()) },
                                { Tuple.Create(typeof(ConceptType), typeof(IConceptObject)), builderFactory => new ConceptXmlBuilder() },
                                { Tuple.Create(typeof(CodeType), typeof(ICode)), builderFactory => new CodeXmlBuilder() },
                                { Tuple.Create(typeof(ConceptSchemeType), typeof(IConceptSchemeObject)), builderFactory => new ConceptSchemeXmlBuilder(builderFactory.GetBuilder<ConceptType, IConceptObject>()) },
                                { Tuple.Create(typeof(OrganisationType), typeof(IOrganisation)), builderFactory => new OrganisationRoleXmlBuilder() },
                                { Tuple.Create(typeof(OrganisationSchemeType), typeof(IDataConsumerScheme)), builderFactory => new OrganisationSchemeXmlBuilder(builderFactory.GetBuilder<OrganisationType, IOrganisation>()) },
                                { Tuple.Create(typeof(OrganisationSchemeType), typeof(IDataProviderScheme)), builderFactory => new OrganisationSchemeXmlBuilder(builderFactory.GetBuilder<OrganisationType, IOrganisation>()) },
                                { Tuple.Create(typeof(HeaderType), typeof(IHeader)), builderFactory => new StructureHeaderXmlBuilder() },
                                { Tuple.Create(typeof(HierarchicalCodelistType), typeof(IHierarchicalCodelistObject)), builderFactory => new HierarchicalCodelistXmlBuilder() },
                                { Tuple.Create(typeof(MetadataAttributeType), typeof(IMetadataAttributeObject)), builderFactory => new MetadataAttributeXmlBuilder() },
                                { Tuple.Create(typeof(ReportStructureType), typeof(IReportStructure)), builderFactory => new ReportStructureXmlBuilder(builderFactory.GetBuilder<MetadataAttributeType, IMetadataAttributeObject>()) },
                                { Tuple.Create(typeof(MetadataStructureDefinitionType), typeof(IMetadataStructureDefinitionObject)), builderFactory => new MetadataStructureDefinitionXmlsBuilder(builderFactory.GetBuilder<ReportStructureType, IReportStructure>()) },
                                { Tuple.Create(typeof(OrganisationSchemeType), typeof(IOrganisationUnitSchemeObject)), builderFactory => new OrganisationSchemeXmlBuilder(builderFactory.GetBuilder<OrganisationType, IOrganisation>()) },
                                { Tuple.Create(typeof(ProcessType), typeof(IProcessObject)), builderFactory => new ProcessXmlBuilder() },
                                { Tuple.Create(typeof(ReportingTaxonomyType), typeof(IReportingTaxonomyObject)), builderFactory => new ReportingTaxonomyXmlBuilder() },
                                { Tuple.Create(typeof(StructureSetType), typeof(IStructureSetObject)), builderFactory => new StructureSetXmlBuilder() },
                                { Tuple.Create(typeof(KeyFamilyType), typeof(IDataStructureObject)), builderFactory => new DataStructureXmlBuilder(builderFactory) },
                                { Tuple.Create(typeof(CodeListType), typeof(ICodelistObject)), builderFactory => new CodelistXmlBuilder(builderFactory.GetBuilder<CodeType, ICode>()) }, 
                            };

            this._categorisedMap = new Dictionary<Tuple<Type, Type>, Func<IBuilderFactory, object>>
                                       {
                                           { Tuple.Create(typeof(DataflowType), typeof(IDataflowObject)), builderFactory => new DataflowXmlBuilder() },
                                           { Tuple.Create(typeof(MetadataflowType), typeof(IMetadataFlow)), builderFactory => new MetadataflowXmlBuilder() },
                                           { Tuple.Create(typeof(CategorySchemeType), typeof(ICategorySchemeObject)), builderFactory => new CategorySchemeXmlBuilder() }
                                       };
        }

        /// <summary>
        /// Gets an instance of a builder which builds a <typeparamref name="TTarget" /> object from a <typeparamref name="TSource" /> object
        /// </summary>
        /// <typeparam name="TTarget">The target type</typeparam>
        /// <typeparam name="TSource">The source type</typeparam>
        /// <returns>
        /// A builder which builds a <typeparamref name="TTarget" /> object from a <typeparamref name="TSource" /> object
        /// </returns>
        public IBuilder<TTarget, TSource> GetBuilder<TTarget, TSource>()
        {
            var sourceType = typeof(TSource);
            var targetType = typeof(TTarget);
            Func<IBuilderFactory, object> builder;
            if (this._map.TryGetValue(Tuple.Create(targetType, sourceType), out builder))
            {
                return (IBuilder<TTarget, TSource>)builder(this);
            }

            throw new NotImplementedException(string.Format(CultureInfo.InvariantCulture, "Could not find an implementation for IBuilder<{1}, {0}>", sourceType, targetType));
        }

        /// <summary>
        /// Gets an instance of a categorized builder which builds a <typeparamref name="TTarget" /> object from a <typeparamref name="TSource" /> object
        /// </summary>
        /// <typeparam name="TTarget">The type of the target.</typeparam>
        /// <typeparam name="TSource">The type of the source.</typeparam>
        /// <returns>
        /// A builder which builds a <typeparamref name="TTarget" /> object from a <typeparamref name="TSource" /> object and a set of categorizations.
        /// </returns>
        public ICategorisedBuilder<TTarget, TSource> GetCategorisedBuilder<TTarget, TSource>()
        {
            var sourceType = typeof(TSource);
            var targetType = typeof(TTarget);
            Func<IBuilderFactory, object> builder;
            if (this._categorisedMap.TryGetValue(Tuple.Create(targetType, sourceType), out builder))
            {
                return (ICategorisedBuilder<TTarget, TSource>)builder(this);
            }

            throw new NotImplementedException(string.Format(CultureInfo.InvariantCulture, "Could not find an implementation for ICategorisedBuilder<{1}, {0}>", sourceType, targetType));
        }

        /// <summary>
        /// Registers the specified builder.
        /// </summary>
        /// <typeparam name="TTarget">The type of the target.</typeparam>
        /// <typeparam name="TSource">The type of the source.</typeparam>
        /// <param name="builder">The builder.</param>
        /// <exception cref="System.ArgumentNullException">The <paramref name="builder"/> is null.</exception>
        public void Register<TTarget, TSource>(Func<IBuilderFactory, object> builder)
        {
            if (builder == null)
            {
                throw new ArgumentNullException("builder");
            }

            var key = Tuple.Create(typeof(TTarget), typeof(TSource));
            this._map[key] = builder;
        }

        /// <summary>
        /// Registers the specified builder.
        /// </summary>
        /// <typeparam name="TTarget">The type of the target.</typeparam>
        /// <typeparam name="TSource">The type of the source.</typeparam>
        /// <param name="builder">The builder.</param>
        /// <exception cref="System.ArgumentNullException">The <paramref name="builder"/> is null.</exception>
        public void RegisterCategorised<TTarget, TSource>(Func<IBuilderFactory, object> builder)
        {
            if (builder == null)
            {
                throw new ArgumentNullException("builder");
            }

            var key = Tuple.Create(typeof(TTarget), typeof(TSource));
            this._categorisedMap[key] = builder;
        }
    }
}
