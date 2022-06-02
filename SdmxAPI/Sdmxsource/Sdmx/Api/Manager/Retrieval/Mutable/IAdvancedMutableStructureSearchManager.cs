// -----------------------------------------------------------------------
// <copyright file="IAdvancedMutableStructureSearchManager.cs" company="EUROSTAT">
//   Date Created : 2013-06-11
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
namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Mutable
{
    using System;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex;

    /// <summary>
    ///     Implementations of this interface are able to process a complex structure query and return the
    ///     <see cref="IMutableObjects" /> containing <see cref="IMaintainableMutableObject" /> which correspond to the query
    ///     parameters
    /// </summary>
    [Obsolete("After migrating to MSDB 7.0 this is replaced by ICommonSdmxObjectRetrievalManager & ICommonSdmxObjectRetrievalManagerSoap20.")]
    public interface IAdvancedMutableStructureSearchManager
    {
        /// <summary>
        ///     Process the specified <paramref name="structureQuery" /> returning an <see cref="IMutableObjects" /> container
        ///     which contains the Maintainable Structure hat correspond to the <paramref name="structureQuery" /> query
        ///     parameters.
        /// </summary>
        /// <param name="structureQuery">
        ///     The structure query.
        /// </param>
        /// <returns>
        ///     The <see cref="IMutableObjects" />.
        /// </returns>
        IMutableObjects GetMaintainables(IComplexStructureQuery structureQuery);
    }
}