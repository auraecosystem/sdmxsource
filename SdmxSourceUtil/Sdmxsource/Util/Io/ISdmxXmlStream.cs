// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ISdmxXmlStream.cs" company="EUROSTAT">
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
//   The interface used for XML streaming and carrying SDMX-ML message information
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Util.Io
{
    using System;
    using System.Xml;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    /// <summary>
    ///     The interface used for XML streaming and carrying SDMX-ML message information
    /// </summary>
    /// <example>
    ///     A sample implementation in C# of <see cref="ISdmxXmlStream" />.
    ///     <code source="..\ReUsingExamples\Structure\ReUsingStructureParsingManagerFast.cs" lang="cs" />
    /// </example> 
    public interface ISdmxXmlStream : IDisposable
    {
        #region Public Properties

        /// <summary>
        ///     Gets a value indicating whether it has reader.
        /// </summary>
        bool HasReader { get; }

        /// <summary>
        ///     Gets a value indicating whether it has writer.
        /// </summary>
        bool HasWriter { get; }

        /// <summary>
        ///     Gets the message type.
        /// </summary>
        MessageEnumType MessageType { get; }

        /// <summary>
        ///     Gets the reader.
        /// </summary>
        XmlReader Reader { get; }

        /// <summary>
        ///     Gets the registry type.
        /// </summary>
        RegistryMessageEnumType RegistryType { get; }

        /// <summary>
        ///     Gets the schema enum type.
        /// </summary>
        SdmxSchemaEnumType SdmxVersion { get; }

        /// <summary>
        ///     Gets the writer.
        /// </summary>
        XmlWriter Writer { get; }

        #endregion
    }
}