// --------------------------------------------------------------------------------------------------------------------
// <copyright file="HeaderRetrievalManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The header retrieval manager.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.StructureRetrieval.Manager
{
    using System;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header;

    public class HeaderRetrievalManager : IHeaderRetrievalManager
    {
        private string _senderId = "unknown";

        public string SenderId
        {
            get { return _senderId; }
            set { _senderId = value; }
        }

        public IHeader Header
        {
            get { return new HeaderImpl("IDREF" + Guid.NewGuid().ToString(), _senderId); }
        }

    }
}
