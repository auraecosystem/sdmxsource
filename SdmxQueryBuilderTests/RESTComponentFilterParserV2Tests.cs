using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference;

namespace SdmxQueryBuilderTests
{

    [TestFixture]
    public class RESTComponentFilterParserV2Tests
    {
        private RESTComponentFilterParserV2 _parser;

        [SetUp]
        public void Setup()
        {
            _parser = new RESTComponentFilterParserV2();
        }

        [Test]
        [TestCase("FREQ", "D", "Simple equals filter")]
        public void TestSimpleEqualsFilter(string componentName, string queryValue, string description)
        {
            var filter = _parser.Parse(componentName, queryValue);
            var iterator = filter.StartIterator();
            int count = 0;

            while (iterator.MoveNext())
            {
                count++;
                var current = iterator.Current;

                Assert.AreEqual(componentName, current.ComponentName);
                Assert.AreEqual(RESTQueryOperatorEnumType.Equals, current.OperatorType.EnumType);
                Assert.AreEqual(1, current.Values.Count);
                Assert.AreEqual("D", current.Values[0]);
                Assert.IsFalse(current.HasArrayValues);
            }

            Assert.AreEqual(1, count, "Should have exactly one filter");
        }

        [Test]
        [TestCase("FREQ", "D,W", "OR condition with multiple values")]
        public void TestMultipleValuesOrCondition(string componentName, string queryValue, string description)
        {
            var filter = _parser.Parse(componentName, queryValue);
            var iterator = filter.StartIterator();
            int count = 0;

            while (iterator.MoveNext())
            {
                count++;
                var current = iterator.Current;

                Assert.AreEqual(componentName, current.ComponentName);
                Assert.AreEqual(RESTQueryOperatorEnumType.Equals, current.OperatorType.EnumType);
                Assert.AreEqual(2, current.Values.Count);
                CollectionAssert.Contains(current.Values, "D");
                CollectionAssert.Contains(current.Values, "W");
                Assert.IsFalse(current.HasArrayValues);
            }

            Assert.AreEqual(1, count, "Should have exactly one filter");
        }

        [Test]
        [TestCase("FREQ", "ge:M", "Greater than or equal operator")]
        public void TestGreaterThanOrEqualOperator(string componentName, string queryValue, string description)
        {
            var filter = _parser.Parse(componentName, queryValue);
            var iterator = filter.StartIterator();
            int count = 0;

            while (iterator.MoveNext())
            {
                count++;
                var current = iterator.Current;

                Assert.AreEqual(componentName, current.ComponentName);
                Assert.AreEqual(RESTQueryOperatorEnumType.GreaterThanOrEqualTo, current.OperatorType.EnumType);
                Assert.AreEqual(1, current.Values.Count);
                Assert.AreEqual("M", current.Values[0]);
                Assert.IsFalse(current.HasArrayValues);
            }

            Assert.AreEqual(1, count, "Should have exactly one filter");
        }

        [Test]
        [TestCase("FREQ", "ge:Q+le:Y", "Range with AND operators")]
        public void TestRangeWithAndOperators(string componentName, string queryValue, string description)
        {
            var filter = _parser.Parse(componentName, queryValue);
            var iterator = filter.StartIterator();
            int count = 0;

            while (iterator.MoveNext())
            {
                count++;
                var current = iterator.Current;

                Assert.AreEqual(componentName, current.ComponentName);

                if (count == 1)
                {
                    Assert.AreEqual(RESTQueryOperatorEnumType.GreaterThanOrEqualTo, current.OperatorType.EnumType);
                    Assert.AreEqual(1, current.Values.Count);
                    Assert.AreEqual("Q", current.Values[0]);
                    Assert.AreEqual(0, current.LogicalOperator);
                }
                else if (count == 2)
                {
                    Assert.AreEqual(RESTQueryOperatorEnumType.LessThanOrEqualTo, current.OperatorType.EnumType);
                    Assert.AreEqual(1, current.Values.Count);
                    Assert.AreEqual("Y", current.Values[0]);
                    Assert.AreEqual((int)LogicalOperator.And, current.LogicalOperator);
                }
            }

            Assert.AreEqual(2, count, "Should have exactly two filters");
        }

