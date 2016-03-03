using System.Xml.Linq;
using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message;
using Xml.Schema.Linq;

namespace Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common
{
    public partial class GenericMetadataStructureType
    {
        /// <summary>
        /// Gets the type of the metadata structure reference.
        /// </summary>
        /// <value>
        /// The type of the metadata structure reference.
        /// </value>
        public MetadataStructureReferenceType MetadataStructureReferenceType
        {
            get
            {
                var y = GetElement(XName.Get("Structure", "http://www.sdmx.org/resources/sdmxml/schemas/v2_1/common"));
                return XTypedServices.ToXTypedElement<MetadataStructureReferenceType>(y, LinqToXsdTypeManager.Instance);
            }
        }
    }
}