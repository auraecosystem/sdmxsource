// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MessageType.cs" company="EUROSTAT">
// Copyright (c) 2012 Metadata Technology Ltd.
// All rights reserved. This program and the accompanying materials
// are made available under the terms of the GNU Public License v3.0
// which accompanies this distribution, and is available at
// http://www.gnu.org/licenses/gpl.html
// 
// This file is part of the SDMX Component Library.
// 
// The SDMX Component Library is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// The SDMX Component Library is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with The SDMX Component Library If not, see <http://www.gnu.org/licenses/>.
// 
// Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// <summary>
//   Contains a list of the types of SDMX document that can be processed
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Constants
{
    #region Using directives

    using System;
    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     Contains a list of the types of SDMX document that can be processed
    /// </summary>
    public enum MessageEnumType
    {
        /// <summary>
        ///     Null value; Can be used to check if the value is not set;
        /// </summary>
        Null = 0,

        /// <summary>
        ///     The structure.
        /// </summary>
        Structure,

        /// <summary>
        ///     The registry interface.
        /// </summary>
        RegistryInterface,

        /// <summary>
        ///     The query.
        /// </summary>
        Query,

        /// <summary>
        ///     The generic data.
        /// </summary>
        GenericData,

        /// <summary>
        ///     The utility data.
        /// </summary>
        UtilityData,

        /// <summary>
        ///     The compact data.
        /// </summary>
        CompactData,

        /// <summary>
        ///     The cross sectional data.
        /// </summary>
        CrossSectionalData,

        /// <summary>
        ///     The generic metadata.
        /// </summary>
        GenericMetadata,

        /// <summary>
        ///     The metadata report.
        /// </summary>
        MetadataReport,

        /// <summary>
        ///     The message group.
        /// </summary>
        MessageGroup,

        /// <summary>
        ///     The sdmx edi.
        /// </summary>
        SdmxEdi,

        /// <summary>
        ///     The ecv.
        /// </summary>
        Ecv,

        /// <summary>
        ///     The error.
        /// </summary>
        Error,

        /// <summary>
        ///     The unknown.
        /// </summary>
        Unknown
    }

    /// <summary>
    ///     The message type.
    /// </summary>
    public class MessageType : BaseConstantType<MessageEnumType>
    {
        #region Static Fields

        /// <summary>
        ///     The _instances.
        /// </summary>
        private static readonly Dictionary<MessageEnumType, MessageType> _instances =
            new Dictionary<MessageEnumType, MessageType>
                {
                    {
                        MessageEnumType.Structure, 
                        new MessageType(MessageEnumType.Structure, "Structure")
                    }, 
                    {
                        MessageEnumType.RegistryInterface, 
                        new MessageType(
                        MessageEnumType.RegistryInterface, "RegistryInterface")
                    }, 
                    {
                        MessageEnumType.Query, 
                        new MessageType(MessageEnumType.Query, "QueryMessage")
                    }, 
                    {
                        MessageEnumType.GenericData, 
                        new MessageType(
                        MessageEnumType.GenericData, "GenericData")
                    }, 
                    {
                        MessageEnumType.UtilityData, 
                        new MessageType(
                        MessageEnumType.UtilityData, "UtilityData")
                    }, 
                    {
                        MessageEnumType.CompactData, 
                        new MessageType(
                        MessageEnumType.CompactData, "CompactData")
                    }, 
                    {
                        MessageEnumType.CrossSectionalData, 
                        new MessageType(
                        MessageEnumType.CrossSectionalData, 
                        "CrossSectionalData")
                    }, 
                    {
                        MessageEnumType.GenericMetadata, 
                        new MessageType(
                        MessageEnumType.GenericMetadata, "GenericMetadata")
                    }, 
                    {
                        MessageEnumType.MetadataReport, 
                        new MessageType(
                        MessageEnumType.MetadataReport, "MetadataReport")
                    }, 
                    {
                        MessageEnumType.MessageGroup, 
                        new MessageType(
                        MessageEnumType.MessageGroup, "MessageGroup")
                    }, 
                    {
                        MessageEnumType.SdmxEdi, 
                        new MessageType(MessageEnumType.SdmxEdi, "EDI")
                    }, 
                    {
                        MessageEnumType.Ecv, 
                        new MessageType(MessageEnumType.Ecv, "ECV")
                    }, 
                    {
                        MessageEnumType.Error, 
                        new MessageType(MessageEnumType.Error, "Error")
                    }, 
                    {
                        MessageEnumType.Unknown, 
                        new MessageType(MessageEnumType.Unknown, "Unknown")
                    }
                };

        #endregion

        #region Fields

        /// <summary>
        ///     The _node name.
        /// </summary>
        private readonly string _nodeName;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MessageType"/> class.
        /// </summary>
        /// <param name="enumType">
        /// The enum type.
        /// </param>
        /// <param name="nodeName">
        /// The node name.
        /// </param>
        private MessageType(MessageEnumType enumType, string nodeName)
            : base(enumType)
        {
            this._nodeName = nodeName;
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///     Gets the values.
        /// </summary>
        public static IEnumerable<MessageType> Values
        {
            get
            {
                return _instances.Values;
            }
        }

        /// <summary>
        ///     Gets the node name.
        /// </summary>
        public string NodeName
        {
            get
            {
                return this._nodeName;
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Gets the instance of <see cref="MessageType"/> mapped to <paramref name="enumType"/>
        /// </summary>
        /// <param name="enumType">
        /// The <c>enum</c> type
        /// </param>
        /// <returns>
        /// the instance of <see cref="MessageType"/> mapped to <paramref name="enumType"/>
        /// </returns>
        public static MessageType GetFromEnum(MessageEnumType enumType)
        {
            MessageType output;
            if (_instances.TryGetValue(enumType, out output))
            {
                return output;
            }

            return null;
        }

        /// <summary>
        /// The parse string.
        /// </summary>
        /// <param name="messageType">
        /// The message type.
        /// </param>
        /// <returns>
        /// The <see cref="MessageType"/> .
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Throws ArgumentException. 
        /// </exception>
        public static MessageType ParseString(string messageType)
        {
            if (messageType == null)
            {
                throw new ArgumentException("MESSAGE_TYPE.parseString can not parse null");
            }

            // Dataset messages
            if (messageType.Equals("StructureSpecificTimeSeriesData") || messageType.Equals("StructureSpecificData"))
            {
                return GetFromEnum(MessageEnumType.CompactData);
            }

            if (messageType.Equals("GenericTimeSeriesData"))
            {
                return GetFromEnum(MessageEnumType.GenericData);
            }

            // Data and metadata query v2.1 messages
            if (messageType.Equals("GenericDataQuery"))
            {
                return GetFromEnum(MessageEnumType.Query);
            }
            if (messageType.Equals("StructureSpecificDataQuery"))
            {
                return GetFromEnum(MessageEnumType.Query);
            }
            if (messageType.Equals("GenericTimeSeriesDataQuery"))
            {
                return GetFromEnum(MessageEnumType.Query);
            }
            if (messageType.Equals("StructureSpecificTimeSeriesDataQuery"))
            {
                return GetFromEnum(MessageEnumType.Query);
            }
            if (messageType.Equals("GenericMetadataQuery"))
            {
                return GetFromEnum(MessageEnumType.Query);
            }
            if (messageType.Equals("StructureSpecificMetadataQuery"))
            {
                return GetFromEnum(MessageEnumType.Query);
            }

            // Structure query v2.1 messages
            if (messageType.Equals("StructuresQuery"))
            {
                return GetFromEnum(MessageEnumType.Query);
            }
            if (messageType.Equals("DataflowQuery"))
            {
                return GetFromEnum(MessageEnumType.Query);
            }
            if (messageType.Equals("MetadataflowQuery"))
            {
                return GetFromEnum(MessageEnumType.Query);
            }
            if (messageType.Equals("DataStructureQuery"))
            {
                return GetFromEnum(MessageEnumType.Query);
            }
            if (messageType.Equals("MetadataStructureQuery"))
            {
                return GetFromEnum(MessageEnumType.Query);
            }
            if (messageType.Equals("CategorySchemeQuery"))
            {
                return GetFromEnum(MessageEnumType.Query);
            }
            if (messageType.Equals("ConceptSchemeQuery"))
            {
                return GetFromEnum(MessageEnumType.Query);
            }
            if (messageType.Equals("CodelistQuery"))
            {
                return GetFromEnum(MessageEnumType.Query);
            }
            if (messageType.Equals("HierarchicalCodelistQuery"))
            {
                return GetFromEnum(MessageEnumType.Query);
            }
            if (messageType.Equals("OrganisationSchemeQuery"))
            {
                return GetFromEnum(MessageEnumType.Query);
            }
            if (messageType.Equals("ReportingTaxonomyQuery"))
            {
                return GetFromEnum(MessageEnumType.Query);
            }
            if (messageType.Equals("StructureSetQuery"))
            {
                return GetFromEnum(MessageEnumType.Query);
            }
            if (messageType.Equals("ProcessQuery"))
            {
                return GetFromEnum(MessageEnumType.Query);
            }
            if (messageType.Equals("CategorisationQuery"))
            {
                return GetFromEnum(MessageEnumType.Query);
            }
            if (messageType.Equals("ProvisionAgreementQuery"))
            {
                return GetFromEnum(MessageEnumType.Query);
            }
            if (messageType.Equals("ConstraintQuery"))
            {
                return GetFromEnum(MessageEnumType.Query);
            }

            // check messages that the enumeration value correspont to message root element name
            foreach (MessageType currentType in Values)
            {
                if (currentType.NodeName.Equals(messageType, StringComparison.OrdinalIgnoreCase))
                {
                    return currentType;
                }
            }

            throw new ArgumentException("'" + messageType + "' is not a known root node for an SDMX message");
        }

        #endregion
    }
}