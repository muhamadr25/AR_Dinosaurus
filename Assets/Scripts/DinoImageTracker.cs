
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class DinoImageTracker : MonoBehaviour
{
    [Header("AR Image Manager")]
    [SerializeField] private ARTrackedImageManager imageManager;

    [Header("Dinosaur Prefabs")]
    [SerializeField] private GameObject pachyPrefab;
    [SerializeField] private GameObject stegoPrefab;
    [SerializeField] private GameObject veloPrefab;

    [Header("Dinosaur Settings")]
    [SerializeField] private float modelScale = 0.1f;

    [Header("UI Manager")]
    [Header("Rotation Controller")]
    [SerializeField] private DinoRotationController rotationController;
    [SerializeField] private DinoUIManager uiManager;

    private Dictionary<TrackableId, GameObject> spawnedDinos =
        new Dictionary<TrackableId, GameObject>();

    private void OnEnable()
    {
        if (rotationController == null)
            rotationController = FindFirstObjectByType<DinoRotationController>();

        if (imageManager == null)
            imageManager = GetComponent<ARTrackedImageManager>();

        if (uiManager == null)
            uiManager = FindFirstObjectByType<DinoUIManager>();

        if (imageManager != null)
            imageManager.trackablesChanged.AddListener(OnImageChanged);
        else
            Debug.LogError("AR Tracked Image Manager belum ditemukan!");

        if (uiManager == null)
            Debug.LogError("DinoUIManager belum ditemukan!");
    }

    private void OnDisable()
    {
        if (imageManager != null)
            imageManager.trackablesChanged.RemoveListener(OnImageChanged);

        if (uiManager != null)
            uiManager.HideDinoInfo();
    }

    private void OnImageChanged(
        ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs)
    {
        foreach (var image in eventArgs.added)
        {
            SpawnDino(image);
        }

        foreach (var image in eventArgs.updated)
        {
            UpdateDino(image);
        }

        foreach (var item in eventArgs.removed)
        {
            if (spawnedDinos.TryGetValue(item.Key, out GameObject dino))
            {
                if (rotationController != null)
                    rotationController.ClearCurrentDino(dino);

                    Destroy(dino);
                    spawnedDinos.Remove(item.Key);
            }
        }

        RefreshDinoUI();
    }

    private GameObject GetDinoPrefab(string markerName)
    {
        switch (markerName)
        {
            case "Marker_Pachycephalasaurus":
                return pachyPrefab;

            case "Marker_Stegosaurus":
                return stegoPrefab;

            case "Marker_Velociraptor":
                return veloPrefab;

            default:
                Debug.LogWarning("Marker tidak dikenal: " + markerName);
                return null;
        }
    }

    private void SpawnDino(ARTrackedImage image)
    {
        Debug.Log("MARKER TERDETEKSI: " + image.referenceImage.name);

        GameObject prefab = GetDinoPrefab(image.referenceImage.name);

        if (prefab == null)
            return;

        if (spawnedDinos.ContainsKey(image.trackableId))
            return;

        GameObject dino = Instantiate(prefab, image.transform);

        dino.transform.localPosition = Vector3.zero;
        dino.transform.localRotation = Quaternion.identity;
        dino.transform.localScale = Vector3.one * modelScale;

        dino.SetActive(image.trackingState == TrackingState.Tracking);

        spawnedDinos.Add(image.trackableId, dino);
        if (image.trackingState == TrackingState.Tracking &&
            rotationController != null)
        {
            rotationController.SetCurrentDino(dino);
        }

        Debug.Log("Dinosaurus muncul: " + image.referenceImage.name);
    }

    private void UpdateDino(ARTrackedImage image)
    {
        if (!spawnedDinos.TryGetValue(image.trackableId, out GameObject dino))
        {
            SpawnDino(image);
            return;
        }

        dino.SetActive(image.trackingState == TrackingState.Tracking);
        if (rotationController != null)
        {
            if (image.trackingState == TrackingState.Tracking)
            {
                rotationController.SetCurrentDino(dino);
            }
            else
            {
                rotationController.ClearCurrentDino(dino);
            }
        }
    }

    private void RefreshDinoUI()
    {
        if (imageManager == null || uiManager == null)
            return;

        foreach (var image in imageManager.trackables)
        {
            if (image.trackingState == TrackingState.Tracking)
            {
                string markerName = image.referenceImage.name;

                if (GetDinoPrefab(markerName) != null)
                {
                    uiManager.ShowDinoInfo(markerName);
                    return;
                }
            }
        }

        // Tidak ada marker yang sedang terdeteksi
        uiManager.HideDinoInfo();
    }

}
