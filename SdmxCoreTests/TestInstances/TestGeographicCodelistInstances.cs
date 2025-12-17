// -----------------------------------------------------------------------
// <copyright file="TestCategorisationInstances.cs" company="EUROSTAT">
//   Date Created : 2023-05-17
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

namespace SdmxCoreTests.TestInstances
{
    using System;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Codelist;
    using SdmxCoreTests.TestUtils;

    public class TestGeographicCodelistInstances
    {
        public static IGeographicCodelistObject GeographicCodelist => TestGeographicCodelistUtil.GenerateCodelist("ACY", "CL_GEO", "1.0.0", "UK:asd");

        public static IGeographicCodelistObject[] GeographicCodelists => new IGeographicCodelistObject[]
        {
           TestGeographicCodelistUtil.GenerateCodelist("ACY", "CL_GEO", "1.0.0", "UK:asd"),
           TestGeographicCodelistUtil.GenerateCodelist("ESTAT", "CL_GEO", "1.0.0", "US:bsd"),
        };

        public static IGeographicCodelistObject CreateSingleGeoFeature()
        {
            string geoCodeId = "UK";
            string geoFeatureSet = "asd";

            var geoCl = TestGeographicCodelistUtil.GenerateCodelist("ACY", "CL_GEO", "1.0.0", geoCodeId + ":" + geoFeatureSet);
            return geoCl;
        }

        internal static IGeographicCodelistObject GetGeospatialGeographicCodelist()
        {
            IGeographicCodelistMutableObject mutable = new GeographicCodelistMutableObjectCore();
            TestMaintainableUtil.SetMaintainableProperties(mutable, "EXAMPLE","CL_ADMIN_AREA","1.0");

            IGeoFeatureSetCodeMutableObject code1 = new GeoFeatureSetCodeMutableCore();
            code1.Id = "A1";
            code1.AddName("en", "Admin Area 1");
            code1.GeoFeatureSet = "CRS, PRECISION: {(POLYGON Z ((X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), (X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), …), POLYGON Z ((X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), (X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), …), POLYGON Z ((X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), (X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), …), …): GEO _DESCRIPTION}, {(POLYGON Z ((X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), (X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), …), POLYGON Z ((X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), (X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), …), POLYGON Z ((X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), (X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), …), …): GEO _DESCRIPTION}, …: GEO_DESCRIPTION";
            mutable.AddItem(code1);

            IGeoFeatureSetCodeMutableObject code2 = new GeoFeatureSetCodeMutableCore();
            code2.Id = "A2";
            code2.AddName("en", "Admin Area 2");
            code2.GeoFeatureSet = "CRS, PRECISION: {(POLYGON Z ((X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), (X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), …), POLYGON Z ((X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), (X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), …), POLYGON Z ((X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), (X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), …), …): GEO _DESCRIPTION}, {(POLYGON Z ((X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), (X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), …), POLYGON Z ((X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), (X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), …), POLYGON Z ((X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), (X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), …), …): GEO _DESCRIPTION}, …: GEO_DESCRIPTION";
            mutable.AddItem(code2);

            IGeoFeatureSetCodeMutableObject code3 = new GeoFeatureSetCodeMutableCore();
            code3.Id = "A3";
            code3.AddName("en", "Admin Area 3");
            code3.GeoFeatureSet = "CRS, PRECISION: {(POLYGON Z ((X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), (X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), …), POLYGON Z ((X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), (X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), …), POLYGON Z ((X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), (X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), …), …): GEO _DESCRIPTION}, {(POLYGON Z ((X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), (X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), …), POLYGON Z ((X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), (X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), …), POLYGON Z ((X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), (X_COORDINATE Y_COORDINATE ALT, X_COORDINATE Y_COORDINATE ALT, …), …), …): GEO _DESCRIPTION}, …: GEO_DESCRIPTION";
            mutable.AddItem(code3);

            return mutable.ImmutableInstance;

        }
    }
}