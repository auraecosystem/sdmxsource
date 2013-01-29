// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICrossSectionalWriterEngine.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The interface for SDMX Cross Sectional Data Writers
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.SdmxDataParser.Engine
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
        #region Public Properties

        /// <summary>
        ///     Gets the total number of Cross Sectional Observations Written.
        /// </summary>
        int TotalObservationsWritten { get; }

        /// <summary>
        ///     Gets the total number of Cross Sectional Sections Written.
        /// </summary>
        int TotalSectionsWritten { get; }

        /// <summary>
        ///     Gets the total number of Cross Sectional Groups Written.
        /// </summary>
        int TotalXSGroupsWritten { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Starts a dataset with the data conforming to the <paramref name="dsd"/>
        /// </summary>
        /// <param name="dsd">
        /// The <see cref="ICrossSectionalDataStructureObject"/>
        /// </param>
        /// <param name="header">
        /// The Dataset attributes
        /// </param>
        /// <exception cref="System.ArgumentNullException">
        /// if the <paramref name="dsd"/> is null
        /// </exception>
        void StartDataset(ICrossSectionalDataStructureObject dsd, IDatasetHeader header);

        /// <summary>
        ///     Start a Cross Sectional Section
        /// </summary>
        void StartSection();

        /// <summary>
        ///     Start a Cross Sectional group
        /// </summary>
        void StartXSGroup();

        /// <summary>
        /// Write a Cross Sectional Measure with <paramref name="measure"/> and <paramref name="value"/>
        /// </summary>
        /// <param name="measure">
        /// The measure code
        /// </param>
        /// <param name="value">
        /// The measure value
        /// </param>
        void StartXSObservation(string measure, string value);

        /// <summary>
        /// Write an <paramref name="attribute"/> and the <paramref name="value"/>
        /// </summary>
        /// <param name="attribute">
        /// The attribute concept id
        /// </param>
        /// <param name="value">
        /// The value
        /// </param>
        void WriteAttributeValue(string attribute, string value);

        /// <summary>
        /// Write a Cross Sectional section <paramref name="key"/> and the <paramref name="value"/>
        /// </summary>
        /// <param name="key">
        /// The key. i.e. the dimension
        /// </param>
        /// <param name="value">
        /// The value
        /// </param>
        void WriteSectionKeyValue(string key, string value);

        /// <summary>
        /// Write a Cross Sectional DataSet <paramref name="key"/> and the <paramref name="value"/>
        /// </summary>
        /// <param name="key">
        /// The key. i.e. the dimension
        /// </param>
        /// <param name="value">
        /// The value
        /// </param>
        void WriteXSDataSetKeyValue(string key, string value);

        /// <summary>
        /// Write a Cross Sectional Group <paramref name="key"/> and the <paramref name="value"/>
        /// </summary>
        /// <param name="key">
        /// The key. i.e. the dimension
        /// </param>
        /// <param name="value">
        /// The value
        /// </param>
        void WriteXSGroupKeyValue(string key, string value);

        /// <summary>
        /// Write a Cross Sectional measure <paramref name="key"/> and the <paramref name="value"/>
        /// </summary>
        /// <param name="key">
        /// The key. i.e. the dimension
        /// </param>
        /// <param name="value">
        /// The value
        /// </param>
        void WriteXSObservationKeyValue(string key, string value);

        #endregion
    }
}