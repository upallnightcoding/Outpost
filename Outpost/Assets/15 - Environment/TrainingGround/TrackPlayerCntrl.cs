using UnityEngine;

public class TrackPlayerCntrl : MonoBehaviour
{
    private GameObject player = null;

    public void SetPlayer(GameObject player)
    {
        this.player = player;
    }

    public GameObject GetPlayer()
    {
        return (player);
    }
}
