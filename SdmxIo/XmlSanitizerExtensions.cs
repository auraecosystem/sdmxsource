using System;
using System.Xml;

namespace Estat.Sri.SdmxParseBase
{
    public static class XmlSanitizerExtensions
    {
        public static string RemoveInvalidXmlChars(this string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            for (var i = 0; i < input.Length; i++)
            {
                if (!XmlConvert.IsXmlChar(input[i]))
                {
                    return SlowPath(input, i);
                }
            }

            return input;
        }

        private static string SlowPath(string input, int firstInvalidIndex)
        {
            var buffer = new char[input.Length];

            if (firstInvalidIndex > 0)
            {
                input.AsSpan(0, firstInvalidIndex).CopyTo(buffer);
            }
            
            var pos = firstInvalidIndex;

            for (var i = firstInvalidIndex + 1; i < input.Length; i++)
            {
                if (XmlConvert.IsXmlChar(input[i]))
                {
                    buffer[pos++] = input[i];
                }
            }

            return new string(buffer, 0, pos);
        }
    }
}
