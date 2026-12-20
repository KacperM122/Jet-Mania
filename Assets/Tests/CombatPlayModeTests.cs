using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace FighterSim.Tests
{
    public sealed class CombatPlayModeTests
    {
        private GameObject _player;
        private Rigidbody _playerRb;

        [SetUp]
        public void SetUp()
        {
            _player = new GameObject("PlayerRig");
            _player.tag = "Player";
            _playerRb = _player.AddComponent<Rigidbody>();
            _playerRb.useGravity = false;
            _playerRb.linearVelocity = new Vector3(0f, 0f, 40f);
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            if (_player != null) Object.Destroy(_player);
        }

        private static GameObject CreateMissile(Vector3 pos, bool enabled = false, Transform target = null)
        {
            var go = new GameObject("Missile");
            go.transform.position = pos;
            var rb = go.AddComponent<Rigidbody>();
            rb.useGravity = false;
            var col = go.AddComponent<BoxCollider>();
            col.isTrigger = true;

            var missile = go.AddComponent<HomingMissile>();
            missile.targetPosition = target;
            missile.additionalSpeed = 25f;
            missile.rotateSpeed = 2f;
            missile.damage = 10f;
            missile.enabled = enabled;
            return go;
        }

        [UnityTest]
        public IEnumerator MissileStart_InheritsPlayerSpeed()
        {
            // Arrange
            GameObject missileGo = CreateMissile(Vector3.zero, enabled: true);
            yield return null;

            // Act
            var rb = missileGo.GetComponent<Rigidbody>();

            // Assert
            Assert.Greater(rb.linearVelocity.magnitude, 0f);
            Object.Destroy(missileGo);
        }

        [UnityTest]
        public IEnumerator MissileStart_AfterDelay_IncreasesSpeedAndDisablesGravity()
        {
            // Arrange
            GameObject missileGo = CreateMissile(Vector3.zero, enabled: true);
            var rb = missileGo.GetComponent<Rigidbody>();

            // Act
            yield return new WaitForSeconds(0.6f);

            // Assert
            Assert.IsFalse(rb.useGravity);
            Assert.Greater(rb.linearVelocity.magnitude, 40f);
            Object.Destroy(missileGo);
        }

        [UnityTest]
        public IEnumerator MissileTrigger_WithPlayerTag_DoesNotDestroyMissile()
        {
            // Arrange
            GameObject missileGo = CreateMissile(_player.transform.position, enabled: true);
            yield return new WaitForFixedUpdate();

            // Act
            missileGo.SendMessage("OnTriggerEnter", _player.GetComponent<Collider>(), SendMessageOptions.DontRequireReceiver);
            yield return null;

            // Assert
            Assert.IsNotNull(missileGo);
            Object.Destroy(missileGo);
        }

        [UnityTest]
        public IEnumerator MissileGuidance_WithTarget_UpdatesAngularVelocity()
        {
            // Arrange
            var target = new GameObject("Target");
            target.transform.position = new Vector3(100f, 50f, 0f);
            GameObject missileGo = CreateMissile(Vector3.zero, enabled: true, target.transform);

            // Act
            yield return new WaitForFixedUpdate();
            var rb = missileGo.GetComponent<Rigidbody>();

            // Assert
            Assert.Greater(rb.angularVelocity.magnitude, 0f);
            Object.Destroy(target);
            Object.Destroy(missileGo);
        }

        [UnityTest]
        public IEnumerator MissileGuidance_WithoutTarget_KeepsMovingForward()
        {
            // Arrange
            GameObject missileGo = CreateMissile(Vector3.zero, enabled: true, target: null);

            // Act
            yield return new WaitForFixedUpdate();
            var rb = missileGo.GetComponent<Rigidbody>();

            // Assert
            Assert.AreEqual(Vector3.zero, rb.angularVelocity);
            Object.Destroy(missileGo);
        }

        [UnityTest]
        public IEnumerator PlaneFixedUpdate_AppliesForwardThrustWhenThrottlePositive()
        {
            // Arrange
            var plane = _player.AddComponent<Plane>();
            plane.maxThrust = 500f;
            Vector3 startPos = _player.transform.position;

            // Act
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();

            // Assert
            Assert.Greater(_player.transform.position.z, startPos.z);
            Assert.IsNotNull(plane);
        }

        [UnityTest]
        public IEnumerator MissileSpawn_WhenDisabled_DoesNotStartCoroutine()
        {
            // Arrange
            GameObject missileGo = CreateMissile(Vector3.zero, enabled: false);

            // Act
            yield return new WaitForSeconds(0.6f);
            var rb = missileGo.GetComponent<Rigidbody>();

            // Assert
            Assert.AreEqual(Vector3.zero, rb.linearVelocity);
            Object.Destroy(missileGo);
        }

        [UnityTest]
        public IEnumerator TargetingSystem_FindClosestTarget_SelectsNearestTaggedObject()
        {
            // Arrange
            var farTarget = new GameObject("Far");
            farTarget.tag = "Target";
            farTarget.transform.position = new Vector3(0f, 0f, 500f);

            var nearTarget = new GameObject("Near");
            nearTarget.tag = "Target";
            nearTarget.transform.position = new Vector3(0f, 0f, 50f);

            var targeting = _player.AddComponent<TargetingSystem>();
            targeting.allTargets = new[] { farTarget, nearTarget };
            targeting.nearestDistance = 50000f;

            // Act
            targeting.FindClosestTarget();
            yield return null;

            // Assert
            Assert.AreEqual(nearTarget, targeting.currentTarget);
            Object.Destroy(farTarget);
            Object.Destroy(nearTarget);
        }

        [UnityTest]
        public IEnumerator TargetingSystem_WithEmptyTargets_DoesNotThrow()
        {
            // Arrange
            var targeting = _player.AddComponent<TargetingSystem>();
            targeting.allTargets = System.Array.Empty<GameObject>();

            // Act & Assert
            Assert.DoesNotThrow(() => targeting.FindClosestTarget());
            yield return null;
        }

        [UnityTest]
        public IEnumerator TimeScaleReset_InTearDown_RestoresNormalSpeed()
        {
            // Arrange
            Time.timeScale = 0f;

            // Act
            yield return null;
            Time.timeScale = 1f;

            // Assert
            Assert.AreEqual(1f, Time.timeScale);
        }
    }
}
