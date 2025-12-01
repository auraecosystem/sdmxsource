// -----------------------------------------------------------------------
// <copyright file="ProcessExtCore.cs" company="EUROSTAT">
//   Date Created : 2025-11-25
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxObjects.
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.ProcessExt
{
    using System;
    using System.Collections.Generic;

    using log4net;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Diff;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.ProcessExt;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ProcessExt;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.ProcessExt;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;

    /// <summary>
    ///     The process ext object core.
    /// </summary>
    [Serializable]
    public class ProcessExtCore : MaintainableObjectCore<IProcessExtObject, IProcessExtMutableObject>, IProcessExtObject
    {
        /// <summary>
        ///     The log.
        /// </summary>
        private static readonly ILog Log = LogManager.GetLogger(typeof(ProcessExtCore));

        /// <summary>
        ///     The _process steps.
        /// </summary>
        private readonly IList<IProcessStepExtObject> _processExtSteps;

        /// <summary>
        ///     The _listen dictionary.
        /// </summary>
        private readonly IDictionary<string, string> _listen;

        /// <summary>
        ///     The _variables dictionary.
        /// </summary>
        private readonly IDictionary<string, string> _variables;

        /// <summary>
        ///     The _associations dictionary.
        /// </summary>
        private IList<string> _associations;

        /// <summary>
        ///     The _technical error step.
        /// </summary>
        private readonly string _technicalErrorStep;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ProcessExtCore" /> class.
        /// </summary>
        /// <param name="agencyScheme">
        ///     The agencyScheme.
        /// </param>
        /// <param name="actualLocation">
        ///     The actual location.
        /// </param>
        /// <param name="isServiceUrl">
        ///     The is service url.
        /// </param>
        /// <param name="listen"></param>
        /// <param name="variables"></param>
        /// <param name="associations"></param>
        /// <param name="technicalErrorStep"></param>
        private ProcessExtCore(IProcessExtObject agencyScheme, Uri actualLocation, bool isServiceUrl,
            IDictionary<string, string> listen = null,
            IDictionary<string, string> variables = null,
            IList<string> associations = null,
            string technicalErrorStep = null)
            : base(agencyScheme, actualLocation, isServiceUrl)
        {
            this._processExtSteps = new List<IProcessStepExtObject>();
            this._listen = listen ?? new Dictionary<string, string>();
            this._variables = variables ?? new Dictionary<string, string>();
            this._associations = associations ?? new List<string>();
            this._technicalErrorStep = technicalErrorStep;
            Log.Debug("Stub IProcessExtObject Built");
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ProcessExtCore" /> class.
        /// </summary>
        /// <param name="processMutableObject">
        ///     The process mutable object.
        /// </param>
        /// <param name="listen">
        ///     The listen dictionary.
        /// </param>
        /// <param name="variables">
        ///     The variables dictionary.
        /// </param>
        /// <param name="associations">
        ///     The associations dictionary.
        /// </param>
        /// <param name="technicalErrorStep">
        ///     The technical error step.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws SdmxSemmanticException.
        /// </exception>
        public ProcessExtCore(
            IProcessExtMutableObject processMutableObject,
            IDictionary<string, string> listen = null,
            IDictionary<string, string> variables = null,
            IList<string> associations = null,
            string technicalErrorStep = null)
            : base(processMutableObject)
        {
            this._processExtSteps = new List<IProcessStepExtObject>();
            this._listen = listen ?? new Dictionary<string, string>();
            this._variables = variables ?? new Dictionary<string, string>();
            this._associations = associations ?? new List<string>();
            this._technicalErrorStep = technicalErrorStep;

            Log.Debug("Building IProcessExtObject from Mutable Object");
            try
            {
                if (processMutableObject.ProcessStepsExt != null)
                {
                    foreach (IProcessStepExtMutableObject processStepExt in processMutableObject.ProcessStepsExt)
                    {
                        this._processExtSteps.Add(new ProcessStepExtCore(this, processStepExt));
                    }
                }
            }
            catch (Exception th)
            {
                throw new SdmxSemmanticException(th, ExceptionCode.ObjectStructureConstructionError, this);
            }

            try
            {
                this.Validate();
            }
            catch (SdmxSemmanticException e)
            {
                throw new SdmxSemmanticException(e, ExceptionCode.FailValidation, this);
            }

            if (Log.IsDebugEnabled)
            {
                Log.DebugFormat("IProcessExtObject Built {0}", this.Urn);
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ProcessExtCore" /> class.
        /// </summary>
        /// <param name="process">
        ///     The process.
        /// </param>
        /// <param name="listen">
        ///     The listen dictionary.
        /// </param>
        /// <param name="variables">
        ///     The variables dictionary.
        /// </param>
        /// <param name="associations">
        ///     The associations dictionary.
        /// </param>
        /// <param name="technicalErrorStep">
        ///     The technical error step.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws SdmxSemmanticException.
        /// </exception>
        //public ProcessExtCore(
        //    ProcessType process,
        //    IDictionary<string, string> listen = null,
        //    IDictionary<string, string> variables = null,
        //    IList<string> associations = null,
        //    string technicalErrorStep = null)
        //    : base(process, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ProcessExt))
        //{
        //    this._processExtSteps = new List<IProcessStepExtObject>();
        //    this._listen = listen ?? new Dictionary<string, string>();
        //    this._variables = variables ?? new Dictionary<string, string>();
        //    this._associations = associations ?? new List<string>();
        //    this._technicalErrorStep = technicalErrorStep;

        //    Log.Debug("Building IProcessExtObject from 2.1 SDMX");
        //    try
        //    {
        //        if (process.ProcessStep != null)
        //        {
        //            foreach (ProcessStepType processStep in process.ProcessStep)
        //            {
        //                this._processExtSteps.Add(new ProcessStepExtCore(this, processStep));
        //            }
        //        }
        //    }
        //    catch (Exception th)
        //    {
        //        throw new SdmxSemmanticException(th, ExceptionCode.ObjectStructureConstructionError, this);
        //    }

        //    try
        //    {
        //        this.Validate();
        //    }
        //    catch (SdmxSemmanticException e)
        //    {
        //        throw new SdmxSemmanticException(e, ExceptionCode.FailValidation, this);
        //    }

        //    if (Log.IsDebugEnabled)
        //    {
        //        Log.DebugFormat("IProcessExtObject Built {0}", this.Urn);
        //    }
        //}

        /// <summary>
        ///     Initializes a new instance of the <see cref="ProcessExtCore" /> class.
        /// </summary>
        /// <param name="processObject">
        ///     The process object.
        /// </param>
        /// <param name="actualLocation">
        ///     The actual location.
        /// </param>
        /// <param name="isServiceUrl">
        ///     The is service url.
        /// </param>
        /// <param name="listen">
        ///     The listen dictionary.
        /// </param>
        /// <param name="variables">
        ///     The variables dictionary.
        /// </param>
        /// <param name="associations">
        ///     The associations dictionary.
        /// </param>
        /// <param name="technicalErrorStep">
        ///     The technical error step.
        /// </param>
        //private ProcessExtCore(
        //    IProcessObject processObject,
        //    Uri actualLocation,
        //    bool isServiceUrl,
        //    IDictionary<string, string> listen = null,
        //    IDictionary<string, string> variables = null,
        //    IDictionary<string, string> associations = null,
        //    string technicalErrorStep = null)
        //    : base(processObject, actualLocation, isServiceUrl)
        //{
        //    this._processSteps = new List<IProcessStepObject>();
        //    this._listen = listen ?? new Dictionary<string, string>();
        //    this._variables = variables ?? new Dictionary<string, string>();
        //    this._associations = associations ?? new Dictionary<string, string>();
        //    this._technicalErrorStep = technicalErrorStep;
        //    Log.Debug("Stub IProcessExtObject Built");
        //}

        /// <summary>
        ///     Gets the mutable instance.
        /// </summary>
        public override IProcessExtMutableObject MutableInstance
        {
            get
            {
                return new ProcessExtMutableCore(this);
            }
        }

        /// <summary>
        ///     Gets the process steps.
        /// </summary>
        public virtual IList<IProcessStepExtObject> ProcessStepsExt
        {
            get
            {
                return new List<IProcessStepExtObject>(this._processExtSteps);
            }
        }

        /// <summary>
        ///     Gets the Urn
        /// </summary>
        public override sealed Uri Urn
        {
            get
            {
                return base.Urn;
            }
        }

        /// <summary>
        ///     Gets the listen dictionary.
        /// </summary>
        public IDictionary<string, string> Listen
        {
            get
            {
                return new Dictionary<string, string>(this._listen);
            }
        }

        /// <summary>
        ///     Gets the variables dictionary.
        /// </summary>
        public IDictionary<string, string> Variables
        {
            get
            {
                return new Dictionary<string, string>(this._variables);
            }
        }

        /// <summary>
        ///     Gets or sets the associations dictionary.
        /// </summary>
        public IList<string> Associations
        {
            get
            {
                return new List<string>(this._associations);
            }
            set
            {
                this._associations = value ?? new List<string>();
            }
        }

        /// <summary>
        ///     Gets the technical error step.
        /// </summary>
        public string TechnicalErrorStep
        {
            get
            {
                return this._technicalErrorStep;
            }
        }
       

        /// <summary>
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="includeFinalProperties">The include final properties flag.</param>
        /// <param name="diffReport">The diff report.</param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties, IDiffReport diffReport)
        {
            if (sdmxObject == null)
            {
                return false;
            }

            if (sdmxObject.StructureType == this.StructureType)
            {
                var retValue = true;

                if (sdmxObject is IProcessExtObject that)
                {
                    // Compare process steps
                    if (!this.Equivalent(this._processExtSteps, that.ProcessStepsExt, includeFinalProperties, "ProcessStepsExt", diffReport))
                    {
                        retValue = false;
                    }

                    // Compare dictionaries
                    if (!CompareDictionaries(that, this._listen, that.Listen, "Listen", diffReport))
                    {
                        retValue = false;
                    }

                    if (!CompareDictionaries(that, this._variables, that.Variables, "Variables", diffReport))
                    {
                        retValue = false;
                    }

                    if (!CompareListsIgnoreOrder(that, this._associations, that.Associations, "Associations", diffReport))
                    {
                        retValue = false;
                    }

                    // Compare technical error step
                    if (this._technicalErrorStep != that.TechnicalErrorStep)
                    {
                        if (diffReport != null)
                        {
                            diffReport.AddDiff(that, "TechnicalErrorStep", this._technicalErrorStep, that.TechnicalErrorStep);
                        }
                        retValue = false;
                    }

                    return this.DeepEqualsMaintainable(that, includeFinalProperties, diffReport) && retValue;
                }
                else if (sdmxObject is IProcessExtObject processObject)
                {
                    // If comparing with a regular IProcessObject, only compare the process steps
                    if (!this.Equivalent(this._processExtSteps, processObject.ProcessStepsExt, includeFinalProperties, "ProcessStepsExt", diffReport))
                    {
                        retValue = false;
                    }

                    return this.DeepEqualsMaintainable(processObject, includeFinalProperties, diffReport) && retValue;
                }
            }

            return false;
        }

        /// <summary>
        ///     The get stub.
        /// </summary>
        /// <param name="actualLocation">
        ///     The actual location.
        /// </param>
        /// <param name="isServiceUrl">
        ///     The is service url.
        /// </param>
        /// <returns>
        ///     The <see cref="IProcessObject" /> .
        /// </returns>
        public override IProcessExtObject GetStub(Uri actualLocation, bool isServiceUrl)
        {
            return new ProcessExtCore(this, actualLocation, isServiceUrl,
                this._listen, this._variables, this._associations, this._technicalErrorStep);
        }

        /// <summary>
        ///     Get composites internal.
        /// </summary>
        /// <returns>
        ///     The composites
        /// </returns>
        protected override ISet<ISdmxObject> GetCompositesInternal()
        {
            ISet<ISdmxObject> composites = base.GetCompositesInternal();
            this.AddToCompositeSet(this._processExtSteps, composites);
            return composites;
        }

        /// <summary>
        ///     The populate process step sets.
        /// </summary>
        /// <param name="processSteps0">
        ///     The process steps 0.
        /// </param>
        /// <param name="processStepIds">
        ///     The process step ids.
        /// </param>
        /// <param name="processStepReferences">
        ///     The process step references.
        /// </param>
        private static void PopulateProcessExtStepSets(
            IList<IProcessStepExtObject> processSteps0,
            ISet<string> processStepIds,
            ISet<string> processStepReferences)
        {
            var stack = new Stack<IList<IProcessStepExtObject>>();
            stack.Push(processSteps0);
            while (stack.Count > 0)
            {
                processSteps0 = stack.Pop();
                foreach (IProcessStepExtObject processStep in processSteps0)
                {                   
                    processStepIds.Add(processStep.GetFullIdPath(false));
                    stack.Push(processStep.ProcessStepsExt);
                }
            }
        }

        /// <summary>
        ///     Compare two dictionaries.
        /// </summary>
        /// <param name="source"></param>
        /// <param name="dict1">The first dictionary.</param>
        /// <param name="dict2">The second dictionary.</param>
        /// <param name="name">The name of the dictionary for reporting.</param>
        /// <param name="diffReport">The diff report.</param>
        /// <returns>True if dictionaries are equal, false otherwise.</returns>
        private static bool CompareDictionaries(ISdmxObject source,
            IDictionary<string, string> dict1,
            IDictionary<string, string> dict2,
            string name,
            IDiffReport diffReport)
        {
            if (dict1.Count != dict2.Count)
            {
                if (diffReport != null)
                {
                    diffReport.AddDiff(source, name + ".Count", dict1.Count, dict2.Count);
                }
                return false;
            }

            foreach (var pair in dict1)
            {
                if (!dict2.TryGetValue(pair.Key, out string value) || value != pair.Value)
                {
                    if (diffReport != null)
                    {
                        diffReport.AddDiff(source, name + "[" + pair.Key + "]", pair.Value, value);
                    }
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        ///     Compare two lists, ignoring the order of elements.
        /// </summary>
        /// <param name="source">The source object for reporting differences.</param>
        /// <param name="list1">The first list.</param>
        /// <param name="list2">The second list.</param>
        /// <param name="name">The name of the list for reporting.</param>
        /// <param name="diffReport">The diff report.</param>
        /// <returns>True if lists contain the same elements (ignoring order), false otherwise.</returns>
        private static bool CompareListsIgnoreOrder<T>(ISdmxObject source,
            IList<T> list1,
            IList<T> list2,
            string name,
            IDiffReport diffReport)
        {
            // Check for null references
            if (list1 == null && list2 == null)
            {
                return true;
            }

            if (list1 == null || list2 == null)
            {
                if (diffReport != null)
                {
                    diffReport.AddDiff(source, name, list1 == null ? "null" : "not null",
                                                  list2 == null ? "null" : "not null");
                }
                return false;
            }

            // Check if sizes are different
            if (list1.Count != list2.Count)
            {
                if (diffReport != null)
                {
                    diffReport.AddDiff(source, name + ".Count", list1.Count, list2.Count);
                }
                return false;
            }

            // Create dictionaries to count occurrences of each element
            var counts1 = new Dictionary<T, int>();
            var counts2 = new Dictionary<T, int>();

            // Count elements in first list
            foreach (var item in list1)
            {
                if (counts1.ContainsKey(item))
                {
                    counts1[item]++;
                }
                else
                {
                    counts1[item] = 1;
                }
            }

            // Count elements in second list
            foreach (var item in list2)
            {
                if (counts2.ContainsKey(item))
                {
                    counts2[item]++;
                }
                else
                {
                    counts2[item] = 1;
                }
            }

            // Compare the dictionaries
            foreach (var pair in counts1)
            {
                if (!counts2.TryGetValue(pair.Key, out int count) || count != pair.Value)
                {
                    if (diffReport != null)
                    {
                        diffReport.AddDiff(source, name + "[element: " + pair.Key + "]",
                                          "count: " + pair.Value,
                                          counts2.ContainsKey(pair.Key) ? "count: " + counts2[pair.Key] : "missing");
                    }
                    return false;
                }
            }

            return true;
        }


        /// <summary>
        ///     The validate.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        private void Validate()
        {
            ISet<string> processStepReferences = new HashSet<string>(); // Process Step References
            ISet<string> processStepIds = new HashSet<string>(); // Process Step Ids

            PopulateProcessExtStepSets(this._processExtSteps, processStepIds, processStepReferences);

            // Validate that all referenced process steps exist
            if (!processStepIds.IsSupersetOf(processStepReferences))
            {
                foreach (string currentReference in processStepReferences)
                {
                    if (!processStepIds.Contains(currentReference))
                    {
                        throw new SdmxSemmanticException(
                            "Transition references non existent process step '" + currentReference + "'");
                    }
                }
            }

            // Validate technical error step if specified
            //if (!string.IsNullOrEmpty(this._technicalErrorStep) && !processStepIds.Contains(this._technicalErrorStep))
            //{
            //    throw new SdmxSemmanticException(
            //        "Technical error step '" + this._technicalErrorStep + "' does not exist in process steps");
            //}
        }
    }
}
