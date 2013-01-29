// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IStructureWritingEngine.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Classes that support this interface can write one or many structures.
//   <p />
//   The location and format that the structures are written to and in, are implementation dependent.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Engine
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     Classes that support this interface can write one or many structures.
    ///     <p />
    ///     The location and format that the structures are written to and in, are implementation dependent.
    /// </summary>
    public interface IStructureWritingEngine
    {
        #region Public Methods and Operators

        /// <summary>
        /// Writes the @maintainableObject out to the output location in the format specified by the implementation
        /// </summary>
        /// <param name="maintainableObject">
        /// The maintainableObject.
        /// </param>
        void WriteStructure(IMaintainableObject maintainableObject);

        /// <summary>
        /// Writes the sdmxObjects to the output location in the format specified by the implementation
        /// </summary>
        /// <param name="sdmxObjects">SDMX objects
        /// </param>
        void WriteStructures(ISdmxObjects sdmxObjects);

        #endregion
    }
}