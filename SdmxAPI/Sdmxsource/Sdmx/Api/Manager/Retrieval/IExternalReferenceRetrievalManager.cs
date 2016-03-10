// -----------------------------------------------------------------------
// <copyright file="IExternalReferenceRetrievalManager.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval
{
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    /// <summary>
    ///     This interface is responsible for providing the capabilities of resolving externally referenced structures
    /// </summary>
    public interface IExternalReferenceRetrievalManager
    {
        /// <summary>
        ///     Resolves the full structure from the specified stub structure.
        /// </summary>
        /// <param name="externalStructure">The external structure.</param>
        /// <returns>The full structure from the stub structure</returns>
        /// <remarks>
        ///     If the external structure has IsExternalReference.IsTrue == false, then it is not externally maintained and no
        ///     action will be taken, the same structure will be passed back.  Otherwise the external structure will be resolved
        ///     using
        ///     the StructureURL or ServiceURL obtained from the structure
        /// </remarks>
        /// <exception cref="SdmxNoResultsException">if the maintainable could not be resolved from the given endpoint</exception>
        IMaintainableObject ResolveFullStructure(IMaintainableObject externalStructure);
    }
}