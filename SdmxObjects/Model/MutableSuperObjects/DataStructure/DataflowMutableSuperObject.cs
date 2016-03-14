// -----------------------------------------------------------------------
// <copyright file="DataflowMutableSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.DataStructure
{
    using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base;

    /// <summary>
    ///     DataflowMutableSuperObject class
    /// </summary>
    public class DataflowMutableSuperObject : MaintainableMutableSuperObject, IDataflowMutableSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="DataflowMutableSuperObject" /> class.
        /// </summary>
        /// <param name="dataflow">The dataflow.</param>
        public DataflowMutableSuperObject(IDataflowSuperObject dataflow)
            : base(dataflow)
        {
            if (dataflow.DataStructure != null)
            {
                this.DataStructure = new DataStructureMutableSuperObject(dataflow.DataStructure);
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataflowMutableSuperObject" /> class.
        /// </summary>
        public DataflowMutableSuperObject()
        {
        }

        /// <summary>
        /// Gets or sets the data structure.
        /// </summary>
        public IDataStructureMutableSuperObject DataStructure { get; set; }
    }
}