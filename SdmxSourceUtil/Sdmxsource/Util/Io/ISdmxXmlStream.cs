// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ISdmxXmlStream.cs" company="EUROSTAT">
//   TODO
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