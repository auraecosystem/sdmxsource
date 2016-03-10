// -----------------------------------------------------------------------
// <copyright file="IErrorList.cs" company="EUROSTAT">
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

    #endregion

    /// <summary>
    ///     Contains a list of error messages
    /// </summary>
    public interface IErrorList
    {
        /// <summary>
        ///     Gets a copy of the list, the first in the list is the last error in the stack, the last item in the list is the
        ///     originating error message
        /// </summary>
        /// <value> </value>
        IList<string> ErrorMessage { get; }

        /// <summary>
        ///     Gets a value indicating whether the is just a warning
        /// </summary>
        /// <value> </value>
        bool Warning { get; }
    }
}