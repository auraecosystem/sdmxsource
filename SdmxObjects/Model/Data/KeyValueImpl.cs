// -----------------------------------------------------------------------
// <copyright file="KeyValueImpl.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data
{
    using System;
    using System.IO;
    using System.Runtime.Serialization;

    using Org.Sdmxsource.Sdmx.Api.Model.Data;

    /// <summary>
    ///     The key value impl.
    /// </summary>
    [Serializable]
    public class KeyValueImpl : IKeyValue
    {
        /// <summary>
        ///     The _code.
        /// </summary>
        private readonly string _code;

        /// <summary>
        ///     The _concept.
        /// </summary>
        private readonly string _concept;

        /// <summary>
        ///     Initializes a new instance of the <see cref="KeyValueImpl" /> class.
        /// </summary>
        public KeyValueImpl()
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="KeyValueImpl" /> class.
        /// </summary>
        /// <param name="code0">
        ///     The code 0.
        /// </param>
        /// <param name="concept1">
        ///     The concept 1.
        /// </param>
        public KeyValueImpl(string code0, string concept1)
        {
            this._code = code0;
            this._concept = concept1;
        }

        /// <summary>
        ///     Gets the code.
        /// </summary>
        public virtual string Code
        {
            get
            {
                return this._code;
            }
        }

        /// <summary>
        ///     Gets the concept.
        /// </summary>
        public virtual string Concept
        {
            get
            {
                return this._concept;
            }
        }

        /// <summary>
        ///     The read external.
        /// </summary>
        /// <param name="formatter">
        ///     The formatter.
        /// </param>
        /// <param name="stream">
        ///     The stream.
        /// </param>
        /// <returns>
        ///     The <see cref="KeyValueImpl" /> .
        /// </returns>
        public static KeyValueImpl ReadExternal(IFormatter formatter, Stream stream)
        {
            return (KeyValueImpl)formatter.Deserialize(stream);
        }

        /// <summary>
        ///     The compare to.
        /// </summary>
        /// <param name="other">
        ///     Key value to compare to
        /// </param>
        /// <returns>
        ///     The <see cref="int" /> .
        /// </returns>
        public virtual int CompareTo(IKeyValue other)
        {
            if (this._concept.Equals(other.Concept))
            {
                return string.CompareOrdinal(this._code, other.Code);
            }

            return string.CompareOrdinal(this._concept, other.Concept);
        }

        /// <summary>
        ///     The equals.
        /// </summary>
        /// <param name="obj">
        ///     The obj.
        /// </param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool Equals(object obj)
        {
            var that = obj as IKeyValue;
            if (that != null)
            {
                return this.Concept.Equals(that.Concept) && this.Code.Equals(that.Code);
            }

            return base.Equals(obj);
        }

        /// <summary>
        ///     The get hash code.
        /// </summary>
        /// <returns> The <see cref="int" /> . </returns>
        public override int GetHashCode()
        {
            return (this._concept + this._code).GetHashCode();
        }

        /// <summary>
        ///     The to string.
        /// </summary>
        /// <returns> The <see cref="string" /> . </returns>
        public override string ToString()
        {
            return this._concept + ":" + this._code;
        }

        /// <summary>
        ///     The write external.
        /// </summary>
        /// <param name="formatter">
        ///     The formatter.
        /// </param>
        /// <param name="stream">
        ///     The stream.
        /// </param>
        public void WriteExternal(IFormatter formatter, Stream stream)
        {
            formatter.Serialize(stream, this);
        }

        ////{

        ////public void WriteXml(XmlWriter writer)
        ////}
        ////    _code = reader.ReadContentAsString();
        ////    _concept = reader.ReadContentAsString();
        ////{

        ////public void ReadXml(XmlReader reader)
        ////}
        ////    return null;
        ////{

        ////public XmlSchema GetSchema()

        /*    public virtual void WriteExternal(ObjectOutput xout) {
            xout.WriteObject(_concept);
            xout.WriteObject(_code);
        }
    
        public virtual void ReadExternal(ObjectInput ins0) {
            _concept = (string) ins0.ReadObject();
            _code = (string) ins0.ReadObject();
        }*/
        ///// According to the http://msdn.microsoft.com/en-us/library/system.serializableattribute(v=vs.100).aspx
        ///// ALL we need to do is use the SerializableAttribute which we do. TODO test
        ///// IXmlSerializable //$$$ Externalizable 
        ////    throw new NotImplementedException("Not yet implemented");
        ////    //// TODO $$$ writer.Wqqqq
        ////}
    }
}