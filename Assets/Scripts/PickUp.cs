using UnityEngine;
using UnityEngine.Tilemaps;
using DG.Tweening;

[RequireComponent(typeof(SpriteRenderer))]
public class PickUp : MonoBehaviour
{
    [SerializeField] private float tweenTime = 1f;
    private bool isPickedUp = false;
    
    private SpriteRenderer _spriteRenderer;
    
    [SerializeField] private SoundPlayer soundPlayer;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FadeOutAnim()
    {
        transform.DOMove(new Vector2(transform.position.x, transform.position.y + 0.1f), tweenTime).SetEase(Ease.OutCubic);
        
        // and destroy object
        _spriteRenderer.DOFade(0, tweenTime).SetEase(Ease.OutCubic).OnComplete(() => Destroy(gameObject));
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isPickedUp)  return;
        
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.Score++;
            soundPlayer.PlayCoinPickup();
            isPickedUp = true;
            FadeOutAnim();
        }
    }
}
