// -----------------------------------------------------------------------
// <copyright file="MetadataTargetKeyValuesMutableObjectCore.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Registry
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    #endregion

    /// <summary>
    ///     TODO: Update summary.
    /// </summary>
    public class MetadataTargetKeyValuesMutableObjectCore : KeyValuesMutableImpl, IMetadataTargetKeyValuesMutable
    {
        private readonly IList<IDataSetReferenceMutableObject> datasetReferences =
            new List<IDataSetReferenceMutableObject>();

        private readonly IList<IStructureReference> objectReferences = new List<IStructureReference>();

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

        public IList<IDataSetReferenceMutableObject> DatasetReferences
        {
            get
            {
                return datasetReferences;
            }
        }

        public IList<IStructureReference> ObjectReferences
        {
            get
            {
                return this.objectReferences;
            }
        }

        public void AddDatasetReference(IDataSetReferenceMutableObject reference)
        {
            this.datasetReferences.Add(reference);
        }

        public void AddObjectReference(IStructureReference sRef)
        {
            this.objectReferences.Add(sRef);
        }
    }
}