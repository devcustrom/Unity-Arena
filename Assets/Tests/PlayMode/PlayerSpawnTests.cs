using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public sealed class PlayerSpawnTests
{
    [UnityTest]
    public IEnumerator Arena01_SpawnsPlayerWithRequiredComponents()
    {
        SceneManager.LoadScene("Arena_01");
        yield return null;
        yield return null;

        GameObject player = GameObject.Find("PF_FirstPersonPlayer");

        Assert.IsNotNull(player, "PlayerSpawner не создал PF_FirstPersonPlayer.");

        Assert.IsNotNull(
            player.GetComponent<CharacterController>(),
            "На Player нет CharacterController.");

        Assert.IsNotNull(player.GetComponent("PlayerInputReader"), "Нет PlayerInputReader.");
        Assert.IsNotNull(player.GetComponent("PlayerMovement"), "Нет PlayerMovement.");
        Assert.IsNotNull(player.GetComponent("PlayerLook"), "Нет PlayerLook.");
        Assert.IsNotNull(player.GetComponent("ObstaclePusher"), "Нет ObstaclePusher.");
        Assert.IsNotNull(player.GetComponent("PlayerFallRespawner"), "Нет PlayerFallRespawner.");

        Assert.IsNull(player.GetComponent<CapsuleCollider>(), "Лишний CapsuleCollider.");
        Assert.IsNull(player.GetComponent<Rigidbody>(), "Лишний Rigidbody на Player.");

        Camera camera = player.GetComponentInChildren<Camera>(true);

        Assert.IsNotNull(camera, "В Player нет камеры.");
        Assert.AreEqual("MainCamera", camera.tag, "Камера Player не имеет тег MainCamera.");
        Assert.AreEqual(1, player.GetComponentsInChildren<AudioListener>(true).Length,
            "AudioListener должен быть ровно один.");
        Assert.AreEqual(1, Camera.allCameras.Length, "В сцене должна быть одна камера Player.");

        Assert.Less(
            Vector3.Distance(player.transform.position, new Vector3(0f, 0.1f, -8f)),
            1.5f,
            "Player появился не в PlayerSpawnPoint.");

        GameObject walls = GameObject.Find("Walls");
        Assert.IsNotNull(walls, "Нет группы Walls.");
        Assert.AreEqual(4, walls.transform.childCount, "Должно быть четыре стены.");

        GameObject staticGroup = GameObject.Find("StaticObstacles");
        GameObject physicsGroup = GameObject.Find("PhysicsObstacles");

        Assert.IsNotNull(staticGroup, "Нет StaticObstacles.");
        Assert.IsNotNull(physicsGroup, "Нет PhysicsObstacles.");
        Assert.AreEqual(2, staticGroup.transform.childCount, "Должно быть два статических препятствия.");
        Assert.AreEqual(3, physicsGroup.transform.childCount, "Должно быть три физических препятствия.");

        for (int i = 0; i < staticGroup.transform.childCount; i++)
        {
            Assert.IsNull(
                staticGroup.transform.GetChild(i).GetComponent<Rigidbody>(),
                "У статического препятствия не должно быть Rigidbody.");
        }

        for (int i = 0; i < physicsGroup.transform.childCount; i++)
        {
            Rigidbody body = physicsGroup.transform.GetChild(i).GetComponent<Rigidbody>();

            Assert.IsNotNull(body, "У физического препятствия нет Rigidbody.");
            Assert.IsFalse(body.isKinematic, "Физическое препятствие не должно быть kinematic.");
            Assert.AreEqual(2f, body.mass, 0.01f, "Масса физического препятствия должна быть 2.");
        }
    }
}
