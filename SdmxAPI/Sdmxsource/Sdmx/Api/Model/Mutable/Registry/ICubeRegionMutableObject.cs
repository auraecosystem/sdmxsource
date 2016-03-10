// -----------------------------------------------------------------------
// <copyright file="ICubeRegionMutableObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The CubeRegionMutableObject interface.
    /// </summary>
    public interface ICubeRegionMutableObject : IMutableObject
    {
        /// <summary>
        ///     Gets the attribute values.
        /// </summary>
        IList<IKeyValuesMutable> AttributeValues { get; }

        /// <summary>
        ///     Gets the key values.
        /// </summary>
        IList<IKeyValuesMutable> KeyValues { get; }

        /// <summary>
        ///     The add attribute value.
        /// </summary>
        /// <param name="attvalue">
        ///     The attribute value.
        /// </param>
        void AddAttributeValue(IKeyValuesMutable attvalue);

        /// <summary>
        ///     The add key value.
        /// </summary>
        /// <param name="keyvalue">
        ///     The key value.
        /// </param>
        void AddKeyValue(IKeyValuesMutable keyvalue);
    }
}