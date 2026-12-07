using Bloomfall.Navigation;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public GameObject CurrentCheckpoint;

    private void Start()
    {
        if (CurrentCheckpoint) MenuNavigation.RegisterCheckpoint(RespawnPlayer);
    }

    public void RespawnPlayer()
    {
        var player = FindObjectOfType<PlayerController>();
        if (!player || !CurrentCheckpoint) return;
        player.transform.position = CurrentCheckpoint.transform.position;
        if (player.TryGetComponent(out Rigidbody2D body))
        {
            body.position = CurrentCheckpoint.transform.position;
            body.velocity = Vector2.zero;
        }
    }
}
