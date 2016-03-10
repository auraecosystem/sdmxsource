// -----------------------------------------------------------------------
// <copyright file="ErrorWriterManager.cs" company="EUROSTAT">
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
    using System;
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Manager.Output;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Structureparser.Factory;

    public class ErrorWriterManager : IErrorWriterManager
    {
        /// <summary>
        ///     The structure writer factory
        /// </summary>
        private readonly IErrorWriterFactory _errorWriterFactory;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureWritingManager" /> class.
        /// </summary>
        public ErrorWriterManager()
            : this(null)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureWritingManager" /> class.
        /// </summary>
        /// <param name="structureWriterFactory">
        ///     The structure writer factory. If set to null the default factory will be used:
        ///     <see cref="SdmxStructureWriterFactory" />
        /// </param>
        public ErrorWriterManager(IErrorWriterFactory errorWriterFactory)
        {
            this._errorWriterFactory = errorWriterFactory ?? new SdmxErrorWriterFactory();
        }

        public int WriteError(Exception ex, Stream outPutStream, IErrorFormat outputFormat)
        {
            return GetErrorWriterEngine(outputFormat).WriteError(ex, outPutStream);
        }

        private IErrorWriterEngine GetErrorWriterEngine(IErrorFormat outputFormat)
        {
            IErrorWriterEngine engine = this._errorWriterFactory.GetErrorWriterEngine(outputFormat);
            if (engine != null)
            {
                return engine;
            }

            throw new SdmxNotImplementedException("Could not write error out in format: " + outputFormat);
        }
    }
}