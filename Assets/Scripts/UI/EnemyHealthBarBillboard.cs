using UnityEngine;

public class EnemyHealthBarBillboard : MonoBehaviour
{
    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void LateUpdate()
    {
        if (mainCamera == null)
            return;

        transform.rotation = Quaternion.LookRotation(
            -mainCamera.transform.forward,
            mainCamera.transform.up
        );
    }
}