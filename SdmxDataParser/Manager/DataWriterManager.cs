// -----------------------------------------------------------------------
// <copyright file="DataWriterManager.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.DataParser.Factory;
    using Org.Sdmxsource.Util;

    #endregion

    /// <summary>
    ///     The data writer manager.
    /// </summary>
    public class DataWriterManager : IDataWriterManager
    {
        /// <summary>
        ///     The factory
        /// </summary>
        private readonly IDataWriterFactory[] _factory;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataWriterManager" /> class.
        /// </summary>
        /// <param name="factory">
        ///     The factory.
        /// </param>
        public DataWriterManager(params IDataWriterFactory[] factory)
        {
            this._factory = ObjectUtil.ValidArray(factory)
                                ? factory
                                : new IDataWriterFactory[] { new DataWriterFactory() };
        }

        /// <summary>
        ///     The get data writer engine.
        /// </summary>
        /// <param name="dataFormat">
        ///     The data format.
        /// </param>
        /// <param name="outPutStream">
        ///     The output stream.
        /// </param>
        /// <returns>
        ///     The <see cref="IDataWriterEngine" />.
        /// </returns>
        public virtual IDataWriterEngine GetDataWriterEngine(IDataFormat dataFormat, Stream outPutStream)
        {
            foreach (IDataWriterFactory dwf in this._factory)
            {
                IDataWriterEngine dwe = dwf.GetDataWriterEngine(dataFormat, outPutStream);
                if (dwe != null)
                {
                    return dwe;
                }
            }

            throw new SdmxNotImplementedException("Could not write data out in type: " + dataFormat);
        }
    }
}