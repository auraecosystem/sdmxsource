// -----------------------------------------------------------------------
// <copyright file="SdmxObjectsBuilder.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxStructureParser.
//     SdmxStructureParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxStructureParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureParser.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.SdmxObjects
{
    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Message;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Util.Objects;

    using Structure = Org.Sdmx.Resources.SdmxMl.Schemas.V10.message.Structure;

    /// <summary>
    ///     The sdmx objects builder implementation.
    /// </summary>
    public class SdmxObjectsBuilder : ISdmxObjectsBuilder
    {
        /// <summary>
        ///     The sdmx beans v1.0 builder.
        /// </summary>
        private readonly IBuilder<ISdmxObjects, Structure> _sdmxObjectsV1Builder;

        /// <summary>
        ///     The sdmx beans v2.1 builder.
        /// </summary>
        private readonly IBuilder<ISdmxObjects, Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message.Structure> _sdmxObjectsV21Builder;

        /// <summary>
        /// The _SDMX objects V21 registry builder
        /// </summary>
        private readonly IBuilder<ISdmxObjects, Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message.RegistryInterface> _sdmxObjectsV21RegBuilder;

        /// <summary>
        ///     The sdmx beans v2.0 registry builder.
        /// </summary>
        private readonly IBuilder<ISdmxObjects, RegistryInterface> _sdmxObjectsV2RegDocBuilder;

        /// <summary>
        ///     The sdmx beans v2.0 structure builder.
        /// </summary>
        private readonly IBuilder<ISdmxObjects, Org.Sdmx.Resources.SdmxMl.Schemas.V20.Message.Structure> _sdmxObjectsV2StrucDocBuilder;

        /// <summary>
        /// Initializes a new instance of the <see cref="SdmxObjectsBuilder"/> class.
        /// </summary>
        /// <param name="sdmxObjectsV1Builder">The SDMX objects v1 builder.</param>
        /// <param name="sdmxObjectsV21Builder">The SDMX objects V21 builder.</param>
        /// <param name="sdmxObjectsV21RegBuilder">The SDMX objects V21 registry builder.</param>
        /// <param name="sdmxObjectsV2RegDocBuilder">The SDMX objects v2 registry document builder.</param>
        /// <param name="sdmxObjectsV2StrucDocBuilder">The SDMX objects v2 structure document builder.</param>
        public SdmxObjectsBuilder(IBuilder<ISdmxObjects, Structure> sdmxObjectsV1Builder, IBuilder<ISdmxObjects, Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message.Structure> sdmxObjectsV21Builder, IBuilder<ISdmxObjects, Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message.RegistryInterface> sdmxObjectsV21RegBuilder, IBuilder<ISdmxObjects, RegistryInterface> sdmxObjectsV2RegDocBuilder, IBuilder<ISdmxObjects, Org.Sdmx.Resources.SdmxMl.Schemas.V20.Message.Structure> sdmxObjectsV2StrucDocBuilder)
        {
            this._sdmxObjectsV1Builder = sdmxObjectsV1Builder;
            this._sdmxObjectsV21Builder = sdmxObjectsV21Builder;
            this._sdmxObjectsV21RegBuilder = sdmxObjectsV21RegBuilder;
            this._sdmxObjectsV2RegDocBuilder = sdmxObjectsV2RegDocBuilder;
            this._sdmxObjectsV2StrucDocBuilder = sdmxObjectsV2StrucDocBuilder;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SdmxObjectsBuilder"/> class.
        /// </summary>
        public SdmxObjectsBuilder()
        {
            this._sdmxObjectsV2StrucDocBuilder = new SdmxObjectsV2StrucDocBuilder(new Sdmxv2ConceptRoleBuilder());
            this._sdmxObjectsV2RegDocBuilder = new SdmxObjectsV2RegDocBuilder(new Sdmxv2ConceptRoleBuilder());
            this._sdmxObjectsV21Builder = new SdmxObjectsV21Builder();
            this._sdmxObjectsV21RegBuilder = new SdmxObjectsV21Builder();
            this._sdmxObjectsV1Builder = new SdmxObjectsV1Builder();
        }

        /// <summary>
        ///     Build from Version 1.0 Structure Document
        /// </summary>
        /// <param name="structuresDoc">
        ///     The structures Doc.
        /// </param>
        /// <returns>
        ///     The <see cref="ISdmxObjects" />.
        /// </returns>
        public virtual ISdmxObjects Build(Structure structuresDoc)
        {
            return this._sdmxObjectsV1Builder.Build(structuresDoc);
        }

        /// <summary>
        ///     Build from a Registry Document, this can be either a submit structure request, or a query structure response
        /// </summary>
        /// <param name="rid">
        ///     The registryInterface.
        /// </param>
        /// <returns>
        ///     The <see cref="ISdmxObjects" />.
        /// </returns>
        public virtual ISdmxObjects Build(RegistryInterface rid)
        {
            return this._sdmxObjectsV2RegDocBuilder.Build(rid);
        }

        /// <summary>
        ///     Build beans from a v2.0 Structure Document
        /// </summary>
        /// <param name="structuresDoc">
        ///     The structures Doc.
        /// </param>
        /// <returns>
        ///     The <see cref="ISdmxObjects" />.
        /// </returns>
        public virtual ISdmxObjects Build(Org.Sdmx.Resources.SdmxMl.Schemas.V20.Message.Structure structuresDoc)
        {
            return this._sdmxObjectsV2StrucDocBuilder.Build(structuresDoc);
        }

        /// <summary>
        ///     Build beans from a v2.0 Registry Document
        /// </summary>
        /// <param name="registryInterface">
        ///     The registry Doc.
        /// </param>
        /// <returns>
        ///     The <see cref="ISdmxObjects" />.
        /// </returns>
        public virtual ISdmxObjects Build(
            Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message.RegistryInterface registryInterface)
        {
            return this._sdmxObjectsV21RegBuilder.Build(registryInterface);
        }

        /// <summary>
        ///     Build beans from a v2.1 Structure Document
        /// </summary>
        /// <param name="structuresDoc">
        ///     The structures Doc.
        /// </param>
        /// <returns>
        ///     The <see cref="ISdmxObjects" />.
        /// </returns>
        public virtual ISdmxObjects Build(Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message.Structure structuresDoc)
        {
            return this._sdmxObjectsV21Builder.Build(structuresDoc);
        }
    }
}