using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Format;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
using Org.Sdmxsource.Sdmx.Api.Util;
using Org.Sdmxsource.Sdmx.Util.Objects.Annotation;
using Org.Sdmxsource.Util;

namespace Org.Sdmxsource
{
    public static class StructureSdmxStandardUtil
    {
        public static void UpdateAnnotationsForIncompatibleArtefacts(IStructureFormat outputFormat, ISdmxObjects requestedObjects)
        {
            var stubMappings = new List<(IMaintainableObject Source, IMaintainableObject Target)>();
            stubMappings.AddRange(CheckDsds(requestedObjects.DataStructures, outputFormat));
            stubMappings.AddRange(CheckMsd(requestedObjects.MetadataStructures,outputFormat));
            stubMappings.AddRange(CheckMetadaflow(requestedObjects.Metadataflows,outputFormat));
            stubMappings.AddRange(CheckStructureSet(requestedObjects.StructureSets, outputFormat));
            stubMappings.AddRange(CheckStructureMap(requestedObjects.StructureMaps, outputFormat));
            stubMappings.AddRange(CheckRepresentationMap(requestedObjects.RepresentationMaps, outputFormat));
            stubMappings.AddRange(CheckHierarchicalCodelist(requestedObjects.HierarchicalCodelists, outputFormat));
            stubMappings.AddRange(CheckHierachy(requestedObjects.Hierarchies, outputFormat));
            //should we also check geospatial_geogridcodelist,geospatial_geographiccodelist,geospatial_geocomponents?

            foreach (var mappings in stubMappings)
            {
                //we replace only artefacts that have a SdmxVersion
                if (mappings.Source.SdmxVersion != SdmxStandard.Null)
                {
                    requestedObjects.RemoveMaintainable(mappings.Source);
                    requestedObjects.AddIdentifiable(mappings.Target);
                }
            }
            
        }

        private static List<(IMaintainableObject Source, IMaintainableObject Target)> CheckHierachy(ISet<IHierarchyV30> hierarchies, IStructureFormat outputFormat)
        {
            var stubMappings = new List<(IMaintainableObject Source, IMaintainableObject Target)>();
            foreach (var hierarchy in hierarchies)
            {
                //hierarchy is 3.0
                if (IsPriorToThreePointZero(outputFormat) && hierarchy.SdmxVersion != SdmxStandard.VersionThree)
                {
                    var stub = CreateStubWithAnnotation(outputFormat.SdmxOutputFormat.OutputVersion.ToString(), hierarchy.SdmxVersion.ToVersionString(), hierarchy);
                    stubMappings.Add((hierarchy, stub));
                }
            }
            return stubMappings;
        }

    

        private static List<(IMaintainableObject Source, IMaintainableObject Target)> CheckHierarchicalCodelist(ISet<IHierarchicalCodelistObject> hierarchicalCodelists, IStructureFormat outputFormat)
        {
            var stubMappings = new List<(IMaintainableObject Source, IMaintainableObject Target)>();
            foreach (var hierarchicalCodelist in hierarchicalCodelists)
            {
                //hierarchy is prior to 3.0
                if (IsThreePointZero(outputFormat) && hierarchicalCodelist.SdmxVersion != SdmxStandard.VersionThree)
                {
                    var stub = CreateStubWithAnnotation(outputFormat.SdmxOutputFormat.OutputVersion.ToString(), hierarchicalCodelist.SdmxVersion.ToVersionString(), hierarchicalCodelist);
                    stubMappings.Add((hierarchicalCodelist, stub));
                }
            }
            return stubMappings;
        }

        private static List<(IMaintainableObject Source, IMaintainableObject Target)> CheckRepresentationMap(ISet<IRepresentationMapObject> representationMaps, IStructureFormat outputFormat)
        {
            var stubMappings = new List<(IMaintainableObject Source, IMaintainableObject Target)>();
            foreach (var representationMap in representationMaps)
            {
                //hierarchy is 3.0
                if (IsPriorToThreePointZero(outputFormat) && representationMap.SdmxVersion != SdmxStandard.VersionThree)
                {
                    var stub = CreateStubWithAnnotation(outputFormat.SdmxOutputFormat.OutputVersion.ToString(), representationMap.SdmxVersion.ToVersionString(), representationMap);
                    stubMappings.Add((representationMap, stub));
                }
            }
            return stubMappings;
        }

