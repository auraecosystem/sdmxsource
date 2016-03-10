// -----------------------------------------------------------------------
// <copyright file="IDataWriterFactory.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Factory
{
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;

    /// <summary>
    ///     The DataWriterFactory interface. A DataWriterFactory operates as a plugin to a manager which can request a
    ///     DataWriterEngine, to which the implementation will
    ///     respond with an appropriate DataWriterEngine if it is able, otherwise it will return null
    /// </summary>
    public interface IDataWriterFactory
    {
        /// <summary>
        ///     Gets the data writer engine.
        /// </summary>
        /// <param name="dataFormat">
        ///     The data format.
        /// </param>
        /// <param name="outStream">
        ///     The output stream.
        /// </param>
        /// <returns>
        ///     The <see cref="IDataWriterEngine" />.
        /// </returns>
        IDataWriterEngine GetDataWriterEngine(IDataFormat dataFormat, Stream outStream);
    }
}