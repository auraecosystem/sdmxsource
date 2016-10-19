namespace Org.Sdmxsource.Json
{
    using System.IO;
    using Newtonsoft.Json;

    /// <summary>
    /// The json generator class.
    /// </summary>
    public class JsonGenerator : JsonTextWriter
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="JsonGenerator"/> class. 
        /// </summary>
        /// <param name="textWriter">
        /// The text writer.
        /// </param>
        public JsonGenerator(TextWriter textWriter) : base(textWriter)
        {
        }

        /// <summary>
        /// Writes an array field start.
        /// </summary>
        /// <param name="name">The name.</param>
        public void WriteArrayFieldStart(string name)
        {
            WritePropertyName(name);
            WriteStartArray();
        }

        /// <summary>
        /// Writes an object field start.
        /// </summary>
        /// <param name="fieldName">The field name.</param>
        public void WriteObjectFieldStart(string fieldName)
        {
            WritePropertyName(fieldName);
            WriteStartObject();
        }

        /// <summary>
        /// Writes a string field.
        /// </summary>
        /// <param name="fieldName">The field name.</param>
        /// <param name="value">The value.</param>
        public void WriteStringField(string fieldName, string value)
        {
            WritePropertyName(fieldName);
            WriteValue(value);
        }

        /// <summary>
        /// Writes a number field.
        /// </summary>
        /// <param name="fieldName">The field name.</param>
        /// <param name="value">The value.</param>
        public void WriteNumberField(string fieldName, decimal value)
        {
            WritePropertyName(fieldName);
            WriteValue(value);
        }

        /// <summary>
        /// Writes a number field.
        /// </summary>
        /// <param name="fieldName">The field name.</param>
        /// <param name="value">The value.</param>
        public void WriteNumberField(string fieldName, double value)
        {
            WritePropertyName(fieldName);
            WriteValue(value);
        }

        /// <summary>
        /// Writes a number field.
        /// </summary>
        /// <param name="fieldName">The field name.</param>
        /// <param name="value">The value.</param>
        public void WriteNumberField(string fieldName, float value)
        {
            WritePropertyName(fieldName);
            WriteValue(value);
        }

        /// <summary>
        /// Writes a number field.
        /// </summary>
        /// <param name="fieldName">The field name.</param>
        /// <param name="value">The value.</param>
        public void WriteNumberField(string fieldName, int value)
        {
            WritePropertyName(fieldName);
            WriteValue(value);
        }

        /// <summary>
        /// Writes a number field.
        /// </summary>
        /// <param name="fieldName">The field name.</param>
        /// <param name="value">The value.</param>
        public void WriteNumberField(string fieldName, long value)
        {
            WritePropertyName(fieldName);
            WriteValue(value);
        }

        /// <summary>
        /// Writes a boolean field.
        /// </summary>
        /// <param name="fieldName">The field name.</param>
        /// <param name="value">The value.</param>
        public void WriteBooleanField(string fieldName, bool value)
        {
            WritePropertyName(fieldName);
            WriteValue(value);
        }

        /// <summary>
        /// Writes a null field.
        /// </summary>
        /// <param name="fieldName">The field name.</param>
        public void WriteNullField(string fieldName)
        {
            WritePropertyName(fieldName);
            WriteNull();
        }

        /// <summary>
        /// Writes a number.
        /// </summary>
        /// <param name="value">The value.</param>
        public void WriteNumber(decimal value)
        {
            WriteValue(value);
        }

        /// <summary>
        /// Writes a number.
        /// </summary>
        /// <param name="value">The value.</param>
        public void WriteNumber(double value)
        {
            WriteValue(value);
        }

        /// <summary>
        /// Writes a number.
        /// </summary>
        /// <param name="value">The value.</param>
        public void WriteNumber(float value)
        {
            WriteValue(value);
        }

        /// <summary>
        /// Writes a number.
        /// </summary>
        /// <param name="value">The value.</param>
        public void WriteNumber(int value)
        {
            WriteValue(value);
        }

        /// <summary>
        /// Writes a number.
        /// </summary>
        /// <param name="value">The value.</param>
        public void WriteNumber(long value)
        {
            WriteValue(value);
        }

        /// <summary>
        /// Writes a string.
        /// </summary>
        /// <param name="value">The value.</param>
        public void WriteString(string value)
        {
            WriteValue(value);
        }

        /// <summary>
        /// Writes a boolean.
        /// </summary>
        /// <param name="value">The value.</param>
        public void WriteBoolean(bool value)
        {
            WriteValue(value);
        }
    }
}
