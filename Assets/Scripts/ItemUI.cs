using System;
using UnityEngine.UI;
using UnityEngine;


//[ RequireComponent(typeof(Button))]
/*public class ItemUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    Image image;
    [SerializeField]
    Button button;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Initialize(string incentoryId, Item item, Action<string> removeItemAction)
    {
        image.sprite = item.icon;
        transform.localScale = Vector3.one;
        button.onClick.AddListener(() => removeItemAction.Invoke(inventoryId));

    }
    void OnDestroy()

    {
        button.onClick.RemoveAllListeners();
    }
}*/
