// -----------------------------------------------------------------------
// <copyright file="SdmxErrorWriterFactory.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Factory
{
    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Structureparser.Engine.Writing;
    using Org.Sdmxsource.Sdmx.Structureparser.Model;

    /// <summary>
    ///     The SDMX error writer factory.
    /// </summary>
    public class SdmxErrorWriterFactory : IErrorWriterFactory
    {
        /// <summary>
        ///     The error writer engine.
        /// </summary>
        private readonly ErrorWriterEngineV21 _errorWriterEngine;

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxErrorWriterFactory" /> class.
        /// </summary>
        public SdmxErrorWriterFactory()
            : this(null)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxErrorWriterFactory" /> class.
        /// </summary>
        /// <param name="errorWriterEngine">
        ///     The error writer engine.
        /// </param>
        public SdmxErrorWriterFactory(ErrorWriterEngineV21 errorWriterEngine)
        {
            this._errorWriterEngine = errorWriterEngine ?? new ErrorWriterEngineV21();
        }

        /// <summary>
        ///     Returns an error writer in the format specified.  Returns null if the format is unknown by the implementation
        /// </summary>
        /// <param name="format">
        ///     The format
        /// </param>
        /// <returns>
        ///     Engine, or null if the format is unknown to this factory
        /// </returns>
        public IErrorWriterEngine GetErrorWriterEngine(IErrorFormat format)
        {
            if (format is SdmxErrorFormat)
            {
                return this._errorWriterEngine;
            }

            return null;
        }
    }
}