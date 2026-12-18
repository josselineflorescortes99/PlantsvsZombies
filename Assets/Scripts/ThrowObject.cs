using UnityEngine;
using System.Collections;

public class ThrowObject : MonoBehaviour
{
    [SerializeField]
    private Transform fromPosition;
    [SerializeField]
    private float throwSpeed = 5f;
    [SerializeField]
    private float arcHeight = 1.5f;
    private const float ParabolaPeakNormalizer = 4f;

    public IEnumerator ThrowRoutine(Transform target, Vector3 targetPosition)
    {
        Zombie zombie = target.GetComponent<Zombie>();
        if (zombie != null)
        {
            zombie.SetThrownState(true); // Desactiva movimiento, collider y detección
        }

        target.SetParent(null, true);
        target.position = fromPosition.position;
        Vector3 start = target.position;
        float distance = Vector3.Distance(start, targetPosition);
        float duration = distance / Mathf.Max(0.01f, throwSpeed);
        float progress = 0f;

        while (progress < 1f)
        {
            progress = duration > 0f ? Mathf.Min(1f, progress + Time.deltaTime / duration) : 1f;
            Vector3 pos = Vector3.Lerp(start, targetPosition, progress);
            pos.y += ParabolaPeakNormalizer * arcHeight * progress * (1f - progress);

            target.position = pos;

            yield return null;
        }

        target.position = targetPosition;

        if (zombie != null)
        {
            zombie.SetThrownState(false);
        }
    }
}
