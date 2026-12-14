using UnityEngine;

public class DataContainer : MonoBehaviour
{
    [SerializeField] private BowDataSO _bowDataSO;
    private BowData _bowData;
    private void Awake()
    {
        BootStrap();
        Register();
    }

    private void OnDestroy() => Unregister();

    private void BootStrap()
    {
        _bowData = new BowData(_bowDataSO);
    }

    private void Register()
    {
        ServiceLocator.Register<BowData>(_bowData);
    }

    private void Unregister()
    {
        ServiceLocator.Unregister<BowData>(_bowData);
    }
}
