// -----------------------------------------------------------------------
// <copyright file="IExternalReferenceManager.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Manager
{
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;

    /// <summary>
    ///     Manages the retrieval of externally referenced structures.  These are determined by the isExternal attribute of a
    ///     maintainable artifact being set
    ///     to true, and the URI attribute containing the URI of the full artifact.
    ///     <p />
    /// </summary>
    public interface IExternalReferenceManager
    {
        /// <summary>
        ///     Resolves external references, where the 'externalReference' attribute is set to 'true'.
        ///     The external reference locations are expected to be given by a URI, and the URI is expected to point to the
        ///     location of a valid SDMX document containing the referenced structure.
        ///     <p />
        ///     External references can be of a different version to those that created the input StructureBeans.
        /// </summary>
        /// <param name="structures">
        ///     containing structures which may have the external reference attribute set to `true`
        /// </param>
        /// <param name="isSubstitute">
        ///     if set to true, this will substitute the external reference beans for the real beans
        /// </param>
        /// <param name="isLenient">
        ///     The is Lenient.
        /// </param>
        /// <returns>
        ///     a StructureBeans containing only the externally referenced beans
        /// </returns>
        ISdmxObjects ResolveExternalReferences(ISdmxObjects structures, bool isSubstitute, bool isLenient);
    }
}