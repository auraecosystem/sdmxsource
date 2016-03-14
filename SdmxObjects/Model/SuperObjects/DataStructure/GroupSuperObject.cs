// -----------------------------------------------------------------------
// <copyright file="GroupSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.DataStructure
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

    /// <summary>
    ///     GroupSuperObject class
    /// </summary>
    public class GroupSuperObject : IdentifiableSuperObject, IGroupSuperObject
    {
        /// <summary>
        ///     The attachment constraint reference
        /// </summary>
        private readonly ICrossReference _attachmentConstraintRef;

        /// <summary>
        ///     The dimension
        /// </summary>
        private readonly IList<IDimensionSuperObject> _dimension = new List<IDimensionSuperObject>();

        /// <summary>
        ///     The dimension map
        /// </summary>
        private readonly IDictionary<string, IDimensionSuperObject> _dimensionMap =
            new Dictionary<string, IDimensionSuperObject>();

        /// <summary>
        ///     The identifier
        /// </summary>
        private readonly string id;

        /// <summary>
        ///     Initializes a new instance of the <see cref="GroupSuperObject" /> class.
        /// </summary>
        /// <param name="group">The group.</param>
        /// <param name="keyFamily">The key family.</param>
        public GroupSuperObject(IGroup group, IDataStructureSuperObject keyFamily)
            : base(group)
        {
            _attachmentConstraintRef = group.AttachmentConstraintRef;
            foreach (string conceptId in group.DimensionRefs)
            {
                IDimensionSuperObject dim = keyFamily.GetDimensionById(conceptId);
                _dimension.Add(dim);
                _dimensionMap.Add(conceptId, dim);
            }

            id = group.Id;
        }

        /// <summary>
        ///     Gets the attachment constraint ref.
        /// </summary>
        public ICrossReference AttachmentConstraintRef
        {
            get
            {
                return _attachmentConstraintRef;
            }
        }

        /// <summary>
        ///     Gets the dimension.
        /// </summary>
        public IList<IDimensionSuperObject> Dimensions
        {
            get
            {
                return new List<IDimensionSuperObject>(_dimension);
            }
        }

        /// <summary>
        ///     Gets the identifier.
        /// </summary>
        /// <value>
        ///     The identifier.
        /// </value>
        public new string Id
        {
            get
            {
                return id;
            }
        }

        /// <summary>
        ///     The get dimension by id.
        /// </summary>
        /// <param name="conceptId">The concept id.</param>
        /// <returns>
        ///     The <see cref="IDimensionSuperObject" /> .
        /// </returns>
        public IDimensionSuperObject GetDimensionById(string conceptId)
        {
            return _dimensionMap[conceptId];
        }
    }
}