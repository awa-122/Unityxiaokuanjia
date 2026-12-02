using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SlotView : MonoBehaviour,
    IPointerClickHandler, 
    IBeginDragHandler, 
    IDragHandler, 
    IEndDragHandler, 
    IDropHandler
{
    public Image icon;
    public Text amount;

    private InventoryView view;

    public BagPage Page { get; private set; }
    public int Index { get; private set; }

    public void Init(InventoryView owner, BagPage page, int index)
    {
        view = owner;
        Page = page;
        Index = index;

        if (icon == null)
        {
            Transform t = transform.Find("Image");
            if (t != null) icon = t.GetComponent<Image>();
        }

        if (amount == null)
        {
            Transform t = transform.Find("Anmount");
            if (t != null) amount = t.GetComponent<Text>();
        }

        Transform highlight = transform.Find("HightLight");
        if (highlight != null) highlight.gameObject.SetActive(false);
    }

    public void SetData(ItemModel slot)
    {
        if (icon != null)
        {
            icon.enabled = slot != null;
            icon.sprite = slot != null ? slot.itemSO.icon : null;
        }

        if (amount != null)
        {
            bool showCount = slot != null && slot.count > 1;
            amount.text = showCount ? "×" + slot.count : "";
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (view != null) view.OnSlotClick(Page, Index);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (view != null) view.OnSlotBeginDrag(this);
    }

    public void OnDrag(PointerEventData eventData)
    {
        // 空方法必须留
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (view != null) view.OnSlotEndDrag();
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (view != null) view.OnSlotDrop(this);
    }
}