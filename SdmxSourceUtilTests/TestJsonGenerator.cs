namespace SdmxSourceUtilTests
{
    using System.IO;
    using NUnit.Framework;

    using Org.Sdmxsource.Json;

    /// <summary>
    /// 
    /// </summary>
    [TestFixture]
    public class TestJsonGenerator
    {
        [Test]
        public void TestWriteArrayFieldStart()
        {
            using (var stringWriter = new StringWriter())
            {
                using (var jsonGenerator = new JsonGenerator(stringWriter))
                {
                    jsonGenerator.WriteArrayFieldStart("test");

                    Assert.AreEqual("\"test\":[", stringWriter.ToString());
                }
            }
        }

        [Test]
        public void TestWriteObjectFieldStart()
        {
            using (var stringWriter = new StringWriter())
            {
                using (var jsonGenerator = new JsonGenerator(stringWriter))
                {
                    jsonGenerator.WriteObjectFieldStart("test");

                    Assert.AreEqual("\"test\":{", stringWriter.ToString());
                }
            }
        }

        [Test]
        public void TestWriteStringField()
        {
            using (var stringWriter = new StringWriter())
            {
                using (var jsonGenerator = new JsonGenerator(stringWriter))
                {
                    jsonGenerator.WriteStringField("testField", "test");

                    Assert.AreEqual("\"testField\":\"test\"", stringWriter.ToString());
                }
            }
        }

        [Test]
        public void TestWriteDecimalField()
        {
            using (var stringWriter = new StringWriter())
            {
                using (var jsonGenerator = new JsonGenerator(stringWriter))
                {
                    jsonGenerator.WriteNumberField("testField", (decimal)0);

                    StringAssert.StartsWith("\"testField\":0.0", stringWriter.ToString());
                }
            }
        }

        [Test]
        public void TestWriteDoubleField()
        {
            using (var stringWriter = new StringWriter())
            {
                using (var jsonGenerator = new JsonGenerator(stringWriter))
                {
                    jsonGenerator.WriteNumberField("testField", (double)0);

                    StringAssert.StartsWith("\"testField\":0.0", stringWriter.ToString());
                }
            }
        }

        [Test]
        public void TestWriteFloatField()
        {
            using (var stringWriter = new StringWriter())
            {
                using (var jsonGenerator = new JsonGenerator(stringWriter))
                {
                    jsonGenerator.WriteNumberField("testField", (float)0);

                    StringAssert.StartsWith("\"testField\":0.0", stringWriter.ToString());
                }
            }
        }

        [Test]
        public void TestWriteIntField()
        {
            using (var stringWriter = new StringWriter())
            {
                using (var jsonGenerator = new JsonGenerator(stringWriter))
                {
                    jsonGenerator.WriteNumberField("testField", 0);

                    StringAssert.StartsWith("\"testField\":0", stringWriter.ToString());
                }
            }
        }

        [Test]
        public void TestWriteLongField()
        {
            using (var stringWriter = new StringWriter())
            {
                using (var jsonGenerator = new JsonGenerator(stringWriter))
                {
                    jsonGenerator.WriteNumberField("testField", (long)0);

                    StringAssert.StartsWith("\"testField\":0", stringWriter.ToString());
                }
            }
        }

        [Test]
        public void TestWriteBooleanField()
        {
            using (var stringWriter = new StringWriter())
            {
                using (var jsonGenerator = new JsonGenerator(stringWriter))
                {
                    jsonGenerator.WriteBooleanField("testField", true);

                    StringAssert.StartsWith("\"testField\":true", stringWriter.ToString());
                }
            }
        }

        [Test]
        public void TestWriteNullField()
        {
            using (var stringWriter = new StringWriter())
            {
                using (var jsonGenerator = new JsonGenerator(stringWriter))
                {
                    jsonGenerator.WriteNullField("testField");

                    StringAssert.StartsWith("\"testField\":null", stringWriter.ToString());
                }
            }
        }

        [Test]
        public void TestWriteString()
        {
            using (var stringWriter = new StringWriter())
            {
                using (var jsonGenerator = new JsonGenerator(stringWriter))
                {
                    jsonGenerator.WriteString("test");

                    Assert.AreEqual("\"test\"", stringWriter.ToString());
                }
            }
        }

        [Test]
        public void TestWriteDecimal()
        {
            using (var stringWriter = new StringWriter())
            {
                using (var jsonGenerator = new JsonGenerator(stringWriter))
                {
                    jsonGenerator.WriteNumber((decimal)0);

                    StringAssert.StartsWith("0.0", stringWriter.ToString());
                }
            }
        }

        [Test]
        public void TestWriteDouble()
        {
            using (var stringWriter = new StringWriter())
            {
                using (var jsonGenerator = new JsonGenerator(stringWriter))
                {
                    jsonGenerator.WriteNumber((double)0);

                    StringAssert.StartsWith("0.0", stringWriter.ToString());
                }
            }
        }

        [Test]
        public void TestWriteFloat()
        {
            using (var stringWriter = new StringWriter())
            {
                using (var jsonGenerator = new JsonGenerator(stringWriter))
                {
                    jsonGenerator.WriteNumber((float)0);

                    StringAssert.StartsWith("0.0", stringWriter.ToString());
                }
            }
        }

        [Test]
        public void TestWriteInt()
        {
            using (var stringWriter = new StringWriter())
            {
                using (var jsonGenerator = new JsonGenerator(stringWriter))
                {
                    jsonGenerator.WriteNumber(0);

                    StringAssert.StartsWith("0", stringWriter.ToString());
                }
            }
        }

        [Test]
        public void TestWriteLong()
        {
            using (var stringWriter = new StringWriter())
            {
                using (var jsonGenerator = new JsonGenerator(stringWriter))
                {
                    jsonGenerator.WriteNumber((long)0);

                    StringAssert.StartsWith("0", stringWriter.ToString());
                }
            }
        }

        [Test]
        public void TestWriteBoolean()
        {
            using (var stringWriter = new StringWriter())
            {
                using (var jsonGenerator = new JsonGenerator(stringWriter))
                {
                    jsonGenerator.WriteBoolean(true);

                    StringAssert.StartsWith("true", stringWriter.ToString());
                }
            }
        }
    }
}