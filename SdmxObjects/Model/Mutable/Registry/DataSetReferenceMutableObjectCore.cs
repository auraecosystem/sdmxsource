// -----------------------------------------------------------------------
// <copyright file="DataSetReferenceMutableObjectCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Registry
{
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    /// <summary>
    ///  The data set reference class
    /// </summary>
    public class DataSetReferenceMutableObjectCore : MutableCore, IDataSetReferenceMutableObject
    {
        /// <summary>
        /// The data provider reference
        /// </summary>
        private IStructureReference dataProviderRef;

        /// <summary>
        /// The dataset identifier
        /// </summary>
        private string datasetId;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataSetReferenceMutableObjectCore"/> class.
        /// </summary>
        public DataSetReferenceMutableObjectCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.DatasetReference))
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataSetReferenceMutableObjectCore"/> class.
        /// </summary>
        /// <param name="createdFrom">The created from.</param>
        public DataSetReferenceMutableObjectCore(IDataSetReference createdFrom)
            : base(createdFrom)
        {
            if (createdFrom.DataProviderReference != null)
            {
                this.dataProviderRef = new StructureReferenceImpl(createdFrom.DataProviderReference.TargetUrn);
            }

            this.datasetId = createdFrom.DatasetId;
        }

        /// <summary>
        /// Gets or sets the data provider reference.
        /// </summary>
        /// <value>
        /// The data provider reference.
        /// </value>
        public IStructureReference DataProviderReference
        {
            get
            {
                return dataProviderRef;
            }

            set
            {
                dataProviderRef = value;
            }
        }

        /// <summary>
        /// Gets or sets the dataset identifier.
        /// </summary>
        /// <value>
        /// The dataset identifier.
        /// </value>
        public string DatasetId
        {
            get
            {
                return datasetId;
            }

            set
            {
                datasetId = value;
            }
        }
    }
}