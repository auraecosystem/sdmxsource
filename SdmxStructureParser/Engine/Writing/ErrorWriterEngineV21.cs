using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Org.Sdmxsource.Sdmx.Api.Engine;
using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.Error;
using System.IO;
using Xml.Schema.Linq;
using Org.Sdmxsource.Sdmx.Api.Exception;

namespace Org.Sdmxsource.Sdmx.Structureparser.Engine.Writing
{
    public class ErrorWriterEngineV21 : IErrorWriterEngine
    {
        private static readonly ErrorResponseBuilder errorResponseBuilder;

        public int WriteError(Exception ex, Stream outPutStream)
        {
            XTypedElement error;
		    int statusCode;
		    if(ex.GetType() == typeof(SdmxException)) 
            {
			    SdmxException sdmxEx = (SdmxException)ex;
			    statusCode  = sdmxEx.HttpRestErrorCode;
			    error = errorResponseBuilder.BuildErrorResponse(ex, sdmxEx.SdmxErrorCode.ClientErrorCode.ToString());
            } 
            else 
            {
			    error = errorResponseBuilder.BuildErrorResponse(ex, "500");
			    statusCode = 500;
		    }
		    
            try 
            {
			    error.Untyped.Save(outPutStream);
		    } 
            catch (IOException e) 
            {
                Console.Error.WriteLine(e.StackTrace);
			    throw new SystemException(e.StackTrace);
		    }
		
		    return statusCode;
        }
    }
}