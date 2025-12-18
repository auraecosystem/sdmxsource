// -----------------------------------------------------------------------
// <copyright file="SdmxJsonStructureMapReaderEngineV2.cs" company="EUROSTAT">
//   Date Created : 2025-04-24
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
using global::Io.Sdmx.Api.Singleton;
using global::Io.Sdmx.Utils.Core.Application;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Time;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2.Util;

namespace SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2
{
    public class SdmxJsonStructureMapReaderEngineV2 : SdmxJsonMaintainableBeanReaderEngineV2<IMaintainableObject>, IFusionSingleton
    {
        private static SdmxJsonStructureMapReaderEngineV2 _instance;

        public static SdmxJsonStructureMapReaderEngineV2 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new SdmxJsonStructureMapReaderEngineV2();
                    IFusionObjectStore.RegisterInstance(_instance);
                }
                return _instance;
            }
        }


        public void DestroyInstance()
        {
            _instance = null;
        }

        private SdmxJsonStructureMapReaderEngineV2() : base(SdmxStructureEnumType.StructureMapV30)
        {
        }
   
        protected override IMaintainableObject Build(JsonReader jReader, ISdmxObjectRetrievalManager objectRetrievalManager)
        {
            var returnObject = new StructureMapV3MutableCore();

            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }
                if (SdmxJsonMaintainableUtil.ProcessBean(returnObject, jReader))
                {
                    continue;
                }
                string nodeName = jReader.GetCurrentFieldName();
                if (nodeName.Equals("source"))
                {
                    returnObject.SetSourceRef(new StructureReferenceImpl(jReader.GetValueAsString()));
                }
                else if (nodeName.Equals("target"))
                {
                    returnObject.SetTargetRef(new StructureReferenceImpl(jReader.GetValueAsString()));
                }
                else if (nodeName.Equals("epochMaps"))
                {
                    ProcessEpochMaps(jReader, returnObject);
                }
                else if (nodeName.Equals("datePatternMaps"))
                {
                    ProcessTimePatternMaps(jReader, returnObject);
                }
                else if (nodeName.Equals("frequencyFormatMappings"))
                {
                    ProcessFrequencyFormatMap(jReader, returnObject);
                }
                else if (nodeName.Equals("componentMaps"))
                {
                    ProcessComponentMaps(jReader, returnObject);
                }
                else if (nodeName.Equals("fixedValueMaps"))
                {
                    ProcessFixedValueMaps(jReader, returnObject);
                }
            }
            return returnObject.ImmutableInstance;
        }



        private static void ProcessEpochMaps(JsonReader jReader, IStructureMapV3Mutable map)
        {
            while (jReader.MoveNext())
            {
                if (jReader.IsEndArray())
                {
                    break;
                }
                ProcessEpochMap(jReader, map);
            }
        }

        private static void ProcessEpochMap(JsonReader jReader, IStructureMapV3Mutable map)
        {
            IEpochMapMutableObject IreturnObject = map.AddEpochMap();
            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }

                if (!ProcessBaseTimeMap(jReader, IreturnObject))
                {
                    string nodeName = jReader.GetCurrentFieldName();
                    if (nodeName.Equals("basePeriod"))
                    {
                        IreturnObject.BasePeriod = jReader.GetValueAsString();
                    }
                    else if (nodeName.Equals("epochPeriod"))
                    {
                        IreturnObject.EpochInterval = EpochExtensions.FromString(jReader.GetValueAsString());
                    }
                    else if (nodeName.Equals("resolvePeriod"))
                    {
                        IreturnObject.PeriodResolution = PeriodPositionExtensions.FromString(jReader.GetValueAsString());
                    }
                }
            }
        }


        private static void ProcessTimePatternMaps(JsonReader jReader, IStructureMapV3Mutable map)
        {
            while (jReader.MoveNext())
            {
                if (jReader.IsEndArray())
                {
                    break;
                }
                ProcessTimePatternMap(jReader, map);
            }
        }

        private static void ProcessTimePatternMap(JsonReader jReader, IStructureMapV3Mutable map)
        {
            ITimePatternMapMutableObject returnObject = map.AddTimePatternMap();
            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }
                if (!ProcessBaseTimeMap(jReader, returnObject))
                {
                    string nodeName = jReader.GetCurrentFieldName();
                    if (nodeName.Equals("resolvePeriod"))
                    {
                        returnObject.PeriodResolution = PeriodPositionExtensions.FromString(jReader.GetValueAsString());
                    }
                    else if (nodeName.Equals("sourcePattern"))
                    {
                        returnObject.Pattern = jReader.GetValueAsString();
                    }
                    else if (nodeName.Equals("locale"))
                    {
                        returnObject.Locale = jReader.GetValueAsString();
                    }
                }
            }
        }


        private static bool ProcessBaseTimeMap(JsonReader jReader, ITimeComponentMapMutableObject returnObject)
        {
            if (SdmxJsonAnnotableUtil.ProcessBean(returnObject, jReader))
            {
                return true;
            }
            string nodeName = jReader.GetCurrentFieldName();
            switch (nodeName)
            {
                case "mappedComponents":
                    while (jReader.MoveNext())
                    {
                        if (jReader.IsEndArray())
                        {
                            return true;
                        }
                        if (jReader.IsEndObject())
                        {
                            continue;
                        }
                        nodeName = jReader.GetCurrentFieldName();
                        if (nodeName.Equals("source"))
                        {
                            returnObject.SourceComponent = jReader.GetValueAsString();

                        }
                        else if (nodeName.Equals("target"))
                        {
                            returnObject.TargetComponent = jReader.GetValueAsString();
                        }
                    }
                    break;
                case "frequencyDimension":
                    returnObject.OutputFrequencyDimId = jReader.GetValueAsString();
                    return true;
                case "targetFrequencyID":
                    returnObject.OutputFrequencyId = jReader.GetValueAsString();
                    return true;
            }
            return false;
        }


        private static void ProcessFrequencyFormatMap(JsonReader reader, IStructureMapV3Mutable map)
        {
            //TODO - can not store this information as it is not modelled in the Object
            reader.MoveToEndArray();
        }

        private static void ProcessComponentMaps(JsonReader jReader, IStructureMapV3Mutable map)
        {
            while (jReader.MoveNext())
            {
                if (jReader.IsEndArray())
                {
                    break;
                }
                ProcessComponentMap(jReader, map);
            }
        }

        private static void ProcessComponentMap(JsonReader jReader, IStructureMapV3Mutable map)
        {
            IComponentMapV3MutableObject returnObject = map.AddComponentMap();
            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    return;
                }
                string nodeName = jReader.GetCurrentFieldName();

                if (nodeName.Equals("source"))
                {
                    returnObject.SetSourceComponents(jReader.ReadStringArray());
                }
                else if (nodeName.Equals("target"))
                {
                    returnObject.SetTargetComponents(jReader.ReadStringArray());
                }
                else if (nodeName.Equals("representationMap"))
                {
                    returnObject.SetRepresentationMapRef(new StructureReferenceImpl(jReader.GetValueAsString()));
                }
            }
        }

        private static void ProcessFixedValueMaps(JsonReader jReader, IStructureMapV3Mutable map)
        {

            while (jReader.MoveNext())
            {
                if (jReader.IsEndArray())
                {
                    return;
                }
                ProcessFixedValueMap(jReader, map);
            }
        }

        private static void ProcessFixedValueMap(JsonReader jReader, IStructureMapV3Mutable map)
        {
            string source = null;
            string target = null;
            string value = null;
            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    if (source != null)
                    {
                        map.AddFixedInput(source, value);
                    }
                    else if (target != null)
                    {
                        map.AddFixedOutput(target, value);
                    }
                    break;
                }
                if (SdmxJsonAnnotableUtil.ProcessBean(map, jReader))
                {
                    continue;
                }
                string nodeName = jReader.GetCurrentFieldName();
                if (nodeName.Equals("source"))
                {
                    source = jReader.GetValueAsString();
                }
                else if (nodeName.Equals("target"))
                {
                    target = jReader.GetValueAsString();
                }
                else if (nodeName.Equals("values"))
                {
                    value = string.Join(",", "", jReader.ReadStringArray());                   
                }
            }
        }

    }

}