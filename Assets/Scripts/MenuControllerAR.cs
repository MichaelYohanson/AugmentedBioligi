using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuControllerAR : MonoBehaviour
{
    [Header("Tombol-tombol")]
    public Button btnARLidah;
    public Button btnARKulit;
    public Button btnKembali;

    [Header("Nama Scene")]
    public string sceneARLidah = "ARLIDAH";
    public string sceneARKulit = "ARKULIT";
    public string sceneMenuUtama = "MenuController"; // isi dengan nama scene menu sebelumnya

    void Start()
    {
        if (btnARLidah != null)
            btnARLidah.onClick.AddListener(() => SceneManager.LoadScene(sceneARLidah));

        if (btnARKulit != null)
            btnARKulit.onClick.AddListener(() => SceneManager.LoadScene(sceneARKulit));

        if (btnKembali != null)
            btnKembali.onClick.AddListener(() => SceneManager.LoadScene(sceneMenuUtama));
    }
}
