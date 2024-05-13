// -----------------------------------------------------------------------
// <copyright file="TestRegexUtil.cs" company="EUROSTAT">
//   Date Created : 2024-05-13
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxSourceUtilTests.
//     SdmxSourceUtilTests is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxSourceUtilTests is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxSourceUtilTests.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

using System;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Org.Sdmxsource.Util.Regexpr;

namespace SdmxSourceUtilTests
{
    [TestFixture]
    public class TestRegexUtil
    {
        [Test]
        public void TestWildcardToRegEx()
        {
            string wildcardString = "UK%IND%";
            string wildcard = "%";

            Regex regex = RegexUtil.WildcardToRegEx(wildcardString, wildcard);
            Assert.IsTrue(regex.IsMatch("UK123IND_FF")); //Wildcard replaced with number and letters
            Assert.IsTrue(regex.IsMatch("UKIND_FF")); //Wildcard replaced with nothing
            Assert.IsTrue(regex.IsMatch("UKXIND_FF")); //Wildcard letters only
            Assert.IsFalse(regex.IsMatch("U123IND_FF")); //No match as it does not start with UK
        }

        [Test]
        public void TestWildcardToRegExdifferentChar()
        {
            string wildcardString = "UK*IND%";
            string wildcard = "*";

            Regex regex = RegexUtil.WildcardToRegEx(wildcardString, wildcard);
            Assert.IsTrue(regex.IsMatch("UK123IND%")); //Wildcard replaced with number and letters
            Assert.IsTrue(regex.IsMatch("UKIND%")); //Wildcard replaced with nothing
            Assert.IsTrue(regex.IsMatch("UKXIND%")); //Wildcard letters only
            Assert.IsFalse(regex.IsMatch("U123IND%")); //No match as it does not start with UK
            Assert.IsFalse(regex.IsMatch("U123IND_NOPE")); //No match as the end % in the original string does not mean wildcard
        }

        /// Ensures . and * characters are replaced with [.][*] before the pattern is built
        [Test]
        public void TestWildcardToRegExWithRegexChars()
        {
            string wildcardString = "EUR.UK-%42";
            string wildcard = "%";

            Regex regex = RegexUtil.WildcardToRegEx(wildcardString, wildcard);
            Assert.True(regex.IsMatch("EUR.UK-A42")); //Wildcard replaced with number and letters
            Assert.False(regex.IsMatch("EUR-UK-A42")); //Wildcard replaced with number and letters
        }
    }
}
