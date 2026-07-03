using System;
using Meowdoku.Domain;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class CellView : MonoBehaviour, ICellView, IPointerClickHandler, IPointerDownHandler, IPointerEnterHandler, IPointerUpHandler
{
    [Header("Visual")]
    [SerializeField] private Image background;
    [SerializeField] private Image catIcon;
    [SerializeField] private Image crossIcon;

    [Header("Optional")]
    [SerializeField] private TMP_Text debugText;

    public CellIndex Index { get; private set; }

    public event Action<CellIndex> Clicked;
    public event Action<CellIndex> PointerDown;
    public event Action<CellIndex> PointerEntered;
    public event Action<CellIndex> PointerUp;

    public void Initialize(CellIndex index)
        => Initialize(index, Color.white);

    public void Initialize(CellIndex index, Color backgroundColor)
    {
        Index = index;

        if (background != null)
            background.color = backgroundColor;

        if (debugText != null)
        {
            debugText.text = $"{index.X},{index.Y}";
        }

        Refresh(CellState.Empty);
    }

    public void Refresh(CellState state)
    {
        if (catIcon != null)
            catIcon.gameObject.SetActive(state == CellState.Cat);

        if (crossIcon != null)
            crossIcon.gameObject.SetActive(state == CellState.Cross);
    }

    private void OnClicked()
    {
        Clicked?.Invoke(Index);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.dragging)
            return;

        OnClicked();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        PointerDown?.Invoke(Index);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        PointerEntered?.Invoke(Index);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        PointerUp?.Invoke(Index);
    }
}
