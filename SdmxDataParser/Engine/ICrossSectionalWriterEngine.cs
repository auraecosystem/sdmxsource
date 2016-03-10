// -----------------------------------------------------------------------
// <copyright file="ICrossSectionalWriterEngine.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.DataParser.Engine
{
    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;

    /// <summary>
    ///     The interface for SDMX Cross Sectional Data Writers
    /// </summary>
    /// <example>
    ///     A sample in C# for <see cref="ICrossSectionalWriterEngine" />
    ///     <code source="..\ReUsingExamples\DataWriting\ReUsingCrossWriter.cs" lang="cs" />
    /// </example>
    public interface ICrossSectionalWriterEngine : IWriterEngine
    {
        /// <summary>
        ///     Closes the writer. Makes to close any opened XSObservation/Section/XSGroup and write the closing dataset/message
        ///     elements.
        /// </summary>
        void Close();

        /// <summary>
        ///     Starts a dataset with the data conforming to the <paramref name="dsd" />
        /// </summary>
        /// <param name="dataflow">
        ///     The <see cref="IDataflowObject" />
        /// </param>
        /// <param name="dsd">
        ///     The <see cref="ICrossSectionalDataStructureObject" />
        /// </param>
        /// <param name="header">
        ///     The Dataset attributes
        /// </param>
        /// <exception cref="System.ArgumentNullException">
        ///     if the <paramref name="dsd" /> is null
        /// </exception>
        void StartDataset(IDataflowObject dataflow, ICrossSectionalDataStructureObject dsd, IDatasetHeader header);

        /// <summary>
        ///     Start a Cross Sectional Section
        /// </summary>
        void StartSection();

        /// <summary>
        ///     Start a Cross Sectional group
        /// </summary>
        void StartXSGroup();

        /// <summary>
        ///     Write a Cross Sectional Measure with <paramref name="measure" /> and <paramref name="value" />
        /// </summary>
        /// <param name="measure">
        ///     The measure code
        /// </param>
        /// <param name="value">
        ///     The measure value
        /// </param>
        void StartXSObservation(string measure, string value);

        /// <summary>
        ///     Write an <paramref name="attribute" /> and the <paramref name="value" />
        /// </summary>
        /// <param name="attribute">
        ///     The attribute concept id
        /// </param>
        /// <param name="value">
        ///     The value
        /// </param>
        void WriteAttributeValue(string attribute, string value);

        /// <summary>
        ///     Write a Cross Sectional DataSet <paramref name="key" /> and the <paramref name="value" />
        /// </summary>
        /// <param name="key">
        ///     The key. i.e. the dimension
        /// </param>
        /// <param name="value">
        ///     The value
        /// </param>
        void WriteDataSetKeyValue(string key, string value);

        /// <summary>
        ///     Write a Cross Sectional section <paramref name="key" /> and the <paramref name="value" />
        /// </summary>
        /// <param name="key">
        ///     The key. i.e. the dimension
        /// </param>
        /// <param name="value">
        ///     The value
        /// </param>
        void WriteSectionKeyValue(string key, string value);

        /// <summary>
        ///     Write a Cross Sectional Group <paramref name="key" /> and the <paramref name="value" />
        /// </summary>
        /// <param name="key">
        ///     The key. i.e. the dimension
        /// </param>
        /// <param name="value">
        ///     The value
        /// </param>
        void WriteXSGroupKeyValue(string key, string value);

        /// <summary>
        ///     Write a Cross Sectional measure <paramref name="key" /> and the <paramref name="value" />
        /// </summary>
        /// <param name="key">
        ///     The key. i.e. the dimension
        /// </param>
        /// <param name="value">
        ///     The value
        /// </param>
        void WriteXSObservationKeyValue(string key, string value);
    }
}