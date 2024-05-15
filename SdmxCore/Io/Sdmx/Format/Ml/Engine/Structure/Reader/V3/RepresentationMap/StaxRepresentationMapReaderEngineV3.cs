// -----------------------------------------------------------------------
// <copyright file="StaxRepresentationMapReaderEngineV3.cs" company="EUROSTAT">
//   DateTime Created : 2024-04-25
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

namespace Io.Sdmx.Format.Ml.Engine.Structure.Reader.V3.RepresentationMap
{
    using System.Collections.Generic;
    using Io.Sdmx.Api.Singleton;
    using Io.Sdmx.Api.Xml;
    using Io.Sdmx.Format.Ml.Api.Engine;
    using Io.Sdmx.Format.Ml.Engine.Structure.Reader.V3.Util;
    using Io.Sdmx.Format.Ml.Util;
    using Io.Sdmx.Utils.Core.Application;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping.V3;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping.V3;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;

    public class StaxRepresentationMapReaderEngineV3 : IStaxMaintainableReaderEngine<IRepresentationMapObject>, IFusionSingleton
    {

        private static StaxRepresentationMapReaderEngineV3 _instance;

        //Private constructor - lazy load instance
        private StaxRepresentationMapReaderEngineV3() { }

        public static StaxRepresentationMapReaderEngineV3 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new StaxRepresentationMapReaderEngineV3();
                    IFusionObjectStore.RegisterInstance(_instance);
                }
                return _instance;
            }

        }

        public void DestroyInstance()
        {
            _instance = null;
        }

        public ISdmxObjects ObtainObjectsFromSDMX(IStaxReader reader)
        {
            ISdmxObjects objects = new SdmxObjectsImpl();
            objects.AddIdentifiables(ProcessSDMX(reader));
            return objects;
        }

        public ISet<IRepresentationMapObject> ProcessSDMX(IStaxReader reader)
        {
            ISet<IRepresentationMapObject> returnSet = new HashSet<IRepresentationMapObject>();

            string containerElement = reader.ElementName;
            while (reader.MoveNextNode())
            {
                string nodeName = reader.ElementName;
                if (reader.IsStartElement)
                {
                    if (nodeName.Equals("RepresentationMap"))
                    {
                        IRepresentationMapObject maint = ProcessMaint(reader);
                        if (!returnSet.Add(maint))
                        {
                            throw new SdmxSemmanticException("Duplicate Hierarchy found in message. AgencyId=" + maint.AgencyId + " Id=" + maint.Id + " Version=" + maint.Version);
                        }
                    }
                    else
                    {
                        StaxStructureUtil.ThrowUnexpectedNodeException(reader);
                    }
                }
                else if (nodeName.Equals(containerElement))
                {
                    break;
                }
            }
            return returnSet;
        }

        /// <summary> 
        /// Start node is IncludedCodelist 
        /// </summary>
        /// <param name=" reader"> 
        /// </param>
        /// <returns>
        /// </returns> 
        private IRepresentationMapObject ProcessMaint(IStaxReader reader)
        {
            IRepresentationMapMutableObject IreturnObject = new RepresentationMapMutableCore();

            StaxMaintainableUtilV3.ProcessObject(IreturnObject, reader);

            while (reader.IsStartElement)
            {
                string nodeName = reader.ElementName;
                if (nodeName.Equals("SourceCodelist"))
                {
                    IreturnObject.AddSourceRef(StaxStructureRefReaderV3.GetStructureReference(reader, SdmxStructureEnumType.CodeList, SdmxStructureEnumType.ValueList));
                }
                else if (nodeName.Equals("TargetCodelist"))
                {
                    IreturnObject.AddTargetRef(StaxStructureRefReaderV3.GetStructureReference(reader, SdmxStructureEnumType.CodeList, SdmxStructureEnumType.ValueList));
                }
                else if (nodeName.Equals("SourceDataType"))
                {
                    IreturnObject.AddSourceRef(TextType.ParseString(reader.GetElementText()));
                }
                else if (nodeName.Equals("TargetDataType"))
                {
                    IreturnObject.AddTargetRef(TextType.ParseString(reader.GetElementText()));
                }
                else if (nodeName.Equals("RepresentationMapping"))
                {
                    ProcessMappedRelationship(reader, IreturnObject);
                }
                else
                {
                    StaxStructureUtil.ThrowUnexpectedNodeException(reader);
                }
                reader.MoveNextNode();
            }
            return IreturnObject.ImmutableInstance;
        }


        /// <summary> 
        /// Start node is IncludedCodelist 
        /// </summary>
        /// <param name=" reader"> 
        /// </param>
        /// <returns>
        /// 
        /// </returns> 
        private void ProcessMappedRelationship(IStaxReader reader, IRepresentationMapMutableObject mutable)
        {
            IMappedRelationshipMutableObject mr = mutable.AddMappedRelationship();

            IDictionary<string, string> attributes = reader.GetAttributes();
            mr.ValidFrom = StaxStructureUtil.GetAttribute(attributes, "validFrom", false);
            mr.ValidTo = StaxStructureUtil.GetAttribute(attributes, "validTo", false);
            while (reader.MoveNextNode())
            {
                string nodeName = reader.ElementName;
                if (reader.ElementName.Equals("Annotations"))
                {
                    StaxAnnotableUtilV3.ProcessAnnotations(mr, reader);
                }
                if (reader.IsStartElement)
                {
                    attributes = reader.GetAttributes();
                    if (nodeName.Equals("SourceValue"))
                    {
                        IMappedValueMutableObject mv = mr.AddSourceValue();
                        mv.Value = reader.GetElementText();
                        mv.RegEx = StaxStructureUtil.GetAttributeAsBoolean(attributes, "isRegEx", false, false);

                        int? startIndex = StaxStructureUtil.GetAttributeAsInteger(attributes, "startIndex", false);
                        int? endIndex = StaxStructureUtil.GetAttributeAsInteger(attributes, "endIndex", false);

                        if (startIndex.HasValue)
                        {
                            mv.StartIndex = startIndex.Value;
                        }
                        if (endIndex.HasValue)
                        {
                            mv.EndIndex = endIndex.Value;
                        }
                    }
                    else if (nodeName.Equals("TargetValue"))
                    {
                        mr.AddTargetValue(reader.GetElementText());
                    }
                    else
                    {
                        StaxStructureUtil.ThrowUnexpectedNodeException(reader);
                    }
                }
                else if (nodeName.Equals("RepresentationMapping"))
                {
                    break;
                }
            }
        }
    }

}