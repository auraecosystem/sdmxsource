// -----------------------------------------------------------------------
// <copyright file="ICommonSdmxObjectRetrievalManagerSoap20.cs" company="EUROSTAT">
//   Date Created : 2022-05-12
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

namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval
{
    using System.Security.Principal;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Common;

    /// <summary>
    /// Replaces the IAuthMutableStructureSearchManager.RetrieveStructures method from sdmxextension.
    /// Used only for SOAP 2.0 requests - until end of support.
    /// </summary>
    public interface ICommonSdmxObjectRetrievalManagerSoap20
    {
        /// <summary>
        /// Retrieves all structures that match the given query parameters.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="principal">The principal of the request.</param>
        /// <returns></returns>
        ISdmxObjects RetrieveStructures(ISoap20CommonStructureQuery query, IPrincipal principal);
    }
}
