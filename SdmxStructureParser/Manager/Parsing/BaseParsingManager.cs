// -----------------------------------------------------------------------
// <copyright file="BaseParsingManager.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing
{
    using log4net;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.Util.Sdmx;
    using Org.Sdmxsource.Util.Log;

    /// <summary>
    ///     Base parsing manager.
    /// </summary>
    public abstract class BaseParsingManager
    {
        /// <summary>
        ///     The log.
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(BaseParsingManager));

        /// <summary>
        ///     If set to a value other than <see cref="MessageEnumType.Null" />, this message type will be assumed for all input
        /// </summary>
        private readonly MessageEnumType _messageType;

        /// <summary>
        ///     If set to a value other than <see cref="SdmxSchemaEnumType.Null" />, this SDMX schema will be assumed for all input
        /// </summary>
        private readonly SdmxSchemaEnumType _sdmxSchema;

        /// <summary>
        ///     Initializes a new instance of the <see cref="BaseParsingManager" /> class.
        /// </summary>
        protected BaseParsingManager()
            : this(SdmxSchemaEnumType.Null)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="BaseParsingManager" /> class.
        /// </summary>
        /// <param name="sdmxSchema">
        ///     The sdmx schema.
        /// </param>
        protected BaseParsingManager(SdmxSchemaEnumType sdmxSchema)
            : this(sdmxSchema, MessageEnumType.Null)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="BaseParsingManager" /> class.
        /// </summary>
        /// <param name="sdmxSchema">
        ///     The sdmx schema.
        /// </param>
        /// <param name="messageType">
        ///     The message Type.
        /// </param>
        protected BaseParsingManager(SdmxSchemaEnumType sdmxSchema, MessageEnumType messageType)
        {
            this._sdmxSchema = sdmxSchema;
            this._messageType = messageType;
        }

        /// <summary>
        ///     Gets message type, if set from the constructor otherwise from the <paramref name="dataLocation" />
        /// </summary>
        /// <param name="dataLocation">
        ///     The data location.
        /// </param>
        /// <returns>
        ///     The <see cref="MessageEnumType" />.
        /// </returns>
        protected virtual MessageEnumType GetMessageType(IReadableDataLocation dataLocation)
        {
            SdmxSchemaEnumType sdmxSchemaEnumType = this.GetSchemaVersion(dataLocation);
            bool readDataLocation = this._messageType == MessageEnumType.Null
                                    && sdmxSchemaEnumType != SdmxSchemaEnumType.Edi;
            MessageEnumType messageType = readDataLocation
                                              ? SdmxMessageUtil.GetMessageType(dataLocation)
                                              : this._messageType;

            if (readDataLocation)
            {
                LoggingUtil.Debug(_log, "Message Type Determined to be : " + messageType);
            }
            else
            {
                LoggingUtil.Debug(_log, "Message Type specified on CTOR : " + messageType);
            }

            return messageType;
        }

        /// <summary>
        ///     Gets schema version, if set from the constructor otherwise from the <paramref name="dataLocation" />
        /// </summary>
        /// <param name="dataLocation">
        ///     The data location.
        /// </param>
        /// <returns>
        ///     The <see cref="SdmxSchemaEnumType" />.
        /// </returns>
        protected virtual SdmxSchemaEnumType GetSchemaVersion(IReadableDataLocation dataLocation)
        {
            SdmxSchemaEnumType schemaVersion = this._sdmxSchema == SdmxSchemaEnumType.Null
                                                   ? SdmxMessageUtil.GetSchemaVersion(dataLocation)
                                                   : this._sdmxSchema;

            if (this._sdmxSchema == SdmxSchemaEnumType.Null)
            {
                LoggingUtil.Debug(_log, "Schema Version Determined to be : " + schemaVersion);
            }
            else
            {
                LoggingUtil.Debug(_log, "Using Schema Version specified on CTOR : " + schemaVersion);
            }

            return schemaVersion;
        }
    }
}