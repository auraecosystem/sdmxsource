// -----------------------------------------------------------------------
// <copyright file="MetadataTargetKeyValuesMutableObjectCore.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.Mutable.Registry
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    #endregion

    /// <summary>
    ///   TODO: Update summary.
    /// </summary>
    public class MetadataTargetKeyValuesMutableObjectCore : KeyValuesMutableImpl, IMetadataTargetKeyValuesMutable
    {
        private IList<IStructureReference> objectReferences = new List<IStructureReference>();

        private IList<IDataSetReferenceMutableObject> datasetReferences = new List<IDataSetReferenceMutableObject>();

        public MetadataTargetKeyValuesMutableObjectCore()
        {
        }

        public MetadataTargetKeyValuesMutableObjectCore(IMetadataTargetKeyValues createdFrom)
            : base(createdFrom)
        {
            foreach (ICrossReference crossRef in createdFrom.ObjectReferences)
            {
                this.objectReferences.Add(new StructureReferenceImpl(crossRef.TargetUrn));
            }
            foreach (IDataSetReference dsRef in createdFrom.DatasetReferences)
            {
                this.datasetReferences.Add(new DataSetReferenceMutableObjectCore(dsRef));
            }
        }

        #region Implementation of IMetadataTargetKeyValuesMutable

        public IList<IStructureReference> ObjectReferences
        {
            get
            {
                return this.objectReferences;
            }
            set
            {
                this.objectReferences = value;
            }
        }

        public void AddObjectReference(IStructureReference sRef)
        {
            if (this.objectReferences == null)
            {
                this.objectReferences = new List<IStructureReference>();
            }
            this.objectReferences.Add(sRef);
        }

        public IList<IDataSetReferenceMutableObject> DatasetReferences
        {
            get
            {
                return datasetReferences;
            }
            set
            {
                datasetReferences = value;
            }
        }

        public void AddDatasetReference(IDataSetReferenceMutableObject reference)
        {
            if (this.datasetReferences == null)
            {
                this.datasetReferences = new List<IDataSetReferenceMutableObject>();
            }
            this.datasetReferences.Add(reference);
        }

        #endregion
    }
}
