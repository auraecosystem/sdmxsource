// -----------------------------------------------------------------------
// <copyright file="DataQueryV2Impl.cs" company="EUROSTAT">
//   Date Created : 2021-09-09
//   Copyright (c) 2012, 2021 by the European Union.
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxObjects.
// 
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
// 
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Extension;
    using Org.Sdmxsource.Util.Extensions;

    /// <summary>
    /// The data query implementation for SDMX REST 2.0
    /// </summary>
    public class DataQueryV2Impl : DataQueryImpl, IDataQueryV2
    {
        private readonly int? _limit;
        private readonly int? _offset;
        private readonly IList<SortFilter> _sortFilters;

        /// <summary>
        /// Initializes a new instance of the class <see cref="DataQueryV2Impl"/>.
        /// See base constructor
        /// </summary>
        /// <param name="dataQuery">The data query.</param>
        /// <param name="retrievalManager">The retrieval manager.</param>
        /// <param name="applyContentConstraints">The apply contentConstraints flag.</param>
        /// <exception cref="SdmxNoResultsException">See base constructor.</exception>
        /// <exception cref="SdmxSemmanticException">See base constructor.</exception>
        /// <exception cref="ArgumentNullException">See base constructor.</exception>
        public DataQueryV2Impl(IRestDataQueryV2 dataQuery, ISdmxObjectRetrievalManager retrievalManager, bool applyContentConstraints = false)
            : base(dataQuery, retrievalManager, applyContentConstraints)
        {
            this.DataQuery = dataQuery;
            this._limit = dataQuery.Limit;
            this._offset = dataQuery.OffSet;
            this._sortFilters = dataQuery.SortFilters;
        }

        /// <summary>
        /// The data query
        /// </summary>
        public IRestDataQueryV2 DataQuery { get; }

        /// <inheritdoc />
        public IList<ComponentFilter> ComponentFilters => this.DataQuery.ComponentFilters;

        /// <inheritdoc />
        public IDataQueryIterator StartIterator()
        {
            return new DataQueryIteratorCore(SetStructureReferences, this.DataQuery);
        }

        /// <summary>
        /// Any dimension value omitted at the end of the Key is assumed as equivalent to a wildcard
        /// </summary>
        /// <param name="dimsFound"></param>
        protected override void HandleQueryDimensionNotFound(int dimsFound)
        {
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void SetStructureReferences()
        {
            var dataQueryV2 = _dataQuery as IRestDataQueryV2;
            if (dataQueryV2 != null)
            {
                //when dataquery is not generic(i.e doenst contain `*` we expect only one structure reference)
                //otherwise there might be multiple dataflows as reference
                if (!dataQueryV2.HasGenericElement || 
                    (dataQueryV2.Measures == Measures.GetFromEnum(MeasuresEnumType.None) && dataQueryV2.Attributes == Attributes.GetFromEnum(AttributesEnumType.Msd)))
                {
                    base.SetStructureReferences();
                }
                else
                {
                    ISet<IDataflowObject> dataflows = new HashSet<IDataflowObject>();
                    foreach (var structRef in dataQueryV2.StructureReferences)
                    {
                        IStructureReference queryReferenceBean = structRef.ChangeStarsToNull();
                        dataflows.AddAll(_retrievalManager.GetMaintainableObjects<IDataflowObject>(queryReferenceBean, dataQueryV2.QueryMetadata));
                    }

                    dataQueryV2.ResetReferencesTo(dataflows.Select(x => x.AsReference).ToList());
                }
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override List<IStructureReference> StructureReferences => DataQuery.StructureReferences.ToList();

        public int? Limit => _limit;

        public int? OffSet => _offset;

        public IList<SortFilter> SortFilters => _sortFilters;
    }
}
