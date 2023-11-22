// -----------------------------------------------------------------------
// <copyright file="IConstrainedDataKeyMutableObject.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;

    #endregion

    /// <summary>
    ///     The ConstrainedDataKeyMutableObject interface.
    /// </summary>
    public interface IConstrainedDataKeyMutableObject : IMutableObject
    {
        /// <summary>
        ///     Gets the key values.
        /// </summary>
        IList<IKeyValue> KeyValues { get; }

        /// <summary>
        ///     Adds the specified key value.
        /// </summary>
        /// <param name="keyvalue">
        ///     The key value.
        /// </param>
        void AddKeyValue(IConstrainedKeyValue keyvalue);

        /// <summary>
        ///  Get Component Values
        /// </summary>
        IList<IConstrainedKeyValue> ComponentValues { get; set; }

        /// <summary>
        ///  Adds a Component Value
        /// </summary>
        /// <param name="componentValue"></param>
        void AddComponentValues(IConstrainedKeyValue componentValue);

        /// <summary>
        ///   Property Valid From
        /// </summary>
        string ValidFrom { get; set; }

        /// <summary>
        ///   Property Valid To
        /// </summary>
        string ValidTo { get; set; }

        /// <summary>
        ///  Returns the list of constrainted key values
        /// </summary>
        List<IConstrainedKeyValue> ConstrainedKeyValues { get; }

    }
}