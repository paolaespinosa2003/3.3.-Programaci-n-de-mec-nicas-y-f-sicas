using UnityEngine;

public class SavePoint : MonoBehaviour
{
    [Tooltip("Nombre de la llave de guardado en PlayerPrefs (opcional)")]
    public string saveKey = "LastSave";

    [Tooltip("Mensaje mostrado en consola al activar el punto de guardado")]
    public string saveMessage = "Punto de guardado activado!";

    void Reset()
    {
        // Ensure collider is trigger in the editor if user adds component via Add Component
        var col = GetComponent<Collider2D>();
        if (col != null)
            col.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log(saveMessage);
            PlayerPrefs.SetInt(saveKey, 1);
            PlayerPrefs.Save();
            // You can expand this to save player position, level, etc.
        }
    }
}
