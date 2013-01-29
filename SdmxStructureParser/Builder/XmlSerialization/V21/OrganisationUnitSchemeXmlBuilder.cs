// --------------------------------------------------------------------------------------------------------------------
// <copyright file="OrganisationUnitSchemeXmlBuilder.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The organisation unit scheme xml bean builder.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21
{
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21.Assemblers;

    /// <summary>
    ///     The organisation unit scheme xml bean builder.
    /// </summary>
    public class OrganisationUnitSchemeXmlBuilder : MaintainableAssembler, 
                                                    IBuilder<OrganisationUnitSchemeType, IOrganisationUnitSchemeObject>
    {
        #region Public Methods and Operators

        /// <summary>
        /// Build a <see cref="OrganisationUnitSchemeType"/> from <paramref name="buildFrom"/> and return it
        /// </summary>
        /// <param name="buildFrom">
        /// The <see cref="IOrganisationUnitSchemeObject"/>
        /// </param>
        /// <returns>
        /// The <see cref="OrganisationUnitSchemeType"/>.
        /// </returns>
        public virtual OrganisationUnitSchemeType Build(IOrganisationUnitSchemeObject buildFrom)
        {
            var returnType = new OrganisationUnitSchemeType();
            this.AssembleMaintainable(returnType, buildFrom);
            if (buildFrom.Items != null)
            {
                /* foreach */
                foreach (IOrganisationUnit currentBean in buildFrom.Items)
                {
                    var organisationUnitType = new OrganisationUnit();
                    returnType.Organisation.Add(organisationUnitType);
                    this.AssembleNameable(organisationUnitType.Content, currentBean);
                }
            }

            return returnType;
        }

        #endregion
    }
}