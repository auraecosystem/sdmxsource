// -----------------------------------------------------------------------
// <copyright file="EdiPrefix.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.EdiParser.Constants
{
    /// <summary>
    ///     The EDI prefix.
    /// </summary>
    public enum EdiPrefix
    {
        /// <summary>
        ///     The null
        /// </summary>
        Null = 0, 

        /// <summary>
        ///     The message start.
        /// </summary>
        MessageStart = 1, 

        /// <summary>
        ///     The interchange header.
        /// </summary>
        InterchangeHeader, 

        /// <summary>
        ///     The message identification.
        /// </summary>
        MessageIdentification, 

        /// <summary>
        ///     The message function.
        /// </summary>
        MessageFunction, 

        /// <summary>
        ///     The end message administration.
        /// </summary>
        EndMessageAdministration, 

        /// <summary>
        ///     The end message.
        /// </summary>
        EndMessage, 

        /// <summary>
        ///     The contact information.
        /// </summary>
        ContactInformation, 

        /// <summary>
        ///     The communication number.
        /// </summary>
        CommunicationNumber, 

        /// <summary>
        ///     The data start.
        /// </summary>
        DataStart, 

        /// <summary>
        ///     The dataset action.
        /// </summary>
        DatasetAction, 

        /// <summary>
        ///     The dataset date time.
        /// </summary>
        DatasetDatetime, 

        /// <summary>
        ///     The dataset send method.
        /// </summary>
        DatasetSendMethod, 

        /// <summary>
        ///     The dataset missing value Symbol.
        /// </summary>
        DatasetMissingValueSymbol, 

        /// <summary>
        ///     The dataset data.
        /// </summary>
        DatasetData, 

        /// <summary>
        ///     The dataset data attribute.
        /// </summary>
        DatasetDataAttribute, 

        /// <summary>
        ///     The dataset footnote section.
        /// </summary>
        DatasetFootnoteSection, 

        /// <summary>
        ///     The dataset attribute scope.
        /// </summary>
        DatasetAttributeScope, 

        /// <summary>
        ///     The dataset attribute coded.
        /// </summary>
        DatasetAttributeCoded, 

        /// <summary>
        ///     The message id provided by sender.
        /// </summary>
        MessageIdProvidedBySender, 

        /// <summary>
        ///     The dataset attribute un-coded.
        /// </summary>
        DatasetAttributeUncoded, 

        /// <summary>
        ///     The DSD reference.
        /// </summary>
        DsdReference, 

        /// <summary>
        ///     The message agency.
        /// </summary>
        MessageAgency, 

        /// <summary>
        ///     The receiving agency.
        /// </summary>
        ReceivingAgency, 

        /// <summary>
        ///     The sending agency.
        /// </summary>
        SendingAgency, 

        /// <summary>
        ///     The code list.
        /// </summary>
        Codelist, 

        /// <summary>
        ///     The code value.
        /// </summary>
        CodeValue, 

        /// <summary>
        ///     The DSD.
        /// </summary>
        Dsd, 

        /// <summary>
        ///     The attribute.
        /// </summary>
        Attribute, 

        /// <summary>
        ///     The dimension.
        /// </summary>
        Dimension, 

        /// <summary>
        ///     The concept.
        /// </summary>
        Concept, 

        /// <summary>
        ///     The string.
        /// </summary>
        String, 

        /// <summary>
        ///     The field length.
        /// </summary>
        FieldLength, 

        /// <summary>
        ///     The usage status.
        /// </summary>
        UseageStatus, 

        /// <summary>
        ///     The attribute attachment value.
        /// </summary>
        AttributeAttachmentValue, 

        /// <summary>
        ///     The code list reference.
        /// </summary>
        CodelistReference
    }
}