using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;
    [SerializeField] private float _speed = 8f;
    [SerializeField] private float _jump = 8f;

    private Rigidbody2D _rigidbody;
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;

    private bool _facingLeft;
    private bool _isGrounded;
    private readonly HashSet<Collider2D> _groundContacts = new();

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _facingLeft = _spriteRenderer.flipX;
    }

    private void Update()
    {
        float move = 0f;

        if (Input.GetKey(KeyCode.A))
            move -= 1f;

        if (Input.GetKey(KeyCode.D))
            move += 1f;

        if (move != 0f)
        {
            _facingLeft = move < 0f;
            _spriteRenderer.flipX = _facingLeft;
        }

        Vector2 velocity = _rigidbody.linearVelocity;
        velocity.x = move * _speed;

        if (Input.GetKeyDown(KeyCode.W) && _isGrounded)
        {
            velocity.y = _jump;
            _groundContacts.Clear();
            _isGrounded = false;
        }

        _rigidbody.linearVelocity = velocity;

        if (_animator != null && _animator.runtimeAnimatorController != null)
        {
            _animator.SetBool("IsMoving", move != 0f);
            _animator.SetBool("IsGrounded", _isGrounded);
        }

        if (Input.GetKeyDown(KeyCode.Space))
            Kick();
    }

    private void Kick()
    {
        if (_animator != null && _animator.runtimeAnimatorController != null)
            _animator.SetTrigger("Kick");

        GameObject kickHitbox = _facingLeft ? _kickLeft : _kickRight;

        if (kickHitbox != null)
            kickHitbox.SetActive(true);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckGround(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        CheckGround(collision);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        _groundContacts.Remove(collision.collider);
        _isGrounded = _groundContacts.Count > 0;
    }

    private void CheckGround(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Ground"))
            return;

        _groundContacts.Remove(collision.collider);

        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
            {
                _groundContacts.Add(collision.collider);
                break;
            }
        }

        _isGrounded = _groundContacts.Count > 0;
    }
}