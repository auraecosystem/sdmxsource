// -----------------------------------------------------------------------
// <copyright file="StaxValueListReaderEngineV3.cs" company="EUROSTAT">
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

namespace Io.Sdmx.Format.Ml.Engine.Structure.Reader.V3.Codelist
{
    using System.Collections.Generic;
    using Io.Sdmx.Api.Singleton;
    using Io.Sdmx.Api.Xml;
    using Io.Sdmx.Format.Ml.Api.Engine;
    using Io.Sdmx.Format.Ml.Engine.Structure.Reader.V3.Util;
    using Io.Sdmx.Format.Ml.Util;
    using Io.Sdmx.Utils.Core.Application;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Valuelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Valuelist;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Valuelist;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;

    public class StaxValueListReaderEngineV3 : IStaxMaintainableReaderEngine<IValueListObject>, IFusionSingleton
    {
        private static StaxValueListReaderEngineV3 _instance;

        //Private constructor - lazy load instance
        private StaxValueListReaderEngineV3() { }

        public static StaxValueListReaderEngineV3 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new StaxValueListReaderEngineV3();
                    IFusionObjectStore.RegisterInstance(_instance);
                }

                return _instance;
            }        
        }
    
        public void DestroyInstance()
        {
            _instance = null;
        }
     
        public ISet<IValueListObject> ProcessSDMX(IStaxReader reader)
        {
            ISet<IValueListObject> returnSet = new HashSet<IValueListObject>();

            string containerElement = reader.ElementName;
            while (reader.MoveNextNode())
            {
                string nodeName = reader.ElementName;
                if (reader.IsStartElement)
                {
                    if (nodeName.Equals("ValueList"))
                    {
                        IValueListObject IaObject = ProcessCodelistObject(reader);
                        if (!returnSet.Add(IaObject))
                        {
                            throw new SdmxSemmanticException("Duplicate Codelist found in message. AgencyId=" + IaObject.AgencyId + " Id=" + IaObject.Id + " Version=" + IaObject.Version);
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

        public ISdmxObjects ObtainObjectsFromSDMX(IStaxReader reader)
        {
            ISdmxObjects objects = new SdmxObjectsImpl();
            objects.AddIdentifiables(ProcessSDMX(reader));
            return objects;
        }

        private IValueListObject ProcessCodelistObject(IStaxReader reader)
        {
            IValueListMutableObject maint = new ValueListMutableCore();
            StaxMaintainableUtilV3.ProcessObject(maint, reader);

            do
            {
                string nodeName = reader.ElementName;
                if (reader.IsStartElement)
                {
                    if (nodeName.Equals("ValueItem"))
                    {
                        IValueItemMutableObject aCode = ProcessValueItem(reader);
                        maint.AddItem(aCode);
                    }
                    else
                    {
                        StaxStructureUtil.ThrowUnexpectedNodeException(reader);
                    }
                }
                else if (nodeName.Equals("ValueList"))
                {
                    break;
                }
            } while (reader.MoveNextNode());

            return (IValueListObject)maint.ImmutableInstance;
        }

        private IValueItemMutableObject ProcessValueItem(IStaxReader reader)
        {
            IValueItemMutableObject code = new ValueItemMutableCore();
            code.Id = reader.GetAttributeValue("id");
            StaxAnnotableUtilV3.ProcessObject(code, reader);

            do
            {
                string nodeNameEnum = reader.ElementName;
                if (reader.IsStartElement)
                {
                    if (nodeNameEnum.Equals("Name"))
                    {
                        code.AddName(StaxStructureUtil.GetLangLocale(reader), reader.GetElementText());
                    }
                    else if (nodeNameEnum.Equals("Description"))
                    {
                        code.AddDescription(StaxStructureUtil.GetLangLocale(reader), reader.GetElementText());
                    }
                }
                else if (nodeNameEnum.Equals("ValueItem"))
                {
                    break;
                }
            } while (reader.MoveNextNode());

            return code;
        }
    }
}