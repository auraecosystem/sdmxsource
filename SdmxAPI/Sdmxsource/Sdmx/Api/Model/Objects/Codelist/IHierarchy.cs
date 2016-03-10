// -----------------------------------------------------------------------
// <copyright file="IHierarchy.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     Represents an SDMX Hierarchy, belonging to a HierarchicalCodelist
    /// </summary>
    /// <seealso cref="T:Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist.IHierarchicalCodelistObject" />
    public interface IHierarchy : IItemObject
    {
        /// <summary>
        ///     Gets the hierarchical code Objects.
        /// </summary>
        /// <value> the child IHierarchical Codes for this hierarchy, returns an empty list if there are no children </value>
        IList<IHierarchicalCode> HierarchicalCodeObjects { get; }

        /// <summary>
        ///     Gets the level.
        /// </summary>
        /// <value> the level for this hierarchy, returns null if there is no level </value>
        ILevelObject Level { get; }

        /// <summary>
        ///     Gets the maintainable parent.
        /// </summary>
        new IHierarchicalCodelistObject MaintainableParent { get; }

        /// <summary>
        ///     Gets the ILevelObject at the position indicated, by scrolling back the ILevelObject hierarchy,
        ///     returns null if there is no level
        /// </summary>
        /// <param name="levelPos">
        ///     The level position
        /// </param>
        /// <returns>
        ///     the level at the given hierarchical position (0 indexed) - returns null if there is no level at that position
        /// </returns>
        ILevelObject GetLevelAtPosition(int levelPos);

        /// <summary>
        ///     If true this indicates that the hierarchy has formal levels. In this case, every code should have a level
        ///     associated with it.
        ///     If false this does not have formal levels.  This hierarchy may still have levels, getLevel() may still return a
        ///     value, the levels are not formal and the call to a code for its level may return null.
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        bool HasFormalLevels();
    }
}