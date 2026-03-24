
using System;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

namespace SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2.Util
{
    public class SdmxJsonComponentUtil
    {
        public static bool ProcessBean(IComponentMutableObject bean, JsonReader jReader, bool isJsonVersion2)
        {
            string fieldName = jReader.GetCurrentFieldName();
            if (SdmxJsonIdentifiableUtil.ProcessBean(bean, jReader))
            {
                return true;
            }

            if (fieldName.Equals("usage"))
            {
                string value = jReader.GetValueAsString().ToLower();
                if (!value.Equals("optional") && !value.Equals("mandatory"))
                {
                    throw new Exception("'usage' has illegal value of:" + value);
                }
                bean.SetMandatory(!value.Equals("optional"));
            }
            else if (fieldName.Equals("localRepresentation"))
            {
                var representation = bean.Representation;
                if (representation == null)
                {
                    representation = new RepresentationMutableCore();
                    bean.Representation = representation;
                }
                SdmxJsonRepresentationUtil.ReadRepresentation(representation, jReader, isJsonVersion2);
                return true;
            }
            else if (fieldName.Equals("conceptIdentity"))
            {
                var conceptRef = new StructureReferenceImpl(jReader.GetValueAsString());
                bean.ConceptRef = conceptRef;
                return true;
            }
            return false;
        }
    }
}