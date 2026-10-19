using UnityEngine;

public enum KeyType
{
    door,
    exitDoor,
    cofre
}
public class KeyCode2 : MonoBehaviour
{

    [SerializeField] private KeyType _keyType;
    public bool VerifyKeyType(KeyType doorType)
    {
        if (doorType == _keyType)
        {
            return true;
        }
        return false;
    }
}
