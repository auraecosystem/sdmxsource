// -----------------------------------------------------------------------
// <copyright file="DataStructureCrossReferenceUpdaterEngine.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Engine.Reversion
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    ///     TODO: Update summary.
    /// </summary>
    public class DataStructureCrossReferenceUpdaterEngine : ComponentCrossReferenceUpdater, 
                                                            IDataStructureCrossReferenceUpdaterEngine
    {
        /// <summary>
        ///     The update references.
        /// </summary>
        /// <param name="maintianable">
        ///     The maintianable.
        /// </param>
        /// <param name="updateReferences">
        ///     The update references.
        /// </param>
        /// <param name="newVersionNumber">
        ///     The new version number.
        /// </param>
        /// <returns>
        ///     The <see cref="IDataStructureObject" />.
        /// </returns>
        public IDataStructureObject UpdateReferences(
            IDataStructureObject maintianable, 
            IDictionary<IStructureReference, IStructureReference> updateReferences, 
            string newVersionNumber)
        {
            IDataStructureMutableObject dsd = maintianable.MutableInstance;
            dsd.Version = newVersionNumber;

            if (dsd.DimensionList != null && dsd.DimensionList.Dimensions != null)
            {
                UpdateComponentReferneces(dsd.DimensionList.Dimensions, updateReferences);
            }

            if (dsd.AttributeList != null && dsd.AttributeList.Attributes != null)
            {
                UpdateComponentReferneces(dsd.AttributeList.Attributes, updateReferences);
            }

            if (dsd.MeasureList != null && dsd.MeasureList.PrimaryMeasure != null)
            {
                UpdateComponentReferneces(dsd.MeasureList.PrimaryMeasure, updateReferences);
            }

            return dsd.ImmutableInstance;
        }
    }
}