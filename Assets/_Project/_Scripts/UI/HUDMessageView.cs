using TMPro;
using UnityEngine;

public sealed class HUDMessageView : MonoBehaviour
{
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private float messageDuration = 1.2f;

    private float hideMessageAt;

    private void Awake()
    {
        ClearMessage();
    }

    private void Update()
    {
        if (messageText == null)
            return;
        if (!messageText.gameObject.activeSelf)
            return;
        if (Time.unscaledTime < hideMessageAt)
            return;

        ClearMessage();
    }

    public void ShowMessage(string message)
    {
        if (messageText == null)
        {
            Debug.Log(message);
            return;
        }

        messageText.text = message;
        messageText.gameObject.SetActive(true);
        hideMessageAt = Time.unscaledTime + messageDuration;
    }

    private void ClearMessage()
    {
        if (messageText == null)
            return;

        messageText.text = string.Empty;
        messageText.gameObject.SetActive(false);
    }
}
