using System;
using Meowdoku.Domain;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class CellView : MonoBehaviour, ICellView, IPointerClickHandler
{
    [Header("Visual")]
    [SerializeField] private Image background;
    [SerializeField] private Image catIcon;
    [SerializeField] private Image crossIcon;

    [Header("Optional")]
    [SerializeField] private TMP_Text debugText;

    public CellIndex Index { get; private set; }

    public event Action<CellIndex> Clicked;

    public void Initialize(CellIndex index)
    {
        Index = index;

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
        OnClicked();
    }
}
