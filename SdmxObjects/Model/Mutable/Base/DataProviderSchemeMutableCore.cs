// -----------------------------------------------------------------------
// <copyright file="DataProviderSchemeMutableCore.cs" company="EUROSTAT">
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
    ///     The data provider scheme mutable core.
    /// </summary>
    [Serializable]
    public class DataProviderSchemeMutableCore :
        ItemSchemeMutableCore<IDataProviderMutableObject, IDataProvider, IDataProviderScheme>, 
        IDataProviderSchemeMutableObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="DataProviderSchemeMutableCore" /> class.
        /// </summary>
        /// <param name="dataProviderScheme">
        ///     The dataProviderScheme.
        /// </param>
        public DataProviderSchemeMutableCore(IDataProviderScheme dataProviderScheme)
            : base(dataProviderScheme)
        {
            foreach (IDataProvider dataProvider in dataProviderScheme.Items)
            {
                this.AddItem(new DataProviderMutableCore(dataProvider));
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataProviderSchemeMutableCore" /> class.
        /// </summary>
        public DataProviderSchemeMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.DataProviderScheme))
        {
        }

        /// <summary>
        ///     Gets the immutable instance.
        /// </summary>
        public override IDataProviderScheme ImmutableInstance
        {
            get
            {
                return new DataProviderSchemeCore(this);
            }
        }

        /// <summary>
        /// Creates the item.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="name">The name.</param>
        /// <returns>The data provider object</returns>
        public override IDataProviderMutableObject CreateItem(string id, string name)
        {
            IDataProviderMutableObject dataProviderMutableCore = new DataProviderMutableCore();
            dataProviderMutableCore.Id = id;
            dataProviderMutableCore.AddName("en", name);
            AddItem(dataProviderMutableCore);
            return dataProviderMutableCore;
        }
    }
}