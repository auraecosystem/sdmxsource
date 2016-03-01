using System.Collections.Generic;
using System.Xml.Linq;
using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message;
using Xml.Schema.Linq;

namespace Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message
{
    public partial class BaseHeaderType
    {
        /// <summary>
        /// The reference element name
        /// </summary>
        private static readonly XName _referenceName = XName.Get("Ref", string.Empty);

        /// <summary>
        /// <para>
        /// Set the Reference. Ref is used to provide a complete set of reference fields. Derived reference types will restrict the RefType so that the content of the Ref element requires exactly what is needed for a complete reference.
        /// </para>
        /// <para>
        /// Occurrence: required
        /// </para>
        /// <para>
        /// Setter: Appends
        /// </para>
        /// <para>
        /// Regular expression: ((@Ref, URN?)|URN)
        /// </para>
        /// </summary>
        /// <typeparam name="T">
        /// The type of <see cref="RefBaseType"/>
        /// </typeparam>
        /// <param name="value">
        /// The value.
        /// </param>
        /// <returns>
        /// The <paramref name="value"/>
        /// </returns>
        //public T SetTypedRef<T>(T value) where T : RefBaseType
        //{
        //    this.SetElement(_referenceName, value);
        //    return value;
        //}

        /// <summary>
        /// <para>
        /// Gets the reference of type <typeparamref name="T"/>. Ref is used to provide a complete set of reference fields. Derived reference types will restrict the RefType so that the content of the Ref element requires exactly what is needed for a complete reference.
        /// </para>
        /// <para>
        /// Occurrence: required
        /// </para>
        /// <para>
        /// Setter: Appends
        /// </para>
        /// <para>
        /// Regular expression: ((@Ref, URN?)|URN)
        /// </para>
        /// </summary>
        /// <typeparam name="T">
        /// The type of <see cref="RefBaseType"/> to return
        /// </typeparam>
        /// <returns>
        /// The reference of type <typeparamref name="T"/>
        /// </returns>
        public IList<T> GetTypedRef<T>() where T : PayloadStructureType
        {
            return new XTypedList<T>(this, LinqToXsdTypeManager.Instance,
                XName.Get("Structure", "http://www.sdmx.org/resources/sdmxml/schemas/v2_1/message"));
        }
    }
}