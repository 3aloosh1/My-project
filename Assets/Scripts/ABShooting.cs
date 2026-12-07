using UnityEngine;

public class ABShooting : MonoBehaviour
{
    public KeyCode Return;
    public Transform shootingPoint;
    public GameObject bullet;
    public SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Input.GetKeyDown(Return))
        {
            Shooting();
        }
    }

    public void Shooting()
    {
        Instantiate(bullet, shootingPoint.position, shootingPoint.rotation);
    }
}
