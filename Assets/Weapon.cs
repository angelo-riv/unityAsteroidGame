using UnityEngine;

public class Weapon : MonoBehaviour
{
    int playerNumber;
    [SerializeField] float offset = 0.75f;

    private void Start() {
        playerNumber = GetComponent<Player>().Number; 
    }

    void OnFire() {
        GameObject projectile = GameManager.instance.projectilePools[playerNumber].GetObject();
        projectile.transform.position = transform.position + (transform.up * offset);
        projectile.transform.rotation = transform.rotation;
        projectile.SetActive(true);
    }
}
