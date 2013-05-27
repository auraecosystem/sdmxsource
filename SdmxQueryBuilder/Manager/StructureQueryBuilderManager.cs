// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StructureQueryBuilderManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The structure query builder manager implementation.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Manager
{

    #region Using Directives

    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Manager.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;

    #endregion

    /// <summary>
    /// Checks each StructureQueryFactory registered to the Spring beans framework asking each one in turn to
    /// obtain a query builder.  The StructureQueryFactory to respond with a not null value, will be returned.
    /// </summary>
    public class StructureQueryBuilderManager : IStructureQueryBuilderManager
    {

        #region Fields

        private readonly IStructureQueryFactory _structureQueryFactory;

        #endregion


        #region Constructors and Destructors

        /// <summary>
        /// Set the structure query factory
        /// </summary>
        /// <param name="structureQueryFactory">
        /// The structure query factory
        /// </param>
        public StructureQueryBuilderManager(IStructureQueryFactory structureQueryFactory)
        {
            this._structureQueryFactory = structureQueryFactory;
        }

        #endregion


        #region Public Methods and Operators

        /// <summary>
        /// Builds a structure query in the requested format
        /// </summary>
        /// <param name="structureQuery">
        /// The query to build a representation of
        /// </param>
        /// <param name="structureQueryFormat">
        /// The required format
        /// </param>
        /// <typeparam name="T">
        /// Generic type parameter.
        /// </typeparam>
        /// <returns>
        /// Representation of query in the desired format.
        /// </returns>
        public T BuildStructureQuery<T>(IRestStructureQuery structureQuery, IStructureQueryFormat<T> structureQueryFormat)
        {
            var builder = this._structureQueryFactory.GetStructureQueryBuilder(structureQueryFormat);
            if (builder != null)
            {
                return builder.BuildStructureQuery(structureQuery);
            }

            return default(T);
        }

        #endregion

    }
}