        [Test]
        [TestCase("FREQ", "D,W+M", "Complex condition with OR and AND")]
        public void TestComplexConditionWithOrAndAnd(string componentName, string queryValue, string description)
        {
            var filter = _parser.Parse(componentName, queryValue);
            var iterator = filter.StartIterator();
            int count = 0;
            bool foundSimpleValue = false;
            bool foundComplexValue = false;

            while (iterator.MoveNext())
            {
                count++;
                var current = iterator.Current;

                Assert.AreEqual(componentName, current.ComponentName);
                Assert.AreEqual(RESTQueryOperatorEnumType.Equals, current.OperatorType.EnumType);

                if (current.Values.Count == 1 && current.Values[0] == "D")
                {
                    foundSimpleValue = true;
                }

                if (current.HasArrayValues && current.ArrayValues.Count == 1)
                {
                    foundComplexValue = true;
                    var multipleValue = current.ArrayValues[0];
                    Assert.AreEqual(2, multipleValue.Count);
                    Assert.AreEqual("W", multipleValue[0]);
                    Assert.AreEqual("M", multipleValue[1]);
                }
            }

            Assert.AreEqual(1, count, "Should have one filter with complex structure");
            Assert.IsTrue(foundSimpleValue, "Should have found simple value 'D'");
            Assert.IsTrue(foundComplexValue, "Should have found complex value 'W+M'");
        }

        [Test]
        [TestCase("FREQ", "ge:M+le:S,ge:A+le:D", "Complex ranges with AND and OR")]
        public void TestComplexRangesWithAndOr(string componentName, string queryValue, string description)
        {
            var filter = _parser.Parse(componentName, queryValue);
            var iterator = filter.StartIterator();
            int count = 0;

            while (iterator.MoveNext())
            {
                count++;
                var current = iterator.Current;

                Assert.AreEqual(componentName, current.ComponentName);

                switch (count)
                {
                    case 1:
                        Assert.AreEqual(RESTQueryOperatorEnumType.GreaterThanOrEqualTo, current.OperatorType.EnumType);
                        Assert.AreEqual("M", current.Values[0]);
                        Assert.AreEqual(0, current.LogicalOperator);
                        break;
                    case 2:
                        Assert.AreEqual(RESTQueryOperatorEnumType.LessThanOrEqualTo, current.OperatorType.EnumType);
                        Assert.AreEqual("S", current.Values[0]);
                        Assert.AreEqual((int)LogicalOperator.And, current.LogicalOperator);
                        break;
                    case 3:
                        Assert.AreEqual(RESTQueryOperatorEnumType.GreaterThanOrEqualTo, current.OperatorType.EnumType);
                        Assert.AreEqual("A", current.Values[0]);
                        Assert.AreEqual((int)LogicalOperator.Or, current.LogicalOperator);
                        break;
                    case 4:
                        Assert.AreEqual(RESTQueryOperatorEnumType.LessThanOrEqualTo, current.OperatorType.EnumType);
                        Assert.AreEqual("D", current.Values[0]);
                        Assert.AreEqual((int)LogicalOperator.And, current.LogicalOperator);
                        break;
                }
            }

            Assert.AreEqual(4, count, "Should have four filters");
        }

