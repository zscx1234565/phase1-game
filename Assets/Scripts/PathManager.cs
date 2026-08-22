using UnityEngine;

public class PathManager : MonoBehaviour
{
    public static PathManager Instance;

    [Header("Path Points")]
    public Transform[] waypoints;

    private void Awake()
    {
        Instance = this;
    }

    public Transform[] GetWaypoints()
    {
        return waypoints;
    }
}