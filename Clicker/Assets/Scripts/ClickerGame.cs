using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ClickerGame : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private Button clickButton;
    [SerializeField] private TextMeshProUGUI buttonText;
    [SerializeField] private TMP_Dropdown saveMethodDropdown;
    
    [SerializeField] private int basePoints = 1;
    
    private long totalScore = 0;
    private float gameStartTime;
    private float currentPlayTime = 0;
    private float buttonHoldTime = 0;
    private bool isButtonHeld = false;

    private SaveManager saveManager;
    
    private void Start()
    {
        InitializeSaveSystem();
        LoadGame();
        SetupUI();
        
        gameStartTime = Time.time - currentPlayTime;
    }
    
    private void InitializeSaveSystem()
    {
        saveManager = new SaveManager(new PlayerPrefsSaveSystem());
    }
    
    private void SetupUI()
    {
        saveMethodDropdown.ClearOptions();
        saveMethodDropdown.AddOptions(new List<string> { "PlayerPrefs", "JSON File" });
        saveMethodDropdown.onValueChanged.AddListener(OnSaveMethodChanged);
        
        UpdateUI();
    }
    
    private void Update()
    {
        currentPlayTime = Time.time - gameStartTime;
        UpdateTimerUI();
    }
    
    public void OnHoldStart()
    {
        isButtonHeld = true;
        buttonHoldTime = 0;
    }
    
    
    public void OnButtonClickEnd(float time)
    {
        buttonHoldTime = time;
        if (buttonHoldTime < 0.1f) return; 
        
        long pointsEarned = (long)(basePoints * buttonHoldTime);
        totalScore += pointsEarned;
       
        buttonHoldTime = 0;
        
        UpdateUI();
        SaveGame();
    }
    
    private void UpdateUI()
    {
        scoreText.text = $"Score: {totalScore:N0}";
        buttonText.text = "Click and Hold";
    }
    
    private void UpdateTimerUI()
    {
        TimeSpan timeSpan = TimeSpan.FromSeconds(currentPlayTime);
        timerText.text = $"Time: {timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
    }
    
    private void OnSaveMethodChanged(int index)
    {
        switch (index)
        {
            case 0: 
                saveManager.ChangeSaveSystem(new PlayerPrefsSaveSystem());
                Debug.Log("Switched to PlayerPrefs save system");
                break;
            case 1: 
                saveManager.ChangeSaveSystem(new JsonFileSaveSystem());
                Debug.Log("Switched to JSON file save system");
                break;
        }
        
        SaveGame(); 
    }
    
    private void SaveGame()
    {
        saveManager.SaveGame(totalScore, currentPlayTime);
    }
    
    private void LoadGame()
    {
        GameData loadedData = saveManager.LoadGame();
        totalScore = loadedData.score;
        currentPlayTime = loadedData.playTime;
        
        Debug.Log($"Game loaded. Score: {totalScore}, Time: {currentPlayTime}");
    }
    
    private void OnApplicationQuit()
    {
        SaveGame();
    }
    
    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            SaveGame();
        }
    }
}