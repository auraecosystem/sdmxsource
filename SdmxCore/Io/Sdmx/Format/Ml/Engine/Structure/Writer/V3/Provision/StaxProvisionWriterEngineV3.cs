using Io.Sdmx.Api.Singleton;
using Io.Sdmx.Core.Sdmx.Api.Model.Structure;
using Io.Sdmx.Format.Ml.Engine.Structure.Writer.V3.Util;
using Io.Sdmx.Utils.Core.Application;
using Io.Sdmx.Utils.Core.Xml;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;

namespace Io.Sdmx.Format.Ml.Engine.Structure.Writer.V3.Provision
{
    public class StaxProvisionWriterEngineV3 : AbstractV3Writer<IProvisionAgreementObject>, IFusionSingleton
    {      
        private static StaxProvisionWriterEngineV3 _instance;

        private StaxProvisionWriterEngineV3(){}
      
        public static StaxProvisionWriterEngineV3 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new StaxProvisionWriterEngineV3();
                    IFusionObjectStore.RegisterInstance(_instance);
                }
                return _instance;
            }
        }

        public void DestroyInstance()
        {
            _instance = null;
        }

        protected override string RootNodeName => "ProvisionAgreement";

        protected override void WriteMaintainableInternal(IProvisionAgreementObject maint, IExternalMaintainableLinks externalLinks, StaxWriter writer)
        {
            StaxRefUtilV3.WriteReference(maint.StructureUseage, writer, "Dataflow");
            StaxRefUtilV3.WriteReference(maint.DataproviderRef, writer, "DataProvider");
        }

        
    }
}
