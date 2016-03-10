// -----------------------------------------------------------------------
// <copyright file="IEdiWorkspace.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.EdiParser.Model
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.EdiParser.Model.Document;

    /// <summary>
    ///     The EdiWorkspace interface.
    /// </summary>
    public interface IEdiWorkspace : IDisposable
    {
        /// <summary>
        ///     Gets the dataset headers.
        /// </summary>
        /// <value>
        ///     The dataset headers.
        /// </value>
        IList<IDatasetHeader> DatasetHeaders { get; }

        /// <summary>
        ///     Gets a value indicating whether any <see cref="IEdiDataDocument" /> exist in this workspace.
        /// </summary>
        /// <value>
        ///     <c>true</c> if [has data]; otherwise, <c>false</c>.
        /// </value>
        bool HasData { get; }

        /// <summary>
        ///     Gets a value indicating whether any <see cref="ISdmxObjects" /> exist in this workspace.
        /// </summary>
        /// <value>
        ///     <c>true</c> if [has structures]; otherwise, <c>false</c>.
        /// </value>
        bool HasStructures { get; }

        /// <summary>
        ///     Gets the header.
        /// </summary>
        /// <value>
        ///     The header.
        /// </value>
        IHeader Header { get; }

        /// <summary>
        ///     Gets the merged objects.
        /// </summary>
        /// <value>
        ///     The merged objects.
        /// </value>
        ISdmxObjects MergedObjects { get; }

        /// <summary>
        ///     Gets the objects.
        /// </summary>
        /// <value>
        ///     The objects.
        /// </value>
        IList<ISdmxObjects> Objects { get; }

        /// <summary>
        ///     Gets the data reader.
        /// </summary>
        /// <param name="retrievalManager">
        ///     The retrieval manager.
        /// </param>
        /// <returns>
        ///     The <see cref="IDataReaderEngine" /> if this <see cref="HasData" /> is <c>True</c>; otherwise null.
        /// </returns>
        IDataReaderEngine GetDataReader(ISdmxObjectRetrievalManager retrievalManager);

        /// <summary>
        ///     Gets the data reader.
        /// </summary>
        /// <param name="keyFamily">
        ///     The key family.
        /// </param>
        /// <param name="dataflow">
        ///     The dataflow (Optional).
        /// </param>
        /// <returns>
        ///     The <see cref="IDataReaderEngine" /> if this <see cref="HasData" /> is <c>True</c>; otherwise null.
        /// </returns>
        IDataReaderEngine GetDataReader(IDataStructureObject keyFamily, IDataflowObject dataflow);
    }
}