        [Test]
        [TestCase("FREQ", "ne:A,Q", "Not equals with OR")]
        public void TestNotEqualsWithOr(string componentName, string queryValue, string description)
        {
            var filter = _parser.Parse(componentName, queryValue);
            var iterator = filter.StartIterator();
            int count = 0;

            while (iterator.MoveNext())
            {
                count++;
                var current = iterator.Current;

                Assert.AreEqual(componentName, current.ComponentName);

                if (count == 1)
                {
                    Assert.AreEqual(RESTQueryOperatorEnumType.NotEqualTo, current.OperatorType.EnumType);
                    Assert.AreEqual(1, current.Values.Count);
                    Assert.AreEqual("A", current.Values[0]);
                    Assert.AreEqual(0, current.LogicalOperator);
                }
                else if (count == 2)
                {
                    Assert.AreEqual(RESTQueryOperatorEnumType.Equals, current.OperatorType.EnumType);
                    Assert.AreEqual(1, current.Values.Count);
                    Assert.AreEqual("Q", current.Values[0]);
                    Assert.AreEqual((int)LogicalOperator.Or, current.LogicalOperator);
                }
            }

            Assert.AreEqual(2, count, "Should have two filters");
        }

        [Test]
        [TestCase("FREQ", "ne:W+M", "Not equals with AND")]
        public void TestNotEqualsWithAnd(string componentName, string queryValue, string description)
        {
            var filter = _parser.Parse(componentName, queryValue);
            var iterator = filter.StartIterator();
            int count = 0;

            while (iterator.MoveNext())
            {
                count++;
                var current = iterator.Current;

                Assert.AreEqual(componentName, current.ComponentName);

                if (count == 1)
                {
                    Assert.AreEqual(RESTQueryOperatorEnumType.NotEqualTo, current.OperatorType.EnumType);
                    Assert.AreEqual(1, current.Values.Count);
                    Assert.AreEqual("W", current.Values[0]);
                    Assert.AreEqual(0, current.LogicalOperator);
                }
                else if (count == 2)
                {
                    Assert.AreEqual(RESTQueryOperatorEnumType.Equals, current.OperatorType.EnumType);
                    Assert.AreEqual(1, current.Values.Count);
                    Assert.AreEqual("M", current.Values[0]);
                    Assert.AreEqual((int)LogicalOperator.And, current.LogicalOperator);
                }
            }

            Assert.AreEqual(2, count, "Should have two filters");
        }

        [Test]
        [TestCase("FREQ", "ne:D,ne:W", "Multiple not equals with OR")]
        public void TestMultipleNotEqualsWithOr(string componentName, string queryValue, string description)
        {
            var filter = _parser.Parse(componentName, queryValue);
            var iterator = filter.StartIterator();
            int count = 0;
         
            while (iterator.MoveNext())
            {
                count++;
                var current = iterator.Current;

                Assert.AreEqual(componentName, current.ComponentName);
                Assert.AreEqual(RESTQueryOperatorEnumType.NotEqualTo, current.OperatorType.EnumType);
                Assert.AreEqual(1, current.Values.Count);

                if (count == 1)
                {
                    Assert.AreEqual("D", current.Values[0]);
                    Assert.AreEqual(0, current.LogicalOperator);
                }
                else if (count == 2)
                {
                    Assert.AreEqual("W", current.Values[0]);
                    Assert.AreEqual((int)LogicalOperator.Or, current.LogicalOperator);
                }
            }

            Assert.AreEqual(2, count, "Should have two filters");
        }

        [Test]
        [TestCase("FREQ", "ne:M+ne:Q", "Multiple not equals with AND")]
        public void TestMultipleNotEqualsWithAnd(string componentName, string queryValue, string description)
        {
            var filter = _parser.Parse(componentName, queryValue);
            var iterator = filter.StartIterator();
            int count = 0;

            while (iterator.MoveNext())
            {
                count++;
                var current = iterator.Current;

                Assert.AreEqual(componentName, current.ComponentName);
                Assert.AreEqual(RESTQueryOperatorEnumType.NotEqualTo, current.OperatorType.EnumType);
                Assert.AreEqual(1, current.Values.Count);

                if (count == 1)
                {
                    Assert.AreEqual("M", current.Values[0]);
                    Assert.AreEqual(0, current.LogicalOperator);
                }
                else if (count == 2)
                {
                    Assert.AreEqual("Q", current.Values[0]);
                    Assert.AreEqual((int)LogicalOperator.And, current.LogicalOperator);
                }
            }

            Assert.AreEqual(2, count, "Should have two filters");
        }
    }
}