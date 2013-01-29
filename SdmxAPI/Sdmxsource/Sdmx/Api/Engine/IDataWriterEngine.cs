// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataWriterEngine.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   A DataWriterEngine has the ability to write data to a given location in a given format based on the calls to the methods provided.
//   <p />
//   The Data Format that is written out depends on the implementation of the DataWriter.
//   <p />
//   The output location also depends on the implementation of the DataWriter
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Engine
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;

    #endregion

    /// <summary>
    ///     A DataWriterEngine has the ability to write data to a given location in a given format based on the calls to the methods provided.
    ///     <p />
    ///     The Data Format that is written out depends on the implementation of the DataWriter.
    ///     <p />
    ///     The output location also depends on the implementation of the DataWriter
    /// </summary>
    /// <example>
    ///     A sample in C# for <see cref="IDataWriterEngine" />
    ///     <code source="..\ReUsingExamples\DataWriting\ReUsingCompactWriter.cs" lang="cs" />
    /// </example>
    public interface IDataWriterEngine : IWriterEngine
    {
        #region Public Methods and Operators

        /// <summary>
        ///     Completes the XML document, closes off all the tags, closes any resources.
        ///     <b>NOTE</b> It is very important to close off a completed DataWriterEngine, as this ensures any output is written to the given location, and any resources are closed.  If this call
        ///     is not made, the output document may be incomplete.
        ///     Validates the following
        ///     <ul>
        ///         <li>The last series key or group key has been completed</li>
        ///     </ul>
        /// </summary>
        void Close();

        /// <summary>
        /// Starts a dataset with the data conforming to the DSD
        /// </summary>
        /// <param name="dsd">The datastructure object.
        /// </param>
        /// <param name="header">Datset header
        /// </param>
        /// <exception cref="System.ArgumentException">
        /// if the dsd is null
        /// </exception>
        void StartDataset(IDataStructureObject dsd, IDatasetHeader header);

        /// <summary>
        /// Starts a group with the given id, the subsequent calls to <c>writeGroupKeyValue</c> will write the id/values to this group.  After
        ///     the group key is complete <c>writeAttributeValue</c> may be called to add attributes to this group.
        ///     <p/>
        ///     <b>Example Useage</b>
        ///     A group 'demo' is made up of 3 concepts (Country/Sex/Status), and has an attribute (Collection).
        ///     <code>
        /// DataWriterEngine dre = //Create instance
        ///     dre.startGroup("demo");
        ///     dre.writeGroupKeyValue("Country", "FR");
        ///     dre.writeGroupKeyValue("Sex", "M");
        ///     dre.writeGroupKeyValue("Status", "U");
        ///     dre.writeAttributeValue("Collection", "A");
        /// </code>
        /// Any subsequent calls, for example to start a series, or to start a new group, will close off this exiting group.
        /// </summary>
        /// <param name="groupId">Group Id
        /// </param>
        void StartGroup(string groupId);

        /// <summary>
        ///     Starts a new series, closes off any existing series keys or attribute/observations.
        /// </summary>
        void StartSeries();

        /// <summary>
        /// Writes an attribute value for the given id.
        ///     <p/>
        ///     If this method is called immediately after a <c>writeSeriesKeyValue</c> method call then it will write
        ///     the attribute at the series level.  If it is called after a <c>writeGroupKeyValue</c> it will write the attribute against the group.
        ///     <p/>
        ///     If this method is called immediately after a <c>writeObservation</c> method call then it will write the attribute at the observation level.
        /// </summary>
        /// <param name="id">
        /// the id of the given value for example 'OBS_STATUS'
        /// </param>
        /// <param name="value_ren">
        /// The value_ren.
        /// </param>
        void WriteAttributeValue(string id, string value_ren);

        /// <summary>
        /// Writes a group key value, for example 'Country' is 'France'.  A group may contain multiple id/value pairs in the key, so this method may be called consecutively with an id / value for each key item.
        ///     <p/>
        ///     If this method is called consecutively multiple times and a duplicate id is passed in, then an exception will be thrown, as a group can only declare one value for a given id.
        ///     <p/>
        ///     The <c>startGroup</c> method must be called before calling this method to add the first id/value, as the WriterEngine needs to know what group to assign the id/values to.
        /// </summary>
        /// <param name="id">
        /// the id of the concept or dimension
        /// </param>
        /// <param name="value_ren">
        /// The value_ren.
        /// </param>
        void WriteGroupKeyValue(string id, string value_ren);

        /// <summary>
        /// Writes an Observation value against the current series.
        ///     <p/>
        ///     The current series is determined by the latest writeKeyValue call,
        ///     If this is a cross sectional dataset, then the obsConcept is expected to be the cross sectional concept value - for example if this is cross sectional on Country the id may be "FR"
        ///     If this is a time series dataset then the obsConcept is expected to be the observation time - for example 2006-12-12
        ///     <p/>
        ///     Validates the following:
        ///     <ul>
        ///         <li>The obsTime string format is one of an allowed SDMX time format</li>
        ///         <li>The obsTime does not replicate a previously reported obsTime for the current series</li>
        ///     </ul>
        /// </summary>
        /// <param name="obsIdValue">
        /// may be time, or the cross section value
        /// </param>
        /// <param name="obsValue">
        /// the observation value - can be numerical
        /// </param>
        void WriteObservation(string obsIdValue, string obsValue);

        /// <summary>
        /// Writes an Observation value against the current series
        ///     <p/>
        ///     The date is formatted as a string, the format rules are determined by the TIME_FORMAT argument
        ///     <p/>
        ///     Validates the following:
        ///     <ul>
        ///         <li>The obsTime does not replicate a previously reported obsTime for the current series</li>
        ///     </ul>
        /// </summary>
        /// <param name="obsTime">
        /// the time of the observation
        /// </param>
        /// <param name="obsValue">
        /// the observation value - can be numerical
        /// </param>
        /// <param name="sdmxSwTimeFormat">
        /// the time format to format the obsTime in when converting to a string
        /// </param>
        void WriteObservation(DateTime obsTime, string obsValue, TimeFormat sdmxSwTimeFormat);

        /// <summary>
        /// Writes a series key value.  This will have the effect of closing off any observation, or attribute values if they are any present
        ///     <p/>
        ///     If this method is called after calling writeAttribute or writeObservation, then the engine will start a new series.
        /// </summary>
        /// <param name="id">
        /// the id of the value for example 'Country'
        /// </param>
        /// <param name="value_ren">
        /// The value_ren.
        /// </param>
        void WriteSeriesKeyValue(string id, string value_ren);

        #endregion
    }
}