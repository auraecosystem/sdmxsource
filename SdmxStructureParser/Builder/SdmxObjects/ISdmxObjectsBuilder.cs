// -----------------------------------------------------------------------
// <copyright file="ISdmxObjectsBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.SdmxObjects
{
    using System.Xml.Linq;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Message;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;

    using Structure = Org.Sdmx.Resources.SdmxMl.Schemas.V10.message.Structure;

    /// <summary>
    ///     SDMXObjects builder builds SDMXObjects from <see cref="XElement" />
    /// </summary>
    public interface ISdmxObjectsBuilder
    {
        /// <summary>
        ///     Builds a <see cref="ISdmxObjects" /> from a V1 <paramref name="structuresDoc" />.
        ///     <p />
        ///     If the <paramref name="structuresDoc" /> contains no Structures then there will be an empty
        ///     <see cref="ISdmxObjects" />
        ///     Object returned.
        ///     <p />
        ///     If the <paramref name="structuresDoc" /> contains duplicate maintainable structures (defined by the same URN) -
        ///     then an exception will be thrown
        /// </summary>
        /// <param name="structuresDoc">
        ///     The structure message
        /// </param>
        /// <returns>
        ///     a <see cref="ISdmxObjects" /> from a V1 <paramref name="structuresDoc" />.
        /// </returns>
        ISdmxObjects Build(Structure structuresDoc);

        /// <summary>
        ///     Builds a <see cref="ISdmxObjects" /> from a V2 <paramref name="structuresDoc" />.
        ///     <p />
        ///     If the <paramref name="structuresDoc" /> contains no Structures then there will be an empty
        ///     <see cref="ISdmxObjects" />
        ///     Object returned.
        ///     <p />
        ///     If the <paramref name="structuresDoc" /> contains duplicate maintainable structures (defined by the same URN) -
        ///     then an exception will be thrown
        /// </summary>
        /// <param name="structuresDoc">
        ///     The structure message
        /// </param>
        /// <returns>
        ///     a <see cref="ISdmxObjects" /> from a V2 <paramref name="structuresDoc" />.
        /// </returns>
        ISdmxObjects Build(Org.Sdmx.Resources.SdmxMl.Schemas.V20.Message.Structure structuresDoc);

        /// <summary>
        ///     Builds a <see cref="ISdmxObjects" /> from a V2 <paramref name="registryInterface" /> QueryStructureRequest.
        ///     <p />
        ///     If the <paramref name="registryInterface" /> contains no Structures then there will be an empty
        ///     <see cref="ISdmxObjects" />
        ///     Object returned.
        ///     <p />
        ///     If the <paramref name="registryInterface" /> contains duplicate maintainable structures (defined by the same URN) -
        ///     then an exception will be thrown
        /// </summary>
        /// <param name="registryInterface">
        ///     The registry interface message containing the QueryStructureRequest
        /// </param>
        /// <returns>
        ///     a <see cref="ISdmxObjects" /> from a V2 <paramref name="registryInterface" /> QueryStructureRequest..
        /// </returns>
        ISdmxObjects Build(RegistryInterface registryInterface);

        /// <summary>
        ///     Builds a <see cref="ISdmxObjects" /> from a V21 <paramref name="registryInterface" />.
        ///     <p />
        ///     If the <paramref name="registryInterface" /> contains no Structures then there will be an empty
        ///     <see cref="ISdmxObjects" />
        ///     Object returned.
        ///     <p />
        ///     If the <paramref name="registryInterface" /> contains duplicate maintainable structures (defined by the same URN) -
        ///     then an exception will be thrown
        /// </summary>
        /// <param name="registryInterface">
        ///     The registry interface message
        /// </param>
        /// <returns>
        ///     a <see cref="ISdmxObjects" /> from a V2 <paramref name="registryInterface" />.
        /// </returns>
        ISdmxObjects Build(Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message.RegistryInterface registryInterface);

        /// <summary>
        ///     Builds a <see cref="ISdmxObjects" /> from a V21 <paramref name="structuresDoc" />.
        ///     <p />
        ///     If the <paramref name="structuresDoc" /> contains no Structures then there will be an empty
        ///     <see cref="ISdmxObjects" />
        ///     Object returned.
        ///     <p />
        ///     If the <paramref name="structuresDoc" /> contains duplicate maintainable structures (defined by the same URN) -
        ///     then an exception will be thrown
        /// </summary>
        /// <param name="structuresDoc">
        ///     The structure message
        /// </param>
        /// <returns>
        ///     a <see cref="ISdmxObjects" /> from a V21 <paramref name="structuresDoc" />.
        /// </returns>
        ISdmxObjects Build(Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message.Structure structuresDoc);
    }
}