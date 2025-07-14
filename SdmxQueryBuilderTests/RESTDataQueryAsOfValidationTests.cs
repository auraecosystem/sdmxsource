using System.Collections.Generic;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference;

namespace SdmxQueryBuilderTests
{
    
    [TestFixture]
    public class RESTDataQueryAsOfValidationTests
    {
        private const string RESTString = "data/Agency/Id/*";
        private readonly IList<string> RESTStringV2 = ["data","dataflow", "Agency", "Id", "*"];

         [Test]
        public void V2_ValidateAsOfAndUpdatedAfter_WhenAsOfIsNull_ShouldNotThrowException()
        {

            var queryParams = new Dictionary<string, string>() {
                {"updatedAfter", "2023-01-01"}
            };
          
            Assert.DoesNotThrow(() => new RESTDataQueryCoreV2(RESTStringV2, queryParams));
        }

        [Test]
        public void V2_ValidateAsOfAndUpdatedAfter_WhenUpdatedAfterIsNull_ShouldNotThrowException()
        {
            var queryParams = new Dictionary<string, string>() {
                {"asOf", "2023-01-01"}
            };
    
            Assert.DoesNotThrow(() => new RESTDataQueryCoreV2(RESTStringV2, queryParams));
        }

        [Test]
        public void V2_ValidateAsOfAndUpdatedAfter_WhenUpdatedAfterIsOlderThanAsOf_ShouldNotThrowException()
        {
            var queryParams = new Dictionary<string, string>() {
                {"updatedAfter", "2023-01-01"},
                {"asOf", "2023-01-15"}
            };
     
            Assert.DoesNotThrow(() => new RESTDataQueryCoreV2(RESTStringV2, queryParams));
        }

        [Test]
        public void V2_ValidateAsOfAndUpdatedAfter_WhenUpdatedAfterIsMoreRecentThanAsOf_ShouldThrowException()
        {
            var queryParams = new Dictionary<string, string>() {
                {"updatedAfter", "2023-01-15"},
                {"asOf", "2023-01-01"}
            };
           
            var exception = Assert.Throws<SdmxSemmanticException>(() => new RESTDataQueryCoreV2(RESTStringV2, queryParams));
            Assert.That(exception.Message, Does.Contain("updatedAfter cannot be more recent than asOf"));
            Assert.AreEqual(422, exception.HttpRestErrorCode);
        }
    
        [Test]
        public void V1_WithInvalidAsOfAndUpdatedAfter_ShouldThrowException()
        {
           
            var queryParams = new Dictionary<string, string>() {
                {"updatedAfter", "2023-02-01"},
                {"asOf", "2023-01-01"}
            };
           
            var exception = Assert.Throws<SdmxSemmanticException>(() => new RESTDataQueryCore(RESTString, queryParams));
            Assert.That(exception.Message, Does.Contain("updatedAfter cannot be more recent than asOf"));
            Assert.AreEqual(422, exception.HttpRestErrorCode);
        }

        [Test]
        public void V1_WithValidAsOfAndUpdatedAfter_ShouldNotThrowException()
        {         
            var queryParams = new Dictionary<string, string>() {
                {"updatedAfter", "2023-01-01"},
                {"asOf", "2023-01-15"}
            };
        
            Assert.DoesNotThrow(() => new RESTDataQueryCore(RESTString, queryParams));
        }

        [Test]
        public void V1_WithQuarterlyDates_WhenUpdatedAfterIsMoreRecentThanAsOf_ShouldThrowException()
        {           
            var queryParams = new Dictionary<string, string>() {
                {"updatedAfter", "2023-Q2"},  // Q2 2023
                {"asOf", "2023-Q1"}           // Q1 2023
            };
 
            var exception = Assert.Throws<SdmxSemmanticException>(() => new RESTDataQueryCore(RESTString, queryParams));
            Assert.That(exception.Message, Does.Contain("updatedAfter cannot be more recent than asOf"));
            Assert.AreEqual(422, exception.HttpRestErrorCode);
        }

        [Test]
        public void V1_WithDifferentDateFormats_WhenUpdatedAfterIsMoreRecentThanAsOf_ShouldThrowException()
        {           
            var queryParams = new Dictionary<string, string>() {
                {"updatedAfter", "2023-02"},   // February 2023
                {"asOf", "2023-01-15"}         // January 15, 2023
            };
       
            var exception = Assert.Throws<SdmxSemmanticException>(() => new RESTDataQueryCore(RESTString, queryParams));
            Assert.That(exception.Message, Does.Contain("updatedAfter cannot be more recent than asOf"));
            Assert.AreEqual(422, exception.HttpRestErrorCode);
        }
    }
}
