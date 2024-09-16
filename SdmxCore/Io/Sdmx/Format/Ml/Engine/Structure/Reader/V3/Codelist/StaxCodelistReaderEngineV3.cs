namespace SdmxCore.Io.Sdmx.Format.Ml.Engine.Structure.Reader.V3.Codelist
{
    using System;
    using System.Collections.Generic;
    using global::Io.Sdmx.Api.Singleton;
    using global::Io.Sdmx.Api.Xml;
    using global::Io.Sdmx.Format.Ml.Engine.Structure.Reader.V3.Util;
    using global::Io.Sdmx.Format.Ml.Util;
    using global::Io.Sdmx.Utils.Core.Application;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Codelist;
    using SdmxCore.IO.Sdmx.Format.Ml.Api.Engine;

    public class StaxCodelistReaderEngineV3 : AbstractStaxMaintainableReaderEngine<IMaintainableObject>, IFusionSingleton
    {
        private static StaxCodelistReaderEngineV3 _instance;

        //Private constructor - lazy load instance
        private StaxCodelistReaderEngineV3() { }

        public static StaxCodelistReaderEngineV3 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new StaxCodelistReaderEngineV3();
                    IFusionObjectStore.RegisterInstance(_instance);
                }

                return _instance;
            }
        }

        public void DestroyInstance()
        {
            _instance = null;
        }

        public override ISet<IMaintainableObject> ProcessSDMX(IStaxReader reader)
        {
            var returnSet = new HashSet<IMaintainableObject>();
            var containerElement = reader.ElementName;
            while (reader.MoveNextNode())
            {
                var nodeName = reader.ElementName;
                if (reader.IsStartElement)
                {
                    if (nodeName.Equals("Codelist"))
                    {
                        var aBean = ProcessCodelistBean(reader);
                        if (!returnSet.Add(aBean))
                        {
                            throw new SdmxSemmanticException($"Duplicate Codelist found in message. AgencyId={aBean.AgencyId} Id={aBean.Id} Version={aBean.Version}");
                        }
                    }
                    else if (nodeName.Equals("GeoGridCodelist"))
                    {
                        var aBean = ProcessGeoGridCodelist(reader);
                        if (!returnSet.Add(aBean))
                        {
                            throw new SdmxSemmanticException($"Duplicate Codelist found in message. AgencyId={aBean.AgencyId} Id={aBean.Id} Version={aBean.Version}");
                        }
                    }
                    else if (nodeName.Equals("GeographicCodelist"))
                    {
                        var aBean = ProcessGeographicCodelist(reader);
                        if (!returnSet.Add(aBean))
                        {
                            throw new SdmxSemmanticException($"Duplicate Codelist found in message. AgencyId={aBean.AgencyId} Id={aBean.Id} Version={aBean.Version}");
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
                else if (nodeName.Equals("Codelists"))
                {
                    break;
                }
                else if (nodeName.Equals("GeographicCodelists"))
                {
                    break;
                }
                else if (nodeName.Equals("GeoGridCodelists"))
                {
                    break;
                }
            }
            return returnSet;
        }

        private ICodelistObject ProcessCodelistBean(IStaxReader reader)
        {
            var maint = new CodelistMutableCore();
            StaxItemSchemeUtilV3.ProcessObject(maint, reader);

            while (reader.IsStartElement)
            {
                if (reader.ElementName.Equals("Code"))
                {
                    var aCode = ProcessCode(reader);
                    maint.AddItem(aCode);
                    reader.MoveNextNode();
                }
                else if (reader.ElementName.Equals("CodelistExtension"))
                {
                    maint.AddInheritenceRules(ProcessExtension(reader));
                    reader.MoveNextNode();
                }
                else
                {
                    StaxStructureUtil.ThrowUnexpectedNodeException(reader);
                }
            }

            return maint.ImmutableInstance;
        }

        private ICodelistInheritanceRuleMutableObject ProcessExtension(IStaxReader reader)
        {
            var exitNode = reader.ElementName;
            var rule = new CodelistInheritanceRuleMutableCore();
            rule.Prefix = reader.GetAttributeValue("prefix");
            while (reader.MoveNextNode())
            {
                var nodeName = reader.ElementName;
                if (reader.IsStartElement)
                {
                    if (nodeName.Equals("Codelist"))
                    {
                        rule.CodelistRef = StaxStructureRefReaderV3.GetStructureReference(reader, SdmxStructureEnumType.CodeList);
                    }
                    else if (nodeName.Equals("InclusiveCodeSelection"))
                    {
                        ProcessExtension(reader, rule, true);
                    }
                    else if (nodeName.Equals("ExclusiveCodeSelection"))
                    {
                        ProcessExtension(reader, rule, false);
                    }
                    else
                    {
                        StaxStructureUtil.ThrowUnexpectedNodeException(reader);
                    }
                }
                else if (nodeName.Equals(exitNode))
                {
                    break;
                }
            }
            return rule;
        }

        private void ProcessExtension(IStaxReader reader, ICodelistInheritanceRuleMutableObject rule, bool isIncluded)
        {
            var exitNode = reader.ElementName;
            while (reader.MoveNextNode())
            {
                var nodeName = reader.ElementName;
                if (reader.IsStartElement)
                {
                    if (rule.CodeSelection is null)
                    {
                        rule.CodeSelection = new CodeSelectionMutableCore();
                    }
                   
                    if (nodeName.Equals("MemberValue"))
                    {
                        var cascadeValue = reader.GetAttributeValue("cascadeValues");
                        var isCascade = "true".Equals(cascadeValue);
                        var id = reader.GetElementText();                     

                        var memberValue = new MemberValueMutableCore()
                        {
                            Cascade = GetCascadeValue(cascadeValue),
                            Value = id
                        };

                        if (isIncluded)
                        {
                            rule.AddInclusiveInheritenceId(id);
                            if (isCascade)
                            {
                                rule.AddInclusiveInheritenceCascades(id);
                            }
                        }
                        else
                        {
                            rule.AddExclusiveInheritenceId(id);
                            if (isCascade)
                            {
                                rule.AddExclusiveInheritenceCascades(id);
                            }
                        }

                        rule.CodeSelection.IsInclusive = isIncluded;
                        rule.CodeSelection.MemberValues.Add(memberValue);
                    }
                    else
                    {
                        StaxStructureUtil.ThrowUnexpectedNodeException(reader);
                    }
                }
                else if (nodeName.Equals(exitNode))
                {
                    break;
                }
            }
        }

        private CascadeSelection GetCascadeValue(string attrValue)
        {           
            switch (attrValue)
            {
                case "true":
                    return CascadeSelection.True;
                case "false":
                    return CascadeSelection.False;
                case "excludeRoot":
                    return CascadeSelection.ExcludeRoot;
                default:
                    return CascadeSelection.False;
            }
         
        }

        private ICodeMutableObject ProcessCode(IStaxReader reader)
        {
            var code = new CodeMutableCore();
            StaxNameableUtilV3.ProcessObject(code, reader);

            if (reader.IsStartElement)
            {
                if (!reader.ElementName.Equals("Parent"))
                {
                    StaxStructureUtil.ThrowUnexpectedNodeException(reader);
                }
                code.ParentCode = StaxStructureRefReaderV3.GetLocalReference(reader);
                reader.MoveNextNode();  // Move to end of parent element
            }
            // Leave on an end element
            return code;
        }

        private IGeoGridCodelistObject ProcessGeoGridCodelist(IStaxReader reader)
        {
            var maint = new GeoGridCodelistMutableCore();
            StaxItemSchemeUtilV3.ProcessObject(maint, reader);

            while (reader.IsStartElement)
            {
                if (reader.ElementName.Equals("GeoGridCode"))
                {
                    var aCode = ProcessGeoGridCode(reader);
                    maint.AddItem(aCode);
                }
                else if (reader.ElementName.Equals("GridDefinition"))
                {
                    maint.GridDefinition = reader.GetElementText();
                }
                else
                {
                    StaxStructureUtil.ThrowUnexpectedNodeException(reader);
                }
                reader.MoveNextNode();
            }
            return maint.ImmutableInstance;
        }

        private IGeoGridCodeMutableObject ProcessGeoGridCode(IStaxReader reader)
        {
            var code = new GeoGridCodeMutableCore();
            StaxNameableUtilV3.ProcessObject(code, reader);

            if (reader.IsStartElement)
            {
                if (reader.ElementName.Equals("GeoCell"))
                {
                    code.GeoCell = reader.GetElementText();
                }
                else if (reader.ElementName.Equals("Parent"))
                {
                    code.ParentCode = StaxStructureRefReaderV3.GetLocalReference(reader);
                }
                else
                {
                    StaxStructureUtil.ThrowUnexpectedNodeException(reader);
                }
                reader.MoveNextNode();  // Move to end of parent element
            }
            // Leave on an end element
            return code;
        }

        private IGeographicCodelistObject ProcessGeographicCodelist(IStaxReader reader)
        {
            var maint = new GeographicCodelistMutableObjectCore();
            StaxItemSchemeUtilV3.ProcessObject(maint, reader);

            while (reader.IsStartElement)
            {
                if (reader.ElementName.Equals("GeoFeatureSetCode"))
                {
                    var aCode = ProcessGeographicCode(reader);
                    maint.AddItem(aCode);
                }
                else
                {
                    StaxStructureUtil.ThrowUnexpectedNodeException(reader);
                }
                reader.MoveNextNode();
            }
            return maint.ImmutableInstance;
        }

        private IGeoFeatureSetCodeMutableObject ProcessGeographicCode(IStaxReader reader)
        {
            var code = new GeoFeatureSetCodeMutableCore();
            var geoValue = reader.GetAttributeValue("value");
            code.GeoFeatureSet = geoValue;

            StaxNameableUtilV3.ProcessObject(code, reader);

            if (reader.IsStartElement)
            {
                if (reader.ElementName.Equals("Parent"))
                {
                    code.ParentCode = StaxStructureRefReaderV3.GetLocalReference(reader);
                }
                else
                {
                    StaxStructureUtil.ThrowUnexpectedNodeException(reader);
                }
                reader.MoveNextNode();  // Move to end of parent element
            }
            // Leave on an end element
            return code;
        }
    }

}
