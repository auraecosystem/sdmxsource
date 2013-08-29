// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataStructureMutableObject.cs" company="Eurostat">
//   Date Created : 2013-04-01
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   // 
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The DataStructureMutableObject interface.
    /// </summary>
    public interface IDataStructureMutableObject : IMaintainableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the attribute list.
        /// </summary>
        IAttributeListMutableObject AttributeList { get; set; }

        /// <summary>
        ///     Gets or sets the dimension list.
        /// </summary>
        IDimensionListMutableObject DimensionList { get; set; }

        /// <summary>
        ///     Gets the dimensions.
        /// </summary>
        IList<IDimensionMutableObject> Dimensions { get; }

        /// <summary>
        ///     Gets the groups.
        /// </summary>
        IList<IGroupMutableObject> Groups { get; }

        /// <summary>
        ///     Gets a representation of itself in a @object which can not be modified, modifications to the mutable @object
        ///     are not reflected in the returned instance of the IMaintainableObject.
        /// </summary>
        /// <value> </value>
        new IDataStructureObject ImmutableInstance { get; }

        /// <summary>
        ///     Gets or sets the measure list.
        /// </summary>
        IMeasureListMutableObject MeasureList { get; set; }

        /// <summary>
        ///    Gets or sets the primary measure.
        /// </summary>
        IPrimaryMeasureMutableObject PrimaryMeasure { get; set; }

        #endregion


        #region Public Methods and Operators

        /// <summary>
        /// The add attribute.
        /// </summary>
        /// <param name="attribute">
        /// The attribute.
        /// </param>
        void AddAttribute(IAttributeMutableObject attribute);

        /// <summary>
        /// TODO
        /// </summary>
        /// <param name="conceptRef">
        /// The concept reference
        /// </param>
        /// <param name="codelistRef">
        /// The code list reference
        /// </param>
        /// <returns>
        /// The attribute
        /// </returns>
        IAttributeMutableObject AddAttribute(IStructureReference conceptRef, IStructureReference codelistRef);

        /// <summary>
        /// The add dimension.
        /// </summary>
        /// <param name="dimension">
        /// The dimension.
        /// </param>
        void AddDimension(IDimensionMutableObject dimension);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="conceptRef"></param>
        /// <param name="codelistRef"></param>
        /// <returns></returns>
        IDimensionMutableObject AddDimension(IStructureReference conceptRef, IStructureReference codelistRef);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="conceptRef"></param>
        /// <returns></returns>
        IPrimaryMeasureMutableObject AddPrimaryMeasure(IStructureReference conceptRef);

        /// <summary>
        /// The add group.
        /// </summary>
        /// <param name="group">
        /// The group.
        /// </param>
        void AddGroup(IGroupMutableObject group);

        #endregion
    }
}