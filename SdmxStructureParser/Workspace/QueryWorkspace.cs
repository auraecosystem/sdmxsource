// -----------------------------------------------------------------------
// <copyright file="QueryWorkspace.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Workspace
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex;

    /// <summary>
    ///     The query workspace implementation
    /// </summary>
    public class QueryWorkspace : IQueryWorkspace
    {
        /// <summary>
        ///     The provision references.
        /// </summary>
        private readonly IStructureReference _provisionReferences;

        /// <summary>
        ///     The registration references.
        /// </summary>
        private readonly IStructureReference _registrationReferences;

        /// <summary>
        ///     The resolve references.
        /// </summary>
        private readonly bool _resolveReferences;

        /// <summary>
        ///     The simple structure queries.
        /// </summary>
        private readonly IList<IStructureReference> _simpleStructureQueries;

        /// <summary>
        ///     The complex structure query.
        /// </summary>
        private readonly IComplexStructureQuery _complexStructureQuery;

        /// <summary>
        ///     Initializes a new instance of the <see cref="QueryWorkspace" /> class.
        /// </summary>
        /// <param name="structureReference">
        ///     The structure reference.
        /// </param>
        /// <param name="resolveReferences0">
        ///     The resolve references 0.
        /// </param>
        public QueryWorkspace(IStructureReference structureReference, bool resolveReferences0)
        {
            this._simpleStructureQueries = new List<IStructureReference> { structureReference };
            this._resolveReferences = resolveReferences0;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="QueryWorkspace" /> class.
        /// </summary>
        /// <param name="complexStructureQuery">
        ///     The complex structure reference.
        /// </param>
        public QueryWorkspace(IComplexStructureQuery complexStructureQuery)
        {
            this._complexStructureQuery = complexStructureQuery;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="QueryWorkspace" /> class.
        /// </summary>
        /// <param name="provisionReferences0">
        ///     The provision references 0.
        /// </param>
        /// <param name="registrationReferences1">
        ///     The registration references 1.
        /// </param>
        /// <param name="structureReferences">
        ///     The structure references.
        /// </param>
        /// <param name="resolveReferences2">
        ///     The resolve references 2.
        /// </param>
        public QueryWorkspace(
            IStructureReference provisionReferences0, 
            IStructureReference registrationReferences1, 
            IList<IStructureReference> structureReferences, 
            bool resolveReferences2)
        {
            this._provisionReferences = provisionReferences0;
            this._registrationReferences = registrationReferences1;
            this._simpleStructureQueries = structureReferences;
            this._resolveReferences = resolveReferences2;
        }

        public IComplexStructureQuery ComplexStructureQuery
        {
            get
            {
                return this._complexStructureQuery;
            }
        }

        /// <summary>
        ///     Gets the provision references.
        /// </summary>
        public virtual IStructureReference ProvisionReferences
        {
            get
            {
                return this._provisionReferences;
            }
        }

        /// <summary>
        ///     Gets the registration references.
        /// </summary>
        public virtual IStructureReference RegistrationReferences
        {
            get
            {
                return this._registrationReferences;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether resolve references.
        /// </summary>
        public virtual bool ResolveReferences
        {
            get
            {
                return this._resolveReferences;
            }
        }

        /// <summary>
        ///     Gets the simple structure queries.
        /// </summary>
        public virtual IList<IStructureReference> SimpleStructureQueries
        {
            get
            {
                return this._simpleStructureQueries;
            }
        }

        /// <summary>
        ///     The has provision queries.
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public virtual bool HasProvisionQueries()
        {
            return this._provisionReferences != null;
        }

        /// <summary>
        ///     The has registration queries.
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public virtual bool HasRegistrationQueries()
        {
            return this._registrationReferences != null;
        }

        /// <summary>
        ///     The has structure queries.
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public virtual bool HasStructureQueries()
        {
            return this._simpleStructureQueries != null && this._simpleStructureQueries.Count > 0;
        }
    }
}