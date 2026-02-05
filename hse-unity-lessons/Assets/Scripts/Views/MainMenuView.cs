using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Views.Base;

public sealed class MainMenuView : ViewBase
{
    [Header("Buttons")]
    [SerializeField]
    private Button btn_Play;

    public UnityEvent PlayButtonClicked => btn_Play.onClick;

    [SerializeField]
    private Button btn_Exit;

    public UnityEvent ExitButtonClicked => btn_Exit.onClick;
}
