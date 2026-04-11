using UnityEngine;

public class SelfDestroy : MonoBehaviour
{
    [Header("Самознищення")]
    [Tooltip("Через скільки секунд видалити цей об'єкт")]
    public float destroyDelay = 10f;

    [Tooltip("Чи показувати повідомлення в консоль")]
    public bool showDebugLog = true;

    private void Start()
    {
        Destroy(gameObject, destroyDelay);

        if (showDebugLog)
        {
            Debug.Log($"Об'єкт {gameObject.name} буде видалено через {destroyDelay} секунд", gameObject);
        }
    }
}