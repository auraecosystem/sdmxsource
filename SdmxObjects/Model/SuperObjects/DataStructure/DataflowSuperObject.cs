/*******************************************************************************
 * Copyright (c) 2013 Metadata Technology Ltd.
 *  
 * All rights reserved. This program and the accompanying materials are made 
 * available under the terms of the GNU Lesser General Public License v 3.0 
 * which accompanies this distribution, and is available at
 * http://www.gnu.org/licenses/lgpl.html
 * 
 * This file is part of the SDMX Component Library.
 * 
 * The SDMX Component Library is free software: you can redistribute it and/or 
 * modify it under the terms of the GNU Lesser General Public License as
 * published by the Free Software Foundation, either version 3 of the License,
 * or (at your option) any later version.
 * 
 * The SDMX Component Library is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of 
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the GNU Lesser 
 * General Public License for more details.
 * 
 * You should have received a copy of the GNU Lesser General Public License 
 * along with The SDMX Component Library If not, see 
 * http://www.gnu.org/licenses/lgpl.
 * 
 * Contributors:
 * Metadata Technology - initial API and implementation
 ******************************************************************************/
/**
 * 
 */
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

/// <summary>
/// 
/// </summary>
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.DataStructure
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base.MaintainableSuperBeanImpl" />
    /// <seealso cref="Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure.IDataflowSuperObject" />
    class DataflowSuperObject : MaintainableSuperBeanImpl, IDataflowSuperObject
    {
        #region Fields

        /// <summary>
        /// The serial version uid
        /// </summary>
        private static long serialVersionUID = 1L;

        /// <summary>
        /// The data structure
        /// </summary>
        private IDataStructureSuperObject dataStructure;

        /// <summary>
        /// The dataflow bean
        /// </summary>
        private IDataflowObject dataflowBean; 

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DataflowSuperObject"/> class.
        /// </summary>
        /// <param name="dataflow">The dataflow.</param>
        /// <param name="keyFamily">The key family.</param>
        /// <exception cref="SdmxSemmanticException">DataflowSuperBeanImpl requires DataStructureSuperBean</exception>
        public DataflowSuperObject(IDataflowObject dataflow, IDataStructureSuperObject keyFamily)
            : base(dataflow)
        {
            if (keyFamily == null)
            {
                throw new SdmxSemmanticException("DataflowSuperBeanImpl requires DataStructureSuperBean");
            }
            this.dataStructure = keyFamily;
            this.dataflowBean = dataflow;
        } 
        #endregion

        #region Public Properties

        /// <summary>
        /// Gets the built from.
        /// </summary>
        /// <value>
        /// The built from.
        /// </value>
        public new IDataflowObject BuiltFrom
        {
            get { return dataflowBean; }
        }

        /// <summary>
        /// Gets a Data Structure for this dataflow.
        /// </summary>
        public IDataStructureSuperObject DataStructure
        {
            get { return dataStructure; }
        } 

        #endregion
    }
}
