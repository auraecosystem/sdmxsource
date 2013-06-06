using Org.Sdmxsource.Sdmx.Api.Engine;
using Org.Sdmxsource.Sdmx.Api.Factory;
using Org.Sdmxsource.Sdmx.Api.Model;
using Org.Sdmxsource.Sdmx.Structureparser.Engine.Writing;
using Org.Sdmxsource.Sdmx.Structureparser.Model;

namespace Org.Sdmxsource.Sdmx.Structureparser.Factory
{
    public class SdmxErrorWriterFactory : IErrorWriterFactory
    {
	    private readonly ErrorWriterEngineV21 errorWriterEngine;
	

        public IErrorWriterEngine GetErrorWriterEngine(IErrorFormat format)
        {
            if (format.GetType() == typeof(SdmxErrorFormat)) 
            {
			    return errorWriterEngine;
		    }
		    return null;
        }
    }
}
