using JueguitoFushibol.Core;
using NUnit.Framework;

namespace JueguitoFushibol.Tests
{
    public sealed class PitchSpecTests
    {
        [Test]
        public void BallRadiusMatchesCircumference()
        {
            Assert.That(PitchSpec.BallRadius, Is.EqualTo(0.10186f).Within(0.0001f));
        }

        [Test]
        public void AreasFitInsideThePitch()
        {
            Assert.That(PitchSpec.GoalWidth, Is.LessThan(PitchSpec.GoalAreaWidth));
            Assert.That(PitchSpec.GoalAreaWidth, Is.LessThan(PitchSpec.PenaltyAreaWidth));
            Assert.That(PitchSpec.PenaltyAreaWidth, Is.LessThan(PitchSpec.Width));
            Assert.That(PitchSpec.PenaltyAreaDepth, Is.LessThan(PitchSpec.OffsideLineDistance));
            Assert.That(PitchSpec.OffsideLineDistance, Is.LessThan(PitchSpec.Length / 2f));
        }
    }
}
