namespace Org.Sdmxsource.Sdmx.DataParser.Engine
{
    using Api.Constants.InterfaceConstant;
    using Api.Engine;
    using Api.Model.Objects.Base;

    using SdmxObjects.Model.Objects.Base;

    /// <inheritdoc />
    /// <summary>
    /// Data writer that calculates the TIME_PERIOD using the defaut value for StartYear
    /// </summary>
    /// <seealso cref="T:Org.Sdmxsource.Sdmx.DataParser.Engine.ReportingPeriodDataWriterEngineBase" />
    public class GregorianPeriodNoStartYearDataWriterEngine : ReportingPeriodDataWriterEngineBase
    {
        /// <inheritdoc />
        /// <summary>
        /// Initializes a new instance of the <see cref="T:Org.Sdmxsource.Sdmx.DataParser.Engine.GregorianPeriodNoStartYearDataWriterEngine" /> class.
        /// </summary>
        /// <param name="decoratedEngine">The decorated engine.</param>
        public GregorianPeriodNoStartYearDataWriterEngine(IDataWriterEngine decoratedEngine) : base(decoratedEngine)
        {
        }

        /// <summary>
        /// </summary>
        /// <param name="observationConceptId"></param>
        /// <param name="obsConceptValue"></param>
        /// <param name="obsValue"></param>
        /// <param name="annotations"></param>
        /// <inheritdoc />
        public override void WriteObservation(string observationConceptId, string obsConceptValue, string obsValue, params IAnnotation[] annotations)
        {
            if (DimensionObject.TimeDimensionFixedId.Equals(observationConceptId) && this.ReportingPeriodConverter.CheckReportingPeriod(obsConceptValue, this.ReportingStartYearDate))
            {
                var gregorianPeriod = this.ReportingPeriodConverter.ToGregorianPeriod(obsConceptValue, this.ReportingStartYearDate);
                var gregorianPeriodDate = new SdmxDateCore(gregorianPeriod.PeriodStart, gregorianPeriod.Frequency);
                this.DecoratedEngine.WriteObservation(observationConceptId, gregorianPeriodDate.DateInSdmxFormat, obsValue, annotations);
            }
            else
            {
                this.DecoratedEngine.WriteObservation(observationConceptId, obsConceptValue, obsValue, annotations);
            }
        }

        /// <inheritdoc />
        public override void WriteSeriesKeyValue(string id, string value)
        {
            if (DimensionObject.TimeDimensionFixedId.Equals(id) && this.ReportingPeriodConverter.CheckReportingPeriod(value, this.ReportingStartYearDate))
            {
                var gregorianPeriod = this.ReportingPeriodConverter.ToGregorianPeriod(value, this.ReportingStartYearDate);
                var gregorianPeriodDate = new SdmxDateCore(gregorianPeriod.PeriodStart, gregorianPeriod.Frequency);
                this.DecoratedEngine.WriteSeriesKeyValue(id, gregorianPeriodDate.DateInSdmxFormat);
            }
            else
            {
                this.DecoratedEngine.WriteSeriesKeyValue(id, value);
            }
        }
    }
}