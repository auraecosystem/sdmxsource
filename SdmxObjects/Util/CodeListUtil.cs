// -----------------------------------------------------------------------
// <copyright file="CodeListUtil.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Util
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;

    /// <summary>
    ///     Utility methods for dealing with CodeLists.
    /// </summary>
    public class CodeListUtil
    {
        /// <summary>
        ///     Returns the size of the longest code contained in the CodeList.
        ///     Zero will be returned if there are no codes in the CodeList.
        /// </summary>
        /// <param name="codelistObject">
        ///     CodeList object
        /// </param>
        /// <returns>
        ///     The size of the longest code or zero.
        /// </returns>
        public static int DetermineMaxCodeLength(ICodelistSuperObject codelistObject)
        {
            IList<ICodeSuperObject> codes = codelistObject.Codes;
            int longestCodeLength = 0;
            foreach (ICodeSuperObject codeObjectBase in codes)
            {
                longestCodeLength = Math.Max(DetermineMaxCodeLength(codeObjectBase), longestCodeLength);
            }

            return longestCodeLength;
        }

        /// <summary>
        ///     The determine max code length.
        /// </summary>
        /// <param name="codeObject">
        ///     The code object.
        /// </param>
        /// <returns>
        ///     The <see cref="int" /> .
        /// </returns>
        private static int DetermineMaxCodeLength(ICodeSuperObject codeObject)
        {
            int longestCodeLength = codeObject.Id.Length;
            if (codeObject.HasChildren())
            {
                foreach (ICodeSuperObject child in codeObject.Children)
                {
                    longestCodeLength = Math.Max(DetermineMaxCodeLength(child), longestCodeLength);
                }
            }

            return longestCodeLength;
        }
    }
}