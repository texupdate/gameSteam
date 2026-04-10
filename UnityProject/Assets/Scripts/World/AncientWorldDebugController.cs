using UnityEngine;

public class AncientWorldDebugController : MonoBehaviour
{
    public AncientWorldManager manager;

    private void Start()
    {
        if (manager == null)
            manager = AncientWorldManager.Instance;
    }

    private void Update()
    {
        if (manager == null)
            return;

        if (Input.GetKeyDown(KeyCode.F5))
        {
            manager.TravelToArea("TENYA");
            Debug.Log("[World1 Debug] Viajou para TENYA");
        }

        if (Input.GetKeyDown(KeyCode.F6))
        {
            manager.TravelToArea("VARZEA_ANTEPASSADOS");
            Debug.Log("[World1 Debug] Viajou para VARZEA_ANTEPASSADOS");
        }

        if (Input.GetKeyDown(KeyCode.F7))
        {
            manager.TravelToArea("RUINAS_OLHO_CELESTE");
            Debug.Log("[World1 Debug] Viajou para RUINAS_OLHO_CELESTE");
        }

        if (Input.GetKeyDown(KeyCode.F8))
        {
            bool unlocked = manager.UnlockRuneInCurrentArea();
            Debug.Log($"[World1 Debug] Tentar desbloquear runa na área atual: {unlocked}");
        }
    }
}
