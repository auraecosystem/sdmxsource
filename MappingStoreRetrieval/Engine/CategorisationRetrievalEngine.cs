// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CategorisationRetrievalEngine.cs" company="Eurostat">
//   Date Created : 2013-02-13
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The categorisation retrieval engine.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.MappingStoreRetrieval.Engine
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.Common;
    using System.Globalization;
    using System.Linq;

    using Estat.Sri.MappingStoreRetrieval.Builder;
    using Estat.Sri.MappingStoreRetrieval.Constants;
    using Estat.Sri.MappingStoreRetrieval.Extensions;
    using Estat.Sri.MappingStoreRetrieval.Helper;
    using Estat.Sri.MappingStoreRetrieval.Manager;
    using Estat.Sri.MappingStoreRetrieval.Model;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Util.Objects;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    /// <summary>
    ///     The categorisation retrieval engine.
    /// </summary>
    internal abstract class CategorisationRetrievalEngine : ArtefactRetrieverEngine<ICategorisationMutableObject>
    {
        #region Fields

        /// <summary>
        ///     The set of allowed dataflows
        /// </summary>
        private readonly ICollection<IMaintainableRefObject> _allowedDataflows;

        /// <summary>
        ///     The _categorisation command builder.
        /// </summary>
        private readonly CategorisationCommandBuilder _categorisationCommandBuilder;

        /// <summary>
        ///     The _category scheme retrieval engine.
        /// </summary>
        private readonly CategorySchemeRetrievalEngine _categorySchemeRetrievalEngine;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CategorisationRetrievalEngine"/> class.
        /// </summary>
        /// <param name="mappingStoreDb">
        /// The mapping store DB.
        /// </param>
        /// <param name="tableAlias">
        /// The table Alias.
        /// </param>
        /// <param name="allowedDataflows">
        /// The allowed Dataflows.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="mappingStoreDb"/> is null.
        /// </exception>
        protected CategorisationRetrievalEngine(Database mappingStoreDb, string tableAlias, ICollection<IMaintainableRefObject> allowedDataflows = null)
            : base(mappingStoreDb, null)
        {
            this._allowedDataflows = allowedDataflows;
            this._categorisationCommandBuilder = new CategorisationCommandBuilder(mappingStoreDb, tableAlias, allowedDataflows);
            this._categorySchemeRetrievalEngine = new CategorySchemeRetrievalEngine(mappingStoreDb);
        }

        #endregion

        #region Properties

        /// <summary>
        ///     Gets the set of allowed dataflows
        /// </summary>
        protected ICollection<IMaintainableRefObject> AllowedDataflows
        {
            get
            {
                return this._allowedDataflows;
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Retrieve the <see cref="IMaintainableMutableObject"/> from Mapping Store.
        /// </summary>
        /// <param name="maintainableRef">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <param name="detail">
        /// The <see cref="StructureQueryDetail"/> which controls if the output will include details or not.
        /// </param>
        /// <returns>
        /// The <see cref="ISet{IMaintainableMutableObject}"/>.
        /// </returns>
        public override ISet<ICategorisationMutableObject> Retrieve(IMaintainableRefObject maintainableRef, StructureQueryDetail detail)
        {
            ISet<ICategorisationMutableObject> categorisations = new HashSet<ICategorisationMutableObject>();
            var categorisationValueObjects = new List<CategorisationValueObject>();
            using (DbCommand command = this._categorisationCommandBuilder.Build(new ArtefactSqlQuery(CategorisationConstant.QueryInfo, maintainableRef)))
            {
                using (IDataReader resultSet = this.MappingStoreDb.ExecuteReader(command))
                {
                    int dfidPos = resultSet.GetOrdinal("DFID");
                    int dfversionPos = resultSet.GetOrdinal("DFVER");
                    int dfagencyPos = resultSet.GetOrdinal("DFAGENCY");
                    int csidPos = resultSet.GetOrdinal("CSID");
                    int csversionPos = resultSet.GetOrdinal("CSVER");
                    int csagencyPos = resultSet.GetOrdinal("CSAGENCY");
                    int categoryIdPos = resultSet.GetOrdinal("CATEGORYID");
                    int cssysId = resultSet.GetOrdinal("CSSYSID");

                    while (resultSet.Read())
                    {
                        string dataflowId = DataReaderHelper.GetString(resultSet, dfidPos);
                        string dataflowVersion = DataReaderHelper.GetString(resultSet, dfversionPos);
                        string dataflowAgencyId = DataReaderHelper.GetString(resultSet, dfagencyPos);
                        string csid = DataReaderHelper.GetString(resultSet, csidPos);
                        string csversion = DataReaderHelper.GetString(resultSet, csversionPos);
                        string csagencyId = DataReaderHelper.GetString(resultSet, csagencyPos);
                        string categoryId = DataReaderHelper.GetString(resultSet, categoryIdPos);

                        ICategorisationMutableObject categorisation = this.CreateArtefact();

                        //// TODO check a standard way to perform this.
                        categorisation.Id =
                            string.Format(CultureInfo.InvariantCulture, "{0}@{1}@{2}@{3}@{4}@{5}@{6}", dataflowId, dataflowAgencyId, dataflowVersion, csid, csagencyId, csversion, categoryId)
                                  .Replace(".", string.Empty);
                        categorisation.AgencyId = CategorisationConstant.CategorisationAgency;
                        categorisation.Version = CategorisationConstant.CategorisationVersion;

                        categorisation.AddName("en", string.Format(CultureInfo.InvariantCulture, "Categorisation between Category {0} and Dataflow {1}", categoryId, dataflowId));
                        switch (detail)
                        {
                            case StructureQueryDetail.Full:
                            case StructureQueryDetail.ReferencedStubs:
                                {
                                    categorisation.StructureReference = new StructureReferenceImpl(dataflowAgencyId, dataflowId, dataflowVersion, SdmxStructureEnumType.Dataflow);
                                    long categorySchemeSysId = DataReaderHelper.GetInt64(resultSet, cssysId);
                                    var categorySchemeRef = new MaintainableRefObjectImpl(csagencyId, csid, csversion);
                                    categorisationValueObjects.Add(
                                        new CategorisationValueObject
                                            {
                                                Categorisation = categorisation, 
                                                Category = categoryId, 
                                                CategorySchemeKey = categorySchemeSysId, 
                                                CategorySchemeRef = categorySchemeRef
                                            });
                                }

                                break;
                                case StructureQueryDetail.AllStubs:
                                categorisation.Stub = true;
                                categorisation.ExternalReference = SdmxObjectUtil.CreateTertiary(true);
                                categorisation.StructureURL = DefaultUri;

                                break;
                        }

                        categorisations.Add(categorisation);
                    }
                }
            }

            this.PopulateCategoryReferences(categorisationValueObjects);

            return categorisations;
        }

        /// <summary>
        /// Retrieve the <see cref="ICategorisationMutableObject"/> with the latest version group by ID and AGENCY from Mapping Store.
        /// </summary>
        /// <param name="maintainableRef">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <param name="detail">
        /// The <see cref="StructureQueryDetail"/> which controls if the output will include details or not.
        /// </param>
        /// <returns>
        /// The <see cref="ISet{ICategorisationMutableObject}"/>.
        /// </returns>
        public override ICategorisationMutableObject RetrieveLatest(IMaintainableRefObject maintainableRef, StructureQueryDetail detail)
        {
            ISet<ICategorisationMutableObject> mutableObjects = this.Retrieve(maintainableRef, detail);
            return mutableObjects.GetOneOrNothing();
        }

        /// <summary>
        /// Retrieve the set of <see cref="IMaintainableMutableObject"/> from Mapping Store that references
        ///     <paramref name="referencedStructure"/>
        ///     .
        /// </summary>
        /// <param name="referencedStructure">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION. This is the referenced structure.
        /// </param>
        /// <param name="detail">
        /// The <see cref="StructureQueryDetail"/> which controls if the output will include details or not.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="referencedStructure"/> is null.
        /// </exception>
        /// <returns>
        /// The <see cref="ISet{IMaintainableMutableObject}"/>.
        /// </returns>
        public override ISet<ICategorisationMutableObject> RetrieveFromReferenced(IStructureReference referencedStructure, StructureQueryDetail detail)
        {
            if (referencedStructure == null)
            {
                throw new ArgumentNullException("referencedStructure");
            }

            return this.Retrieve(referencedStructure.MaintainableReference, detail);
        }

        #endregion

        #region Methods

        /// <summary>
        ///     Create a new instance of <see cref="ICategorisationMutableObject" />.
        /// </summary>
        /// <returns>
        ///     The <see cref="ICategorisationMutableObject" />.
        /// </returns>
        protected override ICategorisationMutableObject CreateArtefact()
        {
            return new CategorisationMutableCore();
        }

        /// <summary>
        /// Retrieve details for the specified <paramref name="artefact"/> with MAPPING STORE ARTEFACT.ART_ID equal to
        ///     <paramref name="sysId"/>
        /// </summary>
        /// <param name="artefact">
        /// The artefact.
        /// </param>
        /// <param name="sysId">
        /// The MAPPING STORE ARTEFACT.ART_ID value
        /// </param>
        /// <returns>
        /// The <see cref="ICategorisationMutableObject"/>.
        /// </returns>
        protected override ICategorisationMutableObject RetrieveDetails(ICategorisationMutableObject artefact, long sysId)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Get category reference.
        /// </summary>
        /// <param name="categoryScheme">
        /// The category scheme.
        /// </param>
        /// <param name="categoryId">
        /// The category id.
        /// </param>
        /// <returns>
        /// The <see cref="IStructureReference"/>.
        /// </returns>
        private static IStructureReference GetCategoryReference(ICategorySchemeMutableObject categoryScheme, string categoryId)
        {
            ICategorySchemeObject immutable = categoryScheme.ImmutableInstance;
            var toVisit = new Stack<ICategoryObject>(immutable.Items);
            while (toVisit.Count > 0)
            {
                ICategoryObject current = toVisit.Pop();
                if (string.Equals(categoryId, current.Id))
                {
                    return current.AsReference();
                }

                foreach (ICategoryObject item in current.Items)
                {
                    toVisit.Push(item);
                }
            }

            return null;
        }

        /// <summary>
        /// Populate category references.
        /// </summary>
        /// <param name="categorisationValueObjects">
        /// The categorisation value objects.
        /// </param>
        private void PopulateCategoryReferences(IList<CategorisationValueObject> categorisationValueObjects)
        {
            var categorySchemeCache = new Dictionary<long, ICategorySchemeMutableObject>();
            for (int index = 0; index < categorisationValueObjects.Count; index++)
            {
                CategorisationValueObject valueObject = categorisationValueObjects[index];
                ICategorySchemeMutableObject categoryScheme;
                long categorySchemeSysId = valueObject.CategorySchemeKey;
                ICategorisationMutableObject categorisation = valueObject.Categorisation;
                IMaintainableRefObject categorySchemeRef = valueObject.CategorySchemeRef;
                string categoryId = valueObject.Category;
                if (!categorySchemeCache.TryGetValue(categorySchemeSysId, out categoryScheme))
                {
                    //// TODO accept MutableObjects at CTOR that could be used as cache.
                    ISet<ICategorySchemeMutableObject> categorySchemeMutableObjects = this._categorySchemeRetrievalEngine.Retrieve(categorySchemeRef, StructureQueryDetail.Full);
                    categoryScheme = categorySchemeMutableObjects.FirstOrDefault();
                    categorySchemeCache.Add(categorySchemeSysId, categoryScheme);
                }

                if (categoryScheme != null)
                {
                    categorisation.CategoryReference = GetCategoryReference(categoryScheme, categoryId);
                }
            }
        }

        #endregion

        /// <summary>
        ///     Categorisation value object helper class
        /// </summary>
        private class CategorisationValueObject
        {
            #region Public Properties

            /// <summary>
            ///     Gets or sets the categorisation.
            /// </summary>
            public ICategorisationMutableObject Categorisation { get; set; }

            /// <summary>
            ///     Gets or sets the category ID.
            /// </summary>
            public string Category { get; set; }

            /// <summary>
            ///     Gets or sets the category scheme primary key.
            /// </summary>
            public long CategorySchemeKey { get; set; }

            /// <summary>
            ///     Gets or sets the category scheme reference.
            /// </summary>
            public IMaintainableRefObject CategorySchemeRef { get; set; }

            #endregion
        }
    }
}