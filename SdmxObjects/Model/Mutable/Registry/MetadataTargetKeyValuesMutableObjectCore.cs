// -----------------------------------------------------------------------
// <copyright file="MetadataTargetKeyValuesMutableObjectCore.cs" company="EUROSTAT">
//   Date Created : 2013-03-14
//   Copyright (c) 2012, 2015 by the European Commission, represented by Eurostat. 
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxObjects.
// 
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
//     
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Registry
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
        private readonly IList<IStructureReference> objectReferences = new List<IStructureReference>();

        private readonly IList<IDataSetReferenceMutableObject> datasetReferences = new List<IDataSetReferenceMutableObject>();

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
        }

        public void AddObjectReference(IStructureReference sRef)
        {
            this.objectReferences.Add(sRef);
        }

        public IList<IDataSetReferenceMutableObject> DatasetReferences
        {
            get
            {
                return datasetReferences;
            }
        }

        public void AddDatasetReference(IDataSetReferenceMutableObject reference)
        {
            this.datasetReferences.Add(reference);
        }

        #endregion
    }
}
