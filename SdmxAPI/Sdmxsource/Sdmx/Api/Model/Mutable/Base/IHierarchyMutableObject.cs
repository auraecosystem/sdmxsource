// -----------------------------------------------------------------------
// <copyright file="IHierarchyMutableObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Reference;

    #endregion

    /// <summary>
    ///     The HierarchyMutableObject interface.
    /// </summary>
    public interface IHierarchyMutableObject : INameableMutableObject
    {
        /// <summary>
        ///     Gets or sets the child level.
        /// </summary>
        ILevelMutableObject ChildLevel { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether the hierarchy has formal levels
        /// </summary>
        /// <returns>
        ///     true this indicates that the hierarchy has formal levels. In this case, every code should have a level associated
        ///     with it.
        ///     false this does not have formal levels.  This hierarchy may still have levels, getLevel() may still return a value,
        ///     the levels are not formal and the call to a code for its level may return null.
        /// </returns>
        bool FormalLevels { get; set; }

        /// <summary>
        ///     Gets the hierarchical code Objects.
        /// </summary>
        IList<ICodeRefMutableObject> HierarchicalCodeObjects { get; }

        /// <summary>
        ///     The add hierarchical code.
        /// </summary>
        /// <param name="codeRef">
        ///     The code ref.
        /// </param>
        void AddHierarchicalCode(ICodeRefMutableObject codeRef);
    }
}