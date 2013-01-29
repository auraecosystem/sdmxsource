// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataProviderSchemeXmlBuilder.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The data provider scheme xml bean builder.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21
{
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21.Assemblers;

    /// <summary>
    ///     The data provider scheme xml bean builder.
    /// </summary>
    public class DataProviderSchemeXmlBuilder : MaintainableAssembler, 
                                                IBuilder<DataProviderSchemeType, IDataProviderScheme>
    {
        #region Public Methods and Operators

        /// <summary>
        /// The build.
        /// </summary>
        /// <param name="buildFrom">
        /// The build from.
        /// </param>
        /// <returns>
        /// The <see cref="DataProviderSchemeType"/>.
        /// </returns>
        public virtual DataProviderSchemeType Build(IDataProviderScheme buildFrom)
        {
            var returnType = new DataProviderSchemeType();
            this.AssembleMaintainable(returnType, buildFrom);
            if (buildFrom.Items != null)
            {
                /* foreach */
                foreach (IDataProvider currentBean in buildFrom.Items)
                {
                    var dataProviderType = new DataProvider();
                    returnType.Item.Add(dataProviderType);
                    this.AssembleNameable(dataProviderType.Content, currentBean);
                }
            }

            return returnType;
        }

        #endregion
    }
}