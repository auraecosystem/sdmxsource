// -----------------------------------------------------------------------
// <copyright file="ISdmxReader.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Exception;

    #endregion

    /// <summary>
    ///     The SdmxReader is a technology independent definition of a reader for SDMX-ML files
    /// </summary>
    public interface ISdmxReader
    {
        /// <summary>
        ///     Gets a map of all the attributes present on the current node
        /// </summary>
        /// <value> </value>
        IDictionary<string, string> Attributes { get; }

        /// <summary>
        ///     Gets the name of the currentElement
        /// </summary>
        /// <value> </value>
        string CurrentElement { get; }

        /// <summary>
        ///     Gets the value in the current element - returns null if there is no value
        /// </summary>
        /// <value> </value>
        string CurrentElementValue { get; }

        /// <summary>
        ///     Closes any underlying resource
        /// </summary>
        void Close();

        /// <summary>
        ///     Gets an attribute value with the given name, if mandatory is true then will enforce the response is not null
        /// </summary>
        /// <param name="attributeName">The attribute name. </param>
        /// <param name="mandatory">Mandatory parameter. </param>
        /// <returns>
        ///     The <see cref="string" /> .
        /// </returns>
        /// <exception cref="SdmxSemmanticException">
        ///     if mandatory is true and the attribute is not present
        /// </exception>
        string GetAttributeValue(string attributeName, bool mandatory);

        /// <summary>
        ///     Reads the next element returning the value.  The response is null if there is no more elements to read
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        bool MoveNextElement();

        /// <summary>
        ///     Moves to the position in the file with the element name, returns true if the move was successful, false if no
        ///     element was found
        /// </summary>
        /// <param name="element">Element parameter. </param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        bool MoveToElement(string element);

        /// <summary>
        ///     The move to element.
        /// </summary>
        /// <param name="element">
        ///     The element.
        /// </param>
        /// <param name="doNoMovePast">
        ///     The do no move past.
        /// </param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        bool MoveToElement(string element, string doNoMovePast);

        /**
         * Reads the next element enforcing it is one of the following elements
         * @param expectedElement this can not be null
         * @return will return a value that matches one of the expected values, response can never be null
         * @throws SdmxSemmanticException if the next element does not match the expected element
         */

        // string readNextElement(string...expectedElement) throws SdmxSemmanticException;

        /**
         * Takes a peek at the next element without moving the parser forward
         * @return
         */

        // string peek();
    }
}