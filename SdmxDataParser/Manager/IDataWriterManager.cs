// -----------------------------------------------------------------------
// <copyright file="IDataWriterManager.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.DataParser.Manager
{
    #region Using directives

    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;

    #endregion

    /// <summary>
    ///     The data writer manager
    /// </summary>
    public interface IDataWriterManager
    {
        /// <summary>
        ///     Returns a {@link DataWriterEngine} that can write the given {@link DATA_TYPE}.
        /// </summary>
        /// <param name="dataFormat">
        ///     DataFormat defines the data format to write the output in
        /// </param>
        /// <param name="outPutStream">
        ///     The {@link OutputStream} to write the data to
        /// </param>
        /// <returns>
        ///     The data writer engine
        /// </returns>
        /// throws SdmxNotImplementedException if no {@link DataWriterEngine} could be found to write the requested data
        IDataWriterEngine GetDataWriterEngine(IDataFormat dataFormat, Stream outPutStream);
    }
}