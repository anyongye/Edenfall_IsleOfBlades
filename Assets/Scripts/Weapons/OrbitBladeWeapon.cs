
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

    void Start()
    {
        CreateBlades();
    }

    void Update()
    {
        currentAngle += rotationSpeed * Time.deltaTime;

        UpdateBladePositions();
    }

    void CreateBlades()
    {
        if (bladePrefab == null)
        {
            Debug.LogError("OrbitBlade Prefab is missing!");
            return;
        }

        for (int i = 0; i < bladeCount; i++)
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

        UpdateBladePositions();
    }

    void UpdateBladePositions()
    {
        if (blades.Count == 0) return;

        float angleStep = 360f / blades.Count;

        for (int i = 0; i < blades.Count; i++)
        {
            if (blades[i] == null) continue;

            float angle =
                (currentAngle + angleStep * i)
                * Mathf.Deg2Rad;

            Vector2 offset = new Vector2(
                Mathf.Cos(angle),
                Mathf.Sin(angle)
            ) * orbitRadius;

            blades[i].position =
                (Vector2)transform.position + offset;

            float swordAngle =
                currentAngle + angleStep * i;

            blades[i].rotation = Quaternion.Euler(
                0f,
                0f,
                swordAngle
            );
        }
    }

    public void AddBlade()
    {
        bladeCount++;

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

        UpdateBladePositions();
    }

    public void IncreaseRotationSpeed(float multiplier)
    {
        rotationSpeed *= multiplier;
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

    void OnDestroy()
    {
        foreach (Transform blade in blades)
        {
            if (blade != null)
            {
                Destroy(blade.gameObject);
            }
        }
    }
    public void IncreaseRange(float multiplier)
    {
        orbitRadius *= multiplier;
    }
}
