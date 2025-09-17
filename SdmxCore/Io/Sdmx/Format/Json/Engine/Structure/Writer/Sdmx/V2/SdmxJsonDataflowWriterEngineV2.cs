// -----------------------------------------------------------------------
// <copyright file="SdmxJsonDataflowWriterEngineV2.cs" company="EUROSTAT">
//   Date Created : 2023-05-11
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
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Json;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Io.Sdmx.Core.Sdmx.Api.Model.Structure;
    using Io.Sdmx.Api.Singleton;
    using Io.Sdmx.Utils.Core.Application;
    using Org.Sdmxsource.Util;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;

    public class SdmxJsonDataflowWriterEngineV2 : SdmxJsonMaintainableStructureWriterEngineV2<IDataflowObject>, IFusionSingleton
    {
        private static SdmxJsonDataflowWriterEngineV2 _instance;

        public static SdmxJsonDataflowWriterEngineV2 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new SdmxJsonDataflowWriterEngineV2();
                    IFusionObjectStore.RegisterInstance(_instance);
                }

                return _instance;
            }
        }

        public void DestroyInstance()
        {
            _instance = null;
        }

        private SdmxJsonDataflowWriterEngineV2()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dataflow))
        {
        }

        protected override void WriteStructureInternal(JsonGenerator jsonGenerator, IExternalMaintainableLinks externalLinks, IDataflowObject aDataflow)
        {
            ICrossReference dataStructureRef = aDataflow.DataStructureRef;
            if (dataStructureRef != null)
            {
                jsonGenerator.WriteStringField("structure", dataStructureRef.MaintainableUrn.AbsoluteUri);
            }
        }

        protected override IDataflowObject AddSdmx3Annotation(IDataflowObject maint)
        {
            if (maint.IsFinal.IsSet() && !maint.IsFinal.IsTrue && !VersionableUtil.IsSdmxV30Valid(maint.Version)) 
            {
                IAnnotationMutableObject nonFinalAnnotation = new AnnotationMutableCore();
                nonFinalAnnotation.Type = CustomV3Annotation.GetFromEnum(CustomV3AnnotationEnumType.NonFinalDataflow).Type;
                nonFinalAnnotation.AddText("en", "true");

                IDataflowMutableObject dataflowMutable = maint.MutableInstance;
                dataflowMutable.AddAnnotation(nonFinalAnnotation);
                return dataflowMutable.ImmutableInstance;
            }

            return maint;
        }
    }
}