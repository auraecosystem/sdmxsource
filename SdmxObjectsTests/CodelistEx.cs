// -----------------------------------------------------------------------
// <copyright file="CodelistEx.cs" company="EUROSTAT">
//   Date Created : 2015-03-30
//   Copyright (c) 2015 by the European   Commission, represented by Eurostat.   All rights reserved.
// 
//   Licensed under the European Union Public License (EUPL) version 1.1. 
//   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// -----------------------------------------------------------------------
namespace SdmxObjectsTests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    public class CodelistEx : ICodelistObject
    {
        private readonly ICodelistObject _decorated;

        /// <summary>
        /// Initializes a new instance of the <see cref="T:System.Object"/> class.
        /// </summary>
        public CodelistEx(ICodelistObject decorated)
        {
            this._decorated = decorated;
        }

        /// <summary>
        ///     Gets the agency id that is responsible for maintaining this maintainable artifact
        /// </summary>
        /// <value> </value>
        public string AgencyId
        {
            get
            {
                return this._decorated.AgencyId;
            }
        }

        /// <summary>
        ///     Gets a list of all the underlying text types for this identifiable (does not recurse down to children).
        ///     <p />
        ///     Gets an empty list if there are no text types for this identifiable
        /// </summary>
        /// <value> </value>
        public IList<ITextTypeWrapper> AllTextTypes
        {
            get
            {
                return this._decorated.AllTextTypes;
            }
        }

        /// <summary>
        ///     Gets the list of annotations
        ///     <p />
        ///     <b>NOTE</b>The list is a copy so modify the returned list will not
        ///     be reflected in the AnnotableObject instance
        /// </summary>
        /// <value> </value>
        public IList<IAnnotation> Annotations
        {
            get
            {
                return this._decorated.Annotations;
            }
        }

        /// <summary>
        ///     Builds a IStructureReference that is a representation of this IIdentifiableObject as a reference.  The
        ///     returned IStructureReference can be used to uniquely identify this identifiable @object.
        /// </summary>
        /// <value> The &lt; see cref= &quot; IStructureReference &quot; / &gt; . </value>
        public IStructureReference AsReference
        {
            get
            {
                return this._decorated.AsReference;
            }
        }

        /// <summary>
        /// Compares the current object with another object of the same type.
        /// </summary>
        /// <returns>
        /// A value that indicates the relative order of the objects being compared. The return value has the following meanings: Value Meaning Less than zero This object is less than the <paramref name="other"/> parameter.Zero This object is equal to <paramref name="other"/>. Greater than zero This object is greater than <paramref name="other"/>. 
        /// </returns>
        /// <param name="other">An object to compare with this object.</param>
        public int CompareTo(IMaintainableObject other)
        {
            return this._decorated.CompareTo(other);
        }

        /// <summary>
        ///     Gets a set of composite Objects to this sdmxObject
        /// </summary>
        public ISet<ISdmxObject> Composites
        {
            get
            {
                return this._decorated.Composites;
            }
        }

        /// <summary>
        ///     Gets a set of cross references that are made by this sdmxObject, or by any composite sdmxObject of this sdmxObject
        /// </summary>
        public ISet<ICrossReference> CrossReferences
        {
            get
            {
                return this._decorated.CrossReferences;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the SdmxObject equals the given sdmxObject in every respect (except for the validTo property of a maintainable artefact, this is not taken into consideration)
        ///     <p/>
        ///     This method calls deepEquals on any SdmxObject composites.
        /// </summary>
        /// <param name="sdmxObject">
        /// The sdmxObject.
        /// </param>
        /// <param name="includeFinalProperties"> </param>
        /// <returns>
        /// The <see cref="bool"/> .
        /// </returns>
        public bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties)
        {
            return this._decorated.DeepEquals(sdmxObject, includeFinalProperties);
        }

        /// <summary>
        ///     Gets the description in the default locale
        /// </summary>
        /// <value> first locale value it finds or null if there are none </value>
        public string Description
        {
            get
            {
                return this._decorated.Description;
            }
        }

        /// <summary>
        ///     Gets a list of descriptions for this component
        ///     <p />
        ///     <b>NOTE:</b>The list is a copy so modifying the returned list will not
        ///     be reflected in the IIdentifiableObject instance
        /// </summary>
        /// <value> </value>
        public IList<ITextTypeWrapper> Descriptions
        {
            get
            {
                return this._decorated.Descriptions;
            }
        }

        /// <summary>
        ///     Gets the end date of this maintainable artifact, returns null if there is no endDate
        ///     <p />
        /// </summary>
        /// <value> </value>
        public ISdmxDate EndDate
        {
            get
            {
                return this._decorated.EndDate;
            }
        }

        /// <summary>
        ///     Gets the parent that this SdmxObject belongs to
        ///     <p />
        ///     If this is a Maintainable Object, then there will be no parent to return, so will return a value of null
        /// </summary>
        ISdmxObject ISdmxObject.Parent
        {
            get
            {
                return Parent;
            }
        }

        /// <summary>
        ///     Gets a representation of itself in a Object which can be modified, modifications to the mutable Object
        ///     are not reflected in the instance of the IMaintainableObject.
        /// </summary>
        /// <value> </value>
        IMaintainableMutableObject IMaintainableObject.MutableInstance
        {
            get
            {
                return MutableInstance;
            }
        }

        /// <summary>
        /// Gets a stub reference of itself.
        ///     <p/>
        ///     A stub Object only contains Maintainable and Identifiable Attributes, not the composite Objects that are
        ///     contained within the Maintainable
        /// </summary>
        /// <returns>
        /// The <see cref="IMaintainableObject"/> .
        /// </returns>
        /// <param name="actualLocation">
        /// the Uri indicating where the full structure can be returned from
        /// </param>
        /// <param name="isServiceUrl">
        /// if true this Uri will be present on the serviceURL attribute, otherwise it will be treated as a structureURL attribute
        /// </param>
        IMaintainableObject IMaintainableObject.GetStub(Uri actualLocation, bool isServiceUrl)
        {
            return this.GetStub(actualLocation, isServiceUrl);
        }

        /// <summary>
        /// Filters the items.
        /// </summary>
        /// <param name="filterIds">The filter ids.</param>
        /// <param name="isKeepSet">if set to <c>true</c> [is keep set].</param>
        /// <returns>A new <see cref="IItemSchemeObject{T}"/> with filtered items</returns>
        public IItemSchemeObject<ICode> FilterItems(ICollection<string> filterIds, bool isKeepSet)
        {
            return this._decorated.FilterItems(filterIds, isKeepSet);
        }

        /// <summary>
        /// Returns the annotations with the given title, returns an empty Set is no annotations exist that have a type which
        /// matches the given string
        /// </summary>
        /// <param name="title"></param>
        /// <returns></returns>
        public ISet<IAnnotation> GetAnnotationsByTitle(string title)
        {
            return this._decorated.GetAnnotationsByTitle(title);
        }

        /// <summary>
        /// Returns the annotations with the given type, returns an empty Set is no annotations exist that have a type which
        /// matches the given string
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public ISet<IAnnotation> GetAnnotationsByType(string type)
        {
            return this._decorated.GetAnnotationsByType(type);
        }

        /// <summary>
        /// Gets the code with the given id, returns null if there is no code with the id provided
        /// </summary>
        /// <param name="id">
        /// The id.
        /// </param>
        /// <returns>
        /// The <see cref="ICode"/> .
        /// </returns>
        public ICode GetCodeById(string id)
        {
            return this._decorated.GetCodeById(id);
        }

        /// <summary>
        /// Gets any composites of this SdmxObject of the given type
        /// </summary>
        /// <param name="type">
        /// The type.
        /// </param>
        /// <typeparam name="T">
        /// Generic type parameter 
        /// </typeparam>
        /// <returns>
        /// The <see cref="ISet{T}"/>.
        /// </returns>
        public ISet<T> GetComposites<T>(Type type)
        {
            return this._decorated.GetComposites<T>(type);
        }

        /// <summary>
        /// Gets a period separated id of this identifiable, starting from the non-maintainable top level ancestor to this identifiable.
        ///     <p/>
        ///     For example, if this is Category A living as a child of Category AA, then this method will return AA.A (not the category scheme id is not present in this identifier)
        ///     <p/>
        ///     Gets null if this is a maintainable Object
        /// </summary>
        /// <param name="includeDifferentTypes">Include different types.
        /// </param>
        /// <returns>
        /// The <see cref="string"/> .
        /// </returns>
        public string GetFullIdPath(bool includeDifferentTypes)
        {
            return this._decorated.GetFullIdPath(includeDifferentTypes);
        }

        /// <summary>
        /// Visits all items up the parent hierarchy to return the first occurrence of parent of the given type that this SdmxObject belongs to
        ///     <p/>
        ///     If a parent of the given type does not exist in the hierarchy, null will be returned
        /// </summary>
        /// <typeparam name="T">
        /// Generic type parameter. 
        /// </typeparam>
        /// <param name="includeThisInSearch">
        /// if true then this type will be first checked to see if it is of the given type 
        /// </param>
        /// <returns>
        /// The <see cref="T"/>.
        /// </returns>
        public T GetParent<T>(bool includeThisInSearch) where T : class
        {
            return this._decorated.GetParent<T>(includeThisInSearch);
        }

        /// <summary>
        /// Gets a stub reference of itself.
        ///     <p/>
        ///     A stub @object only contains Maintainable and Identifiable Attributes, not the composite Objects that are
        ///     contained within the Maintainable
        /// </summary>
        /// <returns>
        /// The <see cref="ICodelistObject"/> .
        /// </returns>
        /// <param name="actualLocation">
        /// the Uri indicating where the full structure can be returned from
        /// </param>
        /// <param name="isServiceUrl">
        /// if true this Uri will be present on the serviceURL attribute, otherwise it will be treated as a structureURL attribute
        /// </param>
        public ICodelistObject GetStub(Uri actualLocation, bool isServiceUrl)
        {
            return this._decorated.GetStub(actualLocation, isServiceUrl);
        }

        /// <summary>
        /// Gets a value indicating whether the @object has an annotation with the given type
        /// </summary>
        /// <param name="annoationType">Anotation type
        /// </param>
        /// <returns>
        /// The <see cref="bool"/> .
        /// </returns>
        public bool HasAnnotationType(string annoationType)
        {
            return this._decorated.HasAnnotationType(annoationType);
        }

        /// <summary>
        ///     Gets the id for this component, this is a mandatory field and will never be null
        /// </summary>
        /// <value> </value>
        public string Id
        {
            get
            {
                return this._decorated.Id;
            }
        }

        /// <summary>
        ///     Gets a set of identifiable that are contained within this identifiable
        /// </summary>
        /// <value> </value>
        public ISet<IIdentifiableObject> IdentifiableComposites
        {
            get
            {
                return this._decorated.IdentifiableComposites;
            }
        }

        /// <summary>
        ///     Gets the first identifiable parent of this SDMXObject
        ///     <p />
        ///     If this is a MaintainableObject, then there will be no parent to return, so will return a value of null
        /// </summary>
        /// <value> </value>
        public IIdentifiableObject IdentifiableParent
        {
            get
            {
                return this._decorated.IdentifiableParent;
            }
        }

        /// <summary>
        ///     Gets TERTIARY_BOOL.TRUE if this maintainable artifact is externally referenced
        /// </summary>
        public TertiaryBool IsExternalReference
        {
            get
            {
                return this._decorated.IsExternalReference;
            }
        }

        /// <summary>
        ///     Gets TERTIARY_BOOL.TRUE if the structure is marked as final, meaning the structure can not be modified
        /// </summary>
        public TertiaryBool IsFinal
        {
            get
            {
                return this._decorated.IsFinal;
            }
        }

        /// <summary>
        ///     Gets the list of items contained within this scheme.
        ///     <p />
        ///     <b>NOTE</b>The list is a copy so modify the returned set will not
        ///     be reflected in the IItemSchemeObject instance
        /// </summary>
        //// TODO Use ReadOnlyCollection<T> to avoid copying the list.
        public IList<ICode> Items
        {
            get
            {
                return this._decorated.Items.OrderBy(code => code.HasAnnotationType("CORDER") ? int.Parse(code.GetAnnotationsByType("CORDER").First().Id) : 0).ToArray();
            }
        }

        /// <summary>
        ///     Gets the maintainable parent, by recurring up the parent tree to find
        ///     If this is a maintainable then it will return a reference to itself.
        /// </summary>
        /// <value> </value>
        public IMaintainableObject MaintainableParent
        {
            get
            {
                return this._decorated.MaintainableParent;
            }
        }

        /// <summary>
        ///     Gets a representation of itself in a @object which can be modified, modifications to the mutable @object
        ///     are not reflected in the instance of the IMaintainableObject.
        /// </summary>
        /// <value> </value>
        public ICodelistMutableObject MutableInstance
        {
            get
            {
                return this._decorated.MutableInstance;
            }
        }

        /// <summary>
        ///     Gets the name in the default locale
        /// </summary>
        /// <value> </value>
        public string Name
        {
            get
            {
                return this._decorated.Name;
            }
        }

        /// <summary>
        ///     Gets a list of names for this component - will return an empty list if no Names exist.
        ///     <p />
        ///     <b>NOTE:</b>The list is a copy so modifying the returned list will not
        ///     be reflected in the IIdentifiableObject instance
        /// </summary>
        /// <value> first locale value it finds or null if there are none </value>
        public IList<ITextTypeWrapper> Names
        {
            get
            {
                return this._decorated.Names;
            }
        }

        /// <summary>
        ///     Gets the parent that this SdmxObject belongs to.
        ///     If this is a Maintainable Object, then there will be no parent to return, so will return a value of null
        /// </summary>
        /// <value> </value>
        public ISdmxStructure Parent
        {
            get
            {
                return this._decorated.Parent;
            }
        }

        /// <summary>
        ///   Gets a value indicating whether the codelist is only reporting a subset of the codes.
        ///     <p />
        ///     Partial codelists are used for dissemination purposes only not for reporting updates.
        /// </summary>
        /// <value> </value>
        public bool Partial
        {
            get
            {
                return this._decorated.Partial;
            }
        }

        /// <summary>
        ///     Gets the serviceURL attribute indicates the Uri of an SDMX SOAP web service from which the details of the object can be retrieved.
        ///     Note that this can be a registry or and SDMX structural metadata repository,
        ///     as they both implement that same web service interface.
        ///     Optional.
        /// </summary>
        /// <value> </value>
        public Uri ServiceUrl
        {
            get
            {
                return this._decorated.ServiceUrl;
            }
        }

        /// <summary>
        ///     Gets or sets the start date of this maintainable artifact, returns null if there is no startDate
        ///     <p />
        /// </summary>
        /// <value> </value>
        public ISdmxDate StartDate
        {
            get
            {
                return this._decorated.StartDate;
            }
            set
            {
                this._decorated.StartDate = value;
            }
        }

        /// <summary>
        ///     Gets the structure type of this component.
        /// </summary>
        /// <value> </value>
        public SdmxStructureType StructureType
        {
            get
            {
                return this._decorated.StructureType;
            }
        }

        /// <summary>
        ///     Gets the structureURL attribute indicates the Uri of a SDMX-ML structure message
        ///     (in the same version as the source document) in which the externally referenced object is contained.
        ///     Note that this my be a Uri of an SDMX <c>RESTful</c> web service which will return the referenced object.
        ///     Optional.
        /// </summary>
        /// <value> </value>
        public Uri StructureUrl
        {
            get
            {
                return this._decorated.StructureUrl;
            }
        }

        /// <summary>
        ///     Gets the URI for this component, returns null if there is no URI.
        ///     <p />
        ///     URI describes where additional information can be found for this component, this is guaranteed to return
        ///     a value if the structure is a <c>IMaintainableObject</c> and isExternalReference is true
        /// </summary>
        /// <value> </value>
        public Uri Uri
        {
            get
            {
                return this._decorated.Uri;
            }
        }

        /// <summary>
        ///     Gets the URN for this component.  The URN is unique to this instance and is a computable generated value based on
        ///     other attributes set within the component.
        /// </summary>
        /// <value> </value>
        public Uri Urn
        {
            get
            {
                return this._decorated.Urn;
            }
        }

        /// <summary>
        ///     Gets the version of this maintainable artifact, default version is 1.0
        ///     <p />
        ///     Version is a integer value with period '.' separators between integers, for example 1.2.3.19
        /// </summary>
        /// <value> </value>
        public string Version
        {
            get
            {
                return this._decorated.Version;
            }
        }
    }
}