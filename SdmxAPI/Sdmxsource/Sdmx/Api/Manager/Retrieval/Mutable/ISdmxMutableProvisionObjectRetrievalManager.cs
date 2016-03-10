// -----------------------------------------------------------------------
// <copyright file="ISdmxMutableProvisionObjectRetrievalManager.cs" company="EUROSTAT">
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

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     Manages the retrieval of mutable provision agreements using simple reference of structures that directly reference
    ///     a provision
    /// </summary>
    public interface ISdmxMutableProvisionObjectRetrievalManager
    {
        /// <summary>
        ///     Gets a list of provisions that match the maintainable reference.
        ///     <p />
        ///     Gets an empty list if no provisions match the criteria
        /// </summary>
        /// <param name="xref">
        ///     The structure reference.
        /// </param>
        /// <returns>
        ///     The <see cref="IList{IProvisionAgreementMutableObject}" /> .
        /// </returns>
        IList<IProvisionAgreementMutableObject> GetProvisions(IStructureReference xref);
    }
}