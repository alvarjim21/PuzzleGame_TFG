using UnityEngine;

public class Door : MonoBehaviour
{
    // Referencia a la entrada de la puerta
    [SerializeField] private GameObject entrance;

    [SerializeField] private bool debugDoor;

    // Estado de la puerta
    public bool isOpen {  get; private set; }

    private void Awake()
    {
        isOpen = false;
        entrance.SetActive(true);
    }

    public void Open()
    {
        if (isOpen)
            return;

        Debug.Log("Door.Open() ejecutado");        

        debugDoor = true;

        Debug.Log("Desactivando: " + entrance.name);

        entrance.SetActive(false);
        isOpen = true;
    }

    public void Close()
    {
        if (!isOpen)
            return;

        Debug.Log("Door.Close() ejecutado");

        debugDoor = false;

        Debug.Log("Activando: " + entrance.name);

        entrance.SetActive(true);
        isOpen = false;
    }
}
