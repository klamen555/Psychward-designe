
using System.Collections.Generic;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine;

public class PlSpawnManager : MonoBehaviour
{
    [Header("Settings")]
    public GameObject cell1Prefab;
    public GameObject cell2Prefab;
    public Transform player;

    [Header("Camera & UI")]
    public Camera mainCamera;
    public GameObject spawnButtonUI; // Volitelné: tlaèítko nebo panel, který po spawnu zmizí

    private List<Transform> spawnBuildings = new List<Transform>();

    public void RegisterBuilding(GameObject building)
    {
        string buildingName = building.name.Replace("(Clone)", "").Trim();

        if ((cell1Prefab != null && buildingName == cell1Prefab.name) ||
            (cell2Prefab != null && buildingName == cell2Prefab.name))
        {
            spawnBuildings.Add(building.transform);
            Debug.Log("Spawn buildings: " + spawnBuildings.Count);
        }
    }

    public void RandomSpawn()
    {
        if (spawnBuildings.Count == 0 || player == null)
        {
            Debug.LogWarning("Chybí registrované budovy nebo reference na hráèe!");
            return;
        }

        player.gameObject.SetActive(true);

        int randomIndex = Random.Range(0, spawnBuildings.Count);
        Transform selectedSpawn = spawnBuildings[randomIndex];


        CharacterController controller = player.GetComponent<CharacterController>();
        if (controller != null) controller.enabled = false;

        player.position = selectedSpawn.position + Vector3.up;
        player.rotation = selectedSpawn.rotation;

        if (controller != null) controller.enabled = true;


        PlayerMovement playerMovement = player.GetComponent<PlayerMovement>();
        if (mainCamera != null && playerMovement != null && playerMovement.cameraHolder != null)
        {
            mainCamera.transform.SetParent(playerMovement.cameraHolder);
            mainCamera.transform.localPosition = Vector3.zero;
            mainCamera.transform.localRotation = Quaternion.identity;
        }


        if (spawnButtonUI != null)
        {
            spawnButtonUI.SetActive(false);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}