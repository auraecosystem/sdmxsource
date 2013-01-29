// --------------------------------------------------------------------------------------------------------------------
// <copyright file="GesmesKeyMap.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Holds the position of a dimension in an ARR based on the order they appear in the DSD.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.SdmxEdiDataWriter.Model
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Datastructure;
    using Org.Sdmxsource.Sdmx.Util.Objects;

    /// <summary>
    ///     Holds the position of a dimension in an ARR based on the order they appear in the DSD.
    /// </summary>
    internal class GesmesKeyMap : Dictionary<string, int>
    {
        #region Fields

        /// <summary>
        ///     The DSD
        /// </summary>
        private readonly IDataStructureObject _keyFamily;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="GesmesKeyMap"/> class.
        /// </summary>
        /// <param name="keyFamily">
        /// The key family.
        /// </param>
        public GesmesKeyMap(IDataStructureObject keyFamily)
            : base(StringComparer.Ordinal)
        {
            this._keyFamily = keyFamily;
            var dimensions = new List<IDimension>(this._keyFamily.DimensionList.Dimensions);
            dimensions.Sort((x, y) =>
                {
                    // time dimension is always last
                    if (x.TimeDimension)
                    {
                        return 1;
                    }

                    if (y.TimeDimension)
                    {
                        return -1;
                    }

                    // freq dimension is always first
                    if (x.FrequencyDimension)
                    {
                        return -1;
                    }

                    if (y.FrequencyDimension)
                    {
                        return 1;
                    }

                    return Comparer<int>.Default.Compare(x.Position, y.Position);
                });
            for (int i = 0; i < dimensions.Count; i++)
            {
                IDimension dimension = dimensions[i];
                string conceptId = ConceptRefUtil.GetConceptId(dimension.ConceptRef);
                if (!dimension.TimeDimension)
                {
                    this.Add(conceptId, i);
                }
            }
        }

        #endregion
    }
}