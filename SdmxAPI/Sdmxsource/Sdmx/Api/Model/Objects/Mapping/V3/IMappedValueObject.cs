// -----------------------------------------------------------------------
// <copyright file="IMappedValueObject.cs" company="EUROSTAT">
//   Date Created : 2013-05-09
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3
{
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using System.ComponentModel;
    using System.Text.RegularExpressions;

    public enum Properties
    {
        [Description("Is RegEx")]
        IsRegEx,

        [Description("Substring Start Index")]
        SubstringStartIndex,

        [Description("Substring End Index")]
        SubstringEndIndex,

        [Description("Source Value")]
        SourceValue,

        [Description("Mapped Value")]
        MappedValue
    }

    /// <summary>
    ///  Defines the rule for a mapping from a single source value for example
    ///  to map a value GBP, the value should simply be GBP.  However complex rules such as value must
    ///  start with GBP can be applied using value as GBP and an end index of 2 (0 indexed) which is interpreted as 
    ///  the first three letters should be GBP.  The value may also be a regular expression used to pattern match.
    /// </summary> 
    public interface IMappedValueObject : ISdmxObject
    {

        /// <summary>
        ///  Properties as reported in the Diff 
        /// </summary> 
        //enum Properties {
        //	RegEx("Is RegEx"),
        //	SubstringStartIdx("Substring Start Index"),
        //	SubstringEndIdx("Substring End Index"),
        //	SourceValue("Source Value"),
        //	MappedValue("Mapped Value");

        //	private string property;

        //	private Properties(string property) {
        //		this.property = property;
        //	}

        //	public string GetProperty() {
        //		return property;
        //	}
        //}

        /// <summary>
        /// </summary>
        /// <returns>
        /// IsRegEx() is true, returns the compiled pattern, otherwise returns null
        /// </returns> 
        Regex Pattern { get; }

        /// <summary> 
        /// </summary>
        /// <returns>
        ///  the value to match
        /// </returns> 
        string Value { get; }

        /// <summary>  
        /// </summary>
        /// <returns>
        ///  true if the value should be processed as a regular expression
        /// </returns> 
        bool IsRegEx();

        /// <summary>  
        /// </summary>
        /// <returns>
        ///  the start index of the string to match, zero indexed, -1 to indicate N/A 
        /// </returns> 
        int StartIndex { get; }

        /// <summary>
        /// </summary>
        /// <returns>
        ///  the end index of the string to match, zero indexed, -1 to indicate N/A
        /// </returns> 
        int EndIndex { get; }

    }

}