using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public GameObject player;

    void Start()
    {

    }

    public void AttachPlayer(GameObject player)
    {
        this.player = player;
    }

    void FixedUpdate()
    {
        if (player != null)
        transform.position = new Vector3(player.transform.position.x, player.transform.position.y, transform.position.z);
    }
}
