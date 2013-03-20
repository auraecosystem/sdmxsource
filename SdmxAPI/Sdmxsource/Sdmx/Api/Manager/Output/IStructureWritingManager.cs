// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IStructureWritingManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The structure writing manager is responsible for writing SdmxObject objects to an output stream as SDMX / EDI documents.
//   <p />
//   The Interface gives options for the type of SDMX document to be output
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Output
{
    #region Using directives

    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The structure writing manager is responsible for writing SdmxObject objects to an output stream as SDMX / EDI documents.
    ///     <p />
    ///     The Interface gives options for the type of SDMX document to be output
    /// </summary>
    /// <example>
    ///     A sample implementation in C# of <see cref="IStructureWritingManager" /> using an implementation that supports both SDMX v2.0 and v2.1
    ///     <code source="..\ReUsingExamples\Structure\ReUsingStructureWritingManager.cs" lang="cs" />
    /// </example>
    /// <example>
    ///     A sample implementation in C# of <see cref="IStructureWritingManager" /> using a fast implementation that supports only a subset of SDMX v2.0
    ///     <code source="..\ReUsingExamples\Structure\ReUsingStructureWritingManagerFast.cs" lang="cs" />
    /// </example> 
    public interface IStructureWritingManager
    {
        #region Public Methods and Operators


        /// <summary>
        /// Writes the contents of the beans out to the output stream in the format specified.
        /// Will write the header information contained within the SdmxBeans container if there is a header present.  If the header
        /// is not present a default header will be created
        /// </summary>
        /// <param name="sdmxObjects">
        /// The sdmx objects to write to the output stream.
        /// </param>
        /// <param name="outputFormat">
        /// The output format of the message (required)
        /// </param>
        /// <param name="outputStream">
        /// the stream to write to, the stream is closed on completion, this can be null if not required (i.e the outputFormat may contain a writer)
        /// </param>
        void WriteStructures(ISdmxObjects sdmxObjects, IStructureFormat outputFormat, StreamWriter outputStream);


        /// <summary>
        /// Writes the contents of the bean out to the output stream in the version specified.
        /// </summary>
        /// <param name="sdmxObject">
        /// The sdmxObjects to write to the output stream
        /// </param>
        /// <param name="header">
        /// can be null, if null will create a default header
        /// </param>
        /// <param name="outputFormat">
        /// the output format of the message (required)
        /// </param>
        /// <param name="outputStream">
        /// the stream to write to, the stream is NOT closed on completion, this can be null if not required (i.e the outputFormat may contain a writer)
        /// </param>
        void WriteStructure(
            IMaintainableObject sdmxObject, IHeader header, IStructureFormat outputFormat, StreamWriter outputStream);

       

        #endregion
    }
}