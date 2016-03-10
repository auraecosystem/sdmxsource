// -----------------------------------------------------------------------
// <copyright file="IMutableStubRetrievalManager.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Mutable
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     This interfaces is responsible for returning stub Objects (mutable) from reference objects
    /// </summary>
    public interface IMutableStubRetrievalManager
    {
        /// <summary>
        ///     Gets a set of maintainable mutable Objects from a structure reference
        /// </summary>
        /// <param name="structureReference">
        ///     The structure reference
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{IMaintainableMutableObject}" /> .
        /// </returns>
        ISet<IMaintainableMutableObject> GetStubObjects(IStructureReference structureReference);
    }
}