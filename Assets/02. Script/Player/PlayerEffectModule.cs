using _02._Script.AgentModule.ModuleSystem;
using UnityEngine;

public class PlayerEffectModule : MonoBehaviour, IModule
{
    [SerializeField] private GameObject dashEffect;
    private ModuleOwner _owner;

    public void Initialize(ModuleOwner owner)
    {
        _owner = owner;
        DashEffect(false);
    }

    public void DashEffect(bool value)
    {
        dashEffect.transform.localRotation = Quaternion.Euler(0, 0, 0);
        dashEffect.SetActive(value);
    }

    public void DownDashEffect(bool value)
    {
        if (value == true)
        {
            dashEffect.transform.localRotation = Quaternion.Euler(0, 0, -90);
        }
        else
        {
            dashEffect.transform.localRotation = Quaternion.Euler(0, 0, 0);
        }
        dashEffect.SetActive(value);
    }

    public void UpDashEffect(bool value)
    {
        if (value == true)
        {
            dashEffect.transform.localRotation = Quaternion.Euler(0, 0, 90);
        }
        else
        {
            dashEffect.transform.localRotation = Quaternion.Euler(0, 0, 0);
        }
        dashEffect.SetActive(value);
    }
}
