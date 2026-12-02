using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>一页的绑定：页 + 格子容器 + 页签按钮</summary>
[System.Serializable]
public class BagPageBinding
{
    public BagPage page;
    public Transform holder;
    public Button tab;
}

public class InventoryView : MonoBehaviour
{
    [Header("面板")]
    public GameObject playerBag;
    public InventoryController controller;

    [Header("页（可以加很多条）")]
    public List<BagPageBinding> pages = new List<BagPageBinding>();

    [Header("拖拽")]
    public RectTransform dragIcon;

    [Header("开关")]
    public KeyCode toggleKey = KeyCode.B;

    [Header("打开背包时")]
    public bool unlockCursorWhenOpen = true;
    public DirectionFollow directionFollow;
    public bool pauseGameWhenOpen = false;

    private readonly Dictionary<BagPage, List<SlotView>> _slots =
        new Dictionary<BagPage, List<SlotView>>();

    private BagPage currentPage;
    private BagPage dragPage;
    private int dragFromIndex = -1;

    private void Awake()
    {
        if (controller == null) controller = GetComponent<InventoryController>();
        if (directionFollow == null) directionFollow = FindFirstObjectByType<DirectionFollow>();

        if (dragIcon != null)
        {
            Image img = dragIcon.GetComponent<Image>();
            if (img != null) img.raycastTarget = false;
            dragIcon.gameObject.SetActive(false);
        }

        for (int p = 0; p < pages.Count; p++) BindPage(pages[p]);

        EventCenter.GetInstance().AddEventListener(BagEvents.DataChanged, Refresh);

        if (pages.Count > 0) ShowPage(pages[0].page);
        else Debug.LogError("[背包] Pages 列表是空的", this);
    }

    private void Start()
    {
        SetOpen(playerBag != null && playerBag.activeSelf);
    }

    private void OnDestroy()
    {
        EventCenter.GetInstance().RemoveEventListener(BagEvents.DataChanged, Refresh);
        if (pauseGameWhenOpen) Time.timeScale = 1f;
    }

    private void BindPage(BagPageBinding binding)
    {
        if (binding == null || binding.holder == null)
        {
            Debug.LogError("[背包] 有页没配 Holder", this);
            return;
        }

        List<SlotView> list = new List<SlotView>();

        for (int i = 0; i < binding.holder.childCount; i++)
        {
            Transform child = binding.holder.GetChild(i);
            SlotView slot = child.GetComponent<SlotView>();

            if (slot == null)
            {
                Debug.LogError("[背包] 格子「" + child.name + "」没有 SlotView", child);
                continue;
            }

            slot.Init(this, binding.page, i);
            list.Add(slot);
        }

        _slots[binding.page] = list;

        BagPage captured = binding.page;     // 先存局部变量，避免闭包全绑最后一个
        if (binding.tab != null) binding.tab.onClick.AddListener(() => ShowPage(captured));

        binding.holder.gameObject.SetActive(false);
    }

    public void ShowPage(BagPage page)
    {
        currentPage = page;

        for (int p = 0; p < pages.Count; p++)
        {
            bool visible = pages[p].page == page;
            if (pages[p].holder != null) pages[p].holder.gameObject.SetActive(visible);
        }

        Refresh();
    }

    public void Refresh()
    {
        if (controller == null || controller.Model == null) return;

        foreach (var pair in _slots)
        {
            List<SlotView> list = pair.Value;

            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] != null) list[i].SetData(controller.Model.GetSlot(pair.Key, i));
            }
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
            SetOpen(playerBag != null && !playerBag.activeSelf);

        if (dragFromIndex >= 0 && dragIcon != null)
            dragIcon.position = Input.mousePosition;
    }

    public void SetOpen(bool open)
    {
        if (playerBag != null) playerBag.SetActive(open);

        if (unlockCursorWhenOpen)
        {
            if (open)
            {
                if (directionFollow != null) directionFollow.UnlockCursor();
                else { Cursor.visible = true; Cursor.lockState = CursorLockMode.None; }
            }
            else
            {
                if (directionFollow != null) directionFollow.LockCursor();
                else { Cursor.visible = false; Cursor.lockState = CursorLockMode.Locked; }
            }
        }

        if (pauseGameWhenOpen) Time.timeScale = open ? 0f : 1f;

        Refresh();
    }

    public void OnSlotClick(BagPage page, int index)
    {
        if (controller == null) return;
        controller.UseItem(page, index);
    }

    public void OnSlotBeginDrag(SlotView slot)
    {
        if (slot == null || controller == null) return;

        ItemModel data = controller.Model.GetSlot(slot.Page, slot.Index);
        if (data == null || data.IsEmpty) return;

        dragPage = slot.Page;
        dragFromIndex = slot.Index;

        if (dragIcon != null)
        {
            Image img = dragIcon.GetComponent<Image>();
            if (img != null)
            {
                img.enabled = true;
                img.sprite = data.itemSO.icon;
            }

            dragIcon.gameObject.SetActive(true);
            dragIcon.position = Input.mousePosition;
        }
    }

    public void OnSlotDrop(SlotView target)
    {
        if (target == null || controller == null)
        {
            EndDragVisual();
            return;
        }

        if (dragFromIndex >= 0 && target.Page == dragPage)
        {
            bool changed = controller.RequestSwap(dragPage, dragFromIndex, target.Page, target.Index);
            if (changed) Debug.Log("[背包] 换位：" + dragPage + " " + dragFromIndex + " → " + target.Index);
        }

        EndDragVisual();
    }

    public void OnSlotEndDrag()
    {
        EndDragVisual();
    }

    private void EndDragVisual()
    {
        dragFromIndex = -1;
        if (dragIcon != null) dragIcon.gameObject.SetActive(false);
    }
}