// -----------------------------------------------------------------------
// <copyright file="SdmxJsonAbstractConstraintReaderEngineV2.cs" company="EUROSTAT">
//   Date Created : 2024-11-11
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
namespace SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util;
    using SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2.Util;

    public abstract class SdmxJsonAbstractConstraintReaderEngineV2 : SdmxJsonMaintainableBeanReaderEngineV2<IMaintainableObject>
        //where T : IMaintainableObject
       // where B : IConstraintMutableObject
    {

        protected SdmxJsonAbstractConstraintReaderEngineV2(SdmxStructureEnumType supportedType) : base(supportedType)
        {
        }

        protected bool ReadConstraint(IConstraintMutableObject toPopulate, JsonReader jReader)
        {
            string fieldName = jReader.GetCurrentFieldName();
            if (SdmxJsonMaintainableUtil.ProcessBean(toPopulate, jReader))
            {
                return true;
            }
            switch (fieldName)
            {
                case "constraintAttachment":
                    IConstraintAttachmentMutableObject attach = ReadAttachments(jReader);
                    toPopulate.ConstraintAttachment = attach;
                    return true;
                case "dataKeySets":
                    IList<DescribedDataKeySet> dataKeySets = ReadDataKeySets(jReader);
                    foreach (DescribedDataKeySet describedDataKeySet in dataKeySets)
                    {
                        if (describedDataKeySet.IsIncluded)
                        {
                            toPopulate.IncludedSeriesKeys = describedDataKeySet.DataKeySet;
                        }
                        else
                        {
                            toPopulate.ExcludedSeriesKeys = describedDataKeySet.DataKeySet;
                        }
                    }
                    return true;
            }
            return false;
        }

        private IConstraintAttachmentMutableObject ReadAttachments(JsonReader jReader)
        {
            IConstraintAttachmentMutableObject attach = new ContentConstraintAttachmentMutableCore();
            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }
                string fieldName = jReader.GetCurrentFieldName();
                string value = jReader.GetValueAsString();
                switch (fieldName)
                {
                    case "dataStructures":
                    case "dataflows":
                    case "metadataStructures":
                    case "metadataflows":
                    case "provisionAgreements":
                        ISet<IStructureReference> readSet = new HashSet<IStructureReference>(
                        jReader.ReadStringArray().Select(s => new StructureReferenceImpl(s)));
                        foreach (IStructureReference strf in readSet)
                        {
                            attach.AddStructureReference(strf);
                        }
                        break;
                    case "simpleDataSource":
                        {
                            IDataSourceMutableObject IdsObject = new DataSourceMutableCore();
                            IdsObject.SimpleDatasource = true;
                            IdsObject.DataUrl = new Uri(value);
                            attach.AddDataSources(IdsObject);
                        }
                        break;
                    case "queryableDataSources":
                        {
                            while (jReader.MoveNext())
                            {
                                if (jReader.IsEndArray())
                                {
                                    break;
                                }
                                IDataSourceMutableObject IdsObject = new DataSourceMutableCore();
                                IDictionary<string, string> readStringMap = jReader.ReadStringMap();
                                readStringMap.TryGetValue("isRESTDatasource",out var isRESTDatasource);
                                if (ObjectUtil.ValidString(isRESTDatasource))
                                {
                                    IdsObject.RESTDatasource = bool.Parse(isRESTDatasource);

                                }
                                readStringMap.TryGetValue("isWebServiceDatasource", out var isWebServiceDatasource);
                                if (ObjectUtil.ValidString(isWebServiceDatasource))
                                {
                                    IdsObject.WebServiceDatasource = bool.Parse(isWebServiceDatasource);
                                }
                                readStringMap.TryGetValue("dataURL", out var dataURL);
                                if (ObjectUtil.ValidString(dataURL))
                                {
                                    IdsObject.DataUrl = new Uri(dataURL);
                                }
                                readStringMap.TryGetValue("wadlURL", out var wadlURL);
                                if (ObjectUtil.ValidString(wadlURL))
                                {
                                    IdsObject.WADLUrl = new Uri(wadlURL);
                                }
                                readStringMap.TryGetValue("wsdlURL", out var wsdlURL);
                                if (ObjectUtil.ValidString(wsdlURL))
                                {
                                    IdsObject.WSDLUrl = new Uri(wsdlURL);
                                }
                                attach.AddDataSources(IdsObject);
                            }
                        }
                        break;
                }
            }
            return attach;
        }



        private IList<DescribedDataKeySet> ReadDataKeySets(JsonReader jReader)
        {
            IList<DescribedDataKeySet> retList = new List<DescribedDataKeySet>();
            while (jReader.MoveNext())
            {
                if (jReader.IsEndArray())
                {
                    break;
                }
                DescribedDataKeySet d = new DescribedDataKeySet(new ConstraintDataKeySetMutableCore());
                while (jReader.MoveNext())
                {
                    if (jReader.IsEndObject())
                    {
                        break;
                    }
                    string fieldName = jReader.GetCurrentFieldName();
                    string value = jReader.GetValueAsString();
                    switch (fieldName)
                    {
                        case "isIncluded":
                            bool isIncluded = bool.Parse(value);
                            d.IsIncluded = isIncluded;
                            break;
                        case "keys":
                            while (jReader.MoveNext())
                            {
                                if (jReader.IsEndArray())
                                {
                                    break;
                                }
                                IConstrainedDataKeyMutableObject dataKeyMut = new ConstrainedDataKeyMutableCore();
                                while (jReader.MoveNext())
                                {
                                    if (jReader.IsEndObject())
                                    {
                                        break;
                                    }
                                    // SDMX CORE CHANGE get and set the valid from/to value
                                    if (jReader.GetCurrentFieldName().Equals("validFrom"))
                                    {
                                        dataKeyMut.ValidFrom = jReader.GetValueAsString();
                                    }
                                    if (jReader.GetCurrentFieldName().Equals("validTo"))
                                    {
                                        dataKeyMut.ValidTo = jReader.GetValueAsString();
                                    }
                                    if (jReader.GetCurrentFieldName().Equals("keyValues"))
                                    {
                                        while (jReader.MoveNext())
                                        {
                                            if (jReader.IsEndArray())
                                            {
                                                break;
                                            }
                                            IDictionary<string, string> readStringMap = jReader.ReadStringMap();
                                            string conceptId = readStringMap["id"];
                                            string codeId = readStringMap["value"];
                                            string rmPrfix = readStringMap.ContainsKey("removePrefix") ? readStringMap["removePrefix"] : string.Empty;
                                            bool removePrefix = "true".Equals(rmPrfix, StringComparison.OrdinalIgnoreCase);
                                            if (!ObjectUtil.ValidString(conceptId, codeId))
                                            {
                                                break;
                                            }
                                            IConstrainedKeyValue kv = ConstrainedKeyValue.GetInstance(conceptId, removePrefix, codeId);
                                            dataKeyMut.AddKeyValue(kv);
                                        }
                                    }
                                    if (jReader.GetCurrentFieldName().Equals("components"))
                                    {
                                        while (jReader.MoveNext())
                                        {
                                            if (jReader.IsEndArray())
                                            {
                                                break;
                                            }
                                            if (jReader.IsStartObject())
                                            {
                                                ProcessConstrainedComponentValue(jReader, dataKeyMut);
                                            }
                                        }
                                    }
                                }
                                d.DataKeySet.AddConstrainedDataKey(dataKeyMut);
                            }
                            break;
                    }
                }
                retList.Add(d);
            }
            return retList;
        }

        private void ProcessConstrainedComponentValue(JsonReader jReader, IConstrainedDataKeyMutableObject dataKeyMut)
        {
            string concept = null;
            bool removePrefix = false;
            IList<string> codes = null;
            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }
                switch (jReader.GetCurrentFieldName())
                {
                    case "id":
                        concept = jReader.GetValueAsString();
                        break;
                    case "removePrefix":
                        removePrefix = jReader.GetValueAsBoolean() ?? false;
                        break;
                    case "values":
                        codes = ReadConstrainedCodes(jReader);
                        break;
                }
            }
            if (concept != null & codes != null)
            {
                string[] codesArray = codes.ToArray();
                dataKeyMut.AddComponentValues(ConstrainedKeyValue.GetInstance(concept, removePrefix, codesArray));
            }
        }

        private IList<string> ReadConstrainedCodes(JsonReader jReader)
        {
            IList<string> codes = new List<string>();
            while (jReader.MoveNext())
            {
                if (jReader.IsEndArray())
                {
                    break;
                }
                switch (jReader.GetCurrentFieldName())
                {
                    case "value":
                        //SDMXCORE CHANGE ignore null values
                        if (jReader.GetValueAsString() != null)
                        {
                            codes.Add(jReader.GetValueAsString());
                        }
                        break;
                    case "cascadeValues":
                        break;
                    case "lang":
                        //TODO lang not supported
                        break;
                }
            }
            return codes;
        }


        /// <summary>         
        ///  Describes if this Constraint Data Key ISet Mutable Object is "included" or not 
        /// </summary> 
        private class DescribedDataKeySet
        {
            private readonly IConstraintDataKeySetMutableObject _dataKeySet;

            public DescribedDataKeySet(IConstraintDataKeySetMutableObject dataKeySet)
            {
                _dataKeySet = dataKeySet;
            }

            public IConstraintDataKeySetMutableObject DataKeySet => _dataKeySet;
            public bool IsIncluded { set; get; }
        }

    }

}