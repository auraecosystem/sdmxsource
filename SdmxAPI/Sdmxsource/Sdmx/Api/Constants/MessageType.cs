// -----------------------------------------------------------------------
// <copyright file="MessageType.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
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
        ///     The sdmx csv.
        /// </summary>
        SdmxCsv,

        /// <summary>
        ///     The sdmx csv v2.0.
        /// </summary>
        SdmxCsvV20,

        /// <summary>
        ///     The sdmx edi.
        /// </summary>
        SdmxEdi, 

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
                        MessageEnumType.RegistryInterface, 
                        "RegistryInterface")
                    }, 
                    {
                        MessageEnumType.Query, 
                        new MessageType(MessageEnumType.Query, "QueryMessage")
                    }, 
                    {
                        MessageEnumType.GenericData, 
                        new MessageType(
                        MessageEnumType.GenericData, 
                        "GenericData")
                    }, 
                    {
                        MessageEnumType.UtilityData, 
                        new MessageType(
                        MessageEnumType.UtilityData, 
                        "UtilityData")
                    }, 
                    {
                        MessageEnumType.CompactData, 
                        new MessageType(
                        MessageEnumType.CompactData, 
                        "CompactData")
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
                        MessageEnumType.GenericMetadata, 
                        "GenericMetadata")
                    }, 
                    {
                        MessageEnumType.MetadataReport, 
                        new MessageType(
                        MessageEnumType.MetadataReport, 
                        "MetadataReport")
                    }, 
                    {
                        MessageEnumType.MessageGroup, 
                        new MessageType(
                        MessageEnumType.MessageGroup, 
                        "MessageGroup")
                    }, 
                    {
                        MessageEnumType.SdmxEdi, 
                        new MessageType(MessageEnumType.SdmxEdi, "EDI")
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

        /// <summary>
        ///     The _node name.
        /// </summary>
        private readonly string _nodeName;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MessageType" /> class.
        /// </summary>
        /// <param name="enumType">
        ///     The message type.
        /// </param>
        /// <param name="nodeName">
        ///     The node name.
        /// </param>
        private MessageType(MessageEnumType enumType, string nodeName)
            : base(enumType)
        {
            this._nodeName = nodeName;
        }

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

        /// <summary>
        ///     Gets the instance of <see cref="MessageType" /> mapped to <paramref name="enumType" />
        /// </summary>
        /// <param name="enumType">
        ///     The <c>enum</c> type
        /// </param>
        /// <returns>
        ///     the instance of <see cref="MessageType" /> mapped to <paramref name="enumType" />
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
        ///     The parse string.
        /// </summary>
        /// <param name="messageType">
        ///     The message type.
        /// </param>
        /// <returns>
        ///     The <see cref="MessageType" /> .
        /// </returns>
        /// <exception cref="ArgumentException">
        ///     Not a SDMX Message
        /// </exception>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "It is OK. Big switch.")]
        public static MessageType ParseString(string messageType)
        {
            if (messageType == null)
            {
                throw new ArgumentException("MESSAGE_TYPE.parseString can not parse null");
            }

            switch (messageType)
            {
                // Dataset messages
                case "StructureSpecificTimeSeriesData":
                case "StructureSpecificData":
                    return GetFromEnum(MessageEnumType.CompactData);

                case "GenericTimeSeriesData":
                    return GetFromEnum(MessageEnumType.GenericData);

                // Data and metadata query v2.1 messages
                case "GenericDataQuery":
                case "StructureSpecificDataQuery":
                case "GenericTimeSeriesDataQuery":
                case "StructureSpecificTimeSeriesDataQuery":
                case "GenericMetadataQuery":
                case "StructureSpecificMetadataQuery":
                case "StructuresQuery":
                case "DataflowQuery":
                case "MetadataflowQuery":
                case "DataStructureQuery":
                case "MetadataStructureQuery":
                case "CategorySchemeQuery":
                case "ConceptSchemeQuery":
                case "CodelistQuery":
                case "HierarchicalCodelistQuery":
                case "OrganisationSchemeQuery":
                case "ReportingTaxonomyQuery":
                case "StructureSetQuery":
                case "ProcessQuery":
                case "CategorisationQuery":
                case "ProvisionAgreementQuery":
                case "ConstraintQuery":
                    return GetFromEnum(MessageEnumType.Query);
            }

            // check messages that The enumeration value correspont to message root element name
            foreach (MessageType currentType in Values)
            {
                if (currentType.NodeName.Equals(messageType, StringComparison.OrdinalIgnoreCase))
                {
                    return currentType;
                }
            }

            throw new ArgumentException("'" + messageType + "' is not a known root node for an SDMX message");
        }
    }
}