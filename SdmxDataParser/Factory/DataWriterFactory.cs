// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataWriterFactory.cs" company="Eurostat">
//   Date Created : 2013-04-01
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   // 
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace Estat.Sri.SdmxDataParser.Factory
{
    using System;
    using System.IO;
    using System.Xml;

    using Estat.Sri.SdmxDataParser.Engine;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;

    /// <summary>
    ///     The data writer factory.
    /// </summary>
    public class DataWriterFactory : IDataWriterFactory
    {
        #region Public Methods and Operators

        /// <summary>
        /// Gets the data writer engine.
        /// </summary>
        /// <param name="dataFormat">
        /// The data format.
        /// </param>
        /// <param name="outStream">
        /// The output stream.
        /// </param>
        /// <returns>
        /// The <see cref="IDataWriterEngine"/>.
        /// </returns>
        public IDataWriterEngine GetDataWriterEngine(IDataFormat dataFormat, Stream outStream)
        {
            if (dataFormat.SdmxDataFormat != null)
            {
                switch (dataFormat.SdmxDataFormat.BaseDataFormat.EnumType)
                {
                    case BaseDataFormatEnumType.Generic:
                        {
                            XmlWriter writer = XmlWriter.Create(outStream, new XmlWriterSettings { Indent = true });
                            return new GenericDataWriterEngine(writer, dataFormat.SdmxDataFormat.SchemaVersion);
                        }

                    case BaseDataFormatEnumType.Compact:
                        {
                            XmlWriter writer = XmlWriter.Create(outStream, new XmlWriterSettings { Indent = true });
                            return new CompactDataWriterEngine(writer, dataFormat.SdmxDataFormat.SchemaVersion);
                        }

                    case BaseDataFormatEnumType.Edi:

                        // TODO
                        throw new NotImplementedException("Not implemented yet");
                }
            }

            return null;
        }

        #endregion
    }
}