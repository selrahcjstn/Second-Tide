
using System;
using System.Collections;
using UnityEngine;
using TMPro;

public class DialogManager : MonoBehaviour
{
    public static DialogManager Instance { get; private set; }

    [SerializeField] private GameObject dialogPanel;
    [SerializeField] private TextMeshProUGUI npcNameText;
    [SerializeField] private TextMeshProUGUI dialogText;
    [SerializeField] private float secondsPerCharacter = 0.02f;

    private DialogAsset currentDialog;
    private int index;
    private bool active;
    private NPC currentNPC;

    private bool typing;
    private Coroutine typingRoutine;

    public event Action<bool> OnDialogStateChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (dialogPanel != null) dialogPanel.SetActive(false);
    }

    private void Update()
    {
        if (!active) return;
        if (Input.GetMouseButtonDown(0)) Advance();
    }

    public void StartDialog(DialogAsset dialog, NPC npc)
    {
        if (dialog == null || dialog.dialogLines == null || dialog.dialogLines.Count == 0) return;
        currentDialog = dialog;
        currentNPC = npc;
        index = 0;
        active = true;
        OnDialogStateChanged?.Invoke(true);
        Time.timeScale = 0f;
        Show();
    }

    private void Show()
    {
        if (currentDialog == null || index >= currentDialog.dialogLines.Count)
        {
            EndDialog();
            return;
        }

        var line = currentDialog.dialogLines[index];
        if (dialogPanel != null) dialogPanel.SetActive(true);
        if (npcNameText != null) npcNameText.text = line.npcName;

        if (typingRoutine != null) StopCoroutine(typingRoutine);
        typingRoutine = StartCoroutine(TypeLine(line.dialogText));
    }

    private IEnumerator TypeLine(string fullText)
    {
        typing = true;
        if (dialogText != null) dialogText.text = "";

        if (string.IsNullOrEmpty(fullText))
        {
            typing = false;
            typingRoutine = null;
            yield break;
        }

        for (int i = 0; i < fullText.Length; i++)
        {
            if (!typing) break;
            if (dialogText != null) dialogText.text = fullText.Substring(0, i + 1);
            yield return new WaitForSecondsRealtime(secondsPerCharacter);
        }

        if (dialogText != null) dialogText.text = fullText;
        typing = false;
        typingRoutine = null;
    }

    private void Advance()
    {
        if (!active) return;

        if (typing)
        {
            typing = false;
            var line = currentDialog.dialogLines[index];
            if (dialogText != null) dialogText.text = line.dialogText;
            if (typingRoutine != null) StopCoroutine(typingRoutine);
            typingRoutine = null;
            return;
        }

        index++;
        Show();
    }

    private void EndDialog()
    {
        active = false;
        typing = false;
        if (typingRoutine != null) StopCoroutine(typingRoutine);
        typingRoutine = null;

        if (dialogPanel != null) dialogPanel.SetActive(false);
        OnDialogStateChanged?.Invoke(false);
        if (PauseManager.Instance == null || !PauseManager.Instance.IsPaused)
            Time.timeScale = 1f;

        if (currentNPC != null) currentNPC.OnDialogEnd();
        currentDialog = null;
        currentNPC = null;
    }

    public bool IsDialogActive()
    {
        return active;
    }
}