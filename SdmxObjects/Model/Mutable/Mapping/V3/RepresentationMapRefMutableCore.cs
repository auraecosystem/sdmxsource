using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping.V3;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping.V3
{
    public class RepresentationMapRefMutableCore : MutableCore, IRepresentationMapRefMutableObject
    {
        private static readonly long serialVersionUID = 1l;

        private IStructureReference enumerationRef;
        private TextType textType;

        public RepresentationMapRefMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Any))
        {
        }

        public RepresentationMapRefMutableCore(IRepresentationMapRefObject createdFrom, IRepresentationMapMutableObject parent)
            : base(createdFrom, parent)
        {
            if (createdFrom.EnumerationRef != null)
            {
                this.enumerationRef = new StructureReferenceImpl(createdFrom.EnumerationRef.TargetUrn);
            }
            this.textType = createdFrom.TextType;
        }

        public IStructureReference EnumerationRef
        {
            get => this.enumerationRef;
            set => this.enumerationRef = value;
        }

        public TextType TextType
        {
            get => textType;
            set => textType = value;
        }
    }

}