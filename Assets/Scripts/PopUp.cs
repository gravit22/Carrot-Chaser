using TMPro;
using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(CanvasGroup))]
public class PopUp : MonoBehaviour
{
    public string text;
    [SerializeField] private TextMeshProUGUI textComponent;
    
    private CanvasGroup _canvasGroup;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        textComponent.text = text;
        FadeOut();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    private void FadeOut()
    {
        transform.DOMoveY(transform.position.y + 0.5f, 1f);
        _canvasGroup.DOFade(0f, 1f).OnComplete(() => Destroy(gameObject));
    }
}
