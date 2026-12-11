using Unity.Netcode;
using UnityEngine;
public class Block : MonoBehaviour
{
    public Vector2 position
    {
        get { return _position; }
        set
        {
            _position = value;
            transform.position = value + (Vector2)transform.parent.position;
        }
    }
    private Vector2 _position;
    public void InstantiateBlock(Vector2 pos)
    {
        position = pos;
    }
}
