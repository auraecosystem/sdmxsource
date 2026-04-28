// -----------------------------------------------------------------------
// <copyright file="TestValueListInstances.cs" company="EUROSTAT">
//   Date Created : 2024-11-04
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

using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Valuelist;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Valuelist;
using SdmxCoreTests.TestUtils;

namespace SdmxCoreTests.TestInstances
{
    public class TestValueListInstances
    {

        /// <summary>   
        /// </summary>
        /// <returns>
        ///  $, £, %, with text labels   
        /// </returns> 
        public static IValueListObject GetSymbols(string agencyId, string id, string version)
        {
            return TestValueListUtil.GenerateValuelist(agencyId, id, version,
                    "£ Pound",
                    "$ Dollar",
                    "% Percent",
                    "& Ampersand");
        }

        /// <summary>   
        /// </summary>
        /// <returns>
        /// $, %, with text labels 
        /// </returns> 
        public static IValueListObject GetSymbols2(string agencyId, string id, string version)
        {
            return TestValueListUtil.GenerateValuelist(agencyId, id, version,
                    "$ Dollar",
                    "% Percent");
        }

        /// <summary>   
        /// </summary>
        /// <returns>
        /// $, £, %, with text labels   
        /// </returns> 
        public static IValueListObject GetSymbols()
        {
            return GetSymbols("ACY", "VL_SYMBOLS", "1.0.0");
        }

        internal static IMaintainableObject[] GetComplexSymbols()
        {
            var vl = new ValueListMutableCore();
            TestMaintainableUtil.SetMaintainableProperties(vl, "EXAMPLE", "VL_CURRENCY_SYMBOL", "1.0");

            vl.AddName("en", "Currency Symbol");
            vl.AddDescription("en", "Enumerated list of currencies identified by symbol");

            void Add(string id, string code, string desc)
            {
                var item = new ValueItemMutableCore();
                item.Id = id;
                item.AddName("en", code);
                item.AddDescription("en", desc);
                vl.AddItem(item);
            }

            Add("₽", "RUB", "Russian Ruble");
            Add("₺", "TRY", "Turkish Lira");
            Add("₩", "KRW", "South Korean Won");
            Add("₫", "VND", "Vietnamese Đồng");
            Add("₪", "ILS", "Israeli New Shekel");
            Add("₱", "PHP", "Philippine Peso");
            Add("₹", "INR", "Indian Rupee");
            Add("؋", "AFN", "Afghan Afghani");
            Add("₮", "MNT", "Mongolian Tögrög");
            Add("₭", "LAK", "Lao Kip");
            Add("₴", "UAH", "Ukrainian Hryvnia");
            Add("₦", "NGN", "Nigerian Naira");
            Add("₵", "GHS", "Ghanaian Cedi");
            Add("₲", "PYG", "Paraguayan Guaraní");
            Add("₡", "CRC", "Costa Rican Colón");
            Add("₸", "KZT", "Kazakhstani Tenge");
            Add("₾", "GEL", "Georgian Lari");
            Add("֏", "AMD", "Armenian Dram");
            Add("৳", "BDT", "Bangladeshi Taka");
            Add("៛", "KHR", "Cambodian Riel");
            Add("₼", "AZN", "Azerbaijani Manat");
            Add("R$", "BRL", "Brazilian Real");
            Add("Kč", "CZK", "Czech Koruna");
            Add("zł", "PLN", "Polish Złoty");
            Add("₿", "XBT", "Bitcoin sign");
            Add("🪙", "TEST_SUPP", "Supplementary-plane coin glyph");

            return new IMaintainableObject[]
            {
                (IValueListObject)vl.ImmutableInstance
            };
        }
    }
}

