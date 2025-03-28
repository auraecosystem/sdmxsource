# Table of Contents

- [Preface](#preface)
- [What this guide covers](#what-this-guide-covers)
- [Who this guide is for](#who-this-guide-is-for)
- [What this guide does not cover](#what-this-guide-does-not-cover)
- [Supporting Code](#supporting-code)
- [Anatomy of the SdmxSource Framework](#anatomy-of-the-sdmxsource-framework)
- [SdmxSource Java porting](#sdmxsource-java-porting)
- [SDMX Common API Java to .Net replication](#sdmx-common-api-java-to-net-replication)
- [SdmxSource, a Streaming Framework](#sdmxsource,-a-streaming-framework)
- [SdmxSource and the SDMX Information model](#sdmxsource-and-the-sdmx-information-model)
- [Identifying a Structure](#identifying-a-structure)
- [Referencing Structures in SdmxSource](#referencing-structures-in-sdmxsource)
- [Cross References in SdmxSource](#cross-references-in-sdmxsource)
- [Introduction to the Use Case](#introduction-to-the-use-case)
- [Chapter 1 - Creating Structures](#chapter-1---creating-structures)
- [Import Required Dependencies](#import-required-dependencies)
- [SdmxSource Domain Objects](#sdmxsource-domain-objects)
- [Creating SDMX Structures: Step 1 - Create Agency](#creating-sdmx-structures:-step-1---create-agency)
- [Creating SDMX Structures: Step 2 - Create code lists](#creating-sdmx-structures:-step-2---create-code-lists)
- [Creating SDMX Structures: Step 3 - Create Concept Scheme](#creating-sdmx-structures:-step-3---create-concept-scheme)
- [Example Usage](#example-usage)
- [Writing a SDMX 3.0.0 Dataset](#writing-a-sdmx-300-dataset)
- [Writing different formats with `IDataWriterManager`](#writing-different-formats-with-`idatawritermanager`)
- [Writing a *Cross Sectional* Dataset](#writing-a-*cross-sectional*-dataset)
- [Writing a flat dataset](#writing-a-flat-dataset)
- [Chapter 4 - Reading Data](#chapter-4---reading-data)
- [Chapter 5 - Building a Dissemination Framework](#chapter-5---building-a-dissemination-framework)
- [TODO: Write content on creating and Webservice](#todo:-write-content-on-creating-and-webservice)
- [Chapter 6 - Plugging in a Registry](#chapter-6---plugging-in-a-registry)
- [Chapter 7 - Plugging in a Database](#chapter-7---plugging-in-a-database)
- [Chapter 8 - Plugging in Custom Output Formats](#chapter-8---plugging-in-custom-output-formats)
- [The output plugin part of the SdmxSource framework works off three interfaces:](#the-output-plugin-part-of-the-sdmxsource-framework-works-off-three-interfaces:)
- [To create a new plugin format:](#to-create-a-new-plugin-format:)
  - [Showing the implementation of the `IStructureFormat`.](#showing-the-implementation-of-the-`istructureformat`)
- [Chapter 9 - Plugging in Custom Input Formats](#chapter-9---plugging-in-custom-input-formats)
  - [Plugging in a Custom Structure Input Format](#plugging-in-a-custom-structure-input-format)
  - [Plugging in a Custom Data Input Format](#plugging-in-a-custom-data-input-format)
- [Chapter 10 - SdmxSource Model Coverage Level .Net Implementation](#chapter-10---sdmxsource-model-coverage-level-net-implementation)
  - [SDMX 3.0.0 Coverage](#sdmx-300-coverage)
  - [Previous versions of SDMX coverage](#previous-versions-of-sdmx-coverage)
  - [V2.1 Data readers and writers](#v21-data-readers-and-writers)
- [Chapter 11 - How to build a REST query](#chapter-11---how-to-build-a-rest-query)
- [Chapter 12 – Putting it all together examples](#chapter-12-–-putting-it-all-together-examples)
  - [Reading structural metadata from the database and writing it to a file.](#reading-structural-metadata-from-the-database-and-writing-it-to-a-file)
- [Step 1: Creating an implementation of the `ICommonSdmxObjectRetrievalManager` interface](#step-1:-creating-an-implementation-of-the-`icommonsdmxobjectretrievalmanager`-interface)
  - [Remark:](#remark:)
  - [Implementing the interface called `ICommonSdmxObjectRetrievalManager` with the new class `DatabaseRetrievalManager`.](#implementing-the-interface-called-`icommonsdmxobjectretrievalmanager`-with-the-new-class-`databaseretrievalmanager`)
      - [C# Implementation:](#c#-implementation:)
    - [Example:](#example:)
  - [Step 2. Implementing ICommonSdmxObjectRetrievalManager GetMaintainables method](#step-2-implementing-icommonsdmxobjectretrievalmanager-getmaintainables-method)
  - [Implementation of the method](#implementation-of-the-method)
  - [Step 3. Retrieving codelists from database](#step-3-retrieving-codelists-from-database)
- [Method: `PopulateNameDescription`](#method:-`populatenamedescription`)
- [Method: `PopulateAnnotation`](#method:-`populateannotation`)
- [Step 9. Build the immutable object container](#step-9-build-the-immutable-object-container)
- [Step 10. Create an instance of the IStructureWriterManager](#step-10-create-an-instance-of-the-istructurewritermanager)
- [Step 11. Create a SdmxStructureFormat instance with StructureOutputFormat SdmxV21StructureDocument](#step-11-create-a-sdmxstructureformat-instance-with-structureoutputformat-sdmxv21structuredocument)
- [Step 12. Create a SdmxStructureFormat instance with StructureOutputFormat SdmxV2StructureDocument](#step-12-create-a-sdmxstructureformat-instance-with-structureoutputformat-sdmxv2structuredocument)
- [Step 13. Write to the SDMX v2.1 structure file](#step-13-write-to-the-sdmx-v21-structure-file)
- [Step 13 (continued). Write to the SDMX v2.1 structure file](#step-13-continued-write-to-the-sdmx-v21-structure-file)
- [Step 14. Write to the SDMX v2.0 structure file](#step-14-write-to-the-sdmx-v20-structure-file)
- [Step 15: Run!](#step-15:-run!)
- [SampleDataWriter Class](#sampledatawriter-class)
- [Steps for Writing Sample Data](#steps-for-writing-sample-data)
- [Step 2: Creating a class `ReadingStructuresFromStream`](#step-2:-creating-a-class-`readingstructuresfromstream`)
- [Primary vs Measures](#primary-vs-measures)
  - [Implementation Detail](#implementation-detail)
- [Hierarchy](#hierarchy)
- [isFinal vs SDMX 3.0.0 Unstable Versions](#isfinal-vs-sdmx-300-unstable-versions)
  - [Example](#example)

# Programmers’ Guide for .NET

---

## Preface

SdmxSource is a .NET framework providing a rich API based on the SDMX Information model, and common use cases.  The SDMX information model is a very powerful model for describing statistical data and related metadata, especially in the context of aggregated statistics.  Standardizing the way any multidimensional statistical dataset can be described makes the life of a programmer very simple when it comes to data processing and data (and metadata) visualization.  The programmer can write a single block of code to visualize data, and this block of code will be able to visualize any data that conforms to the SDMX Information model.  The same is true for any other data processing task, for example data validation, data exchange, data cleaning, and so on. SDMX is great for code reuse, and by having an open source project, it enables code sharing.

When people think about SDMX they typically think about the XML as XML is a way to represent the information that is being exchanged.  XML is a very powerful representation for information exchange as it is both platform and machine independent.  This enables an organization to exchange information with another organization without coupling themselves to a particular technology, or software platform.  This is why XML is the language of the Internet (HTML is XML!).  SDMX defines a set of schemas, which are effectively the rules which define how the XML must look, and what is valid and what is not valid.  This set of rules, allows the receiving organization to know exactly how to process a message.  Although XML is a very powerful mechanism for information exchange, once the information is received, it needs to be processed, and this is where SdmxSource comes in.  SdmxSource provides a .NET API which allows developers to work at an object level.  This enables developers to make use of Object Oriented paradigms, such as inheritance, immutability, polymorphism, decoupling, and so on.  SdmxSource enables the developer to work with information, without having to learn, or care about the XML.  SdmxSource does not even enforce the information being read or written is XML, as it allows for other information formats to be plugged in as required.

A very powerful model for information exchange is web services.  A web service enables an organization to expose information via a URL.  There are many types of web service; one of the simplest is known as the RESTful web service.  This allows a user to create a query via the URL itself.  Putting the query within the URL can be seen on the Google website.  When the user performs a search, the search parameters are placed into the URL of the browser.  When the Google servers receive this URL, they are able to determine the user’s search parameters and respond accordingly.

![Figure 1 showing how running a Google search places the search parameters onto the URL, acting as a REST query](figures/figure1.png)

SDMX defines various rules for creating a RESTful query for both data, and metadata.  These rules can be found in the Web Service Guidelines document on the sdmx.org website.  As mentioned previously, the exchange format for SDMX is XML, which is platform independent.  So an SDMX RESTful web service enables a user to retrieve XML information from a URL.  The user does not know, or need to know what technology sits behind the URL.  They do not even need to know if the data comes from a database, file, or an in-memory location.  Implementing SDMX web services enables organizations to share their data externally, by allowing customers to directly query for and retrieve their data.  The organization sharing the data can change any internal infrastructure as they wish, without breaking the client’s ability to retrieve their data, as long as they keep the web service contract in place.  This paradigm for data retrieval is very powerful because it decouples the data consumer from the data providers technology stack.  Because of this reason, it is also a favored approach for internal data dissemination.

In this document we will create an SDMX compliant web service, on top of an existing database, with very little effort required, and more importantly without having to learn XML!  This guide has been designed to build up the software system over a number of chapters in order to cover various aspects of the framework.  The final part of this document describes how to plug in other non-SDMX data formats for dissemination.

## What this guide covers

**Anatomy of the SdmxSource Framework**: This introductory section discusses the conventions, design patterns, and building blocks of the SdmxSource .NET framework.  It pertains to the SdmsSource.NET v0.6.0 which is based on SdmxSource.Java v1.1.4b release.

**Dissemination Use Case**: This section introduces the use case we are going to cover in the following chapters of this guide.  

**Chapter 0, SdmxSource implementation- state of art** provides a detailed overview of which modules were implemented and the level of coverage of the SDMX-IM 

**Chapter 1, Creating Structures** covers how to use the SdmxSource framework to create structural metadata, which includes Codelists, Concepts, and Data Structure Definitions.  The structural metadata will then be written to a file in various flavors of SDMX.

**Chapter 2, Reading Structures** covers how to use the SdmxSource framework to read structural metadata from a file location.  It demonstrates how the framework decouples the user from the underlying XML and version of SDMX. 

**Chapter 3, Writing Data** covers how to use the SdmxSource framework to write datasets.  It demonstrates how to use the DataWriter paradigm to author data without having to worry about the output format.  This chapter writes datasets in various formats to files on the file system.

**Chapter 4, Reading Data** covers how to use the SdmxSource framework to read datasets.  It demonstrates how to use the DataReader paradigm, which enables the programmer to read data in a consistent way, regardless of the underlying data format.  It also covers data transformation, and validation. However this part is not ported from the SdmxSource Java framework.

**Chapter 5, Building the web service framework** involves building a web application that provides web services on top of the data and structure files created in the previous chapters. This chapter demonstrates how the software code is decoupled from the actual datasource, with the subsequent chapters showing how new datasource or output formats can be plugged in, without modifying any .NET code written in this chapter. 

**Chapter 6, plugging in a Registry** shows how the structure file can be replaced with an SdmxRegistry web service, or indeed any SDMX structure web service.  This chapter demonstrates how different implementations of the same interface can be plugged in, with service code changes required.  

**Chapter 7, plugging in a Database** shows how the data file can be replaced with a database enabling data to come back directly from a live datasource.  This chapter demonstrates how different implementations of the same interface can be plugged in, with no service code changes required.

**Chapter 8, adding new structure output formats** shows how different output formats can be plugged into the framework.  This chapter enables a user to retrieve a codelist as a CSV file, without changing any code from chapter 5. Currently this is not supported by the SdmxSource.NET framework.

**Chapter 9, adding new data output formats** shows how to create a new data output formats and how to plug it into the framework.  This chapter enables a user to retrieve a data in a HTML table, and as CSV, without changing any code from chapter 5. Currently this is not supported by the SdmxSource.NET framework.

**Chapter 13, Error handling** shows how to get human readable errors.

---

## Who this guide is for

This guide that is intended for .NET developers therefore familiarity with .Net Framework is assumed.  It is also assumed that the SdmxSource online Getting Started Guide has been read and followed.  A familiarity with SDMX is also beneficial.

---

## What this guide does not cover

This guide does not teach SDMX, .NET, or C#. There are various online resources available for each of these subject areas, including:

- <http://sdmx.org>
- <http://en.wikipedia.org/wiki/C_Sharp_%28programming_language%29>
- <http://en.wikipedia.org/wiki/.NET_Framework>

---

## Supporting Code

This guide includes many code snippets, which are taken from the supporting project. However other code snippets are under construction. All can be found at SdmxSource.Net package under:

src\sdmxsource.net\GuideTests

## Anatomy of the SdmxSource Framework

The SdmxSource framework comprises of a number of .NET modules that are distributed as NuGet packages. Each module has a specific purpose, and there is a naming convention, which is consistent for all modules, allowing a developer to easily lean how to use a new module.  The modules are:

| Module Name             | Module Purpose                                                                 |
|-------------------------|--------------------------------------------------------------------------------|
| SdmxApi                 | This module contains all the Interfaces that form the SDMX common architecture.|
| SdmxObjects             | Contains the SdmxSource domain objects, based on the SDMX Information model.  Includes SdmxObjects, and ObjectsBase |
| SdmxStructureParser     | Processes structural metadata to build SdmxBeans. Can output SDMX from SdmxObjects |
| SdmxDataParser          | Creates DataWriters/Readers |
| SdmxEdiParser           | Processes Edi Data writing/reading |
| SdmxQueryBuilder        | Builds Data Queries for web services |
| SdmxStructureRetrieval  | Contains useful implementations of Interfaces defined in SdmxApi for retrieving structural metadata |
| SdmxSourceUtil          | Utility module |
| SdmxCore                | SDMX 3.0.0 Compliant structural metadata parsers and writers and utility classes ported from java sdmx-core library. |

---

The .NET package conventions used for each module are as follows:

| Package name | Package Purpose |
|--------------|-----------------|
| Manager      | This is the entry point for all modules.  The Manager classes are responsible for performing the high level work.  They typically delegate the work to Engines, Factories, and Builders. |
| Engine       | This package contains the worker classes.  Engines are responsible for doing a package of work. |
| Factory      | Factories are used to allow developers to plug in their own modules.  Managers typically search for Factories when trying to perform a unit of work.  Factories are typically used to obtain Engines. |
| Builder      | Classes in this package build an Object from another Object (or many Objects). |
| Model        | Contains Domain Object.  With the exception of SdmxApi, these domain objects are typically only used internally in the module. |
| Util         | Contains utility classes. |

---

The main NuGet packages of SdmxSource .NET are the following:

| NuGet Package name                     | Module Name            |
|----------------------------------------|-------------------------|
| Estat.SdmxSource.SdmxAPI               | SdmxAPI                 |
| Estat.SdmxSource.SdmxDataParser        | SdmxDataParser          |
| Estat.SdmxSource.SdmxEdiParser         | SdmxEditParser          |
| Estat.SdmxSource.SdmxObjects           | SdmxObjects             |
| Estat.SdmxSource.SdmxQueryBuilder      | SdmxQueryBuilder        |
| Estat.SdmxSource.SdmxSourceUtil        | SdmxSourceUtil          |
| Estat.SdmxSource.SdmxStructureParser   | SdmxStructureParser     |
| Estat.SdmxSource.SdmxStructureRetrieval| SdmxStructureRetrieval  |

## SdmxSource Java porting

SdmxSource.NET is a port from its Java counterpart. However since there is not a one-to-one correspondence between the two platforms constructs some parts were ported in a different manner. The naming conventions have been changed to follow C#. For instance “I” is used in the beginning of all the interface names, Object is used instead of Beans (i.e. a J2EE term) that is used for the Sdmx artefacts.

Moreover, since Java enums are more powerful than their C# counterparts — i.e., besides the enums, it is a class that can include methods and extra data per enum value — using an ordinary enum and a class that wraps it and provides the extra features solves this issue in C#. The naming convention for this is “Name” vs. “NameEnumType” for the ordinary enum (e.g. `SdmxSchema` and `SdmxSchemaEnumType`).

Also the “Core” suffix is used for the Sdmx Artefacts interface implementation (e.g. the `ICodelistObject` implementation is `CodelistObjectCore` instead of `CodelistBean` and `CodelistBeanImpl` in Java.

---

## SDMX Common API Java to .Net replication

| Feature                                  | Mapping | Java Master version         | .NET                      |
|------------------------------------------|---------|------------------------------|---------------------------|
| Interfaces*                              | ✓       |                              |                           |
| Projects                                 | ✓       | pom.xml (Maven)              | .csproj (Visual Studio)   |
| Classes                                  | ✓       | .java                        | .cs                       |
| Library                                  | ✓       | .jar                         | .dll                      |
| Methods (including in/out parameters)    | ✓       |                              |                           |
| Implementation of API spec               | ✗       |                              |                           |
| Interface constants                      | ✗       | Interface constants          | Additional static classes |
| Code syntax                              | ✗       |                              |                           |
| ↳ Enumerations                           | ✗       | java.lang.Enum               | C# enum + class           |
| ↳ Properties                             | ✗       | getters/setters              | properties                |
| ↳ XML binding                            | ✗       | XMLBeans                     | Linq2XSD                  |
| ↳ Covariance                             | ✗       | relaxed                      | stricter                  |

## SdmxSource, a Streaming Framework

SdmxSource was built to stream information.  This means that the framework does not mandate that all the information for a message is held in memory at once.  In reality the implementation classes for SdmxSource do hold structures in memory, as they are typically small.  Data is not held in memory as it is typically large.  In order to allow SdmxSource to stream, the framework makes use of two interfaces: IReadableDataLocation and IWriteableDataLocation.  These Interfaces were designed to allow a programmer to be able to obtain new copies of Stream for reading and writing without having to worry about where the underlying data is being held.  There is more than one implementation depending on what suits best the client needs.  The default implementations make use of memory and the file system; however these implementations do not have to be used.

## SdmxSource and the SDMX Information model

The SDMX Information Model is a UML model of classes, attributes, and relationships between SDMX structure and data artefacts.

The SdmxSource domain Objects are known as SdmxObjects and the architecture of these follows that of the SDMX Information Model.  Figure 2 below shows the main part of the SdmxObject hierarchy, with every SdmxBean sub-classing the Interface SdmxObject.

![Figure 2 – Main part of the SdmxObject hierarchy](figures/figure2.png)

The main Interfaces to take note of are the MaintainableObject and the IdentifiableObject. A MaintainableObject is a structure which is maintained in a structure repository, for example a Code list is Maintainable, as it can be added, modified, and deleted. A Code is not maintainable, as it lives inside a Codelist, and is therefore maintained at the level of the Codelist (in order to delete a code, one must resave the entire codelist, minus the code to be removed). A Code, however, is Identifiable, which means it can be uniquely identified by a number of parameters. As a Maintainable structure subclasses an Identifiable structure, a Maintainable is also Identifiable, meaning it can be identified in an SDMX system. An Identifiable must either be a Maintainable, or live inside a Maintainable. A codelist is a Maintainable, a code is not a maintainable, but it lives inside a Codelist. In this way, it is possible to ask any Identifiable who its’ parent is.

Each SdmxObject is an immutable Object. This means once an Object has been created it cannot be modified. The immutable nature of the SdmxObjects means that a user can be sure of the Object’s validity and that the object will never change to an invalid state. We can create SdmxObjects if we have an SDMX-ML message that defines structures. If this is the case we could use the StructureParser to process the XML and build our SdmxObjects. In this document, we currently do not have any SDMX files to process, so we shall create some SdmxObjects programmatically. In order to create beans programmatically we first have to create the SdmxObjects mutable counterparty, known as the MutableObjects. The sole purpose of the MutableObjects is to allow creation of an SdmxObject.

No validation is performed on the MutableObject at any stage, so it is a dangerous object to pass around a software system. It is only when the Immutable SdmxObject is created that the structure is validated. MutableObjects should not be trusted or used to pass around a software system.


## Identifying a Structure

Every Identifiable structure has a URN (Uniform Resource Name) which is a persistent, location independent, unique identifier for resources. The URN can be constructed from the information on the structure. It is made up of a number of parts, which are as follows:

The structure type (e.g. Code)  
The id of the maintenance agency for the structure (e.g. SDMX)  
The id of the maintainable (e.g. CL_FREQ)  
The id of the identifiable structure, including any identifiable parent ids. Note, this is not required if the URN is for a maintainable structure.

Example URN for a Category Scheme:

![Figure 3 – Example URN for a Category Scheme](figures/Example_URN_for_a_Category_Scheme.png)

Example URN for a Category within the Scheme :

![Figure 4 – Example URN for a Category within the Scheme](figures/Example_URN_for_a_Category_within_the_Scheme.png)

Note that the last two ids (1.1) are used to identify the Category within the scheme. The Category this URN is referencing is a child of a Category with id ‘1’, its id being also ‘1’.

## Referencing Structures in SdmxSource

SdmxSource makes use of the fact that all structures can be uniquely identified using only a small number of identifiers. It provides a single structure, called the IStructureReference to identify any Identifiable structure in a system. The IStructureReference can be used to uniquely identify a single structure or a number of structures if any of the parameters are left null. As an example to identify the SDMXStatMatDomains category scheme, the reference would look like the following:

```csharp
IStructureReference reference = new StructureReferenceImpl(
                "SDMX",  
                "SDMXStatMatDomainsWD1",  
                "1.0",  
                SdmxStructureEnumType.CategoryScheme);
```

As can be seen above, the agency id, id, version, and structure type are all passed into the constructor as a parameter. An equally valid way to construct the same reference is to pass in the URN of your requested structure:

```csharp
Uri urn = new Uri("urn:sdmx:org.sdmx.infomodel.categoryscheme.CategoryScheme=SDMX:SDMXStatSubMatDomainsWD1(1.0)");  
IStructureReference reference = new StructureReferenceImpl(urn);
```
To identify a structure that is a child of a maintainable, such as a category, which lives inside the above scheme, then the URN approach can be used, or alternatively you could use parameters:

```csharp
IStructureReference reference = new StructureReferenceImpl(
                "SDMX",
                "SDMXStatMatDomainsWD1",
                "1.0",
                SdmxStructureEnumType.Category,
				"1",   // Parent category id
				"1");  // Target category id
```
To reference all codelists that are maintained by SDMX, the following approach can be used:

```csharp
IStructureReference reference = new StructureReferenceImpl("SDMX", null, null, SdmxStructureEnumType.CodeList);
```

## Cross References in SdmxSource

The SDMX Information model provides a lot of reuse by allowing structures to reference other structures. In this way, a single Codelist may be used by many Data Structure Definitions (DSDs), as each DSD will reference the same Codelist. These references are all of type IStructureReference, as described in the previous section. However they are a more specialized type (i.e. they inherit from this Interface) known as an ICrossReference. ICrossReference is exactly the same as a IStructureReference apart from 2 key concepts; firstly the documentation states that the reference uniquely identifies a single structure; secondly it is possible to ask the ICrossReference who its’ owner is (i.e. who is doing the referencing).

## Introduction to the Use Case

This guide aims to teach the major aspects of the SdmxSource framework.

Before we can disseminate data, we need to know what type of data we would like to describe. To keep the guide simple, we’ll replicate an existing data source. We can find existing datasets easily by typing into Google ‘population France’ and you will notice the first search result is a graph showing the population of France over time.

![Figure 5 – showing the result of performing a Google search for ‘population France’ ](figures/population_France.png)

The data originates from the World Bank, but after reading the disclaimer, one might assume that this data does not come directly from the World Bank’s database. This assumption would be based on the disclaimer noting that the data is not guaranteed to be up to date. If this were the case, then this would require Google to periodically obtain the data, and host it on their servers. The ‘SDMX dream’ was to allow data consumers to go straight to the data source to get the data in a standardized fashion. The way to realize the dream is to host an SDMX web service on the data source, allowing users to directly query it over the web.

Clicking on the graph provided by Google navigates the user to a web page, which shows the same graph along with more controls. The user can manipulate the information on the graph by selecting more countries, and even change the indicator, which is currently ‘Population’. Next figure shows the graph for ‘population France’ against the population of ‘Europe and Central Asia’. It also shows how the user can change the indicator.

![Figure 6 – the result of clicking the Google graph that resulted from a search for ‘population France’ ](figures/result_population_France.png)

The goal of this programmers guide is to walk through the steps required to understand the SdmxSource framework, with the end result being a .NET Web application which hosts an SDMX Web Service on top of a Database. The guide will then demonstrate how the above information can be replicated using SDMX, getting the same information in real time, directly from the data provider.

## Chapter 1 - Creating Structures

SDMX Structures fall into one of a few categories: structures that are used to describe data; structures used to describe an organization; structures used to describe the flow of data; structures used to categorize data; and more complex structures such as those describing statistical processes. As we will require some SDMX structures to describe our data, we will use the SdmxSource framework to author these, and save them to a file. The structures created in this chapter will allow us to later query for, and visualize the data. The Structures covered in this chapter are:

- Agency  
- Concepts  
- Codelists  
- DataStructures  
- Dataflows  

We will design our data with 3 dimensions: Indicator; Country; and Time. In order to describe the data to an application, we need to create an SDMX structure called a Data Structure Definition (DSD), which will contain the 3 dimensions. The Indicator and Country dimensions will reference SDMX codelists, which are used to define the list of allowable values for the dimension.

## Import Required Dependencies

The first step is to import the relevant SdmxSource modules in order to create SdmxObjects and write them to a file. In this case we require the `SdmxStructureParser`, and all its dependencies.

- Open the **Dependencies** on your project  
- Right click and then **Manage NuGet Packages**  
- Go to the **Browse** tab and search for `"sdmxsource"` and you will get a list of the packages of SDMX Source  
- Choose the package that you need (for example, the package needed for reading/writing structures is `estat.sdmxsource.sdmxstructureparser`)  
- You are good to go

![Figure 7 – SDMX Source NuGet packages ](figures/packages.png)

## SdmxSource Domain Objects

SdmxSource provides .NET Objects, which map to the SDMX Information model. These domain Objects are called `ISdmxObjects`. Each `ISdmxObject` is an immutable Object. This means once an Object has been created it cannot be modified. The immutable nature of the `ISdmxObjects` means that a user can be sure of the Object’s validity and that the object will never change to an invalid state. We can create `ISdmxObjects` if we have an SDMX message that defines structures. If this was the case we could use the `StructureParser` to process the message. Currently we do not have any SDMX to process, so we shall create the `ISdmxObjects` programmatically. In order to create objects programmatically we first have to create the `ISdmxObjects` mutable counterparty, known as the `IMutableObjects`. The sole purpose of the `IMutableObjects` is to allow creation of an `ISdmxObject`. No validation is performed on the `IMutableObject` at any stage, so it is a dangerous object to pass around a software system. It is only when the Immutable `ISdmxObject` is created that the structure is validated. `IMutableObjects` should not be trusted or used to pass around a software system.

In short there are two types of model objects in SDMX Source, mutable (that can be modified by code) and immutable (that are read only). We create a mutable object and from that we create an immutable one. This is an example for a SDMX 3.0.0 ValueList.

```csharp
ValueListMutableObject mutable = new ValueListMutableCore();
mutable.AgencyId = "TEST";
mutable.Id = "TEST";
mutable.AddName("en", "TEST");

var values = new List<string>() { "£ Pound", "$ Dollar", "% Percent", "& Ampersand" };

foreach (string codeId in values) {
    IValueItemMutableObject item = new ValueItemMutableCore();
    string[] split = codeId.Split(" ", 2);
    string codeName = codeId.Length > 1 ? split[1] : codeId + "~name";
    item.AddName("en", codeName);
    item.Id = split[0];
    mutable.AddItem(item);
}

return (IValueListObject)mutable.ImmutableInstance;
```

## Creating SDMX Structures: Step 1 - Create Agency

The first structure we need is an Agency. The purpose of an Agency is to maintain SDMX structures. All the structures that we create will be maintained by the Agency we define in this step. Creating a new Agency is a little different to how one would create all the other structures. To create an Agency we use the static method `AgencySchemeCore.CreateDefaultScheme()`. This method to create a default scheme is provided for convenience as the Default Agency Scheme has fixed values for id, version, and agencyid, and also contains a default agency with id ‘SDMX’. After we create the mutable object, we add our Agency with id of ‘SDMXSOURCE’ and name of ‘Sdmx Source’. We then return the Immutable Instance, which is the point at which our structure is validated.

```csharp
public IAgencyScheme buildAgencyScheme() {
    IAgencyScheme defScheme = AgencySchemeCore.CreateDefaultScheme();
    IAgencySchemeMutableObject mutableDefScheme = defScheme.MutableInstance;

    mutableDefScheme.CreateItem("SDMXSOURCE", "Sdmx Source");
    return mutableDefScheme.ImmutableInstance;
}
```

## Creating SDMX Structures: Step 2 - Create code lists

Two code lists are required for our Data Structure, the Country code list and Indicator code list. The Country code list will contain 3 countries. The Indicator code list will contain 6 indicators, and additionally it will define a simple hierarchy. You will notice we have used the SDMX convention of prefixing the id with ‘CL_’. Both code lists have been given a Version of 1.0. Although in the code we have explicitly stated the version, as 1.0 is the default version it would not make a difference if it was left unspecified. The Agency we are using to maintain both code lists is ‘SDMXSOURCE’, created in step 1.

```csharp
public ICodelistObject buildCountryCodelist() {
    ICodelistMutableObject codelistMutable = new CodelistMutableCore();
    codelistMutable.AgencyId = "SDMXSOURCE";
    codelistMutable.Id = "CL_COUNTRY";
    codelistMutable.Version = "1.0";
    codelistMutable.AddName("en", "Country");

    codelistMutable.CreateItem("UK", "United Kingdom");
    codelistMutable.CreateItem("FR", "France");
    codelistMutable.CreateItem("DE", "Germany");

    return codelistMutable.ImmutableInstance;
}
```
```csharp
public ICodelistObject buildIndicatorCodelist() {
    ICodelistMutableObject codelistMutable = new CodelistMutableCore();
    codelistMutable.AgencyId = "SDMXSOURCE";
    codelistMutable.Id = "CL_INDICATOR";
    codelistMutable.Version = "1.0";
    codelistMutable.AddName("en", "World Development Indicators");

    ICodeMutableObject code;
    codelistMutable.CreateItem("E", "Environment");
    code = codelistMutable.CreateItem("E_A", "Agriculture land");
    code.ParentCode = "E";
    code = codelistMutable.CreateItem("E_P", "Population");
    code.ParentCode = "E";

    codelistMutable.CreateItem("H", "HEALTH");
    code = codelistMutable.CreateItem("H_B", "Birth Rate");
    code.ParentCode = "H";
    code = codelistMutable.CreateItem("H_C", "Children (0-14) living with HIV");
    code.ParentCode = "H";

    return codelistMutable.ImmutableInstance;
}
```

## Creating SDMX Structures: Step 3 - Create Concept Scheme

The Concept is a very atomic structure in SDMX. It is a structure that is referenced in order to give other structures a semantic, or meaning. In our use case our concepts will be referenced by the data structure’s dimensions in order to provide them with a semantic meaning. Although concepts are very atomic, they are actually maintained in a scheme, in the same way that codes are maintained in a code list. In order to create our concepts, we need to create a concept scheme. The concept scheme will have a concept for each dimension, including time. Additionally we require a concept for the phenomenon that is being observed (for which we are showing values). In this case, the phenomenon being observed depends on the indicator so we will use the SDMX convention of using a generic concept for observation value ‘OBS_VALUE’.

The creation of a concept scheme with 4 concepts

```csharp
public IConceptSchemeObject buildConceptScheme() {
    IConceptSchemeMutableObject conceptSchemeMutable = new ConceptSchemeMutableCore();
    conceptSchemeMutable.AgencyId = "SDMXSOURCE";
    conceptSchemeMutable.Id = "CONCEPTS";
    conceptSchemeMutable.Version = "1.0";
    conceptSchemeMutable.AddName("en", "Web Service Concepts");

    conceptSchemeMutable.CreateItem("COUNTRY", "Country");
    conceptSchemeMutable.CreateItem("INDICATOR", "World Developement Indicators");
    conceptSchemeMutable.CreateItem("TIME", "Time");
    conceptSchemeMutable.CreateItem("OBS_VALUE", "Observation Value");

    return conceptSchemeMutable.ImmutableInstance;
}
```
# Creating SDMX Structures: Step 4 - Create Data Structure Definition

All the structures we have created up to this point are required to build the DSD. The DSD describes our data that we wish to create and disseminate, in terms of its dimensionality and coding schemes. The DSD references the code lists and concepts that we have created in previous steps. 

The following code creates our DSD, and returns the Immutable instance. It is important to note, that during the creation of the Immutable instance, the DSD is validated to determine that the structure is complete, and does not contain any missing references, and illegal constructs. The structures that are cross-referenced by the DSD are not checked to exist at this stage.

```csharp
public IDataStructureObject buildDataStructure() {
    IDataStructureMutableObject dsd = new DataStructureMutableCore();
    dsd.AgencyId = "SDMXSOURCE";
    dsd.Id = "WDI";
    dsd.AddName("en", "World Development Indicators");

    dsd.AddDimension(createConceptReference("COUNTRY"), createCodelistReference("CL_COUNTRY"));
    dsd.AddDimension(createConceptReference("INDICATOR"), createCodelistReference("CL_INDICATOR"));
    IDataStructureMutableObject timeDim = dsd.AddDimension(createConceptReference("TIME"), null);
    timeDim.TimeDimension = true;

    dsd.AddPrimaryMeasure(createConceptReference("OBS_VALUE"));

    return dsd.ImmutableInstance;
}

private IStructureReference createCodelistReference(String id) {
    return new StructureReferenceImpl("SDMXSOURCE", id, "1.0", SdmxStructureEnumType.CodeList);
}

private IStructureReference createConceptReference(string id) {
    return new StructureReferenceImpl("SDMXSOURCE", "CONCEPTS", "1.0", SdmxStructureEnumType.Concept, id);
}
```

In the above code, it can be seen how a DSD requires the same information as in the previous examples (`agencyId`, `id`, and `name`). This is true of any top-level structure (which is any structure that subclasses `IMaintainableObject`). 

The DSD we specified contains dimensions and a primary measure, collectively these structures are known as ‘Components’ and both extend the Interface `IComponent`. An `IComponent` must reference a concept, in order to give it a meaning, and can optionally reference a code list in order to restrict the allowable values for the component. If the component is uncoded, the range and types of allowed values can be defined by providing an `ITextFormat`.

# Reference Structure in SdmxSource

As can be seen by the `IDataStructureObject`, structures in SDMX can cross-reference other structures. They do this because they use the information obtained from other structures. Dimensions are very good examples of this, they cross-reference code lists and concepts. The code lists and concepts may even belong to a different Agency, and may even exist in a separate repository. The code list itself does not contain any information about the cross-reference; this is held on the structure that is doing the reference. This allows for structures to be referenced zero to many times from other structures. It is important to note that code lists and concepts can be referenced from other structure types, for example a Metadata Structure Definition, Hierarchical Codelist, Process, and so on.  

All cross-references are described in exactly the same way in SdmxSource, regardless of the structure that is making the reference, and what structure is being referenced. It is possible to uniquely identify any Maintainable Structure in SDMX from just four identifiers: Structure Type (codelist/concept scheme/etc.); agency id; id; and version. Once the Maintainable is identified, it is then possible to identify an object within the Maintainable (for example the code in the code list of the concept in a concept scheme). These are known as Identifiable objects. The information required to identify the Identifiable are the structure type (code) and the id. As Identifiables can be hierarchical, for example a Category can contain sub-categories; this Identifiable reference can contain child references.  

SdmxSource defines a generic object that can be used to reference any Maintainable/Identifiable in the system. This object is called the `IStructureReference`. An `IStructureReference` can be used to query for many structures, not just a single structure. This is achieved by wildcarding some or all of the reference parameters. A wildcard is the absence of information (null).  

You will notice that the Immutable `IDimension` (which extends `IComponent`) has a `ICrossReference` used to reference a concept. `ICrossReference` is still a specialized type of reference, as it subclasses `IStructureReference`. The documentation states that an `ICrossReference` has all reference parameters present (no wildcarding), and the interface also provides the means to determine who owns the `ICrossReference`. This means it is possible for a user to ask the `ICrossReference` who it belongs to: in this case, it will be the `IDimension`.

# Creating SDMX Structures: Step 5 - Create a Dataflow

The last step in structure creation is the dataflow. This is the structure to which a dataset belongs and conforms to. In SDMX, there can be many dataflows for a single DSD. Additionally, a dataflow may be constrained to only use subsets of the code lists referenced from the DSD. 

In this method, we’ll do something slightly different and pass in the data structure that is being referenced, along with the id and name of the Dataflow. This way, the method is slightly more generic and simplifies the creation of multiple `IDataflow` objects from the same `IDataStructure` objects.

```csharp
/// <summary>
/// Builds a dataflow that references a dsd
/// </summary>
/// <param name="id">
/// the id of the dataflow
/// </param>
/// <param name="name">
/// the english name of the dataflow
/// </param>
/// <param name="dsd">
/// the data structure that is being referenced by the dsd.
/// </param>
/// <returns>
/// the newly created dataflow.
/// </returns>

public IDataflowObject buildDataflow(string id, String name, IDataStructureObject dsd) {
    IDataflowMutableObject dataflow = new DataflowMutableCore();
    dataflow.AgencyId = "SDMXSOURCE";
    dataflow.Id = id;
    dataflow.AddName("en", name);

    dataflow.DataStructureRef = dsd.AsReference;  // Sets the Data Structure reference

    return dataflow.ImmutableInstance;
}
```
# Writing SDMX to a SDMX-ML 2.1 Structure file

Now that we have all of our methods for building our structure artefacts, all we have to do is write the contents to a file. We will do this in a variety of formats, just to show how the SdmxObjects are independent of SDMX version.

The first step is to create a generic class for writing. This puts together the structures built in the previous code excerpt and writes them.

```csharp
public class SdmxFileWriter
{
    private StructuresCreator structuresCreator;
    private IStructureWritingManager sw;

    public SdmxFileWriter()
    {
        structuresCreator = new StructuresCreator();
        sw = new StructureWritingManager();
    }

    public void writeStructureToFile(IStructureFormat outputFormat, Stream outputStream)
    {
        SdmxObjects sdmxObjects = new SdmxObjectsImpl();
        
        sdmxObjects.AddAgencyScheme(structuresCreator.buildAgencyScheme());
        sdmxObjects.AddCodelist(structuresCreator.buildCountryCodelist());
        sdmxObjects.AddCodelist(structuresCreator.buildIndicatorCodelist());
        sdmxObjects.AddConceptScheme(structuresCreator.buildConceptScheme());
        
        IDataStructureObject dsd = structuresCreator.buildDataStructure();
        sdmxObjects.AddDataStructure(dsd);
        sdmxObjects.AddDataflow(structuresCreator.buildDataflow("DF_WDI", "World Development Indicators", dsd));
        
        sw.WriteStructures(sdmxObjects, outputFormat, outputStream);
    }
}
```
# SdmxFileWriter Class Explanation

The `SdmxFileWriter` class uses the `StructuresCreator` class that defines all the previous builder methods for creating the structures for this sample. The built structure objects are added into an `ISdmxObjects`, which is a utility class from the SdmxSource framework for grouping all structures into a single container. Then it uses an `IStructureWritingManager` to write the structures to the given stream. 

Notice how this Interface does not mandate that the output format is SDMX and it does not require the output location to be a file.

The public method of the `SdmxFileWriter` requires only the format and stream to be written to.

## Example Usage

The following code shows how this generic class can be used:

```csharp
public class ChapterWritingStructures
{
    public ChapterWritingStructures()
    {
    }

    public static void Main(string[] args)
    {
        SdmxFileWriter fileWriter = new SdmxFileWriter();

        // create the IStructureFormat from a standard Sdmx StructureOutputFormat
        StructureOutputFormat soFormat =
            StructureOutputFormat.GetFromEnum(StructureOutputFormatEnumType.SdmxV21StructureDocument);
        IStructureFormat outputFormat = new SdmxStructureFormat(soFormat);

        // create the output file
        FileStream outputStream = new FileStream("output/structures.xml", FileMode.Create);

        // write the structures to the output file
        fileWriter.writeStructureToFile(outputFormat, outputStream);
    }
}

```

# Main Class Explanation

This is the code in the **Main class**, which is responsible for creating the output file and specifying the output format. This information is then passed to an `SdmxFileWriter`, which obtains the structures and writes them to the file.

Note that the `IStructureFormat` is a wrapper to SDMX format types. This way, it is left open to extend the writing to other non-standard formats.

Congratulations, you have just written your first **SDMX Structure file** using **SdmxSource**!

# Writing SDMX in Other Structure Format Files

Very similar to SDMX-ML 2.1 output, the main difference is the format option used.

# Table 1: Structure Formats

This table provides the SDMX formats, their corresponding `StructureOutputFormat` enumeration items, and the SDMX version compliance.

| SDMX Format         | Structure Output Format enumeration item (StructureOutputFormatEnumType) | SDMX version compliancy |
|---------------------|-------------------------------------------------------------------------|-------------------------|
| SDMX-ML 3.0.0       | SdmxV3StructureDocument                                                 | 3.0.0                   |
| SDMX-JSON 2.0.0     | JsonV20                                                                  | 3.0.0                   |
| SDMX-ML 2.1         | SdmxV21StructureDocument                                                | 2.1                     |
| SDMX-JSON 1.0.0     | JsonV10                                                                  | 2.1                     |
| SDMX-ML 2.0         | SdmxV2StructureDocument                                                 | 2.0                     |
| SDMX-ML 2.0 (Registry) | SdmxV2RegistrySubmitDocument, SdmxV2RegistryQueryResponseDocument      | 2.0                     |

# Writing Structure in SDMX-ML 3.0.0 Format

Below is a code example showing how to write in **SDMX-ML 3.0.0 format**:

```csharp
public void TestWritingStructures()
{
    // create the IStructureFormat from a standard Sdmx StructureOutputFormat
    StructureOutputFormat format = StructureOutputFormat.GetFromEnum(StructureOutputFormatEnumType.SdmxV3StructureDocument);
    IStructureFormat outputFormat = new SdmxStructureFormat(format);

    // create the output file
    using (var outputStream = new FileStream("structures.xml", FileMode.Create))
    {
        SdmxObjects sdmxObjects = new SdmxObjectsImpl();
        IDataStructureObject dsd = this.creator.BuildDataStructure();
        sdmxObjects.AddDataStructure(dsd);
        sdmxObjects.AddDataflow(this.creator.BuildDataflow("DF_WDI", "World Development Indicators", dsd));

        var structureManager = new StructureWriterManager();
        structureManager.WriteStructures(sdmxObjects, outputFormat, outputStream);
    }
}
```

# Chapter 0 

SdmxSource implementation- state of art provides a detailed overview of which modules were implemented and the level of coverage of the SDMX-IM  

# Chapter 1 Recap

- **Domain Objects** in SdmxSource are known as **SdmxBeans**.

- **SdmxObjects** are **Immutable**, but can be created and edited using the **MutableBeans**.

- **SdmxObjects** are **SDMX version independent**.

- **IStructureReference** is a structure that can be used to reference zero to many structures through generic reference parameters of: 
  - Structure Type
  - Agency Id
  - Id
  - Version
  - Possibly Child Structure Type, and Child Id.

- **ICrossReference** is an **IStructureReference** which is guaranteed to reference a single structure as wildcarding is not allowed.

- The **IStructureWriterManager** can be used to write structures to an output stream in a requested format.

# Chapter 2 - Reading Structures

In the previous chapter, we created an SDMX Structure file. We are now going to read in the same file and create the `SdmxObjects`. The class for reading the structures follows. The dependencies for this demo project will be the same as in Chapter 1.

```csharp
internal class ReadingStructures
{
    private readonly IStructureParsingManager _structureParsingManager;
    private readonly IReadableDataLocationFactory _dataLocationFactory;

    public ReadingStructures()
    {
        this._structureParsingManager = new StructureParsingManager();
        this._dataLocationFactory = new ReadableDataLocationFactory();
    }

    public void ReadStructures(FileInfo structureFile)
    {
        IStructureWorkspace workspace;
        using (IReadableDataLocation rdl = this._dataLocationFactory.GetReadableDataLocation(structureFile))
        {
            workspace = this._structureParsingManager.ParseStructures(rdl);
        }

        ISdmxObjects sdmxObjects = workspace.GetStructureObjects(false);
        ISet<IMaintainableObject> maintainable = sdmxObjects.GetAllMaintainables();
        foreach (IMaintainableObject m in maintainable)
        {
            Console.WriteLine(m.Urn);
            Console.WriteLine("{0} - {1}", m.StructureType.StructureType, m.Name);
            Console.WriteLine("~~~~~~~~");
        }
    }
}
```

The above block of code shows how to parse a structure file. The `StructureParsingManager` does not need to be told what type of data it is reading; it will determine this itself. This means that it does not matter what format the data was saved in from Chapter 1, the above code will not change. This includes SDMX 2.0, SDMX 2.1, and SDMX 3.0.0 formats.

It is important to note that the `IStructureParsingManager` does not take a **File** or a **Stream** as an argument, but rather an **IReadableDataLocation**. The `IReadableDataLocation` is an SdmxSource interface that can be used to wrap a file or stream of data. The `IReadableDataLocationFactory` factory can be used to construct an `IReadableDataLocation`. The contract is that the implementation must always provide a new stream on request. This allows many processes to inspect the information without advancing the stream, which would prevent further processes from looking back down the stream.

The actual parsing of the file and creation of the structures is performed on line 36. The remaining code in this method is there to simply output information to the console (shown below).

![Figure 17: Showing the output to the console](figures/console_output.png)

An `IStructureWorkspace` object is the result of parsing a structure file. The `IStructureWorkspace` is intended to be a transitory object: it is used to obtain the `SdmxObjects` information and then thrown away. The purpose of the `IStructureWorkspace` is to provide the ability to obtain information resulting from the structure parse process. For example, if any cross-references were resolved that were external to the file provided, then these structures can be obtained separately from the structures that were in the file. Header information can be requested.

Currently, parsing SDMX-JSON 2.0.0 Structure files requires a slightly different approach, it uses the `SdmxJsonStructureReaderManagerV2` class to parse and generate the `ISdmxObjects`. Below is an example:

```csharp
var fileInfo = new FileInfo("TestFiles/structures.json");
IReadableDataLocation rdl = new ReadableDataLocationTmp(fileInfo);
ISdmxObjects sdmxBeans = SdmxJsonStructureReaderManagerV2.Instance.ReadJson(rdl, new InMemoryRetrievalManager());

Assert.IsNotNull(sdmxBeans);
Assert.AreEqual(sdmxBeans.GetAllMaintainables().Count(), 2);
```

# Reading Structures from a Stream

In case we have to read the structure messages from a stream, the `IReadableDataLocationFactory` can be used to return an `IReadableDataLocation`.

```csharp
using (IReadableDataLocation rdl = this._dataLocationFactory.GetReadableDataLocation(stream)) 
```

# Resolving References

The `IStructureParsingManager` can be asked to resolve references while parsing; this ensures all cross-referenced structures of the parsed message exist. This can be seen in the example below:

```csharp
1. public class ResolveStructures
2. {
3.     private readonly IStructureParsingManager _structureParsingManager;
4.     private readonly IReadableDataLocationFactory _dataLocationFactory;
5. 
6.     public ResolveStructures()
7.     {
8.         this._structureParsingManager = new StructureParsingManager();
9.         this._dataLocationFactory = new ReadableDataLocationFactory();
10.     }
11. 
12.     public void Resolve(FileInfo codelistsConceptsFile, FileInfo dsdFile)
13.     {
14.         ISdmxObjectRetrievalManager retManager;
15.         using (IReadableDataLocation codelistsRdl = this._dataLocationFactory.GetReadableDataLocation(codelistsConceptsFile))
16.         {
17.             retManager = new InMemoryRetrievalManager(codelistsRdl, this._structureParsingManager, null);
18.         }
19.         Console.WriteLine("In memory objects built!");
20. 
21.         IStructureWorkspace workspace;
22.         using (IReadableDataLocation dsdRdl = this._dataLocationFactory.GetReadableDataLocation(dsdFile))
23.         {
24.             ResolutionSettings settings = new ResolutionSettings(ResolveExternalSettings.Resolve, ResolveCrossReferences.ResolveExcludeAgencies);
25.             workspace = this._structureParsingManager.ParseStructures(dsdRdl, settings, retManager);
26.         }
27. 
28.         ISdmxObjects sdmxObjects = workspace.GetStructureObjects(true);
29.         ISet<IMaintainableObject> maintainables = sdmxObjects.GetAllMaintainables();
30.         foreach (IMaintainableObject m in maintainables)
31.         {
32.             Console.WriteLine(m.Urn);
33.             Console.WriteLine("{0} - {1}", m.StructureType.StructureType, m.Name);
34.             Console.WriteLine("~~~~~~~~");
35.         }
36.     }
37. }
```

The example above parses a file setting ‘resolve references’ to `ResolveExcludeAgencies` (line 24). The file parsed contains a data structure and a dataflow; it does not contain any code lists or concepts. However, line 17 creates an implementation of a very powerful and important interface in the SdmxSource framework, the `ISdmxObjectRetrievalManager`. This interface allows applications to retrieve structures without caring where the structures come from (in memory, database, or web service).

The in-memory implementation uses the `IStructureParsingManager` internally to parse the document supplied in the constructor, holding the resulting `SdmxObjects` in memory. This `ISdmxObjectRetrievalManager` is then passed to the `IStructureParsingManager`’s `ParseStructures(..)` method (line 25).

The `IStructureParsingManager` uses the `ISdmxObjectRetrievalManager` to look up any `SdmxObjects` that are cross-referenced from the structures in the parsed document but are not actually present in the parsed document. Therefore, at the end, the `IStructureWorkspace` will also contain the referenced `Codelists` and `ConceptSchemes`.

# Chapter 3 - Writing Data

Now that we have a data structure definition, created in Chapter 1, and we can read the data structure into our system (Chapter 2), we can think about writing a dataset that conforms to it. First, we need to set the dependencies. Compared to the previous chapters, the **nuget** package `Estat.SdmxSource.SdmxDataParser` dependency is added. All dependencies are automatically added.

![Dependencies required for writing data files.](figures/datawriter.png)

Once we have the `SdmxDataParser` dependency, we can easily create some sample data using the `IDataWriterEngine`. The `IDataWriterEngine` is an Interface, which defines methods for writing series values and observation values. The user of the Interface does not need to be concerned with the output format or output location. The following code snippet shows how to create an `IDataWriterEngine` based on a required output format, in this case **StructureSpecific version 2.1** (the framework calls this "Compact", which is the SDMX version 2.0 terminology for this data format).

```csharp
public class WritingData
{
    private readonly IReadableDataLocationFactory _dataLocationFactory = new ReadableDataLocationFactory();
    private readonly IStructureParsingManager _parsingManager = new StructureParsingManager();
    private readonly IDataWriterManager _dataWriterManager = new DataWriterManager();
    private readonly SampleDataWriter _sampleDataWriter = new SampleDataWriter();

    public void WriteData(FileInfo structureFile) {
        DataFormat dataFormat = new SdmxDataFormat(DataType.GetFromEnum(DataEnumType.Compact21));
        using (Stream fileOutputStream = GetFileOutputStream())
        using (IDataWriterEngine compactWriter = this._dataWriterManager.GetDataWriterEngine(dataFormat, fileOutputStream))
        {
            ISdmxObjectRetrievalManager retrievalManager;
            using (IReadableDataLocation structureRdl = this._dataLocationFactory.GetReadableDataLocation(structureFile)) {
                retrievalManager = new InMemoryRetrievalManager(structureRdl, this._parsingManager, null);
            }

            string agencyId = "SDMXSOURCE";
            string version = MaintainableObject.DefaultVersion; // 1.0

            IMaintainableRefObject dsdRef = new MaintainableRefObjectImpl(agencyId, "DSD_ID", version);
            IMaintainableRefObject flowRef = new MaintainableRefObjectImpl(agencyId, "DF_ID", version);

            IDataStructureObject dsd = retrievalManager.GetMaintainableObject<IDataStructureObject>(dsdRef);
            IDataflowObject dataflow = retrievalManager.GetMaintainableObject<IDataflowObject>(flowRef);

            this._sampleDataWriter.writeSampleData(dsd, dataflow, compactWriter);
        }
    }
}
```

It should be noted that the above code snippet introduces another concept, the `IMaintainableRefObject` interface. The `IMaintainableRefObject` is used to reference structures that extend the `IMaintainableObject` interface. The `IMaintainableRefObject` defines the agency ID, the ID of the maintainable structure, and the version of the maintainable structure. We do not need to define the type of structure (e.g. Dataflow) as this is defined by the method signature `getDataflow(..)`. After obtaining our `IDataWriterEngine`, and the `IDataStructureBean` that we wish to create data for, we can write the dataset. This is shown in the code snippet below.

```csharp
public class SampleDataWriter
{
    public SampleDataWriter()
    {
    }

    public void writeSampleData(IDataStructureObject dsd, IDataflowObject dataflow, IDataWriterEngine dwe) {
        dwe.StartDataset(dataflow, dsd, null);

        dwe.StartSeries();
        dwe.WriteSeriesKeyValue("COUNTRY", "UK");
        dwe.WriteSeriesKeyValue("INDICATOR", "E_P");
        dwe.WriteObservation("2000", "18.22");
        dwe.WriteObservation("2000-02", "17.63");

        dwe.StartSeries();
        dwe.WriteSeriesKeyValue("COUNTRY", "FR");
        dwe.WriteSeriesKeyValue("INDICATOR", "E_P");
        dwe.WriteObservation("2000", "22.22");
        dwe.WriteObservation("2000-03", "15.63");

        dwe.Close();
    }
}
```

In the above code, the `IDataWriterEngine` is used to author 1 dataset, containing 2 series, with each series containing 2 observations. StartSeries() starts the dataset, the dataflow argument is optional, and the last argument is the `DatasetHeaderBean`, which is also optional. The `IDatasetHeaderBean` is required when creating cross-sectional. As can be noted from the above method, there is no mention of output format, as the method itself does not know (or need to know) what the output format it. The caller of this method can quite easily pass in any implementation of the `IDataWriterEngine`, including a custom one which does not output SDMX.

It is also important to note that the various implementations of the `IDataWriterEngine` provided by SdmxSource will not validate the input against the rules defined by the `IDataStructureObject`, so it is possible to create invalid datasets.

Showing the SDMX data set written as a result of using the DataWriterEngine
```xml
<?xml version="1.0" encoding="utf-8"?>
<message:CompactData xmlns:message="http://www.sdmx.org/resources/sdmxml/schemas/v2_1/message"
    xmlns="urn:sdmx:org.sdmx.infomodel.data:structure=SDMXSOURCE:WDI(1.0):ObsLevelDim:TIME_PERIOD"
    xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
    xsi:schemaLocation="http://www.sdmx.org/resources/sdmxml/schemas/v2_1/message SDMXMessage.xsd">

    <message:Header>
        <message:ID>635018977823603151</message:ID>
        <message:Test>false</message:Test>
        <message:Prepared>2013-04-18T16:04:32</message:Prepared>
        <message:Sender id="ESTAT"/>
        <message:Structure structureID="SDMXSOURCE_WDI_1_0"
            namespace="urn:sdmx:org.sdmx.infomodel.datastructure=SDMXSOURCE:WDI(1.0):ObsLevelDim:TIME_PERIOD"
            dimensionAtObservation="TIME_PERIOD">
            <common:Structure xmlns:common="http://www.sdmx.org/resources/sdmxml/schemas/v2_1/common">
                <Ref agencyID="SDMXSOURCE" id="WDI" version="1.0" />
            </common:Structure>
        </message:Structure>
    </message:Header>

    <message:DataSet ss:dataScope="DataStructure" xsi:type="ns1:DataSetType" ss:structureRef="SDMXSOURCE_WDI_1_0"
        xmlns:ss="http://www.sdmx.org/resources/sdmxml/schemas/v2_1/data/structurespecific">

        <Series COUNTRY="UK" INDICATOR="E_P"> ///Series 1
            <Obs TIME_PERIOD="2000" OBS_VALUE="18.22"/>
            <Obs TIME_PERIOD="2000-02" OBS_VALUE="17.63"/>
        </Series>

        <Series COUNTRY="FR" INDICATOR="E_P"> ///Series 2
            <Obs TIME_PERIOD="2000" OBS_VALUE="22.22"/>
            <Obs TIME_PERIOD="2000-03" OBS_VALUE="15.63"/>
        </Series>

    </message:DataSet>
</message:CompactData>
```

## Writing a SDMX 3.0.0 Dataset

Two new methods have been added to the interface `IDataWriterEngine`, the `WriteComplexAttributeValue`, `WriteComplexMeasureValue` that allow for writing complex values.

**Writing complex value (SDMX 3.0.0 formats only)**

```csharp
List<IComplexNodeValue> complexNodes1 = new List<IComplexNodeValue>();
complexNodes1.Add(new ComplexNodeValue(typeof(string), "2.3", null));
complexNodes1.Add(new ComplexNodeValue(typeof(string), "NaN", null));
complexNodes1.Add(new ComplexNodeValue(typeof(string), null, null));
var obsKeyValue1 = new KeyValueImpl("MEASURE_1", complexNodes1);
dataWriter.WriteComplexMeasureValue(obsKeyValue1);

var obsConfValues = new List<IComplexNodeValue>
{
    new ComplexNodeValue(typeof(string), "N"),
    new ComplexNodeValue(typeof(string), "C"),
    new ComplexNodeValue(typeof(string), "R")
};
var obsConfKeyValue = new KeyValueImpl("OBS_CONF", obsConfValues);
dataWriter.WriteComplexAttributeValue(obsConfKeyValue);

```
produces
```xml
<Series FREQ="R" REF_AREA="FR" ADJUSTMENT="N" STS_INDICATOR="PROD" STS_ACTIVITY="N03030" STS_INSTITUTION="1" STS_BASE_YEAR="2000" TIME_FORMAT="P1Y">
  <Obs TIME_PERIOD="2002-M01" MEASURE_2="123.456">
    <Value>NaN</Value>
    <Value>2.3</Value>
    <Value xsi:nil="true" xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"/>
  </Obs>
  <Obs TIME_PERIOD="2005-M03" MEASURE_2="123.456">
    <Value>3000</Value>
    <Comp OBS_CONF="OBS_CONFType">
      <Value>N</Value>
      <Value>C</Value>
      <Value>R</Value>
    </Comp>
  </Obs>
</Series>
```

Also, a new method was introduced to write measures, WriteMeasureValue

```csharp
dataWriter.WriteMeasureValue("MEASURE_2", "123.456");
dataWriter.WriteMeasureValue("MEASURE_1", "34.567");
```

```xml
<Series FREQ="R" REF_AREA="FR" ADJUSTMENT="N" STS_INDICATOR="PROD" STS_ACTIVITY="N03030" STS_INSTITUTION="1" STS_BASE_YEAR="2000" TIME_FORMAT="P1Y"
        TIME_PERIOD="2002-M01" MEASURE_2="123.456" MEASURE_1="34.567"/>
```

## Writing different formats with `IDataWriterManager`

The `SdmxSource` provides a format agnostic, as much as possible, programming interface for writing datasets. This can be achieved using the `IDataWriterManager` and the format-specific `IDataFormat` implementation optionally with a specific `DataType`.

**Table 2 – Data formats**

| SDMX Format                               | Data Format implementation and DataType (`IDataFormat`)                                      | SDMX version compliancy |
|-------------------------------------------|-----------------------------------------------------------------------------------------------|--------------------------|
| SDMX-ML *StructureSpecific* Data 3.0.0     | `SdmxDataFormatCore(DataEnumType.Compact30)`                                                  | 3.0.0                    |
| SDMX-JSON Data 2.0.0                       | `SdmxJsonDataFormat(DataEnumType.Json20)`                                                     | 3.0.0                    |
| SDMX-CSV Data 2.0.0                        | `SdmxCsvDataFormat(DataEnumType.Csvv20)`                                                      | 3.0.0                    |
| SDMX-ML *StructureSpecific* Data 2.1       | `SdmxDataFormatCore(DataEnumType.Compact21)`                                                  | 2.1                      |
| SDMX-ML Generic Data 2.1                   | `SdmxDataFormatCore(DataEnumType.Generic21)`                                                  | 2.1                      |
| SDMX-JSON Data 1.0.0                       | `SdmxJsonDataFormat(DataEnumType.Json10)`                                                     | 2.1                      |
| SDMX-ML *CompactData* 2.0                  | `SdmxDataFormatCore(DataEnumType.Compact20)`                                                  | 2.0                      |
| SDMX-ML *GenericData* 2.0                  | `SdmxDataFormatCore(DataEnumType.Generic20)`                                                  | 2.0                      |
| SDMX-ML *CrossSectionalData* 2.0           | `SdmxDataFormatCore(DataEnumType.CrossSectional20)`                                           | 2.0                      |
| SDMX-EDI (GESMES/TS)                       | `SdmxDataFormatCore(DataEnumType.EdiTs)`                                                      | EDI (pre-SDMX)           |

Below is a snippet of an existing test that demonstrates the use of the same code across multiple formats: XML formats and EDI.

```csharp
[TestCase(DataEnumType.Compact20)]
[TestCase(DataEnumType.Compact21)]
[TestCase(DataEnumType.Compact30)]
[TestCase(DataEnumType.Generic20)]
[TestCase(DataEnumType.Generic21)]
[TestCase(DataEnumType.EdiTs)]
public void TestDataWriterEngine(DataEnumType format)
{
    string outfile = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}.xml", format);
    DataType fromEnum = DataType.GetFromEnum(format);
    var objects = GetSdmxObjects("tests/v21/Structure/test-sdmxv2.1-ESTAT+STS+2.0.xml");
    IDataStructureObject dataStructureObject = objects.DataStructures.First();
    dynamic series = BuildSeries(objects);
    var dataWriterManager = new DataWriterManager();
    using (Stream writer = File.Create(outfile))
    {
        using (IDataWriterEngine dataWriter = dataWriterManager
            .GetDataWriterEngine(new SdmxDataFormatCore(fromEnum, writer)))
        {
            var header = GetHeader(dataStructureObject);
            dataWriter.WriteHeader(header);

            dataWriter.StartDataset(null, dataStructureObject, null);
        }
    }
}
```

Some formats require additional information, for example SDMX-JSON needs the requested language(s) and the code and concept names. SDMX-CSV needs also the delimiter, whether to show names and the reported components.

**Selecting a SDMX-CSV 2.0.0 writer**

```csharp
public IDataWriterEngine GetCsvWriter(ISdmxObjects structureObjects, Stream writer)
{
    var reportedComponents = new List<string>()
    {
        "ADJUSTMENT","STS_INDICATOR","DATASET_ATTRIBUTE","FREQ","REF_AREA","MEASURE_1","MEASURE_2","OBS_VALUE","OBS_CONF",
        "STS_ACTIVITY","STS_INSTITUTION","STS_BASE_YEAR","DECIMALS","COMPILATION","TIME_FORMAT","AVAILABILITY"
    };

    var dataType = DataType.GetFromEnum(DataEnumType.Csvv20);
    var csvOptions = new CsvOptions(delimited: true) { CsvLabels = CsvLabels.GetFromEnum(CsvLabelsEnumType.Id) };
    var preferredLanguageTranslator = new PreferredLanguageTranslator(
        new List<CultureInfo>()
        {
            CultureInfo.GetCultureInfo("it"),
            CultureInfo.GetCultureInfo("fr"),
            CultureInfo.GetCultureInfo("en")
        },
        new List<CultureInfo>()
        {
            CultureInfo.GetCultureInfo("fr"),
            CultureInfo.GetCultureInfo("en")
        }
    );

    var csvFormat = new SdmxCsvDataFormat(
        new InMemorySdmxSuperObjectRetrievalManager(new SuperObjectsBuilder(), structureObjects),
        csvOptions,
        dataType,
        preferredLanguageTranslator,
        new InMemoryRetrievalManager(structureObjects)
    );

    return new DataWriterManager(new SdmxCsvDataWriterFactory()).GetDataWriterEngine(csvFormat, writer);
}
```

**Selecting a SDMX-JSON 2.0.0 writer**

```csharp
var preferredLanguageTranslator = new BestMatchLanguageTranslator(
    new List<CultureInfo>() { CultureInfo.GetCultureInfo("it-IT"), CultureInfo.GetCultureInfo("fr"), CultureInfo.GetCultureInfo("en-US") },
    sdmxObjects,
    CultureInfo.GetCultureInfo("en")
);

var dataType = DataType.GetFromEnum(DataEnumType.Json20);

var sdmxJsonFormat = new SdmxJsonDataFormat(
    new InMemorySdmxSuperObjectRetrievalManager(new SuperObjectsBuilder(), sdmxObjects),
    dataType,
    preferredLanguageTranslator,
    new InMemoryRetrievalManager(sdmxObjects)
);

using (Stream writer = File.Create(fileName))
using (IDataWriterEngine dataWriter = dataWriterManager.GetDataWriterEngine(sdmxJsonFormat, writer))
{
    // write logic
}
```

## Writing a *Cross Sectional* Dataset

*Note: this section refers to cross sectional as understood by SDMX version 2.1, not 2.0. To create a 2.0 Cross Sectional output, use an implementation of* `ICrossSectionalWriterEngine`, *e.g.* `CrossSectionalWriterEngine`.

A cross-sectional, or non-time-series dataset can be written by defining the dimension that is being iterated over for each observation in the series. A time-series dataset iterates `time`, and is the default value. To change to a different dimension, for example `Country`, the dataset header must first be created. The dataset header is then passed to the `StartDataset(..)` method, and the information is written to the header of the dataset message. This is shown in the example below:

**Setting header information on the dataset**

```csharp
IDatasetStructureReference dsRef = new DatasetStructureReferenceCore("Test", dsd.AsReference, null, null, "COUNTRY");
IDatasetHeader header = new DatasetHeaderCore("DS12345", DatasetActionEnumType.Information, dsRef);
writerEngine
```

**Writing the observation values for each country, time becomes part of the series key**

```csharp
writerEngine.StartSeries();
writerEngine.WriteSeriesKeyValue("INDICATOR", "E_P");
writerEngine.WriteSeriesKeyValue(DimensionObject.TimeDimensionFixedId, "2000");
writerEngine.WriteObservation("UK", "18.22");
writerEngine.WriteObservation("FR", "22.22");

writerEngine.StartSeries();
writerEngine.WriteSeriesKeyValue("INDICATOR", "E_P");
string date = DateUtil.FormatDate(DateTime.Now, TimeFormatEnumType.Week);
writerEngine.WriteSeriesKeyValue(DimensionObject.TimeDimensionFixedId, date);
writerEngine.WriteObservation("UK", "17.63");
writerEngine.WriteObservation("FR", "15.53");
```

The above example introduces another useful class in the SdmxSource framework, the `DateUtil` class. This can be used to format Java `Date`s as `String`s in the given time format. It can also be used to parse a string date into a .NET `DateTime`. This class is required as we are now writing the `DateTime` to the series key, and the `WriteSeriesKeyValue(..)` method only accepts a string.

The output for the above code can be seen below. Notice on line 10, the dimension at observation is set to `Country`, and the line above the namespace has changed to reflect this.

```xml
<?xml version="1.0" encoding="utf-8"?>                        <!-- line 1 -->
<message:StructureSpecificData xmlns:message="http://www.sdmx.org/resources/sdmxml/schemas/v2_1/message"
    xmlns:ns1="urn:sdmx:org.sdmx.infomodel.datastructure">    <!-- line 2 -->

    <message:Header>                                          <!-- line 3 -->
        <message:ID>IDIREGTS67I363341444000</message:ID>      <!-- line 4 -->
        <message:Test>false</message:Test>                    <!-- line 5 -->
        <message:Prepared>2013-06-13T17:52:14</message:Prepared> <!-- line 6 -->
        <message:Sender id="ESTAT"/>                          <!-- line 7 -->
        <message:Structure structureID="SDMXSOURCE_WDI_1_0"   <!-- line 8 -->
            namespace="urn:sdmx:org.sdmx.infomodel.datastructure.DataStructure=SDMXSOURCE:WDI(1.0):ObsLevelDim:COUNTRY"
            dimensionAtObservation="COUNTRY">                 <!-- line 10 -->
            <common:Structure xmlns:common="http://www.sdmx.org/resources/sdmxml/schemas/v2_1/common"> <!-- line 11 -->
                <Ref agencyID="SDMXSOURCE" id="WDI" version="1.0" /> <!-- line 12 -->
            </common:Structure>                               <!-- line 13 -->
        </message:Structure>                                  <!-- line 14 -->
    </message:Header>                                         <!-- line 15 -->

    <message:DataSet ss:dataScope="DataStructure" xsi:type="ns1:DataSetType" ss:structureRef="SDMXSOURCE_WDI_1_0"
        xmlns:ss="http://www.sdmx.org/resources/sdmxml/schemas/v2_1/data/structurespecific"> <!-- line 17 -->

        <Series INDICATOR="E_P" TIME_PERIOD="2000">           <!-- line 18 -->
            <Obs COUNTRY="UK" OBS_VALUE="18.22"/>             <!-- line 19 -->
            <Obs COUNTRY="FR" OBS_VALUE="22.22"/>             <!-- line 20 -->
        </Series>                                             <!-- line 21 -->

        <Series INDICATOR="E_P" TIME_PERIOD="2005-W20">       <!-- line 22 -->
            <Obs COUNTRY="UK" OBS_VALUE="17.63"/>             <!-- line 23 -->
            <Obs COUNTRY="FR" OBS_VALUE="15.53"/>             <!-- line 24 -->
        </Series>                                             <!-- line 25 -->

    </message:DataSet>                                        <!-- line 26 -->
</message:StructureSpecificData>                              <!-- line 27 -->
```

## Writing a flat dataset

In SDMX version 2.1 it is possible to write data sets that do not have any series explicitly defined in the XML. The dataset is essentially ‘flattened’ so unlike the standard output, where there is a series containing observations, there are no series, but each observation describes the series key and series attributes. To write a flat dataset, the dimension at observation must be set to `AllDimensions`. It then does not matter what is written as a series key, and what is written as an observation, it all gets written at the level of the observation. The code sample below shows the first series writing countries at the observation level, and the second series writing the indicator.

Notice the difference between the previous `WriteObservation(...)` method and the following. Flat datasets require the caller to specify the dimension id, whereas this is not required for standard datasets.

**Writing a flat dataset**

```csharp
IDatasetStructureReference dsRef = new DatasetStructureReferenceCore("Test", dsd.AsReference, null, null, DatasetStructureReference.AllDimensions);
IDatasetHeader header = new DatasetHeaderCore("DS12345", DatasetActionEnumType.Information, dsRef);
writerEngine.StartDataset(dataflowObject, dsd, header);

writerEngine.StartSeries();
writerEngine.WriteSeriesKeyValue("INDICATOR", "E_P");
writerEngine.WriteSeriesKeyValue(DimensionObject.TimeDimensionFixedId, "2000");
writerEngine.WriteObservation("COUNTRY", "UK", "18.22");
writerEngine.WriteObservation("COUNTRY", "FR", "22.22");

writerEngine.StartSeries();
writerEngine.WriteSeriesKeyValue("INDICATOR", "E_P");
string date = DateUtil.FormatDate(DateTime.Now, TimeFormatEnumType.Week);
writerEngine.WriteSeriesKeyValue(DimensionObject.TimeDimensionFixedId, date);
writerEngine.WriteObservation("COUNTRY", "UK", "17.63");
writerEngine.WriteObservation("COUNTRY", "FR", "15.53");
```

## Chapter 4 - Reading Data

SdmxSource provides an `IDataReaderEngine` Interface to read data, decoupling the application code from the underlying data format. This is the same paradigm to that which is used to write data in the SdmxSource framework. The `IDataReaderEngine` allows the user to walk through the series and observations of a dataset, processing each part as they wish. This iterative approach to reading information lends itself to information streaming, and this is exactly what the SdmxSource framework does, meaning there is no limit to the size of dataset read. In the same way that the `IDataWriterEngine` does not validate the data written, the `IDataReaderEngine` does not validate the data on read.

The following block of code shows how the `IDataReaderManager` is used to obtain the relevant `IDataReaderEngine` and how the `IDataReaderEngine` is then used to iterate through the dataset.

```csharp
private void ReadData(FileInfo structureFile, FileInfo dataFile)
{
    // Parse Structures into ISdmxObjects and build a SdmxBeanRetrievalManager
    IStructureWorkspace workspace;
    using (IReadableDataLocation rdl = this._rdlFactory.GetReadableDataLocation(structureFile))
    {
        workspace = this._structureParsingManager.ParseStructures(rdl);
    }

    ISdmxObjects beans = workspace.GetStructureObjects(false);
    ISdmxObjectRetrievalManager retrievalManager = new InMemoryRetrievalManager(beans);

    // Get the DataLocation, and from this: the DataReaderEngine
    using (IReadableDataLocation dataLocation = this._rdlFactory.GetReadableDataLocation(dataFile))
    using (IDataReaderEngine dre = this._dataReaderManager.GetDataReaderEngine(dataLocation, retrievalManager))
    {
        while (dre.MoveNextDataset())
        {
            IDataStructureObject dsd = dre.DataStructure;
            Console.WriteLine(dsd.Name);

            while (dre.MoveNextKeyable())
            {
                IKeyable currentKey = dre.CurrentKey;
                Console.WriteLine(currentKey);

                while (dre.MoveNextObservation())
                {
                    IObservation obs = dre.CurrentObservation;
                    Console.WriteLine(obs);
                }
            }
        }
    }
}
```

Showing the output from reading the dataset

![Showing the output from reading the dataset](figures/output_from_reading_the_dataset.png)

It should be noted from the examples above that by using the `IDataReaderManager`, and an `ISdmxObjectRetrievalManager`, the programmer does need to be concerned with the underlying data format, or even what `DataStructureDefinition` it conforms to. The framework will determine the data format, and when it reads the datasets, it will obtain the correct Data Structure. Using the `IDataReaderManager` allows for new data formats to be supported in the future, without changing any existing code.

```csharp
using (var reader = new DataReaderManager().GetDataReaderEngine(sourceData, structureObjects.DataStructures.FirstOrDefault(), null))
{
    while (reader.MoveNextDataset())
    {
        numberOfDatasets++;
        Assert.That(reader.DatasetAttributes, Is.Not.Null.And.Not.Empty);
        Assert.That(reader.DatasetAttributes[0].Concept, Is.EqualTo("DATASET_ATTRIBUTE"));
        Assert.That(reader.DatasetAttributes[0].ComplexNodeValues.Count, Is.EqualTo(4));
        Assert.That(reader.DatasetAttributes[0].ComplexNodeValues[1].Code, Is.EqualTo("C"));
        Assert.That(reader.DatasetAttributes[0].ComplexNodeValues[2].Code, Is.EqualTo("E"));
        Assert.That(reader.DatasetAttributes[0].ComplexNodeValues[3].Code, Is.EqualTo("F"));
    }

    while (reader.MoveNextKeyable())
    {
        var currentKey = reader.CurrentKey;
        if (reader.CurrentKeySeries)
        {
            numberOfSeries++;
            Assert.That(reader.CurrentKey.Attributes, Is.Not.Null.And.Not.Empty);
            Assert.That(reader.CurrentKey.Attributes.Count, Is.EqualTo(2));
            Assert.That(reader.CurrentKey.Attributes[0].Concept, Is.EqualTo("TIME_FORMAT"));
        }
    }
}
```

Reading data in a consistent way, coupled with writing data in a consistent way, also lends itself to writing generic code to transform data. Datasets can be easily transformed using the `DataReaderWriterTransform` interface. This interface contains many methods for copying complete datasets, parts of datasets, or just single observations from one `ReaderEngine` to a `WriterEngine`. Using this Interface means any type of data can easily be transformed to and from SDMX.

```csharp
private void Transform(FileInfo structureFile, FileInfo dataFile)
{
    IStructureWorkspace workspace;
    using (IReadableDataLocation rdl = this._rdlFactory.GetReadableDataLocation(structureFile))
    {
        workspace = this._structureParsingManager.ParseStructures(rdl);
    }

    ISdmxObjects beans = workspace.GetStructureObjects(false);
    ISdmxObjectRetrievalManager retrievalManager = new InMemoryRetrievalManager(beans);

    var readableDataLocation = rdlFactory.GetReadableDataLocation(dataFile);
    var dataReaderEngine = _dataReaderManager.GetDataReaderEngine(readableDataLocation, retrievalManager);

    string outfile = Path.GetTempFileName();
    using (Stream writer = File.Create(outfile))
    using (var dataWriter = new DataWriterManager().GetDataWriterEngine(new SdmxDataFormatCore(DataType.GetFromEnum(DataEnumType.Generic21)), writer))
    {
        DataReaderWriterTransform.CopyToIter(dataReaderEngine, dataWriter, true, true);
    }

    var xElement = XDocument.Load(outfile).Descendants().First(x => x.Name.LocalName == "DataSet");
    Console.WriteLine(xElement.ToString());
}
```

** Showing the output of transforming a dataset **

```xml
<message:DataSet action="Information" structureRef="SDMXSOURCE_WDI_1_0" xmlns:message="http://www.sdmx.org/resources/sdmxml/schemas/v2_1/message">
    <genericObs xmlns:generic="http://www.sdmx.org/resources/sdmxml/schemas/v2_1/data/generic">
        <generic:Value id="TIME_PERIOD" value="2000" />
        <generic:Value id="COUNTRY" value="UK" />
        <generic:Value id="INDICATOR" value="E_P" />
        <generic:ObsValue value="18.22" />
    </genericObs>
    <genericObs xmlns:generic="http://www.sdmx.org/resources/sdmxml/schemas/v2_1/data/generic">
        <generic:Value id="TIME_PERIOD" value="2000" />
        <generic:Value id="COUNTRY" value="FR" />
        <generic:Value id="INDICATOR" value="E_P" />
        <generic:ObsValue value="19.22" />
    </genericObs>
    <genericObs xmlns:generic="http://www.sdmx.org/resources/sdmxml/schemas/v2_1/data/generic">
        <generic:Value id="TIME_PERIOD" value="2000" />
        <generic:Value id="COUNTRY" value="FR" />
        <generic:Value id="INDICATOR" value="E_P" />
        <generic:ObsValue value="22.22" />
    </genericObs>
    <genericObs xmlns:generic="http://www.sdmx.org/resources/sdmxml/schemas/v2_1/data/generic">
        <generic:Value id="TIME_PERIOD" value="2000" />
        <generic:Value id="COUNTRY" value="FR" />
        <generic:Value id="INDICATOR" value="E_P" />
        <generic:ObsValue value="23.22" />
    </genericObs>
</message:DataSet>
```

Other useful methods on the `IDataReaderEngine` include `CreateCopy`, which creates a copy of the `IDataReaderEngine`, allowing multiple users to independently read from the same dataset. The `Reset()` method allows the data reader to be reset back to the beginning of the dataset, this is useful if processing the same dataset multiple times. The `IDataReaderEngine` exposes methods to obtain the current dataset, series, and observation position.

## Chapter 5 - Building a Dissemination Framework

Now that we know the basics of `SdmxSource` and the tools available to us, it is time to write the web application that will be used to extract data from our `datasource`. At this point in time, we do not need to know what type of `datasource` we have, or indeed what type of data we want to export. Our data dissemination framework will be very generic, and it will be able to be used against any type of `datasource`. It will allow us to easily `plug-in` new output formats and new databases. The framework will be based on a three-tier architecture, with a web service layer, a middle tier, and a data access layer.

In our initial framework, structure repository in the data access layer will consist of the structure file we created in chapter 1. The data repository will consist of the `SampleDataWriter` we created in chapter 3.

## TODO: Write content on creating and Webservice

## Chapter 6 - Plugging in a Registry

In the previous chapter we wrote a simple web service for data which queried an SDMX file for data, with the help of an SDMX file containing the relevant structural metadata. In this chapter we’ll simply unplug the structure file, and plug in a SDMX web service to serve the structures. Any REST compliant SDMX Web Service can be used. Such Web Services are the SDMX-RI Web Service and the Eurostat Registry. Both are free software products from Eurostat. Both SDMX-RI Web Service and the Eurostat Registry store structural metadata in a SQL database. More information on how either SDMX-RI or Eurostat Registry can be installed is detailed in their installation guides. When using SDMX-RI Web Service, it is necessary to use some other tool, such as Mapping Assistant, to populate the database with structural metadata.

The next step is to modify the web service application to obtain the structures from an SDMX web service instead of a file. There are a number of choices to plug in a structure web service; one is to create an `InMemoryRetrievalManager` seeding the class with contents of the web service on creation. This information will then be held in memory for the duration of the application. This is very similar to if the structure were loaded from a flat file. The benefit to this approach is that the speed of structure retrieval is fast, but it will not update when new structures are added to the Fusion Registry. The second option is to use `RESTSdmxObjectRetrievalManager`, which will forward any structure queries to the structure web service, and therefore any changes to the structure in the SDMX Web Service will be immediately available to the data web service. In both cases, the `ISdmxObjectRetrievalManager` would be plugged into the service above and no other change to the Service code would be required.

Note: starting with version 9, the much simpler `ICommonSdmxObjectRetrievalManager` is the preferred way for implementing SDMX artefact retrieval. For compatibility reasons, an implementation of the `ISdmxObjectRetrievalManager` interface exists, and the class `SdmxObjectRetrievalManagerWrapper` wraps around `ICommonSdmxObjectRetrievalManager`.

The next step is to plug in a SQL database, and then the application is fully dynamic.

## Chapter 7 - Plugging in a Database

This is the final stage of hosting an SDMX web service on top of a bespoke datasource. In order to plug in a new datasource, we need to provide a new implementation of the `ISdmxDataRetrievalWithWriter` interface.

Given that the data source would be an RDBMS, a possible architecture would be the following. The responsibilities of this implementation would be to generate the SQL query based on the input `IDataQuery` conditions and the Dataflow and Data Structure pertinent to the query acquired from the `IDataQuery`.

The next step would be to have a `DbDataReader` mapper that, upon reading a new record from the SQL query, would map each value of the result to the related DSD components. Therefore, for a record of the result, it would provide the values of the components required for writing the output message.

Finally, a `QueryEngine` would be required to provide the query from the `QueryGenerator` to the `DbDataReader` Mapper, which will execute it. `QueryEngine` will request each time a new component value set from the `DbDataReader` Mapper that will advance at each call to a new record in the result set.

`QueryEngine` will be responsible for calling the given `ISdmxDataWriter` methods to write the Series and Observations given the component values retrieved for each record. The data is streamed to the response without keeping all the records in memory.

Therefore, having these 3 modules with strictly separated responsibilities could carry out a query to a custom RDBMS.

## Chapter 8 - Plugging in Custom Output Formats

SdmxSource enables programmers to plug-in bespoke output formats easily, without having to modify existing application logic. It achieves this by using an adaptation of the Factory pattern. This pattern involves a Manager class looping through a list of Factories, asking each one in turn if it understands what the requested output format is. If the factory understands the output format, then it will return an implementation of an Engine interface which is capable of producing the required output. If the factory does not understand the output format, then it will return a null Object. If the latter is true, then the Manager will ask the same question to the next Factory in the list. If none of the Factories understand the output format, then a `NotImplemented` Exception will be thrown. This pattern is illustrated in the diagram below.

How SdmxSource makes use of Factories to provide Engines to a requesting Manager:

![Requesting Manager.](figures/requesting_manager.png)

# The Manager requires the client to pass in an Object that specifies the required output format. 

The Manager then loads up a list of Factories from the spring application context; this is achieved by using the functionality provided by Spring providing a lookup for all classes that implement the specified Interface. In the above example, the `IStructureWriterManager` asks for all classes that implement the `IStructureWriterFactory` Interface.

The Manager asks each Factory to perform a check to determine if the output format is one which it is aware of. If the Factory is aware of the output format, then it will provide an Engine back to the Manager. If a Manager receives an Engine from a Factory, then the Manager will not check any more Factories, and will return this Engine to the caller.

## The output plugin part of the SdmxSource framework works off three interfaces:

1. **An Interface used to describe the output format.** The Interface is typically a marker Interface, with no methods, and the user is expected to provide an implementation of this Interface containing the necessary information to describe their custom output format.

2. **A Factory Interface** responsible for determining if it understands the output format. The user is expected to provide an implementation which will check if the Format is one it understands, and return the appropriate Engine.

3. **An Engine Interface** to author the output. The user is also expected to provide an implementation for this, it will require at a minimum the Stream which it is to write the output.

## To create a new plugin format:

It is important to provide an implementation of each Interface, and to ensure the Factory implementation is passed as a parameter to the Manager constructor.

---

# Creating a Custom Structure Output Format

To create a custom output for structures, the SdmxSource framework provides the following three Format/Factory/Engine Interfaces that require an implementation:

1. `IStructureFormat` - to define the custom format to output.
2. `IStructureWriterFactory` - to return the custom `StructureWriterEngine`.
3. `IStructureWriterEngine` - to write the structures.

The following code demonstrates how to plug in an HTML writer for structures. The code in the figure below is the implementation of the `IStructureFormat`, and is used to describe the output format.

### Showing the implementation of the `IStructureFormat`.

```csharp
public class HtmlOutputFormat : IStructureFormat
{
    /// <summary>
    /// Gets the SDMX Structure Output Type that this interface is describing.
    /// If this is not describing an SDMX message then this will return null and the implementation class will be expected to expose additional methods
    /// to describe the output format.
    /// </summary>
    public StructureOutputFormat SdxOutputFormat
    {
        get
        {
            return null;
        }
    }

    /// <summary>
    /// Gets a string representation of the format, that can be used for auditing and debugging purposes.
    /// This is expected to return a not null response.
    /// </summary>
    public string FormatAsString
    {
        get
        {
            return "HTML";
        }
    }
}
```

As can be seen from the above code, no extra information is required on the implementation class. The very fact that the class is called `HtmlOutputFormat` is enough for the Factory to know it is an HTML format. We could populate the class with more information such as CSS file locations for example, but for this demo the implementation is kept simple.

The Factory implementation performs an ‘is’ check on the `structureFormat` passed in by the user. If it is an instance of the `HtmlOutputFormat`, then the `HtmlStructureWriterEngine` is returned.

The final block of code is the Engine itself, which is responsible for writing the output to the user’s output Stream. In this demo, we will just create a simple HTML table which describes the structure that was output, this is shown below:

** Implementation of the `IStructureWriterFactory` **

```csharp
public class HtmlStructureOutputFactory : IStructureWriterFactory
{
    /// <summary>
    /// Obtains a StructureWriterEngine engine for the given output format
    /// </summary>
    /// <param name="structureFormat">An implementation of the StructureFormat to describe the output format for the structures (required)</param>
    /// <param name="streamWriter">The output stream to write to (can be null if it is not required)</param>
    /// <returns>null if this Factory is not capable of creating a data writer engine in the requested format</returns>
    public IStructureWriterEngine GetStructureWriterEngine(IStructureFormat structureFormat, Stream streamWriter)
    {
        if (structureFormat is HtmlOutputFormat)
        {
            return new HtmlStructureWriterEngine(streamWriter);
        }
        return null;
    }
}
```

This code snippet demonstrates how the Factory works by checking if the passed `structureFormat` is an instance of `HtmlOutputFormat`. If true, it returns an instance of `HtmlStructureWriterEngine`.


** Implementation for the `IStructureWriterEngine`, the output is an HTML table. **

```csharp
public class HtmlStructureWriterEngine : IStructureWriterEngine
{
    private readonly TextWriter _writer;

    public HtmlStructureWriterEngine(Stream stream)
    {
        this._writer = new StreamWriter(stream);
        PrintHtmlTable();
    }

    public void WriteStructure(IMaintainableObject maintainableObject)
    {
        PrintMaintainable(maintainableObject);
        Close();
    }

    public void WriteStructures(ISdmxObjects sdmxObjects)
    {
        foreach (var maintainableObject in sdmxObjects.GetAllMaintainables())
        {
            PrintMaintainable(maintainableObject);
        }
        Close();
    }

    private void Close()
    {
        this._writer.WriteLine("</table>");
        this._writer.Close();
    }

    private void PrintMaintainable(IMaintainableObject maintainableObject)
    {
        this._writer.WriteLine("<tr><td>{0}</td>", maintainableObject.AgencyId);
        this._writer.WriteLine("<td>{0}</td>", maintainableObject.StructureType.StructureType);
        this._writer.WriteLine("<td>{0}</td>", maintainableObject.Name);
        this._writer.WriteLine("<td>{0}</td>", maintainableObject.IdentifiableComposites.Count);
        this._writer.WriteLine("</tr>");
    }

    private void PrintHtmlTable()
    {
        this._writer.WriteLine("<table border='1' width='100%' id='outputs'>");
        this._writer.WriteLine("<th>Agency Id</th>");
        this._writer.WriteLine("<th>Structure Type</th>");
        this._writer.WriteLine("<th>Structure Name</th>");
        this._writer.WriteLine("<th>Identifiable Composites</th>");
    }
}
```

The web service class will need to be modified to change the structure output format. It will be very easy to further modify this code so that the response format is passed in on the request.

```csharp
// To support additional data formats pass additional IStructureWriterFactory implementations to the DataWriterManager constructor
IStructureWriterManager structureWriterManager = new StructureWriterManager(new SdxStructureWriterFactory(), new HtmlStructureOutputFactory());
```

The web service needs to map the HTTP `Accept` header to the appropriate `IStructureFormat`. This allows the service to return different types of content depending on the request. In the code below, we see how the HTTP `Accept` header value is mapped to different structure formats:

```csharp
// Map between the HTTP Accept header value and the IStructureFormat
this._acceptToStructureFormats = new Dictionary<string, IStructureFormat>(StringComparer.Ordinal)
{
    { "application/vnd.sdmx.structure+xml", this._structureFormatV21 },  // SDMX XML structure
    { "application/xml", this._structureFormatV21 },                       // Standard XML format
    { "text/html", new HtmlOutputFormat() }                                 // New HTML output format for text/html requests
};
```

This is a sample output

![Sample HTML](figures/sample_html.png)

## Chapter 9 - Plugging in Custom Input Formats  

Custom input formats can be plugged in using a similar paradigm to the output plugin framework. There is one major difference: whereas for the outputs the user has to specify the desired output format, for inputs, the format is determined from the information obtained by the `IReadableDataLocation`. The `IReadableDataLocation` provides access to the underlying input stream, which is the stream of information being read (it is the input). The type of data can either be determined by information in the data itself, or alternatively, information about the data format is carried on a specific implementation of the `IReadableDataLocation` interface.

### Plugging in a Custom Structure Input Format

To plug in a custom structure input format, the following interface requires an implementation:

1. **`IStructureParserFactory`** – to return the `SdmxObjects` from a `ReadableDataLocation`.

For the implementation to become active, the `IStructureParserFactory` implementation must be passed as a parameter to the `StructureParsingManager` constructor.

### Plugging in a Custom Data Input Format

To plug in a custom data input format, the following two interfaces require an implementation:

1. **`IDataReaderFactory`** – to return the custom `DataReaderEngine`.
2. **`IDataReaderEngine`** – to read the custom data.

Alternatively, the `ReadableDataLocation` interface could be subclassed to carry additional information about the input format.

For the implementation to become active, the `IDataReaderFactory` must be passed as a parameter to the `DataReaderManager` constructor.

## Chapter 10 - SdmxSource Model Coverage Level .Net Implementation 

### SDMX 3.0.0 Coverage

Overall, the SDMX 3.0.0 features that are covered by SdmxSource are listed below. ✓ means supported or mostly supported.

| SDXMX 3.0.0 feature | SdmxSource |
|----------------------|------------|
| Semantic Versioning   | ✓          |
| Wildcards in versioning | ✓        |
| SDMX-ML 3.0.0 Structure (XML) | ✓     |
| DSD 3.0 Array          | ✓          |
| DSD 3.0 Measures       | ✓          |
| DSD 3.0 Sentinel Values| ✓          |
| SDMX-ML 3.0.0 Data (XML) | ✓        |
| REST v2.0.0 data/structure/availability API | ✓ |
| SDMX-JSON 2.0.0 Data writer | ✓      |
| SDMX-JSON 2.0.0 Structure | ✓        |
| SDMX-CSV 2.0 Data writer | ✓        |


When it comes to artefacts the table below shows the coverage. ✓ means supported or mostly supported, in both XML and JSON unless format is specified.  

| SDXMX 3.0.0 Artefacts                    | SdmxSource       |
|------------------------------------------|------------------|
| Organisation Schemes (w/o metadata)      | ✓ (XML)          |
| Dataflow                                  | ✓                |
| DataStructure                             | ✓                |
| Codelist                                  | ✓                |
| Codelist Inheritance / Discriminated union | ✓                |
| Concept Scheme                            | ✓                |
| Category Scheme / Categorisation          | ✓                |
| Geo Codelists                             | ✓ (XML)          |
| Mapping artefacts                         | In development   |
| Data Constraint                           | ✓ (XML)          |
| Hierarchy & Hierarchical Association      | ✓ (XML/.NET)     |
| Reference Metadata artefacts (w/o constraints) | ✓ (XML)        |
| ValueList                                 | In development   |
| VTL related artefacts & Reporting taxonomy | Not planned      |
| Provision Agreement                       | ✓ (XML)          |
| Process                                   | Not started      |

The table below shows the coverage of SDMX REST 2.0.0 

| SDXMX REST 2.0.0 Coverage                | SdmxSource       |
|-----------------------------------------|------------------|
| data                                    | ✓                |
| c query parameter (w/o exclusive time range) | ✓            |
| exclusive time range in c query parameter | Under development |
| multiple contexts (e.g. multiple dataflows) |                |
| context other than dataflow             | ✓                |
| measures parameter                      | ✓                |
| attributes parameter                    | ✓                |
| structure                                | ✓                |
| Availability (same level of support as data) | ✓           |
| Maintain structures                     | ✓                |
| REST 2.x.0 HTTP status codes            | Planned          |

Finally, the table below shows the SDMX 3.0.0 features or artefacts that are not implemented or a specific combination that is not implemented e.g. No support for Geo Codelists in JSON 

| SDXMX 3.0.0 Artefact or feature             | Missing SdmxSource .NET |
|--------------------------------------------|-------------------------|
| Metadata provider scheme                  | XML reader, JSON        |
| Datasets - Multilingual support in datasets | Parts in XML, JSON, CSV data            |
| Datasets – metadata attribute usage in datasets | XML, JSON, CSV data   |
| Geo Codelists                             | JSON                    |
| StructureMap & Representation map         | XML, JSON               |
| Data Constraint Key set support           | JSON                    |
| Hierarchy & Hierarchical Association      | JSON                    |
| Metadataflow, Metadata Structure          | JSON                    |
| ValueList                                  | JSON, XML               |
| SDMX-JSON Structure                       | Non data dissemination related structures |                         

### Previous versions of SDMX coverage

- **V2.1 structural artefacts**: 
  - DSD, DF, HCL, CL, Concept Scheme, Category Scheme, Categorisation, MSD, Organisation Unit Scheme, Agency Scheme, Data Provider/Consumer Scheme, Structure Set 
  - Supports: read, write, validate, merge, version handling, transform, etc. 
  - For the other V2.1 artefacts, there is limited support.

- **V2.0 structural artefacts**: 
  - DSD, DF, HCL, CL, Concept Scheme, Category Scheme, MSD 
  - Supports: read, write, validate, merge, version handling, transform, etc. 
  - For the other V2.0 artefacts supported by Java, there is limited support.

- **V1.0 structural artefacts**: 
  - Limited support.

### V2.1 Data readers and writers

| Reader/Writer                     | Supported in SdmxSourceNET (✓/✗) | Comment                                                                 |
|-----------------------------------|---------------------------------|-------------------------------------------------------------------------|
| Generic Data Reader               | ✓                               |                                                                         |
| Structure Specific Data Reader    | ✓                               |                                                                         |
| Generic Data Writer               | ✓                               |                                                                         |
| Structure Specific Data Writer    | ✓                               | Structure Specific Time Series is not supported on output as Structure Specific does an identical job (except for the root tag) |
| Generic Metadata                  | ✗                               |                                                                         |
| Structure Specific Metadata       | ✗                                                         |                                                                         |
| V 2.1 REST Structure              | ✓                               |                                                                         |
| V 2.1 REST Data                   | ✓                               |                                                                         |
| V 2.1 SOAP                        | ✓                               | Writers implemented externally. To be added in the future.              |
| V 2.1 Registry Interface          | ✓                               |                                                                         |


V2.1 Schema generation (not implemented)

| Schema                           | Supported in SdmxSource (✓/✗) | Comment |
|-----------------------------------|-----------------------------|---------|
| Structure Specific Data           | ✗                                                     |         |
| Structure Specific Time Series    | ✗                                                      |         |
| Structure Specific Metadata       | ✗                           |         |


V2.0 Data readers and writers

| Reader/Writer                       | Supported in SdmxSource (✓/✗) | Comment                                     |
|-------------------------------------|-----------------------------|---------------------------------------------|
| Generic Data Reader                 | ✓                           |                                             |
| Compact Data Reader                 | ✓                           |                                             |
| Cross Sectional Data Reader         | ✓                           |                                             |
| Utility Data Reader                 | ✗                           |                                             |
| Generic Data Writer                 | ✓                           |                                             |
| Compact Data Writer                 | ✓                           |                                             |
| Cross Sectional Data Writer         | ✓                           |                                             |
| Utility Data Writer                 | ✗                           |                                             |
| Generic Metadata Reader             | ✗                           |                                             |
| Structure Specific Metadata Reader  | ✗                         |                                             |
| Generic Metadata Writer             | ✗                            |                                             |
| Structure Specific Metadata Writer  | ✗                            |                                             |
| SOAP V 2.0                          | ✓                            | Writers implemented externally. To be added in the future. |
| Registry Interface                  | ✓                            |                                             |

V2.0 Schema generation (not implemented)

| Schema                    | Supported in SdmxSource (✓/✗) | Comment |
|---------------------------|-----------------------------|---------|
| Compact                   | ✗                           |         |
| Cross Sectional           | ✗                           |         |
| Utility                   | ✗                           |         |
| Structure Specific Metadata| ✗                           |         |


## Chapter 11 - How to build a REST query

The following method shows how to build a REST data query:

```csharp
public string BuildRestDataQuery(IDataQuery query)
{
    IDataQueryFormat<string> dataQueryFormat = new RestQueryFormat();
    IDataQueryFactory dataQueryFactory = new DataQueryFactory();
    IDataQueryBuilderManager dataQueryBuilderManager = new DataQueryBuilderManager(dataQueryFactory);
    string restDataRequest = dataQueryBuilderManager.BuildDataQuery(query, dataQueryFormat);
    return restDataRequest;
}
```

`IDataQueryFormat` is an interface that represents the requested format.

`IDataQueryFactory` is a factory that is responsible for creating the builder.

`IDataQueryBuilderManager` builds a data query in the requested format.


First, we create the format instance `RestQueryFormat`, then we create the factory instance `DataQueryFactory` which is responsible for creating the builder, and then the instance `DataQueryBuilderManager` builds a data query in the requested format.

The output is: `data/ESTAT,CH_83_,1.0/ALL/ALL/?detail=full`

The method for building a REST structure query is:

```csharp
public string BuildRestStructureQuery(IRestStructureQuery query)
{
    IStructureQueryFormat<string> structureQueryFormat = new RestStructureQueryFormat();
    IStructureQueryFactory factory = new RestStructureQueryFactory();
    IStructureQueryBuilderManager structureQueryBuilderManager = new StructureQueryBuilderManager(factory);
    string restStructureRequest = structureQueryBuilderManager.BuildStructureQuery(query, structureQueryFormat);
    return restStructureRequest;
}
```

`IStructureQueryFormat` is an interface that represents the requested format.

`IStructureQueryFactory` is a factory that is responsible for creating the builder.

`IStructureQueryBuilderManager` builds a structure query in the requested format.

First, we create the format instance `RestQueryFormat`, then we create the factory instance `RestStructureQueryFactory`, which is responsible for creating the builder. Finally, the instance `StructureQueryBuilderManager` builds the structure query in the requested format.

The output is: `categoryscheme/ALL/ALL/LATEST/?references=parents&detail=Full`

## Chapter 12 – Putting it all together examples

This chapter contains real-world like examples that combine the functionality described in two or more of the above chapters.

### Reading structural metadata from the database and writing it to a file.

What if we want to read structural metadata from a database, create the SDMX Objects and then write them to a SDMX Structure file? Creating SDMX Objects from a database is no different than creating SDMX Objects programmatically.

## Step 1: Creating an implementation of the `ICommonSdmxObjectRetrievalManager` interface

First, we create an implementation of the `ICommonSdmxObjectRetrievalManager` interface. The module SdmxApi provides an interface called `ICommonSdmxObjectRetrievalManager` for retrieving structural metadata from a data store such as a database. This interface is part of the SdmxApi at the namespace:

`Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.`

### Remark:
The methods not implemented should throw a `NotImplementedException` or return null.

### Implementing the interface called `ICommonSdmxObjectRetrievalManager` with the new class `DatabaseRetrievalManager`.

A new class `DatabaseRetrievalManager` should be created, and it should implement the interface `ISdmxObjectRetrievalManager`.

#### C# Implementation:

```csharp
public class DatabaseRetrievalManager : ICommonSdmxObjectRetrievalManager
```

Depending on the version of Visual Studio installed (i.e. VS add-ons or VS edition), the end user has the possibility to automatically add all missing members (including properties and methods). 

Visual Studio provides the “Implement Interface” functionality when right-clicking on the `ICommonSdmxObjectRetrievalManager`.

Ideally, the automatically added body content shall be compilable, for example: 

```csharp
return null;
```

or

```csharp
throw new System.NotImplementedException();
```

#### Example:

```csharp
public ISdmxObjects GetMaintainables(ICommonStructureQuery structureQuery)
{
    throw new System.NotImplementedException();
}
```


### Step 2. Implementing ICommonSdmxObjectRetrievalManager GetMaintainables method

Next, we want to actually implement the single method. During this exercise, only the GetMaintainables method will be implemented. In addition to those, helper methods `GetCodelist*` will be created. The GetMaintainables method will call the `GetCodelist*` methods.

In the method called `GetCodelistObjects(IMaintainableRefObject query, bool returnLatest, bool returnStub)` we will create a connection to the `.mdf` file and retrieve the requested codelists with all the code and annotations.

Other `GetCodelist*` methods will call `GetCodelistObjects(IMaintainableRefObject query, bool returnLatest, bool returnStub)` directly or indirectly.

This step will focus on method `GetCodelistObjects(IMaintainableRefObject query, bool returnLatest, bool returnStub)`.

The other `GetCodelist*` methods are calling directly or indirectly the method `GetCodelistObjects(IMaintainableRefObject query, bool returnLatest, bool returnStub)`.

```csharp
public ICodelistObject GetCodelist(IMaintainableRefObject query) 
{ 
    return this.GetCodelist(query, false); 
}

public ICodelistObject GetCodelist(IMaintainableRefObject query, bool returnStub) 
{ 
    // null  
    var returnLatest = query == null || query.HasVersion(); 
    return this.GetCodelistObjects(query, returnLatest, returnStub).FirstOrDefault(); 
}

public ISet<ICodelistObject> GetCodelistObjects(IMaintainableRefObject query) 
{ 
    return this.GetCodelistObjects(query, false, false); 
}
```

### Implementation of the method  

`GetCodelist(IMaintainableRefObject query, bool returnLatest, bool returnStub)`

The input request is passed in the parameter `IMaintainableRefObject` and the other input parameters are `returnLatest` and `returnStub`.

The `IMaintainableRefObject` query holds the request. It has 3 properties:

- AgencyID
- MaintainableId
- Version

Null or empty strings act as wildcards.

The `returnLatest` bool parameter controls whether the latest version of the artefacts should be returned. This makes sense if the version is not specified.

The `returnStub` bool parameter controls if the returned codelists should be stub or not.

```csharp
public ISet<ICodelistObject> GetCodelistObjects(IMaintainableRefObject query, bool returnLatest, bool returnStub) 
{ 
    // Create the database connection string. TODO You will need to change this! 
    var builder = new SqlConnectionStringBuilder { DataSource = ".\\SQLEXPRESS", AttachDBFilename = Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), @"DATABASE SCRIPTS\USECASE1.MDF"), IntegratedSecurity = true, UserInstance = true }; 
    builder.Add("DATABASE", "USECASE1"); 

    Dictionary<long, ICodelistMutableObject> codelistMap; 

	/// Retrieve from DB the codes
    using (DbConnection connection = new SqlConnection()) 
    { 
        connection.ConnectionString = builder.ConnectionString; 
        connection.Open(); 

        codelistMap = RetrieveCodelistsFromDatabase(connection, query); 
        if (!returnStub) RetrieveCodesFromDatabase(connection, codelistMap); 
    } 

	///Handle codes
    ISet<ICodelistObject> codelistObjects = new HashSet<ICodelistObject>(); 
    foreach (var codelistMutableObject in codelistMap.Values) 
    { 
        var immutableInstance = codelistMutableObject.ImmutableInstance; 
        codelistObjects.Add(returnStub ? immutableInstance.GetStub(new Uri("http://changeme.to"), false) : immutableInstance); 
    } 

    if (!returnLatest) 
    { 
        return codelistObjects; 
    } 

    var immutableObjects = new SdmxObjectsImpl(null, codelistObjects); 
    return immutableObjects.GetCodelists(new MaintainableRefObjectImpl(query.AgencyId, query.MaintainableId, null)); 
} 
```

The first part is dedicated to retrieving the codes from the database and the second is dedicated to building the return value.

In the code above we have detailed each line of this method. The method `RetrieveCodelistsFromDatabase` will be detailed in the next step.

Below is the `GetMaintainables` method, which calls the `GetCodelistObjects` method when a codelist is requested. Else, it will throw a `NotImplementedException`.

```csharp
public ISdmxObjects GetMaintainables(ICommonStructureQuery structureQuery) 
{ 
    SdmxStructureType structureType = structureQuery.MaintainableTarget; 
    IVersionRequest version = structureQuery.VersionRequests.FirstOrDefault(); 
    string versionAsString = null; 
    
    if (version != null) 
    { 
        // The example doesn't support SDMX 3.0.0/REST 2.1 versioning
        // for simplicity 
        if (version.SpecifiesVersion && version.WildCard == null) 
        { 
             versionAsString = version.ToString(); 
        } 
    } 
    
    string agencyId = structureQuery.AgencyIds.FirstOrDefault(); 
    string id = structureQuery.MaintainableIds.FirstOrDefault(); 
    
    IMaintainableRefObject maintainableRefObject = new MaintainableRefObjectImpl( 
                agencyId, id, versionAsString); 
    
    ISdmxObjects objects = new SdmxObjectsImpl();  
    
    switch (structureType.EnumType) 
    { 
        case SdmxStructureEnumType.CodeList: 
            bool returnLatest = maintainableRefObject.HasVersion(); 
            bool returnStub = structureQuery.RequestedDetail.EnumType ==  
                              ComplexStructureQueryDetailEnumType.Stub; 
            objects.AddIdentifiables(this.GetCodelistObjects(maintainableRefObject, returnLatest, returnStub)); 
            break; 
        default: 
            throw new SdmxNotImplementedException(structureType.StructureType); 
    } 
    
    return objects; 
} 
```

### Step 3. Retrieving codelists from database

The method responsible for retrieving codelists from the database, without codes, is the `RetrieveCodelistsFromDatabase`.

In this method, the query is converted to SQL query criteria. The SQL query is then executed, and mutable codelist objects are created.

The maintainable properties of each codelist are filled. This includes:

- Id,
- Agency Id,
- Version,
- Start Date (Valid From),
- End Date (Valid To),
- Is Final,
- Names,
- Descriptions,
- Annotations.

Also, the Item Scheme property “Is Partial” is set.

This method accepts as input parameter the current DB connection and the query (`DbConnection connection, IMaintainableRefObject query`). 

```csharp
private static Dictionary<long, ICodelistMutableObject> RetrieveCodelistsFromDatabase(DbConnection connection, IMaintainableRefObject query)
{
    // create a map that holds the primary keys of codelists and the mutable codelist objects.
    // We need that in order to store the codelists but also retrieve the codes and annotations associated with each codelist.
    var codelistMap = new Dictionary<long, ICodelistMutableObject>();

    using (DbCommand command = connection.CreateCommand())
    {
        // query the codelist and the localised codelist and string tables.
        // This SQL query will return one row for each name or description for each code list.
        command.CommandText =
            "select C.*, LC.IS_DESCRIPTION, LS.LANGUAGE, LS.TEXT FROM CODELIST C INNER JOIN LOCALISED_CODELIST LC ON C.CL_ID = LC.CL_ID INNER JOIN LOCALISED_STRING LS ON LC.LS_ID = LS.LS_ID WHERE (@agency is null or C.AGENCY=@agency) and (@id is null or C.ID = @id) and (@cversion is null or C.CVERSION = @cversion) ORDER BY C.CL_ID";

        // create the parameters.
        var agencyParameter = command.CreateParameter();
        agencyParameter.DbType = DbType.AnsiString;
        agencyParameter.Direction = ParameterDirection.Input;
        agencyParameter.ParameterName = "@agency";

        var idParameter = command.CreateParameter();
        idParameter.DbType = DbType.AnsiString;
        idParameter.Direction = ParameterDirection.Input;
        idParameter.ParameterName = "@id";

        var versionParameter = command.CreateParameter();
        versionParameter.DbType = DbType.AnsiString;
        versionParameter.Direction = ParameterDirection.Input;
        versionParameter.ParameterName = "@cversion";

		//Translate the `IMaintainableRefObject` query to DB parameter values
        if (query != null)
        {
            agencyParameter.Value = query.HasAgencyId() ? (object)query.AgencyId : DBNull.Value;
            idParameter.Value = query.HasMaintainableId() ? (object)query.MaintainableId : DBNull.Value;
            versionParameter.Value = query.HasVersion() ? (object)query.Version : DBNull.Value;
        }
        else
        {
            agencyParameter.Value = DBNull.Value;
            idParameter.Value = DBNull.Value;
            versionParameter.Value = DBNull.Value;
        }

        command.Parameters.Add(agencyParameter);
        command.Parameters.Add(idParameter);
        command.Parameters.Add(versionParameter);

        using (var reader = command.ExecuteReader())
        {
            long previousCodelistId = long.MinValue;
            ICodelistMutableObject mutable = null;

            while (reader.Read())
            {
                // This SQL query will return one row for each name or description for each code.
                // So we check first if we already handled this code.
                var currentCodelistId = DatabaseHelper.GetInt64(reader, "CL_ID");

                if (previousCodelistId != currentCodelistId || mutable == null)
                {
                    previousCodelistId = currentCodelistId;

                    // Create a new mutable codelist Add ID, AGENCY, VERSION, FinalStructure, IsPartial.
                    mutable = new CodelistMutableCore
                    {
                        Id = DatabaseHelper.GetString(reader, "ID"),
                        AgencyId = DatabaseHelper.GetString(reader, "AGENCY"),
                        Version = DatabaseHelper.GetString(reader, "CVERSION"),
                        StartDate = DatabaseHelper.GetDateTime(reader, "VALID_FROM"),
                        EndDate = DatabaseHelper.GetDateTime(reader, "VALID_TO"),
                        FinalStructure = TertiaryBool.ParseBoolean(DatabaseHelper.GetBoolean(reader, "IS_FINAL")),
                        IsPartial = DatabaseHelper.GetBoolean(reader, "IS_PARTIAL"),
                        Uri = DatabaseHelper.GetUri(reader, "URI")
                    };

                    codelistMap.Add(currentCodelistId, mutable);
                }

                PopulateNameDescription(reader, mutable);
            }
        }
    }

    // retrieve the codelist annotations and populate the codelist annotations, if any,
    PopulateAnnotation(connection, codelistMap, "select LC.CL_ID as SYSID, AN.*, LS.LANGUAGE, LS.TEXT from ANNOTATION_CODELIST LC INNER JOIN ANNOTATION AN ON LC.AN_ID = AN.AN_ID INNER JOIN LOCALISED_ANNOTATION LA ON AN.AN_ID = LA.AN_ID INNER JOIN LOCALISED_STRING LS ON LS.LS_ID = LA.LS_ID");

    return codelistMap;
}
```


# SDMX Database Population Methods

## Method: `PopulateNameDescription`

The method `PopulateNameDescription` handles populating names and descriptions for `INameableMutableObject`.

The interfaces `ICodelistMutableObject` and `ICodeMutableObject` extend the `INameableMutableObject` interface.

````csharp
private static void PopulateNameDescription(IDataRecord reader, INameableMutableObject mutable)
{
    string lang = DatabaseHelper.GetString(reader, "LANGUAGE");
    string text = DatabaseHelper.GetString(reader, "TEXT");
    if (GetBoolean(reader, "IS_DESCRIPTION"))
    {
        mutable.AddDescription(lang, text);
    }
    else
    {
        mutable.AddName(lang, text);
    }
}
````

---

## Method: `PopulateAnnotation`

The method `PopulateAnnotation` executes the supplied SQL query and for each record that matches a key in the `annotableMap`, it adds the annotation to the `IAnnotableMutableObject`.

The interfaces `ICodelistMutableObject` and `ICodeMutableObject` extend the `IAnnotableMutableObject` interface.

````csharp
private static void PopulateAnnotation<T>(DbConnection connection, IDictionary<long, T> annotableMap, string commandText) where T : IAnnotableMutableObject
{
    using (var command = connection.CreateCommand())
    {
        command.CommandText = commandText;
        using (var reader = command.ExecuteReader())
        {
            long previousAnnotationID = long.MinValue;
            IAnnotationMutableObject annotation = null;

            while (reader.Read())
            {
                long codelistId = DatabaseHelper.GetInt64(reader, "SYSID");
                long currentAnnotationID = DatabaseHelper.GetInt64(reader, "AN_ID");

                if (previousAnnotationID != currentAnnotationID || annotation == null)
                {
                    previousAnnotationID = currentAnnotationID;
                    annotation = new AnnotationMutableCore();

                    T mutable;
                    if (annotableMap.TryGetValue(codelistId, out mutable))
                    {
                        annotation.Id = DatabaseHelper.GetString(reader, "ID");
                        annotation.Title = DatabaseHelper.GetString(reader, "TITLE");
                        annotation.Type = DatabaseHelper.GetString(reader, "ATYPE");
                        annotation.Uri = DatabaseHelper.GetUri(reader, "URI");
                        mutable.AddAnnotation(annotation);
                    }
                }

                string lang = DatabaseHelper.GetString(reader, "LANGUAGE");
                string text = DatabaseHelper.GetString(reader, "TEXT");

                if (!string.IsNullOrWhiteSpace(lang) && !string.IsNullOrWhiteSpace(text))
                {
                    annotation.AddText(lang, text);
                }
            }
        }
    }
}
````


# Step 4: Retrieving Codes from the Database

The method used to retrieve codes from the database is called `RetrieveCodesFromDatabase`.

Given a database connection (`DbConnection`) to `USECASE1` database and a codelist map (`codelistMap`), it will execute the query and create mutable code with all properties set, including `Id`, `ParentCode`, `Uri`, `Names`, `Description` and finally the `Annotations`.

This method accepts as input the current DB connection and the map of codelist primary keys and `ICodelistMutableObject`. The most important parts, regarding `SdmxSource`,

- The mutable code is constructed from DB values: `new CodeMutableCore(...)`
- The code is added to the code list: `codelist.AddItem(mutable);`

```csharp
private static void RetrieveCodesFromDatabase(DbConnection connection, IDictionary<long, ICodelistMutableObject> codelistMap)
{
    var codeMap = new Dictionary<long, ICodeMutableObject>();
    using (DbCommand command = connection.CreateCommand())
    {
        command.CommandText =
            "select C.*, LC.IS_DESCRIPTION, LS.LANGUAGE, LS.TEXT FROM CODE C INNER JOIN LOCALISED_CODE LC ON C.C_ID = LC.C_ID INNER JOIN LOCALISED_STRING LS ON LC.LS_ID = LS.LS_ID ORDER BY C.C_ID";
        using (var reader = command.ExecuteReader())
        {
            long previousCodeId = long.MinValue;
            ICodeMutableObject mutable = null;
            while (reader.Read())
            {
                // This SQL query will return one row for each name or description for each code.  
                // So we check first if we already handled this code.
                var currentCodeId = DatabaseHelper.GetInt64(reader, "C_ID");
                if (currentCodeId != previousCodeId || mutable == null)
                {
                    previousCodeId = currentCodeId;

                    // Create a new mutable code
                    mutable = new CodeMutableCore { Id = DatabaseHelper.GetString(reader, "ID"), ParentCode = DatabaseHelper.GetString(reader, "PARENT_CODE_ID") };

                    // Add the code to the corresponding codelist
                    var clid = DatabaseHelper.GetInt64(reader, "CL_ID");
                    ICodelistMutableObject codelist;
                    if (codelistMap.TryGetValue(clid, out codelist))
                    {
                        codeMap.Add(currentCodeId, mutable);
                        codelist.AddItem(mutable);
                    }
                }

                PopulateNameDescription(reader, mutable);
            }
        }
    }

    // retrieve the code annotations and populate the code annotations, if any,
    PopulateAnnotation(connection, codeMap, "select LC.C_ID as SYSID, AN.* from ANNOTATION_CODE LC INNER JOIN ANNOTATION AN ON LC.AN_ID = AN.AN_ID INNER JOIN LOCALISED_ANNOTATION LA ON AN.AN_ID = LA.AN_ID INNER JOIN LOCALISED_STRING LS ON LS.LS_ID = LA.LS_ID");
}
```


# Step 5. Create a ISdmxObjectRetrievalManager instance

In the Program class at the Main method, we create a new instance of the `DatabaseRetrievalManager` we created in the previous steps.

```csharp
// create an instance of our retrieval manager.
ICommonSdmxObjectRetrievalManager retrievalManager = new DatabaseRetrievalManager();
```

# Step 6. Create an IHeader instance

Next, again in the Program class at the Main method we create a new instance of the `IHeader` interface using the `HeaderImpl` implementation.

```csharp
// Create a new HeaderImpl instance with ID “IDREF0001”, Sender ID “ZZ9”  
IHeader header = new HeaderImpl("IDREF001", "ZZ9"); // can be an instance or even a static field.
```

# Step 7. Create the query

Next we need to define what codelist we want. It can be a null value which means everything or it could something more specific which can be specified using the agency Id, the Id and/or the version.

In this example we specify all criteria, Agency ID, ID and Version.

```csharp
// Build the query.  
ICommonStructureQuery query = CommonStructureQueryCore 
     .Builder 
     .NewQuery(CommonStructureQueryType.Other, StructureOutputFormatEnumType.SdmxV21StructureDocument) 
     .SetAgencyIds("TEST_AGENCY") 
     .SetMaintainableIds("TEST") 
     .SetVersionRequests(new VersionRequestCore("1.2")) 
     .Build();
```

# Step 8. Get the codelist objects

Using the `ISdmxObjectRetrievalManager` from previous step and the query from the previous step request the codelists.

```csharp
// get the codelist objects. 
ISdmxObjects immutableObjects = new SdmxObjectsImpl(header); 
immutableObjects.Merge(codelistObjects);
```

## Step 9. Build the immutable object container

Using the header instance and the retrieved codelist from the previous step we create an immutable object container.

```csharp
// Create an immutable container with the header and the codelist objects.
// Note that immutable container can be modified.
ISdmxObjects immutableObjects = new SdmxObjectsImpl(header, codelistObjects);
```

---

## Step 10. Create an instance of the IStructureWriterManager

Create an instance of the `IStructureWriterManager` interface using the implementation from `SdmxStructureParser` module, `StructureWriterManager`.

```csharp
// Create the StructureWritingManager instance.
IStructureWriterManager structureWriterManager = new StructureWriterManager();
```

---

## Step 11. Create a SdmxStructureFormat instance with StructureOutputFormat SdmxV21StructureDocument

For SDMX v2.1 Structure XML file output we need to create the corresponding `IStructureFormat`.

```csharp
// SDMX v2.1. Create a SdmxStructureFormat instance with StructureOutputFormat SdmxV21StructureDocument.
// It can also be an instance or even a static field.
IStructureFormat formatV21 = new SdmxStructureFormat(
    StructureOutputFormat.GetFromEnum(StructureOutputFormatEnumType.SdmxV21StructureDocument));
```

---

## Step 12. Create a SdmxStructureFormat instance with StructureOutputFormat SdmxV2StructureDocument

For SDMX v2.0 Structure XML file output we need to create the corresponding `IStructureFormat`.

```csharp
// SDMX v2.0. Create a SdmxStructureFormat instance with StructureOutputFormat SdmxV2StructureDocument.
// It can also be an instance or even a static field.
IStructureFormat formatV20 = new SdmxStructureFormat(
    StructureOutputFormat.GetFromEnum(StructureOutputFormatEnumType.SdmxV2StructureDocument));
```

---

## Step 13. Write to the SDMX v2.1 structure file

Create a File stream to file `output.xml`. The “using”/Disposable pattern should be used.

Using as input:
- the immutable container from Step 9,
- the file stream,
- and the structure format from Step 11
pass them to the `StructureWritingManager` instance from Step 10.

Finally flush the stream.

An output stream is created for file `outputv21.xml` and then using the `structureWriterManager.WriteStructures()` method it writes the contents of the `immutableObjects` to `outputv21.xml`.

```csharp
// Create a File stream to file outputv21.xml. SDMX v2.1  
using (Stream fileStream = File.Create(@"..\..\Exercise Output\outputv21.xml")) 
{ 
    // Write the objects in SDMX v2.1 format. Then flush the output. 
    structureWriterManager.WriteStructures(immutableObjects, formatV21, fileStream); 
    fileStream.Flush(); 
}
```

---

## Step 14. Write to the SDMX v2.0 structure file

Create a File stream to file `outputv20.xml`. The “using”/Disposable pattern should be used.

An output stream is created for file `outputv20.xml` and then using the `structureWritingManager.WriteStructures()` method it writes the contents of the `immutableObjects` to `outputv20.xml`.

```csharp
// Create a File stream to file outputv20.xml. SDMX v2.0  
using (Stream fileStream = File.Create(@"..\..\Exercise Output\outputv20.xml")) 
{ 
    // Write the objects in SDMX v2.0 format. Then flush the output. 
    structureWriterManager.WriteStructures(immutableObjects, formatV20, fileStream); 
    fileStream.Flush(); 
}
```

---
## Step 15: Run!

From Visual Studio run the project. A DOS window should appear and then disappear. After that, please check for the two output files `outputv21.xml` and `outputv20.xml`.


# Writing Data While Reading Structures from a Stream

## SampleDataWriter Class

This class demonstrates how to write SDMX data while reading structures. The main method `WriteSampleData` populates two dataset series with dimensions, observations, and attributes.

```csharp
public class SampleDataWriter
{
    public SampleDataWriter() { }

    public void WriteSampleData(IStructureObject dsd, IDataflowObject dataflow, IDataWriterEngine dwe)
    {
        // (1) Start the dataset
        dwe.StartDataset(dataflow, dsd, null);

        // (2) Start the dataset series
        dwe.StartSeries();

        // (3) Write dimensions
        dwe.WriteSeriesKeyValue("FREQ", "Q");
        dwe.WriteSeriesKeyValue("REF_AREA", "IT");
        dwe.WriteSeriesKeyValue("ADJUSTMENT", "W");
        dwe.WriteSeriesKeyValue("STS_INDICATOR", "PEP");
        dwe.WriteSeriesKeyValue("STS_ACTIVITY", "NS0020");
        dwe.WriteSeriesKeyValue("STS_INSTITUTION", "1");
        dwe.WriteSeriesKeyValue("STS_BASE_YEAR", "2000");

        // (4) Write Attribute at Series Level
        dwe.WriteAttributeValue("TIME_FORMAT", "P3M");

        // (5) Write the observations
        dwe.WriteObservation("2000-Q1", "18.22");
        dwe.WriteObservation("2000-Q2", "17.63");

        // (6) Write Attribute at Observation Level
        dwe.WriteAttributeValue("OBS_STATUS", "C");

        // (7) Repeat the steps from 2 to 6 to create another dataset series
        dwe.StartSeries();
        dwe.WriteSeriesKeyValue("FREQ", "Q");
        dwe.WriteSeriesKeyValue("REF_AREA", "SP");
        dwe.WriteSeriesKeyValue("ADJUSTMENT", "W");
        dwe.WriteSeriesKeyValue("STS_INDICATOR", "PROD");
        dwe.WriteSeriesKeyValue("STS_ACTIVITY", "NS0020");
        dwe.WriteSeriesKeyValue("STS_INSTITUTION", "1");
        dwe.WriteSeriesKeyValue("STS_BASE_YEAR", "2000");
        dwe.WriteAttributeValue("TIME_FORMAT", "P3M");
        dwe.WriteObservation("2000-Q1", "18.22");
        dwe.WriteObservation("2000-Q2", "17.63");
        dwe.WriteAttributeValue("OBS_STATUS", "C");

        // (8) Close the dataset
        dwe.Close();
    }
}
```

## Steps for Writing Sample Data

1. **Start the dataset**

2. **Start the dataset series**  
   - Starting a new series automatically closes off any existing keys, attributes, or observations.

3. **Write dimensions**  
   - Set all required series key values such as frequency, area, indicator, etc.

4. **Write attribute at Series Level**  
   - Write any relevant metadata associated with the entire series using its attribute ID.

5. **Write numerical observation values**  
   - Include actual observation data, typically time series values.

6. **Write attribute at Observation Level**  
   - Add metadata for a specific observation, like quality flags or status indicators.

7. **Repeat steps 2 to 6**  
   - Create additional series within the same dataset as needed.

8. **Close the dataset**  
   - Finalizes and commits the data output.

## Step 2: Creating a class `ReadingStructuresFromStream`

This class reads an SDMX structure file from a stream and uses it to generate sample SDMX data output.

```csharp
class ReadingStructuresFromStream
{
    private IStructureParsingManager spm;

    public void ReadStructures(String structureFile, SdmxSchemaEnumType schema, String output)
    {
        // (1) Call the method getXmlWriter
        XmlWriter xmlWriter = getXmlWriter(output);

        // (2) Obtain IDataWriterEngine
        IDataWriterEngine compactWriter = new CompactDataWriterEngine(xmlWriter, SdmxSchema.GetFromEnum(schema));

        // (3) Read a structure file from a stream
        spm = new StructureParsingManager();
        ISdmxObjects structureObjects = new SdmxObjectsImpl();

        using (FileStream stream = File.Open(structureFile, FileMode.Open, FileAccess.Read))
        {
            using (IReadableDataLocation rdl = new ReadableDataLocationTmp(stream))
            {
                IStructureWorkspace structureWorkspace = spm.ParseStructures(rdl);
                structureObjects = structureWorkspace.GetStructureObjects(false);
            }
        }

        // (4) The IMaintainableRefObject is used to reference structures that extend IMaintainableObject
        IMaintainableRefObject dsdRef = new MaintainableRefObjectImpl("ESTAT", "STS", "2.2");
        IMaintainableRefObject flowRef = new MaintainableRefObjectImpl("ESTAT", "SSTSCONS_PROD_A", "1.0");

        // (5) Get the DataStructure and the Dataflow
        ISet<IDataStructureObject> dsd = structureObjects.GetDataStructures(dsdRef);
        ISet<IDataflowObject> dataflow = structureObjects.GetDataflows(flowRef);

        // (6) After obtaining our IDataWriterEngine, and the IDataStructureObject that we wish to create data for, we can write the dataset
        SampleDataWriter sampleDataWriter = new SampleDataWriter();
        sampleDataWriter.writeSampleData(dsd.FirstOrDefault(), dataflow.FirstOrDefault(), compactWriter);

        xmlWriter.Close();
    }

    public XmlWriter getXmlWriter(String output)
    {
        Stream stream = new FileStream(output, FileMode.Create);
        return XmlWriter.Create(stream, new XmlWriterSettings { Indent = true });
    }
}
```

First, we call the method `getXmlWriter` for getting the XML writer.

Then we obtain `IDataWriterEngine`. The `IDataWriterEngine` is an interface, which defines methods for writing series values and observation values.

After that, we read the structure file from a stream. The `StructureParsingManager` does not need to be told what type of data it is reading—it will determine this itself.  
This means that it does not matter what format the data was saved in from Chapter 1; the code does not need to change.

The `IReadableDataLocation` interface allows implementations to read data from various sources.

An `IStructureWorkspace` object is the result of parsing a stream.  
The `IStructureWorkspace` is intended to be a transitory object: it is used to obtain the `SdmxObjects` information and then discarded.

The `IMaintainableRefObject` is used to reference structures that extend the `IMaintainableObject` interface.  
The `IMaintainableRefObject` defines the agency ID, the ID of the maintainable structure, and the version of the maintainable structure.

Then we get the `DataStructure` and the `Dataflow`.

After obtaining our `IDataWriterEngine`, and the `IDataStructureObject` that we wish to create data for, we can write the dataset.

At the last step, we close the XML writer.

---

The output is an **XML file**.

```xml
<?xml version="1.0" encoding="utf-8"?>
<message:StructureSpecificData xmlns:message="http://www.sdmx.org/resources/sdmxml/schemas/v2_1/message"
    xmlns:ns1="urn:sdmx:org.sdmx.infomodel.datastructure.DataStructure=ESTAT:STS(2.2):ObsLevelDim:TIME_PERIOD"
    xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
    xsi:schemaLocation="http://www.sdmx.org/resources/sdmxml/schemas/v2_1/message SDMXMessage.xsd">

  <message:Header>
    <message:ID>063592926666225984</message:ID>
    <message:Test>false</message:Test>
    <message:Prepared>2014-03-07T12:57:46</message:Prepared>
    <message:Sender id="ESTAT"/>
    <message:Structure structureRef="ESTAT_STS_2_2"
        namespace="urn:sdmx:org.sdmx.infomodel.datastructure=ESTAT:STS(2.2):ObsLevelDim:TIME_PERIOD"
        dimensionAtObservation="TIME_PERIOD">
      <common:Structure xmlns:common="http://www.sdmx.org/resources/sdmxml/schemas/v2_1/common">
        <Ref agencyID="ESTAT" id="STS" version="2.2"/>
      </common:Structure>
    </message:Structure>
  </message:Header>

  <message:DataSet ss:dataScope="DataStructure" xsi:type="ns1:DataSetType" ss:structureRef="ESTAT_STS_2_2"
      xmlns:ss="http://www.sdmx.org/resources/sdmxml/schemas/v2_1/data/structurespecific">

    <Series FREQ="Q" REF_AREA="IT" ADJUSTMENT="W" STS_INDICATOR="E_P" STS_ACTIVITY="NS0020" STS_INSTITUTION="1"
        STS_BASE_YEAR="2000" TIME_FORMAT="P3M">
      <Obs TIME_PERIOD="2000-Q1" OBS_VALUE="18.22"/>
      <Obs TIME_PERIOD="2000-Q2" OBS_VALUE="17.63" OBS_STATUS="C"/>
    </Series>

    <Series FREQ="Q" REF_AREA="SP" ADJUSTMENT="N" STS_INDICATOR="PROD" STS_ACTIVITY="NS0030" STS_INSTITUTION="1"
        STS_BASE_YEAR="2001" TIME_FORMAT="P1M">
      <Obs TIME_PERIOD="2000-Q1" OBS_VALUE="18.22"/>
      <Obs TIME_PERIOD="2000-Q2" OBS_VALUE="17.63" OBS_STATUS="S"/>
    </Series>

  </message:DataSet>
</message:StructureSpecificData>

```

# Chapter 13 – Error Handling

By default, Semantic Errors are returned together with only a numeric code. To format the errors in a human-readable mode, a message resolver has to be passed to `SdmxException.SetMessageResolver`:

```csharp
SdmxException.SetMessageResolver(new MessageDecoder());
```

This needs to be set only once per process, e.g. when your application or web service starts.


A full list of SdmxSource error codes and their descriptions can be found at the following location:

[ExceptionMessages.resx](https://webgate.ec.europa.eu/CITnet/stash/projects/SDMXRI/repos/sdmxsource.net/browse/SdmxSourceUtil/ExceptionMessages.resx#121)


# Chapter 14 – Special Considerations

## Primary vs Measures

In **SDMX 3.0**, the DSD no longer has only one measure but can have **multiple measures**.  
To accommodate this, new properties were created on the `IDataStructureObject` (`Measures`, `MeasureList`), but for compatibility reasons, the old property (`PrimaryMeasure`) is still used in some places.

### Implementation Detail

The implementation already treats older **SDMX 2.1 DSD** `PrimaryMeasure` as a `Measure` by **adding it to the list of Measures**, and there is ongoing effort to **deprecate `PrimaryMeasure`**, though **some consumers still rely on it**.

```csharp
public interface IMeasureList : IIdentifiableObject
{
    /// <summary>
    /// Gets the primary measure, this can not be null
    /// Obsolete in SDMX v3.0.0 schema
    /// </summary>
    /// <value></value>
    IMeasure PrimaryMeasure { get; }

    /// <summary>
    /// Gets the SDMX measures
    /// Introduced in SDMX v3.0.0 schema
    /// </summary>
    IList<IMeasure> Measures { get; }
}
```

## Hierarchy

**Hierarchy** is one of the structure types that has **changed quite a bit**, but due to its limited use, instead of updating the object (`HierarchyCore`) used for it, a new object (`HierarchyCore30`) was created.

These two objects share a **common interface**: `IHierarchy`.

This allows handling of **mixed SDMX versions** (e.g., **2.1 and 3.0 hierarchies**) within the same database and return logic.

---

## isFinal vs SDMX 3.0.0 Unstable Versions

In **SDMX 3.0**, the `isFinal` attribute is no longer used.  
An artefact is considered **final or not based on the version string**:

- `"1.0.3"` → **final**
- `"1.0.3-draft"` → **not final**

This seemingly minor change required:
- Modifications to **SDMX Source**
- Adjustments in the **backend**
- Changes in the **database schema**

Previously, the database held `isFinal` as a dedicated column.  
With SDMX 3.0, a new column `"EXTENSION"` was introduced, and `isFinal` is now treated as a **view alias** based on the extension.

### Example

**SDMX 2.1**
```xml
<str:DataStructure agencyID="EXAMPLE" id="DSD1" version="1.0.3" isFinal="false">
```

**SDMX 3.0.0**

```xml
<str:DataStructure agencyID="EXAMPLE" id="DSD1" version="1.0.3-draft">
```