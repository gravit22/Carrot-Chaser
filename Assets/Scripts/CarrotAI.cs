using System;
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(Movement), typeof(Rigidbody2D))]
public class CarrotAI : MonoBehaviour
{
    private Movement _movement;
    private Rigidbody2D _rb;
    [SerializeField] private Timer directionTimer;
    [SerializeField] private GameObject popUpPrefab;
    [SerializeField] private float directionChangeRate = 0.1f;
    [SerializeField] private float directionChangeRateInChase = 0.1f;
    
    [SerializeField] private Timer runAwayTimer;
    [SerializeField] private float runAwayTime = 2f;
    
    public enum State {Stopped, Move, RunAway, Escape}
    public State currentState = State.Stopped;
    
    private Vector2 sawPlayerDirection = Vector2.zero;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _movement = GetComponent<Movement>();
        _rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        switch (currentState)
        {
            case State.Stopped:
                _movement.isDesiredDirectionChecked = false;
                _movement.DesiredDirection = GenerateNewDirection();
                directionTimer.StartTimer(directionChangeRate);
                
                currentState = State.Move;
                break;
            case State.Move:
                _movement.speed = 5;
                if (_movement.CurrentDirection == Vector2.zero && _movement.isDesiredDirectionChecked)
                {
                    currentState = State.Stopped;
                    directionTimer.StopTimer();
                }

                if (IsHitPlayer(_movement.CurrentDirection))
                {
                    currentState = State.RunAway;
                    _movement.DesiredDirection = SwitchDirection(_movement.CurrentDirection);
                    runAwayTimer.StartTimer(runAwayTime);
                    directionTimer.StartTimer(directionChangeRateInChase);
                    
                    var position = transform.position;
                    position.y += 1;
                    var instance = Instantiate(popUpPrefab, position, Quaternion.identity);
                    instance.GetComponent<PopUp>().text = "Aaaaaa!";
                }
                break;
            // Runaway from the player
            case State.RunAway:
                _movement.speed = 10;
                if (IsHitPlayer(_movement.CurrentDirection))
                {
                    
                }
                break;
            case State.Escape:
                break;
        }
    }

    private void OnEnable()
    {
        directionTimer.Finished += OnDirectionTimerFinished;
        runAwayTimer.Finished += OnRunAwayTimerFinished;
    }

    private void OnDisable()
    {
        directionTimer.Finished -= OnDirectionTimerFinished;
        runAwayTimer.Finished -= OnRunAwayTimerFinished;
    }

    private Vector2 GenerateNewDirection()
    {
        Vector2[] choiceArray = {Vector2.up, Vector2.down, Vector2.left, Vector2.right};
        
        
        Vector2 newDirection = Vector2.zero;
        for (int i = 0; i <= 100; i++)
        {
            if (i == 100)
            {
                Debug.Log("Didn't find solution");
            }
            
            newDirection = choiceArray[Random.Range(0, choiceArray.Length)];
            
            // do not return the direction opposite to current or that was run previously
            if ((_movement.CurrentDirection != newDirection * -1 && newDirection != _movement.lastCurrentDirection && 
                _movement.lastCurrentDirection != newDirection * -1) && newDirection != sawPlayerDirection)
            {
                break;
            }
        }
        
        return newDirection;
    }

    private Vector2 SwitchDirection(Vector2 direction)
    {
        return direction * -1;
    }

    private bool IsHitPlayer(Vector2 direction)
    {
        RaycastHit2D hit = Physics2D.BoxCast(
            _rb.position,
            Vector2.one * 0.78f,
            0f,
            direction,
            100000f,
            LayerMask.GetMask("Walls", "Player")
        );

        if (hit.collider != null &&  hit.collider.CompareTag("Player"))
        {
            // player was hit
            sawPlayerDirection = direction;
            return true;
        }

        return false;
    }

    private void OnDirectionTimerFinished()
    {
        if (currentState == State.Move)
        {
            _movement.DesiredDirection = GenerateNewDirection();
            directionTimer.StartTimer(directionChangeRate);
        } else if (currentState == State.RunAway)
        {
            _movement.DesiredDirection = GenerateNewDirection();
            directionTimer.StartTimer(directionChangeRateInChase);
        }
    }

    private void OnRunAwayTimerFinished()
    {
        if (currentState == State.RunAway)
        {
            currentState = State.Move;
            sawPlayerDirection = Vector2.zero;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.GameWon();
            Destroy(gameObject);
        }
    }
}
