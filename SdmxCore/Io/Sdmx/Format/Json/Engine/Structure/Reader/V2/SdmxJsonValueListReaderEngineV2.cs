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
using Org.Sdmxsource.Sdmx.Api.Util;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Valuelist;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2.Util;

namespace SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2
{
    public class SdmxJsonValueListReaderEngineV2 : SdmxJsonMaintainableBeanReaderEngineV2<IMaintainableObject>, IFusionSingleton
    {
        private static SdmxJsonValueListReaderEngineV2 _instance;

        public static SdmxJsonValueListReaderEngineV2 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new SdmxJsonValueListReaderEngineV2();
                    IFusionObjectStore.RegisterInstance(_instance);
                }
                return _instance;
            }
        }


        public void DestroyInstance()
        {
            _instance = null;
        }

        private SdmxJsonValueListReaderEngineV2() : base(SdmxStructureEnumType.ValueList)
        {
        }
   
        protected override IMaintainableObject Build(JsonReader jReader, ISdmxObjectRetrievalManager objectRetrievalManager)
        {
            IValueListMutableObject valueList = new ValueListMutableCore();

            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }

                if (SdmxJsonMaintainableUtil.ProcessBean(valueList, jReader))
                {
                    continue;
                }

                string fieldName = jReader.GetCurrentFieldName();
                string value = jReader.GetValueAsString();

                ProcessItemSchemeField(valueList, jReader, fieldName, value);
            }

            return valueList.ImmutableInstance;
        }

        protected bool ProcessItemSchemeField(
        IValueListMutableObject valueList,
        JsonReader jReader,
        string fieldName,
        string value)
        {
            if (fieldName == "isPartial")
            {
                if (value.Equals("true", StringComparison.OrdinalIgnoreCase))
                {
                    valueList.IsPartial = true;
                }
                else if (value.Equals("false", StringComparison.OrdinalIgnoreCase))
                {
                    valueList.IsPartial = false;
                }
                else
                {
                    throw new SdmxSemmanticException(
                        "Illegal value for 'isPartial'. Valid values are 'true' or 'false' but the following value was supplied: " + value);
                }

                return true;
            }

            if (fieldName == "valueItems")
            {
                IList<IValueItemMutableObject> items = ReadItems(jReader);
                valueList.Items.AddAll(items);
                return true;
            }

            return false;
        }

        private IList<IValueItemMutableObject> ReadItems(JsonReader jReader)
        {
            IList<IValueItemMutableObject> returnList = new List<IValueItemMutableObject>();

            while (jReader.MoveNext())
            {
                if (jReader.IsEndArray())
                {
                    break;
                }

                if (jReader.IsStartObject())
                {
                    IValueItemMutableObject mutable = ReadValueItem(jReader);
                    returnList.Add(mutable);
                }
            }

            return returnList;
        }

        private IValueItemMutableObject ReadValueItem(JsonReader jReader)
        {
            IValueItemMutableObject mutable = new ValueItemMutableCore();

            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }

                if (ProcessNode(mutable, jReader))
                {
                    continue;
                }

                string fieldName = jReader.GetCurrentFieldName();

                switch (fieldName)
                {
                    case "id":
                        mutable.Id = jReader.GetValueAsString();
                        break;
                }
            }

            return mutable;
        }

        private static bool ProcessNode(IValueItemMutableObject mutable, JsonReader jReader)
        {
            string fieldName = jReader.GetCurrentFieldName();

            if (fieldName == "names")
            {
                IList<ITextTypeWrapperMutableObject> names =
                    SdmxJsonNameableUtil.ReadTextTypeWrappers(jReader);

                foreach (var name in names) {
                    mutable.AddName(name.Locale,name.Value);
                }
                return true;
            }

            if (fieldName == "descriptions")
            {
                IList<ITextTypeWrapperMutableObject> descriptions =
                    SdmxJsonNameableUtil.ReadTextTypeWrappers(jReader);


                foreach (var description in descriptions) {
                    mutable.AddDescription(description.Locale, description.Value);
                }
                return true;
            }

            if (fieldName == "name")
            {
                if (mutable.Names == null || mutable.Names.Count == 0)
                {
                    mutable.AddName("en", jReader.GetValueAsString());
                }

                return true;
            }

            if (fieldName == "description")
            {
                if (mutable.Descriptions == null || mutable.Descriptions.Count == 0)
                {
                    mutable.AddDescription("en", jReader.GetValueAsString());
                }

                return true;
            }

            return false;
        }

    }

}