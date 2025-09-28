using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    [Header("Refs")]
    public Button btnMulai, btnInfo, btnKeluar, btnTutup;
    public CanvasGroup panelInfo;

    [SerializeField] string arSceneName = "MenuPilihAR"; // isi sesuai nama scene AR kamu

    void Start()
    {
        Hide(panelInfo);

        if (btnMulai)  btnMulai.onClick.AddListener(() => SceneManager.LoadScene(arSceneName));
        if (btnInfo)   btnInfo.onClick.AddListener(() => Show(panelInfo));
        if (btnKeluar) btnKeluar.onClick.AddListener(QuitApp);
        if (btnTutup)  btnTutup.onClick.AddListener(() => Hide(panelInfo));
    }

    void Show(CanvasGroup cg){ cg.alpha = 1; cg.interactable = true; cg.blocksRaycasts = true; }
    void Hide(CanvasGroup cg){ cg.alpha = 0; cg.interactable = false; cg.blocksRaycasts = false; }

    void QuitApp(){
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #else
        Application.Quit();
    #endif
    }
}
