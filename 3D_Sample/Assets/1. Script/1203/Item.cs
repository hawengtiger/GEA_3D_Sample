using UnityEngine;

public class Item : MonoBehaviour
{
    private string name;

    public virtual void Use()
    {
        Debug.Log($"{name} 사용");
    }
}
