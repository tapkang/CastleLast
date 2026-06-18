using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

public class UIManager : MonoBehaviour
{
    [Header("Tower Buttons")]
    public Button basicTowerButton;
    public Button sniperTowerButton;
    public Button areaTowerButton;
    public Button slowTowerButton;

    [Header("Tower Prefabs")]
    public GameObject basicTowerPrefab;
    public GameObject sniperTowerPrefab;
    public GameObject areaTowerPrefab;
    public GameObject slowTowerPrefab;

    private GameObject selectedTowerPrefab;
    private GameObject rangePreview;

    void Start()
    {
        basicTowerButton.onClick.AddListener(() => SelectTower(basicTowerPrefab));
        sniperTowerButton.onClick.AddListener(() => SelectTower(sniperTowerPrefab));
        areaTowerButton.onClick.AddListener(() => SelectTower(areaTowerPrefab));
        slowTowerButton.onClick.AddListener(() => SelectTower(slowTowerPrefab));
    }

    void SelectTower(GameObject prefab)
    {
        if (rangePreview != null) Destroy(rangePreview);

        selectedTowerPrefab = prefab;

        Tower t = prefab.GetComponent<Tower>();
        rangePreview = new GameObject("RangePreview");
        LineRenderer lr = rangePreview.AddComponent<LineRenderer>();
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = new Color(1, 1, 0, 0.5f);
        lr.endColor = new Color(1, 1, 0, 0.5f);
        lr.startWidth = 0.05f;
        lr.endWidth = 0.05f;
        lr.sortingOrder = 10;

        int segments = 36;
        lr.positionCount = segments + 1;
        for (int i = 0; i <= segments; i++)
        {
            float angle = i * 2 * Mathf.PI / segments;
            lr.SetPosition(i, new Vector3(Mathf.Cos(angle) * t.range, Mathf.Sin(angle) * t.range, 0));
        }
    }

    void Update()
    {
        if (rangePreview != null)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            mousePos.z = 0;
            rangePreview.transform.position = mousePos;
        }

        if (selectedTowerPrefab == null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            mousePos.z = 0;

            Tower t = selectedTowerPrefab.GetComponent<Tower>();
            if (t != null && GameManager.Instance.SpendGold(t.cost))
            {
                Instantiate(selectedTowerPrefab, mousePos, Quaternion.identity);
            }
            else
            {
                Debug.Log("골드 부족!");
            }

            if (rangePreview != null) Destroy(rangePreview);
            rangePreview = null;
            selectedTowerPrefab = null;
        }
    }
}