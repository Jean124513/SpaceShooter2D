using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class MainMenuManager : MonoBehaviour
{
    [Header("Navigation")]
    [SerializeField] private string gameSceneName = "SpaceShooter2D";

    [Header("Panels")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject loadingScreen;

    [Header("Options")]
    [SerializeField] private Slider volumeSlider;

    [Header("Gamepad First Selected")]
    [SerializeField] private GameObject mainFirstButton;
    [SerializeField] private GameObject optionsFirstButton;

    private const string VolumeKey = "SpaceShooter_Volume";
    private bool isStartingGame;

    private void Start()
    {
        Time.timeScale = 1f;

        if (mainPanel != null) mainPanel.SetActive(true);
        if (optionsPanel != null) optionsPanel.SetActive(false);

        float savedVolume = PlayerPrefs.GetFloat(VolumeKey, 1f);
        AudioListener.volume = savedVolume;

        if (volumeSlider != null)
        {
            volumeSlider.value = savedVolume;
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }

        // Selecciona el primer botón al arrancar el menú
        SelectButton(mainFirstButton);
    }

    public void PlayGame()
    {
        if (isStartingGame) return;
        isStartingGame = true;
        StartCoroutine(PlayGameRoutine());
    }

    private IEnumerator PlayGameRoutine()
    {
        AudioManager.Instance?.PlayStartGame();

        if (mainPanel != null) mainPanel.SetActive(false);
        if (optionsPanel != null) optionsPanel.SetActive(false);
        if (loadingScreen != null)
        {
            loadingScreen.transform.SetAsLastSibling();
            loadingScreen.SetActive(true);
        }

        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene(gameSceneName);
    }



    public void OpenOptions()
    {
        AudioManager.Instance?.PlayUIClick();
        if (mainPanel != null) mainPanel.SetActive(false);
        if (optionsPanel != null) optionsPanel.SetActive(true);
        SelectButton(optionsFirstButton);
    }

    public void CloseOptions()
    {
        AudioManager.Instance?.PlayUIClick();
        if (optionsPanel != null) optionsPanel.SetActive(false);
        if (mainPanel != null) mainPanel.SetActive(true);
        SelectButton(mainFirstButton);
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat(VolumeKey, value);
        PlayerPrefs.Save();
    }

    public void QuitGame()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }

    private void SelectButton(GameObject targetButton)
    {
        if (EventSystem.current == null || targetButton == null) return;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(targetButton);
    }
}