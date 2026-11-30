using UnityEngine;
using UnityEngine.Tilemaps;

public class RoomBounds : MonoBehaviour
{
    [SerializeField] private TilemapRenderer _background;
    [SerializeField] private TilemapRenderer _floor;
    [SerializeField] private Collider2D[] _colliders;

    private void FixedUpdate()
    {
        KeepBodiesInside();
    }

    private void LateUpdate()
    {
        KeepBodiesInside();
    }

    private void KeepBodiesInside()
    {
        Bounds room = _background.bounds;
        room.Encapsulate(_floor.bounds);

        foreach (Collider2D bodyCollider in _colliders)
        {
            if (bodyCollider == null || !bodyCollider.isActiveAndEnabled)
                continue;

            Rigidbody2D body = bodyCollider.attachedRigidbody;
            Bounds shape = bodyCollider.bounds;
            Vector2 position = body.position;
            Vector2 velocity = body.linearVelocity;
            Vector2 correction = new(
                GetCorrection(shape.min.x, shape.max.x, room.min.x, room.max.x),
                GetCorrection(shape.min.y, shape.max.y, room.min.y, room.max.y));

            if (correction.x * velocity.x < 0f)
                velocity.x = 0f;

            if (correction.y * velocity.y < 0f)
                velocity.y = 0f;

            if (correction != Vector2.zero)
            {
                body.position = position + correction;
                body.linearVelocity = velocity;
            }
        }
    }

    private static float GetCorrection(float shapeMin, float shapeMax, float roomMin, float roomMax)
    {
        if (shapeMax - shapeMin >= roomMax - roomMin)
            return (roomMin + roomMax - shapeMin - shapeMax) * 0.5f;

        return Mathf.Clamp(0f, roomMin - shapeMin, roomMax - shapeMax);
    }
}
