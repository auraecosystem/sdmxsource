using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping.V3;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping.V3;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using SdmxCoreTests.TestUtils;

namespace SdmxCoreTests.TestInstances
{

    public class TestRepresentationMapInstances
    {

        /// <summary>   
        ///    Source IDictionary has a Component which maps directly to one other component and the representation maps are 1:1    
        ///    Example   
        ///    COUNTRY => REF_AREA   
        ///    GB => GBR   
        ///    US => USA    
        ///    FR => FRA 
        /// </summary>
        /// <param name="isValueList"> null if no reference, true for valuelist reference, false for codelist reference </param> 
        public static IRepresentationMapObject Get1To1Mapping(bool? isValuelist)
        {
            IRepresentationMapMutableObject repMap = TestRepresentationMapUtil.GenerateMap(new MaintainableRefObjectImpl("ACY", "ONE2ONE_REPMAP", "1.0"), 1, 1, isValuelist);
            TestRepresentationMapUtil.MapValues(repMap, "GB", "GBR");
            TestRepresentationMapUtil.MapValues(repMap, "US", "USA");
            TestRepresentationMapUtil.MapValues(repMap, "FR", "FRA");
            return repMap.ImmutableInstance;
        }

        /// <summary> 
        /// Source mapping contains a rule that maps a single source code to multiple dimension outputs 
        /// SERIES_CODE  => FREQ,  REF_AREA,  INDICATOR,  DOMAIN
        ///  A => A  UK   EMP   EMPL 
        ///  B => A  UK   UEMP  EMPL 
        ///  C => M  UK   EMP   EMPL
        ///  D => M  UK   UEMP  EMPL 
        ///  E => A  FR   EMP   EMPL 
        ///  F => A  FR   UEMP  EMPL
        ///  G => A  UK   HOL   LES
        ///  H => A  FR   HOL   LES 
        ///  I => A  DE   HOL   LES
        /// </summary> 
        public static IRepresentationMapObject GetMultiTargetMapping()
        {
            IRepresentationMapMutableObject repMap = TestRepresentationMapUtil.GenerateMap(new MaintainableRefObjectImpl("ACY", "ONE2MANY_REPMAP", "1.0"), 1, 4);

            TestRepresentationMapUtil.MapValues(repMap, "A", "A", "UK", "EMP", "EMPL");
            TestRepresentationMapUtil.MapValues(repMap, "B", "A", "UK", "UEMP", "EMPL");
            TestRepresentationMapUtil.MapValues(repMap, "C", "M", "UK", "EMP", "EMPL");
            TestRepresentationMapUtil.MapValues(repMap, "D", "M", "UK", "UEMP", "EMPL");
            TestRepresentationMapUtil.MapValues(repMap, "E", "A", "FR", "EMP", "EMPL");
            TestRepresentationMapUtil.MapValues(repMap, "F", "A", "FR", "UEMP", "EMPL");
            TestRepresentationMapUtil.MapValues(repMap, "G", "A", "UK", "HOL", "LES");
            TestRepresentationMapUtil.MapValues(repMap, "H", "A", "FR", "HOL", "LES");
            TestRepresentationMapUtil.MapValues(repMap, "I", "A", "DE", "HOL", "LES");
            return repMap.ImmutableInstance;
        }

        public static IRepresentationMapObject GetRegEx()
        {
            IRepresentationMapMutableObject map = TestRepresentationMapUtil.GenerateMap(new MaintainableRefObjectImpl("ACY", "ID", "1.0"), 1, 1);
            TestRepresentationMapUtil.MapValues(map, "GB", "GBR").SourceValue[0].SetRegEx(true);
            TestRepresentationMapUtil.MapValues(map, "US", "USA");
            return map.ImmutableInstance;
        }

        public static IRepresentationMapObject GetSubstringWithRegex()
        {
            IRepresentationMapMutableObject map = TestRepresentationMapUtil.GenerateMap(new MaintainableRefObjectImpl("ACY", "ID", "1.0"), 1, 1);
            TestRepresentationMapUtil.MapValues(map, "GB", "GBR").SourceValue[0].SetStartIndex(1).SetRegEx(true);
            TestRepresentationMapUtil.MapValues(map, "US", "USA").SourceValue[0].SetEndIndex(3).SetRegEx(true);
            TestRepresentationMapUtil.MapValues(map, "FR", "FRA").SourceValue[0].SetStartIndex(1).SetEndIndex(3).SetRegEx(true);
            return map.ImmutableInstance;
        }

        public static IRepresentationMapObject GetMappingWithValidity()
        {
            IRepresentationMapMutableObject repMap = TestRepresentationMapUtil.GenerateMap(new MaintainableRefObjectImpl("ACY", "ONE2MANY_REPMAP", "1.0"), 1, 1);
            repMap.AddMappedRelationship().SetValidTo("2008-S2").AddTargetValue("Cx").AddSourceValue().SetValue("C");
            repMap.AddMappedRelationship().SetValidFrom("2009").AddTargetValue("Cxx").AddSourceValue().SetValue("C");
            return repMap.ImmutableInstance;
        }

        /// <summary> 
        /// </summary>
        /// <param name="isValuelist"></param>
        /// <returns>
        ///  a reverse of getMultiTargetMapping
        /// </returns> 
        public static IRepresentationMapObject GetMultiSourceMapping()
        {
            RepresentationMapMutableCore mutableInstance = (RepresentationMapMutableCore)GetMultiTargetMapping().MutableInstance;
            return mutableInstance.ReverseMapping(null).ImmutableInstance;    
        }

    }

}