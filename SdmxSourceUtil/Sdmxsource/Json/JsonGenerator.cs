namespace Org.Sdmxsource.Json
{
    using System.IO;
    using Newtonsoft.Json;

    /// <summary>
    /// 
    /// </summary>
    public class JsonGenerator : JsonTextWriter
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="textWriter"></param>
        public JsonGenerator(TextWriter textWriter) : base(textWriter)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        public void WriteArrayFieldStart(string name)
        {
            WritePropertyName(name);
            WriteStartArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        public void WriteObjectFieldStart(string fieldName)
        {
            WritePropertyName(fieldName);
            WriteStartObject();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <param name="value"></param>
        public void WriteStringField(string fieldName, string value)
        {
            WritePropertyName(fieldName);
            WriteValue(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <param name="value"></param>
        public void WriteNumberField(string fieldName, decimal value)
        {
            WritePropertyName(fieldName);
            WriteValue(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <param name="value"></param>
        public void WriteNumberField(string fieldName, double value)
        {
            WritePropertyName(fieldName);
            WriteValue(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <param name="value"></param>
        public void WriteNumberField(string fieldName, float value)
        {
            WritePropertyName(fieldName);
            WriteValue(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <param name="value"></param>
        public void WriteNumberField(string fieldName, int value)
        {
            WritePropertyName(fieldName);
            WriteValue(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <param name="value"></param>
        public void WriteNumberField(string fieldName, long value)
        {
            WritePropertyName(fieldName);
            WriteValue(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <param name="value"></param>
        public void WriteBooleanField(string fieldName, bool value)
        {
            WritePropertyName(fieldName);
            WriteValue(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        public void WriteNullField(string fieldName)
        {
            WritePropertyName(fieldName);
            WriteNull();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public void WriteNumber(decimal value)
        {
            WriteValue(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public void WriteNumber(double value)
        {
            WriteValue(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public void WriteNumber(float value)
        {
            WriteValue(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public void WriteNumber(int value)
        {
            WriteValue(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public void WriteNumber(long value)
        {
            WriteValue(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public void WriteString(string value)
        {
            WriteValue(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public void WriteBoolean(bool value)
        {
            WriteValue(value);
        }
    }
}
