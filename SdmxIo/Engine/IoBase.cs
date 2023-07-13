// -----------------------------------------------------------------------
// <copyright file="IoBase.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxParseBase.
//     SdmxParseBase is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxParseBase is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxParseBase.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Estat.Sri.SdmxParseBase.Engine
{
    using System;
    using System.Globalization;

    using Estat.Sri.SdmxParseBase.Model;
    using Estat.Sri.SdmxXmlConstants;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Util.Attributes;

    /// <summary>
    ///     The writer/reader base.
    /// </summary>
    public abstract class IoBase
    {
        /// <summary>
        ///     The default sdmx schema version
        /// </summary>
        private static readonly SdmxSchema _defaultSchema = SdmxSchema.GetFromEnum(SdmxSchemaEnumType.VersionTwo);

        /// <summary>
        ///     The SDMX namespaces.
        /// </summary>
        private readonly SdmxNamespaces _namespaces;

        /// <summary>
        ///     The target SDMX schema
        /// </summary>
        private readonly SdmxSchema _targetSchema = _defaultSchema;

        /// <summary>
        ///     Initializes a new instance of the <see cref="IoBase" /> class.
        /// </summary>
        /// <param name="namespaces">
        ///     The namespaces.
        /// </param>
        /// <param name="schema">
        ///     The SDMX schema version.
        /// </param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="schema" /> is null
        /// </exception>
        protected IoBase(SdmxNamespaces namespaces, [ValidatedNotNull]SdmxSchema schema)
        {
            if (schema == null)
            {
                throw new ArgumentNullException("schema");
            }

            this._targetSchema = schema;
            this._namespaces = namespaces ?? CreateNamespaces(schema.EnumType);
        }

        /// <summary>
        ///     Gets a value indicating whether the <see cref="TargetSchema" /> is SDMX v2.1 or Higher
        /// </summary>
        protected bool IsHigherThanTwoPoinZero
        {
            get
            {
                return this._targetSchema.EnumType == SdmxSchemaEnumType.VersionTwoPointOne ||
                    this._targetSchema.EnumType == SdmxSchemaEnumType.VersionThree;
            }
        }

        /// <summary>
        /// is schema 3.0
        /// </summary>
        protected bool IsThree
        {
            get
            {
                return this._targetSchema.EnumType == SdmxSchemaEnumType.VersionThree;
            }
        }

        /// <summary>
        ///     Gets the SDMX namespaces.
        /// </summary>
        protected SdmxNamespaces Namespaces
        {
            get
            {
                return this._namespaces;
            }
        }

        /// <summary>
        ///     Gets the target SDMX schema
        /// </summary>
        protected SdmxSchema TargetSchema
        {
            get
            {
                return this._targetSchema;
            }
        }

        /// <summary>
        ///     Create namespaces for the specified <paramref name="version" />
        /// </summary>
        /// <param name="version">
        ///     The SDMX schema version.
        /// </param>
        /// <returns>
        ///     The <see cref="SdmxNamespaces" />.
        /// </returns>
        protected static SdmxNamespaces CreateNamespaces(SdmxSchemaEnumType version)
        {
            var namespaces = new SdmxNamespaces
                                 {
                                     Xsi =
                                         new NamespacePrefixPair(
                                         XmlConstants.XmlSchemaNS, 
                                         XmlConstants.XmlSchemaPrefix)
                                 };
            switch (version)
            {
                case SdmxSchemaEnumType.VersionOne:
                    namespaces.Common = new NamespacePrefixPair(SdmxConstants.CommonNs10, PrefixConstants.Common);
                    namespaces.Message = new NamespacePrefixPair(SdmxConstants.MessageNs10, PrefixConstants.Message);
                    namespaces.Generic = new NamespacePrefixPair(SdmxConstants.GenericNs10, PrefixConstants.Generic);
                    namespaces.Registry = new NamespacePrefixPair(SdmxConstants.RegistryNs10, PrefixConstants.Registry);
                    namespaces.Structure = new NamespacePrefixPair(
                        SdmxConstants.StructureNs10, 
                        PrefixConstants.Structure);
                    namespaces.Query = new NamespacePrefixPair(SdmxConstants.QueryNs10, PrefixConstants.Query);
                    namespaces.SchemaLocation = string.Format(
                        CultureInfo.InvariantCulture, 
                        "{0} SDMXMessage.xsd", 
                        SdmxConstants.MessageNs10);
                    break;
                case SdmxSchemaEnumType.VersionTwo:
                    namespaces.Common = new NamespacePrefixPair(SdmxConstants.CommonNs20, PrefixConstants.Common);

                    ////namespaces.Message = new NamespacePrefixPair(SdmxConstants.MessageNs20, PrefixConstants.Message);
                    namespaces.Message = new NamespacePrefixPair(SdmxConstants.MessageNs20, string.Empty);
                    namespaces.Generic = new NamespacePrefixPair(SdmxConstants.GenericNs20, PrefixConstants.Generic);
                    namespaces.Registry = new NamespacePrefixPair(SdmxConstants.RegistryNs20, PrefixConstants.Registry);
                    namespaces.Structure = new NamespacePrefixPair(
                        SdmxConstants.StructureNs20, 
                        PrefixConstants.Structure);
                    namespaces.Query = new NamespacePrefixPair(SdmxConstants.QueryNs20, PrefixConstants.Query);
                    namespaces.SchemaLocation = string.Format(
                        CultureInfo.InvariantCulture, 
                        "{0} SDMXMessage.xsd", 
                        SdmxConstants.MessageNs20);
                    break;
                case SdmxSchemaEnumType.VersionTwoPointOne:
                    namespaces.Common = new NamespacePrefixPair(SdmxConstants.CommonNs21, PrefixConstants.Common);
                    namespaces.Message = new NamespacePrefixPair(SdmxConstants.MessageNs21, PrefixConstants.Message);
                    namespaces.Generic = new NamespacePrefixPair(SdmxConstants.GenericNs21, PrefixConstants.Generic);
                    namespaces.Registry = new NamespacePrefixPair(SdmxConstants.RegistryNs21, PrefixConstants.Registry);
                    namespaces.Structure = new NamespacePrefixPair(
                        SdmxConstants.StructureNs21, 
                        PrefixConstants.Structure);
                    namespaces.Query = new NamespacePrefixPair(SdmxConstants.QueryNs21, PrefixConstants.Query);
                    namespaces.SchemaLocation = string.Format(
                        CultureInfo.InvariantCulture, 
                        "{0} SDMXMessage.xsd", 
                        SdmxConstants.MessageNs21);
                    break;
            }

            return namespaces;
        }
    }
}