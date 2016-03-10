// -----------------------------------------------------------------------
// <copyright file="WriterHelper.cs" company="EUROSTAT">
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
namespace Estat.Sri.SdmxParseBase.Helper
{
    using Org.Sdmxsource.Sdmx.Api.Exception;

    /// <summary>
    ///     This class contains static helper methods
    /// </summary>
    public static class WriterHelper
    {
        /// <summary>
        ///     Check if the specified <paramref name="errors" /> contains any errors. i.e. is not empty. If it is not empty an
        ///     <see cref="SdmxNotImplementedException" />
        ///     is thrown
        /// </summary>
        /// <param name="errors">
        ///     The string containing
        /// </param>
        /// <exception cref="SdmxNotImplementedException">
        ///     the specified
        ///     <paramref name="errors" />
        ///     is not empty and contains errors
        /// </exception>
        public static void ValidateErrors(string errors)
        {
            if (!string.IsNullOrEmpty(errors))
            {
                throw new SdmxNotImplementedException(errors);
            }
        }
    }
}