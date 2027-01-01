using UnityEngine;
using System;
using UnityEngine.UI;

public class QuestUI : MonoBehaviour
{
    public static QuestUI instance;

    private Action onConfirm;
    private Action onCancel;

    [SerializeField] private GameObject panel;
    [SerializeField] private Button acceptButton;
    [SerializeField] private Button cancelButton;
    [SerializeField] private Text questNotificationText;

    // Hai bảng nằm trong panel: nhận nhiệm vụ và trả nhiệm vụ
    private GameObject questBoard;
    private GameObject claimBoard;

    private void Awake()
    {
        instance = this;

        acceptButton.onClick.AddListener(() =>
        {
            onConfirm?.Invoke();
            Close();
        });

        cancelButton.onClick.AddListener(() =>
        {
            onCancel?.Invoke();
            Close();
        });

        SetupBoards();
        Close();
    }
    private void SetupBoards()
    {
        // Tìm theo tên, nên giữ nguyên tên các object này trong scene
        questBoard = panel.transform.Find("QuestBoard").gameObject;

        Transform claim = panel.transform.Find("ClaimBoard");
        if (claim == null)
        {
            Debug.LogWarning("ClaimBoard not found in quest panel, using QuestBoard to turn in quests.");
            return;
        }
        claimBoard = claim.gameObject;

        claim.Find("ContinueButton").GetComponent<Button>().onClick.AddListener(() =>
        {
            onConfirm?.Invoke();
            Close();
        });
    }
    // Bảng nhận nhiệm vụ
    public void Open(Action confirm, Action cancel = null)
    {
        Show(questBoard, confirm, cancel);
    }
    // Bảng trả nhiệm vụ
    public void OpenClaim(Action confirm, Action cancel = null)
    {
        Show(claimBoard != null ? claimBoard : questBoard, confirm, cancel);
    }
    private void Show(GameObject board, Action confirm, Action cancel)
    {
        onConfirm = confirm;
        onCancel = cancel;

        questBoard.SetActive(board == questBoard);
        if (claimBoard != null)
        {
            claimBoard.SetActive(board == claimBoard);
        }
        panel.SetActive(true);
    }
    public void Close()
    {
        panel.SetActive(false);
    }
    public void OnSubmitButton()
    {
        GameEventsManager.instance.inputEvents.SubmitPressed();
    }
    public void ShowQuestNotification(string message)
    {
        questNotificationText.text = message;
    }
}
