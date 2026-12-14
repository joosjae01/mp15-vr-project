using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "SceneTypeSO", menuName = "SO/SceneTypeSO")]
public class SceneTypeSO : ScriptableObject
{
    [SerializeField] private string _name;
    public void LoadScene()
    {
        SceneManager.LoadScene(_name);
    }
}
