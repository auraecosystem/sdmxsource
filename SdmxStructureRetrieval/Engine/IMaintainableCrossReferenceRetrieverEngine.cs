namespace Org.Sdmxsource.Sdmx.StructureRetrieval.Engine
{
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /**
    * Given a maintainable structure, this will return a set of all the CrossReferenceBean structures that it uses to reference
    * other structures.
    */
    public interface IMaintainableCrossReferenceRetrieverEngine
    {
        /**
         * Returns the set of cross referenced structures from this maintainable
         * @param maintainable
         * @return
         */
        public ISet<ICrossReference> GetCrossReferences(ISdmxObjectRetrievalManager retrievalManager, IMaintainableObject maintainable);
    }
}
