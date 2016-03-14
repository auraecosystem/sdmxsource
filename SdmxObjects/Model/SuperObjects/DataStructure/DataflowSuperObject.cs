// -----------------------------------------------------------------------
// <copyright file="DataflowSuperObject.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

    /// <summary>
    ///     DataflowSuperObject class
    /// </summary>
    /// <seealso cref="MaintainableSuperObject" />
    /// <seealso cref="Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure.IDataflowSuperObject" />
    public class DataflowSuperObject : MaintainableSuperObject, IDataflowSuperObject
    {
        /// <summary>
        ///     The dataflow bean
        /// </summary>
        private readonly IDataflowObject _dataflowBean;

        /// <summary>
        ///     The data structure
        /// </summary>
        private readonly IDataStructureSuperObject _dataStructure;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataflowSuperObject" /> class.
        /// </summary>
        /// <param name="dataflow">The dataflow.</param>
        /// <param name="keyFamily">The key family.</param>
        /// <exception cref="SdmxSemmanticException">DataflowSuperBeanImpl requires DataStructureSuperBean</exception>
        public DataflowSuperObject(IDataflowObject dataflow, IDataStructureSuperObject keyFamily)
            : base(dataflow)
        {
            if (keyFamily == null)
            {
                throw new SdmxSemmanticException("DataflowSuperBeanImpl requires DataStructureSuperBean");
            }

            _dataStructure = keyFamily;
            _dataflowBean = dataflow;
        }

        /// <summary>
        ///     Gets the built from.
        /// </summary>
        /// <value>
        ///     The built from.
        /// </value>
        public new IDataflowObject BuiltFrom
        {
            get
            {
                return _dataflowBean;
            }
        }

        /// <summary>
        ///     Gets a Data Structure for this dataflow.
        /// </summary>
        public IDataStructureSuperObject DataStructure
        {
            get
            {
                return _dataStructure;
            }
        }
    }
}