// -----------------------------------------------------------------------
// <copyright file="SdmxJsonStructureMapReaderEngineV2.cs" company="EUROSTAT">
//   Date Created : 2025-05-07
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
using System;
using System.Collections.Generic;
using global::Io.Sdmx.Api.Singleton;
using global::Io.Sdmx.Utils.Core.Application;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Time;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Valuelist;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Util;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Codelist;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Valuelist;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2.Util;

namespace SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2
{
    public class SdmxJsonHierarchyAssociationEngineV2 : SdmxJsonMaintainableBeanReaderEngineV2<IMaintainableObject>, IFusionSingleton
    {
        private static SdmxJsonHierarchyAssociationEngineV2 _instance;

        public static SdmxJsonHierarchyAssociationEngineV2 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new SdmxJsonHierarchyAssociationEngineV2();
                    IFusionObjectStore.RegisterInstance(_instance);
                }
                return _instance;
            }
        }


        public void DestroyInstance()
        {
            _instance = null;
        }

        private SdmxJsonHierarchyAssociationEngineV2() : base(SdmxStructureEnumType.HierarchyAssociation)
        {
        }
   
        protected override IMaintainableObject Build(JsonReader jReader, ISdmxObjectRetrievalManager objectRetrievalManager)
        {
            IHierarchyAssociationMutableObject mutable = 
            new HierarchyAssociationMutableCore();
            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }

                if (SdmxJsonMaintainableUtil.ProcessBean(mutable, jReader))
                {
                    continue;
                }

                string fieldName = jReader.GetCurrentFieldName();
                string value = jReader.GetValueAsString();

                switch (fieldName)
                {
                    case "linkedHierarchy":
                        mutable.SetHierarchyRef(new StructureReferenceImpl(value));
                        break;

                    case "linkedObject":
                        mutable.SetLinkedStructure(new StructureReferenceImpl(value));
                        break;

                    case "contextObject":
                        mutable.SetContextStructure(new StructureReferenceImpl(value));
                        break;
                }
            }

            return mutable.ImmutableInstance;
        }

    }

}