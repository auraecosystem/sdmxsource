// -----------------------------------------------------------------------
// <copyright file="ReferenceMetadataContainer.cs" company="EUROSTAT">
//   Date Created : 2025-04-07
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Io.Sdmx.Im.Objects.Container
{
    using System.Collections.Generic;
    using System.Linq;
    using Io.Sdmx.Api.Sdmx.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Refmetadata;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;

    public class ReferenceMetadataContainer : MetadataContainer, IReferenceMetadataContainer
    {

        private ISet<IReportedMetadataSetObject> _set;

        public ISet<IReportedMetadataSetObject> ReferenceMetadata
        {
            get
            {
                if (_set == null)
                {
                    _set = new HashSet<IReportedMetadataSetObject>();
                }
                return _set;
            }
        }

        public void AddReferenceMetadata(IReportedMetadataSetObject metadataSet)
        {
            if (metadataSet == null)
            {
                return; 
            }

            if (_set == null)
            {
                _set = new HashSet<IReportedMetadataSetObject>();
            }

            _set.Add(metadataSet);
        }

        public int ReportCount()
        {
            if (ReferenceMetadata != null)
            {
                return ReferenceMetadata.Count;
            }

            return 0;

        }

        public void Merge(IReferenceMetadataContainer container)
        {
            if (container == null || container.ReferenceMetadata == null)
            {
                return;
            }

            foreach (var set in container.ReferenceMetadata)
            {
                if (set != null)
                {
                    AddReferenceMetadata(set);
                }
            }
        }

        public override ISet<IMaintainableObject> AllMaintainables
        {
            get
            {
                if (_set == null || _set.Count == 0)
                {
                    return new HashSet<IMaintainableObject>();
                }

                return new HashSet<IMaintainableObject>(_set.Cast<IMaintainableObject>());
            }
        }

    }
}