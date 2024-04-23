// -----------------------------------------------------------------------
// <copyright file="TestValueListUtil.cs" company="EUROSTAT">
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

using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Valuelist;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Valuelist;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Valuelist;

namespace SdmxCoreTests.TestUtils
{
    public class TestValueListUtil {
	
	public static IValueListObject GenerateValuelist(string agency, string id, string version,params  string[]values) {
		IValueListMutableObject mutable = new ValueListMutableCore();
		TestMaintainableUtil.SetMaintainableProperties( mutable, agency, id, version);
		foreach (string codeId in values) {
			IValueItemMutableObject item = new ValueItemMutableCore();
			string[] split = codeId.Split(" ", 2);
			string codeName = codeId.Length > 1 ? split[1] : codeId+"-name";
			item.AddName("en", codeName);
			item.Id = split[0];
			mutable.AddItem(item);
		}
		return (IValueListObject)mutable.ImmutableInstance;
	}
}

}