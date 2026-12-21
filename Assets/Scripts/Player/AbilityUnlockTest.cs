using UnityEngine;

public class AbilityUnlockTest : MonoBehaviour
{
    [SerializeField] private AbilityUnlockManager unlockManager;
    [SerializeField] private AbilityUnlockDefinition heavyBlow;
    [SerializeField] private AbilityUnlockDefinition quickSlash;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            unlockManager.UnlockAbility(heavyBlow);

        if (Input.GetKeyDown(KeyCode.Alpha2))
            unlockManager.UnlockAbility(quickSlash);
    }
}