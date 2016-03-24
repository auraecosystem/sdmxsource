using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Process;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Process;

namespace SdmxObjectsTests
{
    [TestFixture]
    internal class ProcessSuperObjectTests
    {
        [SetUp]
        public virtual void SetUp()
        {
            process = Utils.Process;
            processSteps =
                Utils.ProcessSteps.Select(x => new ProcessStepSuperObject(x, new List<IInputOutputSuperObject>()
                    , new List<IInputOutputSuperObject>(), x.Computation, x.Transitions.ToList(), null));
        }

        private IEnumerable<ProcessStepSuperObject> processSteps;
        private IProcessObject process;

        /// <summary>
        ///     Creates the sut.
        /// </summary>
        /// <returns></returns>
        public ProcessSuperObject CreateSUT()
        {
            return new ProcessSuperObject(process, new List<IProcessStepSuperObject>(processSteps));
        }

        public class When_constructing_a_ProcessSuperObject : ProcessSuperObjectTests
        {
            [Test]
            public void Should_be_able_to_construct_object()
            {
                CreateSUT();
            }

            [Test]
            public void Should_have_the_same_process_steps_as_the_original_ICategoryObject()
            {
                var sut = CreateSUT();

                sut.ProcessSteps.Should().OnlyContain(x => processSteps.ToList().Exists(y => x.Id == y.Id));
            }
        }
    }
}