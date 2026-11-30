using UnityEngine;

public class KickAttack : MonoBehaviour
{
    [SerializeField] public float _lifetime = 0.1f;
    [SerializeField] private Vector3 _kickAmount = Vector3.up;

    private float _timeRemaining;

    private void OnEnable()
    {
        _timeRemaining = _lifetime;
    }

    private void Update()
    {
        _timeRemaining -= Time.deltaTime;

        if (_timeRemaining <= 0f)
            gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Kickable item = other.GetComponentInParent<Kickable>();

        if (item != null)
            item.Kick(_kickAmount);
    }
}