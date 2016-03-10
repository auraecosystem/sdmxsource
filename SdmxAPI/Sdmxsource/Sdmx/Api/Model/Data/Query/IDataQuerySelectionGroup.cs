// -----------------------------------------------------------------------
// <copyright file="IDataQuerySelectionGroup.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Data.Query
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Base;

    #endregion

    /// <summary>
    ///     A Data Query selection group contains a set of DataQuerySelection's implicit ANDED each DataQuerySelection
    ///     contains a concept along with one or more selection values.  For example DataQuerySelection may contain FREQ=A,B
    ///     which would
    ///     equate to FREQ = A OR B.
    ///     Example :
    ///     DataQuerySelection FREQ=A,B
    ///     DataQuerySelection COUNTRY=UK
    ///     Equates to (FREQ = A OR B) AND (COUNTRY = UK)
    /// </summary>
    /// <example>
    ///     A sample implementation in C# of <see cref="IDataQuerySelectionGroup" />
    ///     <code source="..\ReUsingExamples\DataQuery\ReUsingDataQueryParsingManager.cs" lang="cs" />
    /// </example>
    public interface IDataQuerySelectionGroup
    {
        /// <summary>
        ///     Gets the date from in this selection group
        /// </summary>
        /// <value> </value>
        ISdmxDate DateFrom { get; }

        /// <summary>
        ///     Gets the date to in this selection group
        /// </summary>
        /// <value> </value>
        ISdmxDate DateTo { get; }

        /// <summary>
        ///     Gets the set of selections for this group - these are implicitly ANDED
        /// </summary>
        /// <value> </value>
        ISet<IDataQuerySelection> Selections { get; }

        /// <summary>
        ///     Gets the selection(s) for the given dimension id, returns null if no selection exist for the dimension id
        /// </summary>
        /// <param name="componentId">The component Id. </param>
        /// <returns>
        ///     The <see cref="IDataQuerySelection" /> .
        /// </returns>
        IDataQuerySelection GetSelectionsForConcept(string componentId);

        /// <summary>
        ///     Gets a value indicating whether the selections exist for this dimension Id
        /// </summary>
        /// <param name="dimensionId">
        ///     The dimension Id.
        /// </param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        bool HasSelectionForConcept(string dimensionId);
    }
}