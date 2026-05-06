// -----------------------------------------------------------------------
// <copyright file="TestLinkUtil.cs" company="EUROSTAT">
//   Date Created : 2026-05-05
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
    using Io.Sdmx.Utils.Sdmx.Xs;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using static Io.Sdmx.Format.Json.Util.SdmxJsonStaticHelper;

    public class TestLinkUtil
    {

        /// <summary> 
        ///  Creates a list of links that can be used for testing 
        /// </summary>
        /// <returns>
        /// </returns> 
        public static IList<ILinkObject> CreateLinks()
        {
            IList<ILinkObject> links = new List<ILinkObject>();
            links.Add(CreateLink("custom", "https://server.org/sdmx/v2/structure/userdefinedoperatorscheme/SDMX/OPS/1.0/SUM",
                    "urn:sdmx:org.Sdmx.infomodel.Transformation.UserDefinedOperator=SDMX:OPS(1.0).Sum",
                    "sdmx_artefact"));

            links.Add(CreateLink("custom", "https://server.org/sdmx/v2/structure/userdefinedoperatorscheme/SDMX/OPS/1.0/SUM",
                    "urn:sdmx:org.Sdmx.infomodel.Transformation.UserDefinedOperator=SDMX:OPS(1.0).Sum",
                    null));

            links.Add(CreateLink("custom", "https://server.org/sdmx/v2/structure/userdefinedoperatorscheme/SDMX/OPS/1.0/SUM",
                    null, null));

            return links;
        }

        public static ILinkObject CreateLink(string rel, string hRefStr, string urnStr, string type)
        {
            Uri? href;
            try
            {
                href = hRefStr == null ? null : new Uri(hRefStr);
            }
            catch (UriFormatException e)
            {
                throw new SystemException(e.Message, e);
            }
            IURN? urn = urnStr == null ? null : URN.GetInstance(new Uri(urnStr));
            IDictionary<string, string> locale2Title = new Dictionary<string, string>();
            //		if(locale2Titles != null) {
            //			foreach (string currentL2T in locale2Titles) {
            //				string[] split = currentL2T.split(":", 2);
            //				locale2Title.put(split[0], split[1]);
            //			}
            //		}
            //NOTE Uri is null as this is not supported in XML only JSON, also link title not supported in XML
            return new LinkObject(rel, href, null, urn, type);

        }
    }

}