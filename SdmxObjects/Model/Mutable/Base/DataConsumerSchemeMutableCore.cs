// -----------------------------------------------------------------------
// <copyright file="DataConsumerSchemeMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;

    /// <summary>
    ///     The data consumer scheme mutable core.
    /// </summary>
    [Serializable]
    public class DataConsumerSchemeMutableCore :
        ItemSchemeMutableCore<IDataConsumerMutableObject, IDataConsumer, IDataConsumerScheme>, 
        IDataConsumerSchemeMutableObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="DataConsumerSchemeMutableCore" /> class.
        /// </summary>
        /// <param name="dataConsumerScheme">
        ///     The dataConsumerScheme.
        /// </param>
        public DataConsumerSchemeMutableCore(IDataConsumerScheme dataConsumerScheme)
            : base(dataConsumerScheme)
        {
            foreach (IDataConsumer idataConsumer in dataConsumerScheme.Items)
            {
                this.AddItem(new DataConsumerMutableCore(idataConsumer));
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataConsumerSchemeMutableCore" /> class.
        /// </summary>
        public DataConsumerSchemeMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.DataConsumerScheme))
        {
        }

        /// <summary>
        ///     Gets the immutable instance.
        /// </summary>
        public override IDataConsumerScheme ImmutableInstance
        {
            get
            {
                return new DataConsumerSchemeCore(this);
            }
        }

        /// <summary>
        /// Creates the item.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="name">The name.</param>
        /// <returns>The data consumer.</returns>
        public override IDataConsumerMutableObject CreateItem(string id, string name)
        {
            IDataConsumerMutableObject consumerMutableCore = new DataConsumerMutableCore();
            consumerMutableCore.Id = id;
            consumerMutableCore.AddName("en", name);
            AddItem(consumerMutableCore);
            return consumerMutableCore;
        }
    }
}