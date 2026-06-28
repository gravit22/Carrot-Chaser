using UnityEngine;
using System;
using DG.Tweening;

[RequireComponent(typeof(Rigidbody2D))]
public class Movement : MonoBehaviour
{
    public event Action DesiredDirectionChanged;
    
    public float speed = 5f;
    public Vector2 lastCurrentDirection = Vector2.zero;
    
    private Vector2 _desiredDirection = Vector2.zero;
    public Vector2 DesiredDirection { get => _desiredDirection;
        set
        {
            _desiredDirection = value;
            DesiredDirectionChanged?.Invoke();
        }
    }
    
    private Rigidbody2D _rb;
    public Vector2 CurrentDirection
    { private set; get;}

    [SerializeField] private GameObject leftEdge;
    [SerializeField] private GameObject rightEdge;
    [SerializeField] private GameObject topEdge;
    [SerializeField] private GameObject bottomEdge;

    public bool isDesiredDirectionChecked = false;

    [SerializeField] private GameObject popUpPrefab;
    
    [SerializeField] private SoundPlayer soundPlayer;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        // Try to switch to desired direction if no wall
        if (DesiredDirection != Vector2.zero && CanMove(DesiredDirection))
        {
            lastCurrentDirection = CurrentDirection;
            CurrentDirection = DesiredDirection;
        }

        // Move if current direction is clear
        if (CanMove(CurrentDirection))
        {
            _rb.position = SnapToGrid(_rb.position, CurrentDirection);
            _rb.position = Looping(_rb.position);
            _rb.MovePosition(_rb.position + CurrentDirection * speed * Time.fixedDeltaTime);
        }
        else
            CurrentDirection = Vector2.zero;
        
        isDesiredDirectionChecked = true;
    }

    private void OnEnable()
    {
        GameManager.Instance.Promoting += OnPromoting;
    }

    private void OnDisable()
    {
        GameManager.Instance.Promoting -= OnPromoting;
    }

    public bool CanMove(Vector2 direction)
    {
        // Cast a small ray ahead to check for walls
        RaycastHit2D hit = Physics2D.BoxCast(
            _rb.position,
            Vector2.one * 0.78f,
            0f,
            direction,
            0.2f,
            LayerMask.GetMask("Walls")
        );
        return hit.collider == null;
    }
    
    private Vector2 SnapToGrid(Vector2 position, Vector2 _currentDirection)
    {
        // snap to horizontal axis when moving vertically
        if (_currentDirection.x != 0)
        {
            position.y = Mathf.Floor(position.y) + 0.5f;
        }
        
        // snap to vertical axis when moving horizontally
        if (_currentDirection.y != 0)
        {
            position.x = Mathf.Floor(position.x) + 0.5f;
        }
        
        return position;
    }

    private Vector2 Looping(Vector2 position)
    {
        // loop horizontally
        if (position.x > rightEdge.transform.position.x)
        {
            position.x = leftEdge.transform.position.x;
        }

        if (position.x < leftEdge.transform.position.x)
        {
            position.x = rightEdge.transform.position.x;
        }
        
        // loop vertically
        if (position.y > topEdge.transform.position.y)
        {
            position.y = bottomEdge.transform.position.y;
        }

        if (position.y < bottomEdge.transform.position.y)
        {
            position.y = topEdge.transform.position.y;
        }
        
        return position;
    }

    private void OnPromoting()
    {
        if (gameObject.CompareTag("Player"))
        {
            speed += speed * 0.1f;
            gameObject.transform.DOPunchScale(Vector2.one * 3f, 0.3f);
            
            var position = transform.position;
            position.y += 1;
            var instance = Instantiate(popUpPrefab, position, Quaternion.identity);
            instance.GetComponent<PopUp>().text = "Promoted!";
            
            soundPlayer.PlayPowerUp();
        }
    }
}
