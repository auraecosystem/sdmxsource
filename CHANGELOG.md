# Changelog

## SdmxSource.NET_v1.6.0 (2017-10-31)

## Details

This release includes

1. A micro-data enhancement, the SDMX writers have been modified so it doesn't write a `NaN` when no observation value is given
1. Add an `Other` data type, so new data formats writers and readers can use it
1. Added in programmers guide a new chapter explaining how to make SdmxSource output human readable error messages
1. Avoid encapsulating exceptions into other exceptions when there is no added value in some cases

## Tickets

The following new features added:

- SDMXRI-564: EGR Obs value NaN vs no value output
- SDMXRI-563: ISTAT RDF Writer
- SDMXRI-531: Document MessageDecoder and Error codes
- SDMXSOURCE-10: wrong exception handling when catching Throwable

## SdmxSource.NET_v1.5.0 (2017-10-06)

## Details

This release adds support for reporting periods such as yyyy-Mmm, yyyy-A1, yyyy-Dddd and `REPORTING_START_YEAR_DAY` attribute

Specifically:

- a class [ReportingTimePeriod](https://webgate.ec.europa.eu/CITnet/stash/projects/SDMXRI/repos/sdmxsource.net/browse/SdmxSourceUtil/Sdmxsource/Sdmx/Util/Date/ReportingTimePeriod.cs?at=refs%2Fheads%2F1.5.0) has been added to convert between gregorian and reporting periods.
- The data reader engines `IDataReaderEngine` for SDMX v2.1 XML formats have been modified to convert reporting periods to gregorian, taking in consideration the `REPORTING_START_YEAR_DAY` attribute if it exists. Normally tools using those readers should not be modified. If a reporting period is encountered like `2001-M01` then the reader will produce `2001-01`
- A decorator data writer engine, [ReportingPeriodDataWriterEngine](https://webgate.ec.europa.eu/CITnet/stash/projects/SDMXRI/repos/sdmxsource.net/browse/SdmxDataParser/Engine/ReportingPeriodDataWriterEngine.cs?at=refs%2Fheads%2F1.5.0) has been added which will convert gregorian periods to reporting periods, so the output will have values like `2001-A1` instead of `2001`. This is not automatically used, the developer must explicitly use it to decorate an existing data writer engine.
- Data Queries, both REST and SOAP 2.1, will translate requests with reporting period to gregorian.

## Tickets

- SDMXSOURCE-9: Support for reporting periods (yyyy-Mmm, yyyy-A1, yyyy-Dddd)

## SdmxSource.NET_v1.4.2 (2017-04-25)

The following new features added:

- SDMXRI-466: MSD/MDF persist/retrieve
- SDMXRI-489: SdxmSource mutable TextFormat Bean/Object doesn't have start/endTime
- SDMXRI-488: SdmxSource (Java,.NET, .Org) TextFormat Multilingual property not correctly handled
- SDMXRI-487: Modify ISTAT retriever code to be compatible future SDMX RI proof
- SDMXRI-427: Language 'la'
- SDMXRI-464: NsiWebService: issue on localisation codes

The following bugs have been corrected:

- SDMXRI-258: GenericData flat dataset generation issue