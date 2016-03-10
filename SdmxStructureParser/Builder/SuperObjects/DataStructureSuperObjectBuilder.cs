// -----------------------------------------------------------------------
// <copyright file="DataStructureSuperObjectBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.SuperObjects
{
    using System.Collections.Generic;

    using log4net;

    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.DataStructure;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;

    /// <summary>
    ///     DataStructureSuperObjectBuilder
    /// </summary>
    public class DataStructureSuperObjectBuilder : StructureBuilder<IDataStructureSuperObject, IDataStructureObject>
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(DataStructureSuperObjectBuilder));

        // @Autowired
        private readonly AttributeSuperObjectBuilder _attributeSuperObjectBuilder;

        // @Autowired
        private readonly DimensionSuperObjectBuilder _dimensionSuperObjectBuilder;

        // @Autowired
        private readonly PrimaryMeasureSuperObjectBuilder _primaryMeasureSuperObjectBuilder;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataStructureSuperObjectBuilder" /> class.
        /// </summary>
        /// <param name="attributeSuperObjectBuilder">The attribute super object builder.</param>
        /// <param name="dimensionSuperObjectBuilder">The dimension super object builder.</param>
        /// <param name="primaryMeasureSuperObjectBuilder">The primary measure super object builder.</param>
        public DataStructureSuperObjectBuilder(
            AttributeSuperObjectBuilder attributeSuperObjectBuilder, 
            DimensionSuperObjectBuilder dimensionSuperObjectBuilder, 
            PrimaryMeasureSuperObjectBuilder primaryMeasureSuperObjectBuilder)
        {
            _attributeSuperObjectBuilder = attributeSuperObjectBuilder;
            _dimensionSuperObjectBuilder = dimensionSuperObjectBuilder;
            _primaryMeasureSuperObjectBuilder = primaryMeasureSuperObjectBuilder;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataStructureSuperObjectBuilder" /> class.
        /// </summary>
        public DataStructureSuperObjectBuilder()
            : this(
                new AttributeSuperObjectBuilder(), 
                new DimensionSuperObjectBuilder(), 
                new PrimaryMeasureSuperObjectBuilder())
        {
        }

        /**
	 * Build the DataStructure from an KeyFamilyType XML Bean
	 * @param KeyFamilyType the bean to build the DataStructure from
	 */
        public IDataStructureSuperObject Build(
            IDataStructureObject buildFrom, 
            ISdmxObjectRetrievalManager retrievalManager, 
            ISuperObjects existingBeans)
        {
            if (existingBeans == null)
            {
                existingBeans = new SuperObjects();
            }

            _log.Debug("Build KeyFamilySuperBean SuperBean");
            var attributes = new List<IAttributeSuperObject>();
            var dimensions = new List<IDimensionSuperObject>();

            foreach (var dimension in buildFrom.GetDimensions())
            {
                _log.Debug("Build Dimension: " + dimension.Urn);
                dimensions.Add(_dimensionSuperObjectBuilder.Build(dimension, retrievalManager, existingBeans));
            }

            foreach (var attribute in buildFrom.Attributes)
            {
                _log.Debug("Build Attribute: " + attribute.Urn);
                attributes.Add(_attributeSuperObjectBuilder.Build(attribute, retrievalManager, existingBeans));
            }

            IPrimaryMeasureSuperObject primaryMeasure = null;
            if (buildFrom.PrimaryMeasure != null)
            {
                _log.Debug("Build Measure: " + buildFrom.PrimaryMeasure.Urn);
                primaryMeasure = _primaryMeasureSuperObjectBuilder.Build(
                    buildFrom.PrimaryMeasure, 
                    retrievalManager, 
                    existingBeans);
            }

            return new DataStructureSuperObject(buildFrom, dimensions, attributes, primaryMeasure);
        }
    }
}