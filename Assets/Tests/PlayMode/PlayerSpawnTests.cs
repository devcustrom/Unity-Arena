using System.Collections;
using System.Linq;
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

        GameObject spawnPoint = GameObject.Find("PlayerSpawnPoint");
        Assert.IsNotNull(spawnPoint, "Нет PlayerSpawnPoint.");

        Assert.Less(
            Vector3.Distance(player.transform.position, spawnPoint.transform.position),
            1.5f,
            "Player появился не в PlayerSpawnPoint.");

        GameObject walls = GameObject.Find("Walls");
        Assert.IsNotNull(walls, "Нет группы Walls.");
        Assert.GreaterOrEqual(walls.transform.childCount, 4, "Должно быть не менее четырёх стен.");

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

    [UnityTest]
    public IEnumerator Arena01_HasTerrainRouteAndFallRespawner()
    {
        SceneManager.LoadScene("Arena_01");
        yield return null;
        yield return null;

        Terrain terrain = Object.FindAnyObjectByType<Terrain>();

        Assert.IsNotNull(terrain, "В сцене нет Terrain.");
        Assert.AreEqual(new Vector3(200f, 25f, 200f), terrain.terrainData.size, "Неверный размер Terrain.");

        string[] layerNames = terrain.terrainData.terrainLayers
            .Select(layer => layer.name)
            .ToArray();

        Assert.IsTrue(layerNames.Any(name => name.Contains("Grass")), "Нет слоя Grass.");
        Assert.IsTrue(layerNames.Any(name => name.Contains("Dirt")), "Нет слоя Dirt.");
        Assert.IsTrue(layerNames.Any(name => name.Contains("Rock")), "Нет слоя Rock.");
        Assert.IsTrue(layerNames.Any(name => name.Contains("Path")), "Нет слоя Path.");

        Vector2[] route =
        {
            new(0f, -80f),
            new(-14f, -58f),
            new(10f, -32f),
            new(-8f, -5f),
            new(6f, 24f)
        };

        foreach (Vector2 point in route)
        {
            Vector3 origin = new(point.x, 40f, point.y);
            Assert.IsTrue(
                Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 80f, ~0, QueryTriggerInteraction.Ignore),
                "Маршрут не опирается на коллайдер в точке " + point);

            float slope = Vector3.Angle(hit.normal, Vector3.up);
            Assert.LessOrEqual(slope, 46f, "Слишком крутой склон на маршруте: " + slope);
        }

        bool gateBlocked = Physics.CheckCapsule(
            new Vector3(0f, 5.2f, 50f),
            new Vector3(0f, 6.6f, 50f),
            0.35f,
            ~0,
            QueryTriggerInteraction.Ignore);
        Assert.IsFalse(gateBlocked, "Проход ворот арены заблокирован.");

        GameObject modular = GameObject.Find("ModularStructures");
        Assert.IsNotNull(modular, "Нет ModularStructures.");

        foreach (Transform child in modular.transform)
        {
            Assert.Greater(
                child.GetComponentsInChildren<Collider>(true).Length,
                0,
                "У крупного объекта нет Collider: " + child.name);
        }

        GameObject decorations = GameObject.Find("Decorations");
        Assert.IsNotNull(decorations, "Нет Decorations.");

        foreach (Transform child in decorations.transform)
        {
            if (child.name.StartsWith("PF_Tree") || child.name.StartsWith("PF_Rock"))
            {
                Assert.Greater(
                    child.GetComponentsInChildren<Collider>(true).Length,
                    0,
                    "У крупного декора нет Collider: " + child.name);
            }
        }

        GameObject player = GameObject.Find("PF_FirstPersonPlayer");
        GameObject spawnPoint = GameObject.Find("PlayerSpawnPoint");

        Assert.IsNotNull(player, "Нет Player.");
        Assert.IsNotNull(spawnPoint, "Нет PlayerSpawnPoint.");

        player.transform.position = new Vector3(0f, -20f, 0f);
        yield return null;
        yield return null;

        Assert.Less(
            Vector3.Distance(player.transform.position, spawnPoint.transform.position),
            2f,
            "PlayerFallRespawner не вернул Player в точку появления.");
    }
}
