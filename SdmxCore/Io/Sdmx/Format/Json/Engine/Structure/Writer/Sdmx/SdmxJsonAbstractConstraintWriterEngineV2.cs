// -----------------------------------------------------------------------
// <copyright file="SdmxJsonAbstractConstraintWriterEngineV2.cs" company="EUROSTAT">
//   Date Created : 2024-11-06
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
namespace Io.Sdmx.Format.Json.Engine.Structure.Writer.Sdmx.V2
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Io.Sdmx.Core.Sdmx.Api.Model.Structure;
    using Io.Sdmx.Format.Json.Util;
    using Org.Sdmxsource.Json;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Util;

    public abstract class SdmxJsonAbstractConstraintWriterEngineV2<T>
        : SdmxJsonMaintainableStructureWriterEngineV2<T> where T : IConstraintObject
    {

        protected SdmxJsonAbstractConstraintWriterEngineV2(SdmxStructureType sypportedType)
            : base(sypportedType)
        {
        }

        protected override void WriteStructureInternal(JsonGenerator jsonGenerator, IExternalMaintainableLinks externalLinks, T maint)
        {
            WriteConstraintAttachement(maint.ConstraintAttachment, jsonGenerator);
            IList<IConstraintDataKeySet> constraintList = GetAsList(maint);
            WriteKeySet(constraintList, jsonGenerator, maint);
        }

        private IList<IConstraintDataKeySet> GetAsList(T maint)
        {
            IList<IConstraintDataKeySet> retList = new List<IConstraintDataKeySet>();
            IConstraintDataKeySet includedSeriesKeys = maint.IncludedSeriesKeys;
            IConstraintDataKeySet excludedSeriesKeys = maint.ExcludedSeriesKeys;

            if (includedSeriesKeys != null)
            {
                retList.Add(includedSeriesKeys);
            }

            if (excludedSeriesKeys != null)
            {
                retList.Add(excludedSeriesKeys);
            }
            return retList;
        }

        private static bool IsIncluded(IConstraintDataKeySet keySet, T maint)
        {
            if (keySet == maint.IncludedSeriesKeys)
            {
                return true;
            }
            if (keySet == maint.ExcludedSeriesKeys)
            {
                return false;
            }
            throw new SystemException("Unable to parse IConstraintDataKeySetObject");
        }


        private static void WriteKeySet(IList<IConstraintDataKeySet> keySet, JsonGenerator jsonGenerator, T maint)
        {
            if (!keySet.Any())
            {
                return;
            }
            jsonGenerator.WriteArrayFieldStart("dataKeySets");
            foreach (IConstraintDataKeySet dataKey in keySet)
            {
                jsonGenerator.WriteStartObject();
                jsonGenerator.WriteBooleanField("isIncluded", IsIncluded(dataKey, maint));
                jsonGenerator.WriteArrayFieldStart("keys");
                foreach (IConstrainedDataKey key in dataKey.ConstrainedDataKeys)
                {
                    jsonGenerator.WriteStartObject();
                    if (key.ValidityPeriod != null)
                    {
                        ISdmxPeriod period = key.ValidityPeriod;
                        if (period.GetStartPeriod() != null)
                        {
                            jsonGenerator.WriteStringField("validFrom", period.GetStartPeriod().DateInSdmxFormat);
                        }
                        if (period.GetEndPeriod() != null)
                        {
                            jsonGenerator.WriteStringField("validTo", period.GetEndPeriod().DateInSdmxFormat);
                        }
                    }
                    if (ObjectUtil.ValidCollection(key.KeyValues))
                    {
                        WriteDataKeyValues(key, jsonGenerator);
                    }
                    if (ObjectUtil.ValidCollection(key.ComponentValues))
                    {
                        WriteDataKeyComponentValues(key, jsonGenerator);
                    }
                    jsonGenerator.WriteEndObject();
                }
                jsonGenerator.WriteEndArray();
                jsonGenerator.WriteEndObject();
            }
            jsonGenerator.WriteEndArray();
        }

        private static void WriteDataKeyValues(IConstrainedDataKey key, JsonGenerator jsonGenerator)
        {
            jsonGenerator.WriteArrayFieldStart("keyValues");
            foreach (IConstrainedKeyValue kv in key.ConstrainedKeyValues)
            {
                jsonGenerator.WriteStartObject();
                SdmxJsonStaticHelper.WriteNonNullString(jsonGenerator, "id", kv.Concept);
                SdmxJsonStaticHelper.WriteNonNullString(jsonGenerator, "value", kv.Code);
                if (kv.IsRemovePrefix())
                {
                    jsonGenerator.WriteBooleanField("removePrefix", kv.IsRemovePrefix());
                }
                jsonGenerator.WriteEndObject();
            }
            jsonGenerator.WriteEndArray();
        }

        private static void WriteDataKeyComponentValues(IConstrainedDataKey key, JsonGenerator jsonGenerator)
        {
            jsonGenerator.WriteArrayFieldStart("components");
            foreach (IConstrainedKeyValue kv in key.ComponentValues)
            {
                jsonGenerator.WriteStartObject();
                SdmxJsonStaticHelper.WriteNonNullString(jsonGenerator, "id", kv.Concept);
                jsonGenerator.WriteArrayFieldStart("values");
                if (kv.ComplexNodeValues.Any())
                {
                    foreach (var complex in kv.ComplexNodeValues)
                    {
                        jsonGenerator.WriteStartObject();
                        jsonGenerator.WriteStringField("value", complex.Code);
                        jsonGenerator.WriteEndObject();
                    }
                }
                else
                {
                    jsonGenerator.WriteStartObject();
                    jsonGenerator.WriteStringField("value", kv.Code);
                    jsonGenerator.WriteEndObject();
                }
                jsonGenerator.WriteEndArray();
                if (kv.IsRemovePrefix())
                {
                    jsonGenerator.WriteBooleanField("removePrefix", kv.IsRemovePrefix());
                }
                jsonGenerator.WriteEndObject();
            }
            jsonGenerator.WriteEndArray();
        }

        //TODO: check this
        private void WriteConstraintAttachement(IConstraintAttachment constraintAttachment, JsonGenerator jsonGenerator)
        {
            if (constraintAttachment == null)
            {
                return;
            }
            jsonGenerator.WriteObjectFieldStart("constraintAttachment");
            if (constraintAttachment.DataOrMetadataSetReference != null)
            {
                //TODO test
                IDataAndMetadataSetReference dsRef = constraintAttachment.DataOrMetadataSetReference;
                if (dsRef.IsDataSetReference)
                {
                    jsonGenerator.WriteObjectFieldStart("dataSet");
                }
                else
                {
                    jsonGenerator.WriteObjectFieldStart("metadataSet");
                }
                SdmxJsonStaticHelper.WriteNonNullString(jsonGenerator, "dataProvider", dsRef.DataSetReference.TargetUrn.ToString());
                SdmxJsonStaticHelper.WriteNonNullString(jsonGenerator, "id", dsRef.SetId);
                jsonGenerator.WriteEndObject();
            }
            if (constraintAttachment.StructureReference.Any())
            {
                ISet<ICrossReference> structureReferences = constraintAttachment.StructureReference;
                ISet<ICrossReference> dsdRefs = FilterCrossRef(SdmxStructureEnumType.Dsd, structureReferences);
                ISet<ICrossReference> dataFlowRefs = FilterCrossRef(SdmxStructureEnumType.Dataflow, structureReferences);
                ISet<ICrossReference> msdRefs = FilterCrossRef(SdmxStructureEnumType.Msd, structureReferences);
                ISet<ICrossReference> metadataflowRefs = FilterCrossRef(SdmxStructureEnumType.MetadataFlow, structureReferences);
                ISet<ICrossReference> paRefs = FilterCrossRef(SdmxStructureEnumType.ProvisionAgreement, structureReferences);
                if (dsdRefs.Any())
                {
                    jsonGenerator.WriteArrayFieldStart("dataStructures");
                    foreach (ICrossReference reference in dsdRefs)
                    {
                        WriteReference(reference, jsonGenerator);
                    }
                    jsonGenerator.WriteEndArray();
                }
                if (dataFlowRefs.Any())
                {
                    jsonGenerator.WriteArrayFieldStart("dataflows");
                    foreach (ICrossReference reference in dataFlowRefs)
                    {
                        WriteReference(reference, jsonGenerator);
                    }
                    jsonGenerator.WriteEndArray();
                }
                if (msdRefs.Any())
                {
                    jsonGenerator.WriteArrayFieldStart("metadataStructures");
                    foreach (ICrossReference reference in msdRefs)
                    {
                        WriteReference(reference, jsonGenerator);
                    }
                    jsonGenerator.WriteEndArray();
                }
                if (metadataflowRefs.Any())
                {
                    jsonGenerator.WriteArrayFieldStart("metadataflows");
                    foreach (ICrossReference reference in metadataflowRefs)
                    {
                        WriteReference(reference, jsonGenerator);
                    }
                    jsonGenerator.WriteEndArray();
                }
                if (paRefs.Any())
                {
                    jsonGenerator.WriteArrayFieldStart("provisionAgreements");
                    foreach (ICrossReference reference in paRefs)
                    {
                        WriteReference(reference, jsonGenerator);
                    }
                    jsonGenerator.WriteEndArray();
                }

            }
            if (constraintAttachment.DataSources != null && constraintAttachment.DataSources.Any())
            {
                IDataSource simpleDs = constraintAttachment.DataSources
                    .Where(dataSource => dataSource.SimpleDatasource)
                    .FirstOrDefault();

                if (simpleDs != null)
                {
                    SdmxJsonStaticHelper.WriteNonNullString(jsonGenerator, "simpleDataSource", simpleDs.DataUrl.ToString());
                }

                IList<IDataSource> queryDs = constraintAttachment.DataSources
                        .Where(ds => !ds.SimpleDatasource)
                        .ToList();
                if (queryDs.Any())
                {
                    jsonGenerator.WriteArrayFieldStart("queryableDataSources");
                    foreach (IDataSource qDs in queryDs)
                    {
                        jsonGenerator.WriteStartObject();
                        jsonGenerator.WriteBooleanField("isRESTDatasource", qDs.RESTDatasource);
                        jsonGenerator.WriteBooleanField("isWebServiceDatasource", qDs.WebServiceDatasource);
                        if (qDs.DataUrl != null)
                        {
                            SdmxJsonStaticHelper.WriteNonNullString(jsonGenerator, "dataURL", qDs.DataUrl.ToString());
                        }
                        if (qDs.WadlUrl != null)
                        {
                            SdmxJsonStaticHelper.WriteNonNullString(jsonGenerator, "wadlURL", qDs.WadlUrl.ToString());
                        }
                        if (qDs.WsdlUrl != null)
                        {
                            SdmxJsonStaticHelper.WriteNonNullString(jsonGenerator, "wsdlURL", qDs.WsdlUrl.ToString());
                        }
                        jsonGenerator.WriteEndObject();
                    }
                    jsonGenerator.WriteEndArray();
                }
            }
            jsonGenerator.WriteEndObject();
        }

        private static void WriteReference(ICrossReference xsRef, JsonGenerator jsonGenerator)
        {
            jsonGenerator.WriteString(xsRef.TargetUrn.ToString());
        }

        private static ISet<ICrossReference> FilterCrossRef(SdmxStructureEnumType strucType, ISet<ICrossReference> set)
        {
            return new HashSet<ICrossReference>(set.Where(xsRef => xsRef.TargetReference == strucType));
        }
    }
}