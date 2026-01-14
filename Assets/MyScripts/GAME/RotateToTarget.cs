using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class RotateToTarget
{
    
    public static void RotateToNearestTarget(Transform self, Transform target)
    {
        // Khi khong co muc tieu thi bo qua
        if (target == null) return;
        
        Vector3 direction = target.position - self.position;
        direction.y = 0;
        // Lay vecto huong tu self den target
        direction.Normalize();
        // Xoay muc tieu ve phia target
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        self.rotation = Quaternion.Slerp(
            self.rotation,
            targetRotation,
            Time.deltaTime * 5
            );

    }
}
