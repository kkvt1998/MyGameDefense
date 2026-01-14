using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class FindTarget
{
    public static Transform FindTheNearestTarget(Transform self, float range, string[] targetTags)
    {
        // Tao ra bien luu doi tuong gan nhat
        Transform nearestTarget = null;
        // Dat khoang cach ngan nhat
        float minDistance = Mathf.Infinity;
        foreach (string tag in targetTags) {
            GameObject[] listTargets = GameObject.FindGameObjectsWithTag(tag);

            // Lan luot duyet cac doi tuong trong List
            foreach (GameObject target in listTargets)
            {
                // Lay health cua doi tuong tim
                interfaceHP obj = target.GetComponent<interfaceHP>();
                if (obj == null || obj.IsDead) continue;
                // Dat khoang cach tu chu the den muc tieu
                float distance = Vector3.Distance(self.position, target.transform.position);
                // So sanh khoang cach de tim muc tieu gan nhat
                if (distance < minDistance && distance <= range)
                {
                    minDistance = distance;
                    nearestTarget = target.transform;
                }
            }
        } 
        // Tao mot danh sach cac doi tuong co ten theo tagname
            return nearestTarget;

    }
}
