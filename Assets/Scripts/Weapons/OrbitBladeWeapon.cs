
using System.Collections.Generic;
using UnityEngine;

public class OrbitBladeWeapon : MonoBehaviour
{
    [Header("Blade Prefab")]
    public GameObject bladePrefab;

    [Header("Weapon Stats")]
    public int bladeCount = 2;
    public float orbitRadius = 1.5f;
    public float rotationSpeed = 180f;
    public float damage = 8f;

    private readonly List<Transform> blades =
        new List<Transform>();

    private float currentAngle;

    void OnEnable()
    {
        // Also called when a weapon is unlocked.
        if (bladePrefab != null && blades.Count == 0)
        {
            CreateBlades();
        }
    }

    void Start()
    {
        if (blades.Count == 0)
        {
            CreateBlades();
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        currentAngle += rotationSpeed * Time.deltaTime;
        UpdateBladePositions();
    }


    void CreateBlades()
    {
        if (bladePrefab == null)
        {
            Debug.LogError(
                "OrbitBlade: Blade Prefab is missing!"
            );
            return;
        }

        for (int i = 0; i < bladeCount; i++)
        {
            CreateSingleBlade();
        }

        UpdateBladePositions();
    }

    void CreateSingleBlade()
    {
        GameObject blade = Instantiate(
            bladePrefab,
            transform.position,
            Quaternion.identity
        );

        OrbitBladeDamage bladeDamage =
            blade.GetComponent<OrbitBladeDamage>();

        if (bladeDamage != null)
        {
            bladeDamage.SetDamage(damage);
        }

        blades.Add(blade.transform);
    }

    void UpdateBladePositions()
    {
        if (blades.Count == 0)
            return;

        float angleStep = 360f / blades.Count;

        for (int i = 0; i < blades.Count; i++)
        {
            if (blades[i] == null)
                continue;

            float degrees = currentAngle + angleStep * i;
            float radians = degrees * Mathf.Deg2Rad;

            Vector2 offset = new Vector2(
                Mathf.Cos(radians),
                Mathf.Sin(radians)
            ) * orbitRadius;

            blades[i].position =
                (Vector2)transform.position + offset;

            blades[i].rotation = Quaternion.Euler(
                0f, 0f, degrees
            );
        }
    }

    public void AddBlade()
    {
        bladeCount++;

        if (isActiveAndEnabled && bladePrefab != null)
        {
            CreateSingleBlade();
            UpdateBladePositions();
        }
    }

    public void IncreaseRotationSpeed(float multiplier)
    {
        rotationSpeed *= multiplier;
    }

    public void IncreaseRange(float multiplier)
    {
        orbitRadius *= multiplier;
    }

    public void IncreaseDamage(float multiplier)
    {
        damage *= multiplier;

        foreach (Transform blade in blades)
        {
            if (blade == null) continue;

            OrbitBladeDamage bladeDamage =
                blade.GetComponent<OrbitBladeDamage>();

            if (bladeDamage != null)
            {
                bladeDamage.SetDamage(damage);
            }
        }
    }

    void OnDisable()
    {
        foreach (Transform blade in blades)
        {
            if (blade != null)
            {
                blade.gameObject.SetActive(false);
                Destroy(blade.gameObject);
            }
        }

        blades.Clear();
    }
}
