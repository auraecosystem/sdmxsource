// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StructureWritingManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The structure writing manager implementation.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Structureparser.Manager
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Xml;

    using Org.Sdmxsource.Sdmx.Api.Exception;

    using log4net;

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Manager.Output;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Structureparser.Factory;

    /// <summary>
    ///   The structure writing manager implementation.
    /// </summary>
    /// <example>
    ///   A sample implementation in C# of <see cref="StructureWritingManager" />.
    ///   <code source="..\ReUsingExamples\Structure\ReUsingStructureWritingManager.cs" lang="cs" />
    /// </example>
    public class StructureWritingManager : IStructureWritingManager
    {
        #region Static Fields

        /// <summary>
        ///   The log.
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(StructureWritingManager));

        private IStructureWriterFactory _structureWriterFactory;


        public IStructureWriterFactory StructureWriterFactory
        {
            set
            {
                _structureWriterFactory = value;
            }
        }

         #endregion

        /// <summary>
        /// The write structures.
        /// </summary>
        /// <param name="sdmxObjects">
        /// The sdmx objects.
        /// </param>
        /// <param name="outputFormat">
        /// The output format.
        /// </param>
        /// <param name="outputStream">
        /// The output stream.
        /// </param>
        public void WriteStructures(ISdmxObjects sdmxObjects, IStructureFormat outputFormat, StreamWriter outputStream)
        {
            _log.Debug("Write Structures as " + outputFormat);
            this.GetStructureWritingEngine(outputFormat, outputStream).WriteStructures(sdmxObjects);
        }

        /// <summary>
        ///   The write structure.
        /// </summary>
        /// <param name="sdmxObject"> The sdmx object. </param>
        /// <param name="header"> The header. </param>
        /// <param name="outputFormat"> The output format. </param>
        /// <param name="outputStream"> The output stream. </param>
        /// <exception cref="NotImplementedException"></exception>
        public void WriteStructure(
            IMaintainableObject sdmxObject, IHeader header, IStructureFormat outputFormat, StreamWriter outputStream)
        {
            _log.Debug("Write Structure '" + sdmxObject + "' as " + outputFormat);
            this.GetStructureWritingEngine(outputFormat, outputStream).WriteStructure(sdmxObject);
        }

        /// <summary>
        /// The get structure writing engine.
        /// </summary>
        /// <param name="outputFormat">
        /// The output format.
        /// </param>
        /// <param name="outputStream">
        /// The output stream.
        /// </param>
        /// <returns>
        /// The <see cref="IStructureWriterEngine"/>.
        /// </returns>
        private IStructureWriterEngine GetStructureWritingEngine(
            IStructureFormat outputFormat, StreamWriter outputStream)
        {
            /*var instances = from t in Assembly.GetExecutingAssembly().GetTypes()
                            where
                                t.GetInterfaces().Contains(typeof(IStructureWriterFactory))
                                && t.GetConstructor(Type.EmptyTypes) != null
                            select Activator.CreateInstance(t) as IStructureWriterFactory;*/

            IStructureWriterEngine engine = this._structureWriterFactory.GetStructureWriterEngine(outputFormat, outputStream);
            if (engine != null)
            {
                return engine;
              }

            throw new UnsupportedException("Could not write structures out in format: " + outputFormat);
        }
    }
}