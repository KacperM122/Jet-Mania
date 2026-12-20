using System;
using FighterSim.Runtime.Combat;
using NUnit.Framework;
using UnityEngine;

namespace FighterSim.Tests
{
    public sealed class CombatLogicEditModeTests
    {
        private GameObject _targetA;
        private GameObject _targetB;

        [SetUp]
        public void SetUp()
        {
            _targetA = new GameObject("TargetA");
            _targetB = new GameObject("TargetB");
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(_targetA);
            UnityEngine.Object.DestroyImmediate(_targetB);
        }

        [Test]
        public void FindClosest_ReturnsNearestTarget()
        {
            // Arrange
            var selector = new TargetSelector();
            _targetA.transform.position = new Vector3(0f, 0f, 500f);
            _targetB.transform.position = new Vector3(0f, 0f, 120f);

            // Act
            GameObject result = selector.FindClosest(Vector3.zero, new[] { _targetA, _targetB }, 50000f);

            // Assert
            Assert.AreEqual(_targetB, result);
        }

        [Test]
        public void FindClosest_WhenTargetsEmpty_ReturnsNull()
        {
            // Arrange
            var selector = new TargetSelector();

            // Act
            GameObject result = selector.FindClosest(Vector3.zero, Array.Empty<GameObject>(), 50000f);

            // Assert
            Assert.IsNull(result);
        }

        [Test]
        public void FindClosest_IgnoresNullEntriesInArray()
        {
            // Arrange
            var selector = new TargetSelector();
            _targetA.transform.position = new Vector3(0f, 0f, 300f);

            // Act
            GameObject result = selector.FindClosest(Vector3.zero, new GameObject[] { null, _targetA }, 50000f);

            // Assert
            Assert.AreEqual(_targetA, result);
        }

        [Test]
        public void FindClosest_WhenAllTargetsBeyondInitialMaxDistance_ReturnsNull()
        {
            // Arrange
            var selector = new TargetSelector();
            _targetA.transform.position = new Vector3(0f, 0f, 1000f);

            // Act
            GameObject result = selector.FindClosest(Vector3.zero, new[] { _targetA }, 500f);

            // Assert
            Assert.IsNull(result);
        }

        [Test]
        public void ComputeAngularVelocity_WhenAlignedWithTarget_IsNearZero()
        {
            // Arrange
            var guidance = new MissileGuidanceCalculator();

            // Act
            Vector3 angular = guidance.ComputeAngularVelocity(
                currentUp: Vector3.up,
                missilePos: Vector3.zero,
                targetPos: new Vector3(0f, 200f, 0f),
                rotateSpeed: 2f);

            // Assert
            Assert.Less(angular.magnitude, 0.001f);
        }

        [Test]
        public void ComputeAngularVelocity_ScalesWithRotateSpeed()
        {
            // Arrange
            var guidance = new MissileGuidanceCalculator();
            Vector3 target = new Vector3(100f, 100f, 0f);

            // Act
            Vector3 slow = guidance.ComputeAngularVelocity(Vector3.up, Vector3.zero, target, 1f);
            Vector3 fast = guidance.ComputeAngularVelocity(Vector3.up, Vector3.zero, target, 3f);

            // Assert
            Assert.AreEqual(slow.magnitude * 3f, fast.magnitude, 0.01f);
        }

        [Test]
        public void Adjust_ClampsThrottleBetweenZeroAndMax()
        {
            // Arrange
            var throttle = new ThrottleController();

            // Act
            float afterIncrease = throttle.Adjust(200f);
            float afterDecrease = throttle.Adjust(-500f);

            // Assert
            Assert.AreEqual(100f, afterIncrease, 0.001f);
            Assert.AreEqual(0f, afterDecrease, 0.001f);
        }

        [Test]
        public void Adjust_AccumulatesPositiveAndNegativeDelta()
        {
            // Arrange
            var throttle = new ThrottleController();

            // Act
            throttle.Adjust(5f);
            float result = throttle.Adjust(-1.5f);

            // Assert
            Assert.AreEqual(3.5f, result, 0.001f);
        }

        [Test]
        public void ComputeResponseModifier_MatchesMassFormula()
        {
            // Arrange
            var throttle = new ThrottleController();

            // Act
            float modifier = throttle.ComputeResponseModifier(mass: 50f, responsiveness: 10f);

            // Assert
            Assert.AreEqual(50f, modifier, 0.001f);
        }

        [Test]
        public void ComputeResponseModifier_WhenMassNonPositive_Throws()
        {
            // Arrange
            var throttle = new ThrottleController();

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => throttle.ComputeResponseModifier(0f, 10f));
        }
    }
}
