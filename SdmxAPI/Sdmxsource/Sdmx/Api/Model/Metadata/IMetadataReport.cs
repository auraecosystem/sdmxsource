// -----------------------------------------------------------------------
// <copyright file="IMetadataReport.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Metadata
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The MetadataReport interface.
    /// </summary>
    public interface IMetadataReport : ISdmxObject
    {
        /// <summary>
        ///     Gets the id.
        /// </summary>
        string Id { get; }

        /// <summary>
        ///     Gets a copy of the list of the ReportedAttributes
        /// </summary>
        IList<IReportedAttributeObject> ReportedAttributes { get; }

        /// <summary>
        ///     Gets the target, defining what this metadata report attaches to.  The same information can be found
        ///     using the Target...properties on this interface.
        /// </summary>
        ITarget Target { get; }

        /// <summary>
        ///     Gets the reference to the content constraint, if there is one
        ///     This will search the Target.IReportedAttribute for any that contain a constraint reference, and will return null if
        ///     none do.
        /// </summary>
        ICrossReference TargetContentConstraintReference { get; }

        /// <summary>
        ///     Gets a list of data keys, will return an empty list if IsDatasetReference is false
        ///     This will search the Target.IReportedAttribute for any that contain data keys, and will return null if none do.
        /// </summary>
        IList<IDataKey> TargetDataKeys { get; }

        /// <summary>
        ///     Gets the id of the dataset this bean is referencing, returns null if this is not a dataset reference.
        ///     This will search the Target.ReportedAttribute for any that contain a dataset id, and will return null if none do.
        ///     <remarks>
        ///         This is to be used in conjunction with the IdentifiableReference which will return the data provider reference
        ///     </remarks>
        /// </summary>
        string TargetDatasetId { get; }

        /// <summary>
        ///     Gets null if there is no reference to an identifiable structure
        ///     This will search the Target.IReportedAttribute for any that contain a reportPeriod, and will return null if none
        ///     do.
        /// </summary>
        ICrossReference TargetIdentifiableReference { get; }

        /// <summary>
        ///     Gets the date for which this report is relevant
        ///     This will search the Target.IReportedAttribute for any that contain a report Period, and will return null if none
        ///     do.
        /// </summary>
        ISdmxDate TargetReportPeriod { get; }

        /// <summary>
        ///     Gets the targets that exist in the target object
        /// </summary>
        ISet<TargetType> Targets { get; }
    }
}