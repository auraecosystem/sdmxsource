// -----------------------------------------------------------------------
// <copyright file="MessageFunctionExtension.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.EdiParser.Extension
{
    using System;
    using System.Text;

    using Org.Sdmxsource.Sdmx.EdiParser.Constants;

    /// <summary>
    ///     The message function extension.
    /// </summary>
    public static class MessageFunctionExtension
    {
        /// <summary>
        ///     Gets the EDI string.
        /// </summary>
        /// <param name="messageFunction">
        ///     The message function.
        /// </param>
        /// <returns>
        ///     The EDI string
        /// </returns>
        /// <exception cref="System.ArgumentOutOfRangeException">
        ///     messageFunction;Not supported value.
        /// </exception>
        public static string GetEdiString(this MessageFunction messageFunction)
        {
            switch (messageFunction)
            {
                case MessageFunction.Null:
                    return null;
                case MessageFunction.StatisticalDefinitions:
                case MessageFunction.StatisticalData:
                    return messageFunction.ToString("D");
                case MessageFunction.DataSetList:
                    return "DSL";
                default:
                    throw new ArgumentOutOfRangeException("messageFunction", messageFunction, "Not supported value.");
            }
        }

        /// <summary>
        ///     Gets from EDI string.
        /// </summary>
        /// <param name="ediStr">
        ///     The EDI string.
        /// </param>
        /// <exception cref="System.ArgumentException">
        ///     Unknown Message Function
        /// </exception>
        /// <returns>
        ///     The <see cref="MessageFunction" />.
        /// </returns>
        public static MessageFunction GetFromEdiStr(string ediStr)
        {
            Array currentMfs = Enum.GetValues(typeof(MessageFunction));
            foreach (MessageFunction currentMf in currentMfs)
            {
                if (currentMf != MessageFunction.Null)
                {
                    if (currentMf.GetEdiString().Equals(ediStr))
                    {
                        return currentMf;
                    }
                }
            }

            var sb = new StringBuilder();
            string concat = string.Empty;
            foreach (MessageFunction currentMf in currentMfs)
            {
                sb.Append(concat);
                sb.Append(currentMf.GetEdiString());
                concat = ", ";
            }

            throw new ArgumentException("Unknown Message Function : " + ediStr + " (valid types are - " + sb + ")");
        }

        /// <summary>
        ///     Determines whether the specified message function defines an Edi message that can contain data
        /// </summary>
        /// <param name="messageFunction">
        ///     The message function.
        /// </param>
        /// <returns>
        ///     Returns true if the message function defines an Edi message that can contain data.
        /// </returns>
        public static bool IsData(this MessageFunction messageFunction)
        {
            return messageFunction == MessageFunction.StatisticalData || messageFunction == MessageFunction.DataSetList;
        }

        /// <summary>
        ///     Determines whether the specified message function is structure.
        /// </summary>
        /// <param name="messageFunction">
        ///     The message function.
        /// </param>
        /// <returns>
        ///     Returns true if the message function defines an Edi message that can contain structures.
        /// </returns>
        public static bool IsStructure(this MessageFunction messageFunction)
        {
            return messageFunction == MessageFunction.StatisticalDefinitions
                   || messageFunction == MessageFunction.DataSetList;
        }
    }
}