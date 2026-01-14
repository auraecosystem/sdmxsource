using System.Collections.Generic;
using Io.Sdmx.Api.Singleton;
using Io.Sdmx.Utils.Core.Application;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.ProcessExt;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Util;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.ProcessExt;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2.Util;

namespace SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2
{
    public class SdmxJsonProcessExtReaderEngineV2 : SdmxJsonMaintainableBeanReaderEngineV2<IMaintainableObject>, IFusionSingleton
    {
        private static SdmxJsonProcessExtReaderEngineV2 _instance;
        public static SdmxJsonProcessExtReaderEngineV2 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new SdmxJsonProcessExtReaderEngineV2();
                    IFusionObjectStore.RegisterInstance(_instance);
                }
                return _instance;
            }
        }

        public void DestroyInstance()
        {
            _instance = null;
        }

        private SdmxJsonProcessExtReaderEngineV2() : base(SdmxStructureEnumType.ProcessExt)
        {
        }

        protected override IMaintainableObject Build(JsonReader jReader, ISdmxObjectRetrievalManager beanRetrievalManager)
        {
            var pEx = new ProcessExtMutableCore();
            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }
                if (SdmxJsonMaintainableUtil.ProcessBean(pEx, jReader))
                {
                    continue;
                }
                string fieldName = jReader.GetCurrentFieldName();
                if (fieldName.Equals("listen"))
                {
                    ReadListen(jReader, pEx);
                }
                else if (fieldName.Equals("variables"))
                {
                    ReadVariables(jReader, pEx);
                }
                else if (fieldName.Equals("associations"))
                {
                    ReadAssociation(jReader, pEx);
                }
                else if (fieldName.Equals("technicalErrorStep"))
                {
                    pEx.TechnicalErrorStep = jReader.GetValueAsString();
                }
                else if (fieldName.Equals("processSteps"))
                {
                    ReadProcessStepsExt(jReader, pEx);
                }
            }
            return pEx.ImmutableInstance;
        }

        private static void ReadProcessStepsExt(JsonReader jReader, ProcessExtMutableCore pEx)
        {
            while (jReader.MoveNext())
            {
                if (jReader.IsEndArray())
                {
                    break;
                }
                if (jReader.IsStartObject())
                {
                    var step = ReadProcessExtStep(jReader);
                    pEx.ProcessStepsExt.Add(step);
                }
            }
        }

        private static void ReadVariables(JsonReader jReader, ProcessExtMutableCore pEx)
        {
            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }
                pEx.Variables.Add(jReader.GetCurrentFieldName(), jReader.GetValueAsString());
            }
        }

        private static void ReadListen(JsonReader jReader, ProcessExtMutableCore pEx)
        {
            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }
                pEx.Listen.Add(jReader.GetCurrentFieldName(), jReader.GetValueAsString());
            }
        }

        private static ProcessStepExtMutableCore ReadProcessExtStep(JsonReader jReader)
        {
            var processStep = new ProcessStepExtMutableCore();
            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }

                if (SdmxJsonNameableUtil.ProcessBean(processStep, jReader))
                {
                    continue;
                }

                string fieldName = jReader.GetCurrentFieldName();
                if (fieldName.Equals("id"))
                {
                    processStep.Id = jReader.GetValueAsString();
                }
                else if (fieldName.Equals("name"))
                {
                    processStep.AddName("en", jReader.GetValueAsString());
                }
                else if (fieldName.Equals("required"))
                {
                    processStep.Required.AddAll(ReadRequireds(jReader));
                }
                else if (fieldName.Equals("inputs"))
                {
                    processStep.Input.AddAll(ReadInputsOutputs(jReader));
                }
                else if (fieldName.Equals("outputs"))
                {
                    processStep.Output.AddAll(ReadInputsOutputs(jReader));
                }
                else if (fieldName.Equals("computation"))
                {
                    processStep.Computation = ReadComputation(jReader);
                }
            }

            return processStep;
        }

        private static ComputationExtMutableCore ReadComputation(JsonReader jReader)
        {
            var computation = new ComputationExtMutableCore();
            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }

                string fieldName = jReader.GetCurrentFieldName();
                if (fieldName.Equals("softwarePackage"))
                {
                    computation.SoftwarePackage = jReader.GetValueAsString();
                }
                else if (fieldName.Equals("softwareVersion"))
                {
                    computation.SoftwareVersion = jReader.GetValueAsString();
                }
                else if (fieldName.Equals("description"))
                {
                    computation.Description = jReader.GetValueAsString();
                }
            }

            return computation;
        }

        private static List<string> ReadRequireds(JsonReader jReader)
        {
            var required = new List<string>(); 
            while (jReader.MoveNext())
            {
                if (jReader.IsEndArray())
                {
                    break;
                }
                required.Add(jReader.GetValueAsString());
            }

            return required;
        }

        private static List<InputOutputExtMutableCore> ReadInputsOutputs(JsonReader jReader)
        {
            var inputOutputMutableObject = new List<InputOutputExtMutableCore>();
            while (jReader.MoveNext())
            {
                if (jReader.IsEndArray())
                {
                    break;
                }

                if (jReader.IsStartObject())
                {
                   inputOutputMutableObject.Add(ReadInputOutput(jReader));
                }
            }

            return inputOutputMutableObject;
        }

        private static InputOutputExtMutableCore ReadInputOutput(JsonReader jReader)
        {
            var inputOutputMutableObject = new InputOutputExtMutableCore();
            while (jReader.MoveNext()) 
            {
                if (jReader.IsEndObject())
                {
                    break;
                }

                string fieldName = jReader.GetCurrentFieldName();
                if (fieldName.Equals("localID"))
                {
                    inputOutputMutableObject.LocalId = jReader.GetValueAsString();
                }
                else if (fieldName.Equals("href"))
                {
                    inputOutputMutableObject.Href = jReader.GetValueAsString();
                }
                else if (fieldName.Equals("type"))
                {
                    inputOutputMutableObject.IsWait = jReader.GetValueAsString().Equals("wait");
                }
                else if (fieldName.Equals("parameters"))
                {
                    inputOutputMutableObject.Parameters = ReadParameters(jReader);
                }
            }

            return inputOutputMutableObject;
        }

        private static Dictionary<string, object> ReadParameters(JsonReader jReader)
        {
            var parameters = new Dictionary<string, object>();
            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }
                var fieldName = jReader.GetCurrentFieldName();
                var value = jReader.GetValueAsString();

                parameters[fieldName] = (object)value;
            }

            return parameters;
        }

        private static void ReadAssociation(JsonReader jReader, IProcessExtMutableObject mutableObject)
        {
            while (jReader.MoveNext())
            {
                if (jReader.IsEndArray())
                {
                    break;
                }
                mutableObject.Associations.Add(new StructureReferenceImpl(jReader.GetValueAsString()));
            }
        }
    }
}
