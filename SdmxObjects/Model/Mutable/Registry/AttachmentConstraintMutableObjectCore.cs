// -----------------------------------------------------------------------
// <copyright file="AttachmentConstraintMutableObjectCore.cs" company="EUROSTAT">
//   Date Created : 2016-03-15
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxObjects.
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Registry
{
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Registry;

    /// <summary>
    ///     The attachement constraint class
    /// </summary>
    public class AttachmentConstraintMutableObjectCore : ConstraintMutableCore<IAttachmentConstraintObject>, 
                                                         IAttachmentConstraintMutableObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="AttachmentConstraintMutableObjectCore" /> class.
        /// </summary>
        /// <param name="objTarget">The object target.</param>
        public AttachmentConstraintMutableObjectCore(IAttachmentConstraintObject objTarget)
            : base(objTarget)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="AttachmentConstraintMutableObjectCore" /> class.
        /// </summary>
        public AttachmentConstraintMutableObjectCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.AttachmentConstraint))
        {
        }

        /// <summary>
        ///     Gets ImmutableInstance
        /// </summary>
        public override IAttachmentConstraintObject ImmutableInstance
        {
            get
            {
                return new AttachmentConstraintObjectCore(this);
            }
        }
    }
}