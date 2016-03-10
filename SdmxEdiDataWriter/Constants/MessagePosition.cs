// -----------------------------------------------------------------------
// <copyright file="MessagePosition.cs" company="EUROSTAT">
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
    ///     The message position.
    /// </summary>
    public enum MessagePosition
    {
        /// <summary>
        ///     The message identification.
        /// </summary>
        MessageIdentification, 

        /// <summary>
        ///     The message function.
        /// </summary>
        MessageFunction, 

        /// <summary>
        ///     The codelist maintenance agency.
        /// </summary>
        CodelistMaintenanceAgency, 

        /// <summary>
        ///     The receiver identification.
        /// </summary>
        ReceiverIdentification, 

        /// <summary>
        ///     The sender identification.
        /// </summary>
        SenderIdentification, 

        /// <summary>
        ///     The concept identifier.
        /// </summary>
        ConceptIdentifier, 

        /// <summary>
        ///     The concept name.
        /// </summary>
        ConceptName, 

        /// <summary>
        ///     The codelist identifier.
        /// </summary>
        CodelistIdentifier, 

        /// <summary>
        ///     The code value.
        /// </summary>
        CodeValue, 

        /// <summary>
        ///     The code description.
        /// </summary>
        CodeDescription, 

        /// <summary>
        ///     The key family identifier.
        /// </summary>
        KeyFamilyIdentifier, 

        /// <summary>
        ///     The key family name.
        /// </summary>
        KeyFamilyName, 

        /// <summary>
        ///     The dimension.
        /// </summary>
        Dimension, 

        /// <summary>
        ///     The attribute.
        /// </summary>
        Attribute, 

        /// <summary>
        ///     The codelist reference.
        /// </summary>
        CodelistReference
    }
}