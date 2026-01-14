using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VfxManager : MonoBehaviour
{
    public static VfxManager instance;

    void Awake()
    {
        // chi tao ra duy nhat 1 VfxManager
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    public void PlayVfx(GameObject vfxPrefab, Vector3 position)
    {
        if (vfxPrefab == null) return;
        GameObject vfx = Instantiate(vfxPrefab, position, Quaternion.identity);
        Destroy(vfx, 1f); // Destroy after 2 seconds
    }
}