        private static List<(IMaintainableObject Source, IMaintainableObject Target)> CheckStructureMap(ISet<IStructureMapV3Object> structureMaps, IStructureFormat outputFormat)
        {
            var stubMappings = new List<(IMaintainableObject Source, IMaintainableObject Target)>();
            foreach (var structureMap in structureMaps)
            {
                //structure map is 3.0
                if (IsPriorToThreePointZero(outputFormat) && structureMap.SdmxVersion == SdmxStandard.VersionThree)
                {
                    var stub = CreateStubWithAnnotation(outputFormat.SdmxOutputFormat.OutputVersion.ToString(), structureMap.SdmxVersion.ToVersionString(), structureMap);
                    stubMappings.Add((structureMap, stub));
                }
            }
            return stubMappings;
        }

        private static List<(IMaintainableObject Source, IMaintainableObject Target)> CheckStructureSet(ISet<IStructureSetObject> structureSets, IStructureFormat outputFormat)
        {
            var stubMappings = new List<(IMaintainableObject Source, IMaintainableObject Target)>();
            foreach (var structureSet in structureSets)
            {
                //structure set are not in sdmx 3.0
                if (IsThreePointZero(outputFormat) && structureSet.SdmxVersion != SdmxStandard.VersionThree)
                {
                    var stub = CreateStubWithAnnotation(outputFormat.SdmxOutputFormat.OutputVersion.ToString(), structureSet.SdmxVersion.ToVersionString(), structureSet);
                    stubMappings.Add((structureSet, stub));
                }
            }
            return stubMappings;
        }

        private static List<(IMaintainableObject Source, IMaintainableObject Target)> CheckMetadaflow(ISet<IMetadataFlow> metadataflows, IStructureFormat outputFormat)
        {
            var stubMappings = new List<(IMaintainableObject Source, IMaintainableObject Target)>();
            if (IsThreePointZero(outputFormat))
            {
                foreach (var metadataflow in metadataflows)
                {
                    if (!metadataflow.Targets.Any())
                    {
                        var stub = CreateStubWithAnnotation(outputFormat.SdmxOutputFormat.OutputVersion.ToString(), metadataflow.SdmxVersion.ToVersionString(), metadataflow);
                        stubMappings.Add((metadataflow, stub));
                    }
                }
            }

            if (IsPriorToThreePointZero(outputFormat))
            {
                foreach (var metadataflow in metadataflows)
                {
                    if (metadataflow.Targets.Any())
                    {
                        var stub = CreateStubWithAnnotation(outputFormat.SdmxOutputFormat.OutputVersion.ToString(), metadataflow.SdmxVersion.ToVersionString(), metadataflow);
                        stubMappings.Add((metadataflow, stub));
                    }
                }
            }
            return stubMappings;
        }

        private static List<(IMaintainableObject Source, IMaintainableObject Target)> CheckMsd(ISet<IMetadataStructureDefinitionObject> metadataStructures, IStructureFormat outputFormat)
        {
            var stubMappings = new List<(IMaintainableObject Source, IMaintainableObject Target)>();
            if (outputFormat.SdmxOutputFormat.EnumType != StructureOutputFormatEnumType.SdmxV21StructureDocument)
            {
                foreach (var msd in metadataStructures)
                {
                    for (int i = 0; i < msd.MetadataTargets.Count; i++)
                    {
                        if (msd.SdmxVersion == SdmxStandard.VersionTwoPointOne)
                        {
                            var metadataTarget = msd.MetadataTargets[i];
                            if (metadataTarget.KeyDescriptorValuesTarget != null || metadataTarget.ReportPeriodTarget != null
                                || metadataTarget.ConstraintContentTarget != null || metadataTarget.DataSetTarget != null)
                            {
                                var stub = CreateStubWithAnnotation(outputFormat.SdmxOutputFormat.OutputVersion.ToString(), msd.SdmxVersion.ToVersionString(),msd);
                                stubMappings.Add((msd, stub));
                            }
                        }
                    }
                }
            }

            if (IsThreePointZero(outputFormat))
            {
                foreach (var msd in metadataStructures)
                {
                    if(msd.MetadataTargets.Any() || msd.ReportStructures.Any())
                    {
                        var stub = CreateStubWithAnnotation(outputFormat.SdmxOutputFormat.OutputVersion.ToString(), msd.SdmxVersion.ToVersionString(), msd);
                        stubMappings.Add((msd, stub));
                    }
                }
            }

            if (IsPriorToThreePointZero(outputFormat))
            {
                foreach (var msd in metadataStructures)
                {
                    if (!msd.MetadataTargets.Any() && !msd.ReportStructures.Any())
                    {
                        var stub = CreateStubWithAnnotation(outputFormat.SdmxOutputFormat.OutputVersion.ToString(), msd.SdmxVersion.ToVersionString(), msd);
                        stubMappings.Add((msd, stub));
                    }
                }
            }

            return stubMappings;
        }

