// -----------------------------------------------------------------------
// <copyright file="TestValidationUtil.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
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

namespace SdmxSourceUtilTests
{
    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Util.Objects;

    /// <summary>
    ///     Test unit for <see cref="ValidationUtil"/>
    /// </summary>
    [TestFixture]
    public class TestValidationUtil
    {
        #region Public Methods and Operators

        /// <summary>
        /// Test unit for <see cref="ValidationUtil.CleanAndValidateId"/>
        /// </summary>
        /// <param name="id">
        /// The id.
        /// </param>
        /// <param name="startWithInteger">
        /// The start With Integer.
        /// </param>
        [Test]
        [TestCase("PAOK", false)]
        [TestCase("PAOK1", false)]
        [TestCase("paok1", false)]
        [TestCase("paok$4", false)]
        [TestCase("paok@4", false)]
        [TestCase("paok@4_ole", false)]
        [TestCase("paok@4-*ole*", false)]
        [TestCase("paok_$4-@*ole*_1234_", false)]
        [TestCase("1233", true)]
        [TestCase("123$3@", true)]
        [TestCase(null, true)]
        [TestCase(null, false)]
        [TestCase("", true)]
        [TestCase("", false)]
        public void TestCleanAndValidateId(string id, bool startWithInteger)
        {
            string validateId = ValidationUtil.CleanAndValidateId(id, startWithInteger);
            if (!string.IsNullOrWhiteSpace(id))
            {
                Assert.AreEqual(id, validateId);
            }
            else
            {
                Assert.IsNull(validateId);
            }
        }

        [TestCase("1233k_$4-@*ole*_1234_", false, typeof(SdmxSemmanticException))]
        [TestCase("123A-Z", false, typeof(SdmxSemmanticException))]
        [TestCase("(1.0)", false, typeof(SdmxSemmanticException))]
        [TestCase("(1.0)", true, typeof(SdmxSemmanticException))]
        [TestCase("STS)", true, typeof(SdmxSemmanticException))]
        [TestCase("STS)", false, typeof(SdmxSemmanticException))]
        [TestCase("123STS)", true, typeof(SdmxSemmanticException))]
        [TestCase("$@STS)", false, typeof(SdmxSemmanticException))]
        public void TestCleanAndValidateIdException(string id, bool startWithInteger,Type type)
        {
            Assert.Throws(type, () =>
            {
                string validateId = ValidationUtil.CleanAndValidateId(id, startWithInteger);
                if (!string.IsNullOrWhiteSpace(id))
                {
                    Assert.AreEqual(id, validateId);
                }
                else
                {
                    Assert.IsNull(validateId);
                }
            });
            
        }

        /// <summary>
        /// Test unit for <see cref="ValidationUtil.ValidateTextType"/>
        /// </summary>
        [Test]
        public void TestValidateTextType()
        {
            var textTypes = new ITextTypeWrapper[][]
                                                 {
                                                     new[] { new TextTypeWrapperImpl("en", "Test1", null) }, 
                                                     new[] { new TextTypeWrapperImpl("en", "Test1", null), new TextTypeWrapperImpl("el", "Test1", null) }, 
                                                     new[] { new TextTypeWrapperImpl("en", "This is a test.", null), new TextTypeWrapperImpl("el", "δοκιμή αλαλαλαλαα", null), new TextTypeWrapperImpl("de", "Teste. Straß. Können Sie nichts.", null) }
                                                 };

            foreach (var textTypeWrapper in textTypes)
            {
                ValidationUtil.ValidateTextType(textTypeWrapper, null);
            }

            textTypes = new ITextTypeWrapper[][]
                                                 {
                                                     new[] { new TextTypeWrapperImpl("en", "Test1", null), new TextTypeWrapperImpl("en", "Test1", null) }, 
                                                     new[] { new TextTypeWrapperImpl("en", "This is a test.", null), new TextTypeWrapperImpl("el", "δοκιμή αλαλαλαλαα", null), new TextTypeWrapperImpl("en", "Teste. Straß. Können Sie nichts.", null) }, 
                                                     new[] { new TextTypeWrapperImpl("en", "This is a test.", null), new TextTypeWrapperImpl("en", "δοκιμή αλαλαλαλαα", null), new TextTypeWrapperImpl("de", "Teste. Straß. Können Sie nichts.", null) }
                                                 };
            foreach (var textTypeWrapper in textTypes)
            {
                Assert.Throws<SdmxSemmanticException>(() => ValidationUtil.ValidateTextType(textTypeWrapper, null));
            }
        }

        #endregion
    }
}