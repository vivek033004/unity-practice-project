using UnityEngine;

public class ProjectileLauncher : MonoBehaviour
{
    public Transform launchPoint;
    public GameObject projectilePrefab;
     
     public void FireProjectile()
    {
        GameObject projectile = Instantiate(projectilePrefab,launchPoint.position, projectilePrefab.transform.rotation);
        Vector3 orgiScale = projectile.transform.localScale;

        projectile.transform.localScale = new Vector3(
     orgiScale.x * transform.localScale.x > 0 ?1:-1,
     orgiScale.y,
     orgiScale.z

        );
    }
}