        private static bool IsThreePointZero(IStructureFormat requestedVersion)
        {
            return requestedVersion.SdmxOutputFormat.EnumType == StructureOutputFormatEnumType.SdmxV3StructureDocument ||
                   requestedVersion.SdmxOutputFormat.EnumType == StructureOutputFormatEnumType.JsonV20;
        }

        private static List<(IMaintainableObject Source, IMaintainableObject Target)> CheckDsds(ISet<IDataStructureObject> dataStructures, IStructureFormat requestedVersion)
        {
            var stubMappings = new List<(IMaintainableObject Source, IMaintainableObject Target)>();
            //Dsds with multiple measures or array values can only be represented in 3.0
            //requests 2.0 or 2.1 for these dsds should throw exception
            if (IsPriorToThreePointZero(requestedVersion))
            {
                foreach (IDataStructureObject dataStructure in dataStructures)
                {
                    if (dataStructure.SdmxVersion == SdmxStandard.VersionThree &&
                       (dataStructure.Measures.Count > 1 || dataStructure.Components.Any(x => x.RepresentationMaxOccurs.Occurrences > 1 || x.RepresentationMaxOccurs.IsUnbounded))
)
                    {
                        var stub = CreateStubWithAnnotation(requestedVersion.SdmxOutputFormat.OutputVersion.ToString(), dataStructure.SdmxVersion.ToVersionString(),dataStructure);
                        stubMappings.Add((dataStructure, stub));
                    }
                }
            }

            return stubMappings;
        }

        private static bool IsPriorToThreePointZero(IStructureFormat requestedVersion)
        {
            return requestedVersion.SdmxOutputFormat.EnumType == StructureOutputFormatEnumType.SdmxV21StructureDocument ||
                            requestedVersion.SdmxOutputFormat.EnumType == StructureOutputFormatEnumType.SdmxV2StructureDocument;
        }

        private static IMaintainableObject CreateStubWithAnnotation(string requestedVersion, string artefactVersion, IMaintainableObject maintainable)
        {
            var uriString = "http://example.com/default";
            var stub = maintainable.GetStub(new Uri(uriString),true);
            var annotationText = $"Artefact incompatible with requested version SMDX {requestedVersion} - please use SDMX {artefactVersion}";
            var mutableStub = stub.MutableInstance;
            mutableStub.AddAnnotation(AnnotationConstant.SdmxStandard, AnnotationConstant.SdmxStandard, uriString);
            mutableStub.GetAnnotationsByType(AnnotationConstant.SdmxStandard).First().
                AddText("en", annotationText);
            return mutableStub.ImmutableInstance;
        }
    }

    public static class SdmxStandardExtensions
    {
        public static string ToVersionString(this SdmxStandard standard)
        {
            return standard switch
            {
                SdmxStandard.VersionOne => "1.0",
                SdmxStandard.VersionTwo => "2.0",
                SdmxStandard.VersionTwoPointOne => "2.1",
                SdmxStandard.VersionThree => "3.0",
                SdmxStandard.Null => "null",
                _ => throw new NotImplementedException()
            };
        }
    }
}
