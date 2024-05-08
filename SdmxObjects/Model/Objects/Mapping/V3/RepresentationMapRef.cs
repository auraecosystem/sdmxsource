using System.Collections.Generic;
using System.Linq;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Diff;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping.V3;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Mapping.V3
{
    public class RepresentationMapRef : SdmxObjectCore, IRepresentationMapRefObject
    {
        private static readonly long serialVersionUID = 1L;
        private ICrossReference enumerationRef;
        private TextType tt;

        public RepresentationMapRef(IRepresentationMapRefMutableObject ImutableObject, ISdmxObject parent)
                : base(ImutableObject, parent)
        {
            this.tt = ImutableObject.TextType;
            if (ImutableObject.EnumerationRef != null)
            {
                this.enumerationRef = new CrossReferenceImpl(this, ImutableObject.EnumerationRef);
            }
            Validate();
        }

        public ICrossReference EnumerationRef => enumerationRef;

        public TextType TextType => tt;

        public bool HasEnumerationRef => EnumerationRef != null;

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION							 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        private void Validate()
        {
            if (enumerationRef != null)
            {
                switch (enumerationRef.TargetReference.EnumType)
                {
                    case SdmxStructureEnumType.CodeList:
                    case SdmxStructureEnumType.ValueList:  //OK
                        break;
                    default:
                        throw new SdmxSemmanticException("Representation IDictionary Illegal reference to '" + enumerationRef.TargetUrn + "'.  Reference expected to either a Codelist or Valuemap");
                }
            }
            else if (tt == null)
            {
                throw new SdmxSemmanticException("Representation IDictionary expects either a reference to a Codelist/Valuelist or a Text Type");
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP EQUALS							 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////      
        public bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties, IDiffReport diff)
        {
            if (sdmxObject == null)
            {
                return false;
            }
            if (sdmxObject is IRepresentationMapRefObject)
            {
                IRepresentationMapRefObject that = (IRepresentationMapRefObject)sdmxObject;
                bool returnVal = true;
                if (!base.Equivalent(enumerationRef, that.EnumerationRef, "Reference", diff))
                {
                    returnVal = false;
                }
                if (!base.Equivalent(tt, that.TextType, "Text Type", diff))
                {
                    returnVal = false;
                }
                return base.DeepEqualsInternal(that, includeFinalProperties, diff) && returnVal;
            }
            return false;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////REFERENCES				             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////       
        protected ISet<ICrossReference> GetCrossReferenceInternal()
        {
            if (enumerationRef != null)
            {
                ISet<ICrossReference> references = new HashSet<ICrossReference>
                {
                    enumerationRef
                };
                return references;
            }
            return (ISet<ICrossReference>)Enumerable.Empty<ICrossReference>();
        }
     
        protected override ISet<ISdmxObject> GetCompositesInternal()
        {
            return (ISet<ISdmxObject>)Enumerable.Empty<ISdmxObject>();
        }
                   
        public string GetKey()
        {
            return null;
        }
    }

}