// -----------------------------------------------------------------------
// <copyright file="StructureValidationManager.cs" company="EUROSTAT">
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
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Manager.Output;
    using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model;
    using Org.Sdmxsource.Util.Io;

    /// <summary>
    ///     The structure validation manager implementation
    /// </summary>
    public class StructureValidationManager : BaseParsingManager, IStructureValidationManager
    {
        /// <summary>
        ///     The output format.
        /// </summary>
        private static readonly StructureOutputFormat _outputFormat =
            StructureOutputFormat.GetFromEnum(StructureOutputFormatEnumType.SdmxV21StructureDocument);

        /// <summary>
        ///     The _readable data location factory
        /// </summary>
        private readonly IReadableDataLocationFactory _readableDataLocationFactory;

        /// <summary>
        ///     The structure parsing manager.
        /// </summary>
        private readonly IStructureParsingManager _structureParsingManager;

        /// <summary>
        ///     The structure writing manager.
        /// </summary>
        private readonly IStructureWriterManager _structureWritingManager;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureValidationManager" /> class.
        /// </summary>
        /// <param name="structureParsingManager">
        ///     The structure parsing manager.
        /// </param>
        /// <param name="structureWritingManager">
        ///     The structure writing manager.
        /// </param>
        /// <param name="readableDataLocationFactory">
        ///     The readable data location factory.
        /// </param>
        public StructureValidationManager(
            IStructureParsingManager structureParsingManager, 
            IStructureWriterManager structureWritingManager, 
            IReadableDataLocationFactory readableDataLocationFactory)
        {
            this._structureParsingManager = structureParsingManager ?? new StructureParsingManager();
            this._structureWritingManager = structureWritingManager ?? new StructureWriterManager();
            this._readableDataLocationFactory = readableDataLocationFactory ?? new ReadableDataLocationFactory();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureValidationManager" /> class.
        /// </summary>
        /// <param name="sdmxSchema">
        ///     The sdmx schema.
        /// </param>
        public StructureValidationManager(SdmxSchemaEnumType sdmxSchema)
            : base(sdmxSchema)
        {
            this._structureWritingManager = new StructureWriterManager();
            this._structureParsingManager = new StructureParsingManager(sdmxSchema);
        }

        /// <summary>
        ///     Validates a structure is compliant to the 2.1 SDMX schema, by writing it out as SDMX and validating against the
        ///     schema.
        ///     WARNING: This implementation writes temporary to memory.
        /// </summary>
        /// <param name="maintainableBean">
        ///     The maintainable object
        /// </param>
        public virtual void ValidateStructure(IMaintainableObject maintainableBean)
        {
            using (var memoryStream = new MemoryStream())
            {
                this._structureWritingManager.WriteStructure(
                    maintainableBean, 
                    null, 
                    new SdmxStructureFormat(_outputFormat), 
                    memoryStream);
                memoryStream.Position = 0;

                using (
                    IReadableDataLocation dataLocation =
                        this._readableDataLocationFactory.GetReadableDataLocation(memoryStream.ToArray()))
                {
                    this._structureParsingManager.ParseStructures(dataLocation);
                }
            }
        }
    }
}