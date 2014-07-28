namespace Org.Sdmxsource.Sdmx.EdiParser.Model.Reader
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.EdiParser.Model.Document;

    /// <summary>
    /// The EdiAbstractPositionalReader interface.
    /// </summary>
    public interface IEdiAbstractPositionalReader : IEdiReader
    {
        /// <summary>
        /// Gets the metadata for the EDI document that this EDI data segment came from
        /// </summary> 
        IEdiMetadata EdiDocumentMetadata { get; }

        /// <summary>
        /// Gets the preparation date of this EDI data segment
        /// </summary> 
        DateTime PreparationDate { get; }

        /// <summary>
        /// Gets the agency that maintains the structures defined by the data
        /// </summary> 
        string MessageAgency { get; }

        /// <summary>
        /// Gets the sending Agency 
        /// </summary> 
        IParty SendingAgency { get; }

        /// <summary>
        /// Gets the receiving Agency 
        /// </summary> 
        string RecievingAgency { get; }

    }
}