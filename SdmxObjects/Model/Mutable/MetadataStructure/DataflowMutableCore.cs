// -----------------------------------------------------------------------
// <copyright file="DataflowMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.MetadataStructure
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.DataStructure;

    /// <summary>
    ///     The dataflow mutable core.
    /// </summary>
    [Serializable]
    public class DataflowMutableCore : MaintainableMutableCore<IDataflowObject>, IDataflowMutableObject
    {
        /// <summary>
        ///     The key family ref.
        /// </summary>
        private IStructureReference dataStructureReference;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataflowMutableCore" /> class.
        /// </summary>
        public DataflowMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dataflow))
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataflowMutableCore"/> class.
        /// </summary>
        /// <param name="dataStructure">The data structure.</param>
        public DataflowMutableCore(IDataStructureObject dataStructure)
            : base(dataStructure)
        {
            this.StructureType = SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dataflow);
            this.dataStructureReference = dataStructure.AsReference;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataflowMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The obj target.
        /// </param>
        public DataflowMutableCore(IDataflowObject objTarget)
            : base(objTarget)
        {
            if (objTarget.DataStructureRef != null)
            {
                this.dataStructureReference = objTarget.DataStructureRef.CreateMutableInstance();
            }
        }

        /// <summary>
        ///     Gets or sets the data structure ref.
        /// </summary>
        public virtual IStructureReference DataStructureRef
        {
            get
            {
                return this.dataStructureReference;
            }

            set
            {
                this.dataStructureReference = value;
            }
        }

        /// <summary>
        ///     Gets the immutable instance.
        /// </summary>
        public override IDataflowObject ImmutableInstance
        {
            get
            {
                return new DataflowObjectCore(this);
            }
        }
    }
}