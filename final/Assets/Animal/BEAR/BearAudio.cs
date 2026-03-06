using UnityEngine;
using System.Collections.Generic;

public class WaypointManager : MonoBehaviour
{
    public List<Transform> waypoints = new List<Transform>();  // 存储路径点

    // 添加新的路径点
    public void AddWaypoint(Transform newWaypoint)
    {
        waypoints.Add(newWaypoint);
    }

    // 删除最后一个路径点
    public void RemoveWaypoint()
    {
        if (waypoints.Count > 0)
        {
            waypoints.RemoveAt(waypoints.Count - 1);
        }
    }
}
