using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Diff;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping.V3;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Util;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Mapping.V3
{
    /// <summary>
    ///  Defines a relationship between one or more source values (in combination) which are the equivalent to one or more
    ///  target values (in combination)
    /// </summary> 
    public class MappedRelationshipCore : AnnotableCore, IMappedRelationshipObject
    {
        private static readonly long serialVersionUID = 3L;
        private ISdmxPeriod validityPeriod = SdmxPeriodCore.ALL_PERIODS;
        private IList<IMappedValueObject> sourceValue = new List<IMappedValueObject>();
        private IList<string> targetValue = new List<string>();
        private int position;

        public MappedRelationshipCore(IMappedRelationshipMutableObject sdmxObject, int position, IRepresentationMapObject parent) 
            : base(sdmxObject, parent)
        {
            this.position = position;
            if (ObjectUtil.ValidString(sdmxObject.ValidFrom) || ObjectUtil.ValidString(sdmxObject.ValidTo))
            {
                validityPeriod = new SdmxPeriodCore(sdmxObject.ValidFrom, sdmxObject.ValidTo);
            }
            if (sdmxObject.SourceValue != null)
            {
                foreach (IMappedValueMutableObject mappedValue in sdmxObject.SourceValue)
                {
                    if (mappedValue != null)
                    {
                        this.sourceValue.Add(new MappedValueCore(mappedValue, this));
                    }
                }
            }
            if (sdmxObject.TargetValue != null)
            {
                this.targetValue = new List<string>(sdmxObject.TargetValue);
            }
            Validate();
        }

        //@Override
        public string GetKey()
        {
            return this.ToString();
        }
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION							 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        private void Validate()
        {
            if (!ObjectUtil.ValidCollection(sourceValue))
            {
                throw new SdmxSemmanticException("Mapped relationship missing source Value(s)");
            }
            //Target can be empty
            this.sourceValue = new ReadOnlyCollection<IMappedValueObject>(this.sourceValue);
            this.targetValue = new ReadOnlyCollection<string>(this.targetValue); 
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP EQUALS							 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        //@Override
        public bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties, IDiffReport diff)
        {
            if (sdmxObject == null)
            {
                return false;
            }
            if (sdmxObject.StructureType == this.StructureType)
            {
                IMappedRelationshipObject that = (IMappedRelationshipObject)sdmxObject;
                bool returnVal = true;
                if (!base.Equivalent(validityPeriod, that.ValidityPeriod, MappedRelationshipProperties.ValidityPeriod.ToString(), diff))
                {
                    returnVal = false;
                }
                if (!base.Equivalent(sourceValue, that.SourceValue, includeFinalProperties, MappedRelationshipProperties.SourceValue.ToString(), diff))
                {
                    returnVal = false;
                }
                if (!base.Equivalent(targetValue, that.TargetValue, MappedRelationshipProperties.TargetValue.ToString(), diff))
                {
                    returnVal = false;
                }
                if (!base.Equivalent(position, that.Position, "Position", diff))
                {
                    returnVal = false;
                }
                return base.DeepEqualsInternal(that, includeFinalProperties, diff) && returnVal;
            }
            return false;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////GETTERS								 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
       
        public ISdmxPeriod ValidityPeriod => validityPeriod;       
        public IList<IMappedValueObject> SourceValue => sourceValue;        
        public IList<string> TargetValue => targetValue;      
        public int Position => position;
        public bool HasValidityPeriod => validityPeriod != null;

        public string ToString()
        {
            StringBuilder sb = new StringBuilder();
            string concat = "";
            foreach (IMappedValueObject source in sourceValue)
            {
                sb.Append(concat + source.ToString());
                concat = ":";
            }
            concat = "=";
            foreach (string target in targetValue)
            {
                sb.Append(concat + target);
                concat = ":";
            }
            return sb.ToString();
        }
    }

}