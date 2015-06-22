// -----------------------------------------------------------------------
// <copyright file="AttachmentConstraintMutableObjectCore.cs" company="EUROSTAT">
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
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Registry;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public class AttachmentConstraintMutableObjectCore : ConstraintMutableCore<IAttachmentConstraintObject>, IAttachmentConstraintMutableObject
    {
        public AttachmentConstraintMutableObjectCore(IAttachmentConstraintObject objTarget)
            : base(objTarget)
        {
        }

        public AttachmentConstraintMutableObjectCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.AttachmentConstraint))
        {
        }

        #region Overrides of MaintainableMutableCore<IContentConstraintObject>

        public override IAttachmentConstraintObject ImmutableInstance
        {
            get
            {
                return new AttachmentConstraintObjectCore(this);
            }
        }

        #endregion
    }
}
