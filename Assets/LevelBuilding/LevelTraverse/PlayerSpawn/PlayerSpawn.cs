using UnityEngine;

public class PlayerSpawn : MonoBehaviour
{
    [SerializeField]
    private string spawnId;

    public string SpawnId => spawnId;
    public Vector3 Position => transform.position;
    public Quaternion Rotation => Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
}
