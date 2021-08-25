// -----------------------------------------------------------------------
// <copyright file="IRestAvailableConstraintQuery.cs" company="EUROSTAT">
//   Date Created : 2018-04-26
//   Copyright (c) 2018 by the European Union. 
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

namespace Org.Sdmxsource.Sdmx.Api.Model.Query
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    /// REST query interface for dynamic constraints. TODO name might change Jus
    /// </summary>
    public interface IRestAvailableConstraintQuery
    {
        /// <summary>
        ///     Gets the end date to  the data from, or null if undefined
        /// </summary>
        ISdmxDate EndPeriod { get; }

        /// <summary>
        ///     Gets the dataflow reference
        /// </summary>
        IStructureReference FlowRef { get; }

        /// <summary>
        ///     Gets the data provider reference, or null if ALL. TODO might not be needed 
        /// </summary>
        IStructureReference ProviderRef { get; }
        
        /// <summary>
        ///     Gets the list of dimension code id filters, in the same order as the dimensions are defined by the DataStructure
        /// </summary>
        IList<ISet<string>> QueryList { get; }
        
        /// <summary>
        ///     Gets a String representation of this query, in SDMX REST format starting from Data/.
        ///     <example>
        ///         Example <c>dyunamiconstraint/ACY,FLOW,1.0/M.Q+P....L/ALL?detail=seriesKeysOnly</c>
        ///     </example>
        /// </summary>
        string RestQuery { get; }

        /// <summary>
        ///     Gets the start date to  the data from, or null if undefined
        /// </summary>
        ISdmxDate StartPeriod { get; }

        /// <summary>
        ///     Gets the updated after date to  the data from, or null if undefined
        /// </summary>
        ISdmxDate UpdatedAfter { get; }

        /// <summary>
        ///     Gets the specific structure reference if reference is specified
        /// </summary>
        SdmxStructureType SpecificStructureReference { get; }

        /// <summary>
        /// Gets the component identifiers.
        /// </summary>
        /// <value>
        /// The component identifier.
        /// </value>
        IList<string> ComponentIds { get; }

        /// <summary>
        /// The mmode (TODO Parameter name might change) of the query
        /// </summary>
        AvailableConstraintQueryMode Mode { get; }

        // SDMX REST 2.0 additions
        /// <summary>
        /// Allow multiple <see cref="IStructureReference"/>s.
        /// </summary>
        IStructureReferenceIterator StartFlowRefIterator();

        /// <summary>
        /// The query metadata
        /// </summary>
        IObjectQueryMetadata QueryMetadata { get; }

        /// <summary>
        /// A collection of filters for the components
        /// </summary>
        IList<ComponentFilter> ComponentFilters { get; }

        /// <summary>
        /// The context of the query
        /// </summary>
        SdmxStructureType Context { get; }
    }
}