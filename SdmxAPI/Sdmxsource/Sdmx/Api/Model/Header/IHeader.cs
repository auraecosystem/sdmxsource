// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IHeader.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   A Header Contains any information to go at the beginning of an exchange message.
//   Methods are provided to write and read values.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Header
{
    #region Using directives

    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     A Header Contains any information to go at the beginning of an exchange message.
    ///     Methods are provided to write and read values.
    /// </summary>
    public interface IHeader
    {
        #region Public Properties

        /// <summary>
        ///     Gets the action.
        /// </summary>
        DatasetAction Action { get; }

        /// <summary>
        ///     Gets a map of any additional attributes that are stored in the header - the key is the field, such as Header.DSD_REF, the value is the value of that field
        /// </summary>
        /// <value> </value>
        IDictionary<string, string> AdditionalAttribtues { get; }

        /// <summary>
        ///     Gets the data provider reference.
        /// </summary>
        IStructureReference DataProviderReference { get; }

        /// <summary>
        ///     Gets the dataset id.
        /// </summary>
        string DatasetId { get; }

        /// <summary>
        ///     Gets the embargo date.
        /// </summary>
        DateTime? EmbargoDate { get; }

        /// <summary>
        ///     Gets the extracted.
        /// </summary>
        DateTime? Extracted { get; }

        /// <summary>
        ///     Gets the id.
        /// </summary>
        string Id { get; }

        /// <summary>
        ///     Gets the name.
        /// </summary>
        IDictionary<string, string> Name { get; }

        /// <summary>
        ///     Gets the prepared.
        /// </summary>
        DateTime? Prepared { get; }

        /// <summary>
        ///     Gets the receiver.
        /// </summary>
        IList<IParty> Receiver { get; }

        /// <summary>
        ///     Gets the reporting begin.
        /// </summary>
        DateTime? ReportingBegin { get; }

        /// <summary>
        ///     Gets the reporting end.
        /// </summary>
        DateTime? ReportingEnd { get; }

        /// <summary>
        ///     Gets the sender.
        /// </summary>
        IParty Sender { get; }

        /// <summary>
        ///     Gets the source.
        /// </summary>
        IDictionary<string, string> Source { get; }

        /// <summary>
        ///     Gets the structures.
        /// </summary>
        IList<IDatasetStructureReference> Structures { get; }

        /// <summary>
        ///     Gets a value indicating whether test.
        /// </summary>
        bool Test { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Gets the header value for a given field - for example getHeaderValue(Header.DSD_REF) would return the value given for the keyFamilyRef (SDMX 2.0)
        /// </summary>
        /// <param name="headerField">The field.
        /// </param>
        /// <returns>
        /// The <see cref="string"/> .
        /// </returns>
        string GetAdditionalAttribtue(string headerField);

        /// <summary>
        /// Gets the structure for the given id
        /// </summary>
        /// <param name="structureId">Structure Id
        /// </param>
        /// <returns>
        /// The <see cref="IDatasetStructureReference"/> .
        /// </returns>
        IDatasetStructureReference GetStructureById(string structureId);

        /// <summary>
        /// Gets a value indicating whether the Header instance has a value stored for this property in its additional attributes @See getAdditionalAttribtues()
        /// </summary>
        /// <param name="headerField">The field.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/> .
        /// </returns>
        bool HasAdditionalAttribtue(string headerField);

        #endregion
    }
}