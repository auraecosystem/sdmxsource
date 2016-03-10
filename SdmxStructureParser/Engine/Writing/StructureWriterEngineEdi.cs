// -----------------------------------------------------------------------
// <copyright file="StructureWriterEngineEdi.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Engine
{
    using System;
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    /// <summary>
    ///     Not implemented.
    /// </summary>
    public class StructureWriterEngineEdi : IStructureWriterEngine
    {
        /// <summary>
        ///     The output stream.
        /// </summary>
        private Stream xout;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureWriterEngineEdi" /> class.
        /// </summary>
        /// <param name="xout">
        ///     The output stream.
        /// </param>
        public StructureWriterEngineEdi(Stream xout)
        {
            this.xout = xout;
        }

        /// <summary>
        ///     The write structure.
        /// </summary>
        /// <param name="bean">
        ///     The maintainable object.
        /// </param>
        /// <exception cref="NotImplementedException">
        ///     SDMX EDI for structures is not implemented in this implementation.
        /// </exception>
        public virtual void WriteStructure(IMaintainableObject bean)
        {
            throw new NotImplementedException("SDMX EDI for structures is not implemented in this implementation.");

            ////ISdmxObjects beans = new SdmxObjectsImpl();
            ////beans.AddIdentifiable(bean);
            ////WriteStructures(beans);
        }

        /// <summary>
        ///     The write structures.
        /// </summary>
        /// <param name="beans">
        ///     The beans.
        /// </param>
        /// <exception cref="NotImplementedException">
        ///     SDMX EDI for structures is not implemented in this implementation.
        /// </exception>
        public virtual void WriteStructures(ISdmxObjects beans)
        {
            throw new NotImplementedException("SDMX EDI for structures is not implemented in this implementation.");

            ////if (editParseManager == null) {
            ////    throw new Exception(
            ////            "Required dependancy 'structureReaderEngine' is null, StructureWriterEngineEdi is @Configurable and requires '<context:spring-configured />' to be set");
            ////}
            ////editParseManager.WriteToEDI(beans, xout);
        }

        ////private EdiParseManager editParseManager;
    }
}