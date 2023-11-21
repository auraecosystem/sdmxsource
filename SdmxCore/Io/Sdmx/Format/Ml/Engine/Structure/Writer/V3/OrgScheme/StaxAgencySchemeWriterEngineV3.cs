// -----------------------------------------------------------------------
// <copyright file="StaxAgencySchemeWriterEngineV3.cs" company="EUROSTAT">
//   Date Created : 2023-11-20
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
namespace Io.Sdmx.Format.Ml.Engine.Structure.Writer.V3.OrgScheme
{
    using Io.Sdmx.Api.Singleton;
    using Io.Sdmx.Utils.Core.Application;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    public class StaxAgencySchemeWriterEngineV3 : StaxAbstractOrganisationSchemeWriterEngine<IAgencyScheme, IAgency>, IFusionSingleton
    {
        private static StaxAgencySchemeWriterEngineV3 _instance;
      
        //Private constructor - lazy load instance
        private StaxAgencySchemeWriterEngineV3() { }
     
        public static StaxAgencySchemeWriterEngineV3 Instance 
        {
            get 
            {
                if (_instance == null)
                {
                    _instance = new StaxAgencySchemeWriterEngineV3();
                    IFusionObjectStore.RegisterInstance(_instance);
                }
                return _instance;
            }
        }

        protected override string OrgNodeName => "Agency";

        protected override string RootNodeName => "AgencyScheme";

        public void DestroyInstance()
        {
            _instance = null;
        }
      
        protected string GetRootNodeName()
        {
            return "AgencyScheme";
        }
       
        protected string GetOrgNodeName()
        {
            return "Agency";
        }

    }
}