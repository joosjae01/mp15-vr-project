using UnityEngine;

public class TitleController : MonoBehaviour
{
    public void Active()
    {
        gameObject.SetActive(true);
    }

    public void Deactive()
    {
        gameObject.SetActive(false);
    }
}
