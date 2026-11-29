using UnityEngine;

public class Minimap : MonoBehaviour
{
    public Transform player;

    float distance = 150f;

    private void LateUpdate()
    {
        Vector3 newPosition = player.position;
        newPosition.y += distance;
        transform.position = newPosition;

        transform.rotation = Quaternion.Euler(90f, player.eulerAngles.y, 0f);
    }
}
