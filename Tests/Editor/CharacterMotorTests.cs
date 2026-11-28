using NUnit.Framework;
using UnityEngine;

namespace ITKamianets.Engine.Character.Editor.Tests
{
    public class CharacterMotorTests
    {
        // A step on a slope: the move follows the tilt, so its horizontal part is shorter than the wanted speed.
        static float SteadySpeed(float slopeDegrees, float deltaTime, float target, float acceleration)
        {
            var cos = Mathf.Cos(slopeDegrees * Mathf.Deg2Rad);
            var planar = Vector3.zero;
            for (var t = 0f; t < 5f; t += deltaTime)
            {
                var horizontal = Vector3.MoveTowards(planar, new Vector3(0f, 0f, target), acceleration * deltaTime);
                var expected = horizontal * deltaTime * cos; // what following the ground leaves of the horizontal move
                var actual = expected;                        // nothing in the way
                planar = CharacterMotor.KeepPlanarVelocity(horizontal, expected, actual);
            }
            return planar.magnitude;
        }

        [Test]
        public void Slope_speed_does_not_depend_on_the_frame_rate()
        {
            var at30 = SteadySpeed(25f, 1f / 30f, 5f, 40f);
            var at240 = SteadySpeed(25f, 1f / 240f, 5f, 40f);
            Assert.AreEqual(5f, at30, 1e-3f);
            Assert.AreEqual(5f, at240, 1e-3f);
        }

        [Test]
        public void A_wall_still_takes_the_speed_away()
        {
            var wanted = new Vector3(0f, 0f, 5f);
            var expected = new Vector3(0f, 0f, 0.1f);
            Assert.AreEqual(Vector3.zero, CharacterMotor.KeepPlanarVelocity(wanted, expected, Vector3.zero));
            Assert.AreEqual(2.5f, CharacterMotor.KeepPlanarVelocity(wanted, expected, new Vector3(0f, 0f, 0.05f)).z, 1e-4f);
            Assert.AreEqual(wanted, CharacterMotor.KeepPlanarVelocity(wanted, Vector3.zero, Vector3.zero), "standing still keeps what was wanted");
        }
    }
}
