// -----------------------------------------------------------------------
// <copyright file="StructureMutableWritingManager.cs" company="EUROSTAT">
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
namespace Estat.Sri.SdmxStructureMutableParser.Manager
{
    using System.Xml;

    using Estat.Sri.SdmxStructureMutableParser.Factory;

    using Org.Sdmxsource.Sdmx.Structureparser.Manager;

    /// <summary>
    ///     The structure writing manager implementation.
    ///     It supports only a small subset of SDMX v2.0.
    /// </summary>
    /// <remarks>
    ///     Only the following structures are supported:
    ///     - Category Schemes (<c>MetaDataflow Ref</c> are ignored)
    ///     - Codelists
    ///     - Concept schemes
    ///     - Dataflows
    ///     - Hierarchical Codelists
    ///     - KeyFamilies (DSD)
    /// </remarks>
    /// <example>
    ///     A sample implementation in C# of <see cref="StructureMutableWritingManager" />.
    ///     <code source="..\ReUsingExamples\Structure\ReUsingStructureWritingManagerFast.cs" lang="cs" />
    /// </example>
    public class StructureMutableWritingManager : StructureWriterManager
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureMutableWritingManager" /> class.
        /// </summary>
        /// <param name="writer">
        ///     The writer.
        /// </param>
        public StructureMutableWritingManager(XmlWriter writer)
            : base(new SdmxStructureWriterV2Factory(writer))
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureMutableWritingManager" /> class.
        /// </summary>
        public StructureMutableWritingManager()
            : base(new SdmxStructureWriterV2Factory())
        {
        }
    }
}