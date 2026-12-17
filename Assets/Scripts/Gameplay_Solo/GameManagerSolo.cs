using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class GameManagerSolo : MonoBehaviour
{
    public static GameManagerSolo Instance
    {
        get; private set;
    }

    [SerializeField] Localization gameplaySolo_EN, gameplaySolo_JP;
    [SerializeField] Font gameplaySoloENFont, gameplaySoloJPFont;
    [SerializeField] GameObject playerRocket;
    [SerializeField] GameObject[] fuelObjects;
    [SerializeField] Transform startPosition;
    [SerializeField] Transform[] checkPointPositions;
    [SerializeField] Waypoint[] wayPoints;
    [SerializeField] Transform goalPosition;
    [SerializeField] Transform lastCheckPointPosition;
    [SerializeField] Text playerNameLabelText, playerLifeLabelText, playerSpeedLabelText, playerBoostLabelText;
    [SerializeField] Text remainingTimeLabelText, timeElapsedLabelText, finalPositionLabelText;
    [SerializeField] Text rankingPlayerNameLabelText, rankingFinalPositionLabelText, rankingRemainingTimeLabelText, rankingTimeElapsedLabelText;
    [SerializeField] Text rankingLabelText, pauseLabelText, gameOverLabelText, clearLabelText, sliderStartText, sliderGoalText;
    [SerializeField] Text clearNotInRankingLabelText, pauseResumeLabelText, pauseRestartLabelText, pauseTitleLabelText, clearRankingReturnLabelText;
    [SerializeField] Text clearThankToyForPlayingLabelText, gameOverThankYouForPlayingLabelText;
    [SerializeField] Text gameOverNotInRankingLabelText, gameOverRankingButtonText, gameOverRankedLabelText;
    [SerializeField] Text gameOverRankingPositionText, gameOverRestartButtonText, gameOverTitleButtonText;
    [SerializeField] Text clearRankedLabelText, clearRankingButtonText, clearRestartButtonText, clearTitleButtonText;
    [SerializeField] Text playerNameText;
    [SerializeField] Text playerLifeText;
    [SerializeField] Text playerSpeedText;
    [SerializeField] Text playerBoostText; // For Debug
    [SerializeField] Text remainingTimeText;
    [SerializeField] Text timeElapsedText;
    [SerializeField] Text finalPositionText;
    [SerializeField] Text countDownTimeText;
    [SerializeField] Text clearRankedLabel, clearRankedText, clearOutOfRankText;
    [SerializeField] Text gameOverRankedLabel, gameOverOutOfRankText;
    [SerializeField] float startPointSpawnPositionOffsetY = 10f;
    [SerializeField] float checkPointSpawnPositionOffsetX = 5f;
    [SerializeField] float checkPointSpawnPositionOffsetY = 10f;
    [SerializeField] float maxRemainingTime = 300f;
    [SerializeField] float showGameOverPanelTime = 2f;
    [SerializeField] float startCountDownTime = 3.9f;
    [SerializeField] float hideCountDownTime = 1f;
    [SerializeField] TextAsset rankingDataFile;
    [SerializeField] Canvas pauseCanvas;
    [SerializeField] Canvas gameOverCanvas;
    [SerializeField] Canvas rankingCanvas;
    [SerializeField] GameObject clearPanel, clearPanel2;
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] Canvas clearCanvas;
    [SerializeField] Slider stageMiniSlider;
    [SerializeField] Text[] rankingPlayerNameText;
    [SerializeField] Text[] rankingFinalPositionText;
    [SerializeField] Text[] rankingRemainingTimeText;
    [SerializeField] Text[] rankingTimeElaspedText;

    int currentCheckPointIndex;
    float remainingTime, countDownTimer, timeElapsed, startTime, totalDistance;
    string fromPanel, finalElapsedTime, finalPosition;

    public enum GameState
    {
        CountDown,
        GameStart,
        Pause,
        Win,
        GameOver
    }
    private static GameState currentGameState;

    [Serializable]
    public class RankingJson
    {
        public RankingData[] detail;
    }

    [Serializable]
    public class RankingData
    {
        public string playerName;
        public string finalPosition;
        public int checkPointIndex;
        public int remainingTime;
        public string timeElapsed;
    }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        Initialization();
    }

    private void Initialization()
    {
        if (playerRocket != null)
        {
            playerRocket.transform.position = startPosition.transform.position + new Vector3(checkPointSpawnPositionOffsetX, startPointSpawnPositionOffsetY, 0f); ;
        }
        if (gameOverCanvas != null)
        {
            gameOverCanvas.enabled = false;
        }
        if (clearCanvas != null)
        {
            clearCanvas.enabled = false;
        }
        gameOverPanel.SetActive(false);
        pauseCanvas.enabled = false;
        rankingCanvas.enabled = false;
        currentGameState = GameState.CountDown;
        fromPanel = "";
        finalElapsedTime = "";
        Time.timeScale = 1f;
        remainingTime = maxRemainingTime;
        countDownTimer = startCountDownTime;
        playerNameText.text = PlayerNameTempSaveSolo.playerName;
        playerRocket.GetComponent<MovementSolo>().DisablePlayerControl();
        UpdatePlayerBoostText(); // For Debug
        if (Language.gameDisplayLanguage == Language.DisplayLanguage.None)
        {
            Language.gameDisplayLanguage = Language.DisplayLanguage.English;
        }
        switch (Language.gameDisplayLanguage)
        {
            case Language.DisplayLanguage.English:
                finalPosition = "Start";
                finalPositionText.text = finalPosition;
                break;
            case Language.DisplayLanguage.Japanese:
                finalPosition = "�X�^�[�g";
                finalPositionText.text = finalPosition;
                finalPositionText.fontStyle = FontStyle.Bold;
                break;
        }
        totalDistance = 0;
        // checkPointIndex: 0 = Start, 99 = Goal, 1 = Check1Point 1, 2 Check Point 2, etc.
        currentCheckPointIndex = 0;
        CalculatTotalDistance();
        ShowFinalPosition();
        CheckRemainingTime();
        InitializeRemainingTime();
        ReadRankingData();
        switch (Language.gameDisplayLanguage)
        {
            case Language.DisplayLanguage.English:
                playerNameLabelText.text = gameplaySolo_EN.GetLabelContent("PlayerNameLabelText");
                playerNameLabelText.font = gameplaySoloENFont;
                playerLifeLabelText.text = gameplaySolo_EN.GetLabelContent("PlayerLifeLabelText");
                playerLifeLabelText.font = gameplaySoloENFont;
                playerSpeedLabelText.text = gameplaySolo_EN.GetLabelContent("SpeedLabelText");
                playerSpeedLabelText.font = gameplaySoloENFont;
                remainingTimeLabelText.text = gameplaySolo_EN.GetLabelContent("RemainingTimeLabelText");
                remainingTimeLabelText.font = gameplaySoloENFont;
                timeElapsedLabelText.text = gameplaySolo_EN.GetLabelContent("TimeElapsedLabelText");
                timeElapsedLabelText.font = gameplaySoloENFont;
                finalPositionLabelText.text = gameplaySolo_EN.GetLabelContent("FinalPositionLabelText");
                finalPositionLabelText.font = gameplaySoloENFont;
                rankingLabelText.text = gameplaySolo_EN.GetLabelContent("RankingLabelText");
                rankingLabelText.font = gameplaySoloENFont;
                rankingPlayerNameLabelText.text = gameplaySolo_EN.GetLabelContent("RankingPlayerNameLabelText");
                rankingPlayerNameLabelText.font = gameplaySoloENFont;
                rankingFinalPositionLabelText.text = gameplaySolo_EN.GetLabelContent("RankingFinalPositionLabelText");
                rankingFinalPositionLabelText.font = gameplaySoloENFont;
                rankingRemainingTimeLabelText.text = gameplaySolo_EN.GetLabelContent("RankingRemainingTimeLabelText");
                rankingRemainingTimeLabelText.font = gameplaySoloENFont;
                rankingTimeElapsedLabelText.text = gameplaySolo_EN.GetLabelContent("RankingTimeElapsedLabelText");
                rankingTimeElapsedLabelText.font = gameplaySoloENFont;
                pauseLabelText.text = gameplaySolo_EN.GetLabelContent("PausedLabelText");
                pauseLabelText.font = gameplaySoloENFont;
                clearNotInRankingLabelText.text = gameplaySolo_EN.GetLabelContent("ClearNotInRankingText").Replace("|", Environment.NewLine);
                clearNotInRankingLabelText.font = gameplaySoloENFont;
                gameOverLabelText.text = gameplaySolo_EN.GetLabelContent("GameOverLabelText");
                gameOverLabelText.font = gameplaySoloENFont;
                sliderStartText.text = gameplaySolo_EN.GetLabelContent("SliderStartText");
                sliderStartText.font = gameplaySoloENFont;
                sliderGoalText.text = gameplaySolo_EN.GetLabelContent("SliderGoalText");
                sliderGoalText.font = gameplaySoloENFont;
                clearLabelText.text = gameplaySolo_EN.GetLabelContent("ClearLabelText");
                clearLabelText.font = gameplaySoloENFont;
                clearThankToyForPlayingLabelText.text = gameplaySolo_EN.GetLabelContent("ThankYouForPlayingText");
                clearThankToyForPlayingLabelText.font = gameplaySoloENFont;
                gameOverThankYouForPlayingLabelText.text = gameplaySolo_EN.GetLabelContent("ThankYouForPlayingText");
                gameOverThankYouForPlayingLabelText.font = gameplaySoloENFont;
                pauseResumeLabelText.text = gameplaySolo_EN.GetLabelContent("PauseResumeLabelText");
                pauseResumeLabelText.font = gameplaySoloENFont;
                pauseRestartLabelText.text = gameplaySolo_EN.GetLabelContent("PauseRestartLabelText");
                pauseRestartLabelText.font = gameplaySoloENFont;
                pauseTitleLabelText.text = gameplaySolo_EN.GetLabelContent("PauseTitleLabelText");
                pauseTitleLabelText.font = gameplaySoloENFont;
                gameOverNotInRankingLabelText.text = gameplaySolo_EN.GetLabelContent("GameOverNotInRankingLabelText").Replace("|", Environment.NewLine);
                gameOverNotInRankingLabelText.font = gameplaySoloENFont;
                gameOverRankedLabelText.text = gameplaySolo_EN.GetLabelContent("GameOverRankedLabelText");
                gameOverRankedLabelText.font = gameplaySoloENFont;
                gameOverRankingButtonText.text = gameplaySolo_EN.GetLabelContent("GameOverRankingButtonText");
                gameOverRankingButtonText.font = gameplaySoloENFont;
                gameOverRestartButtonText.text = gameplaySolo_EN.GetLabelContent("GameOverRestartButtonText");
                gameOverRestartButtonText.font = gameplaySoloENFont;
                gameOverTitleButtonText.text = gameplaySolo_EN.GetLabelContent("GameOverTitleButtonText");
                gameOverTitleButtonText.font = gameplaySoloENFont;
                clearRankedLabelText.text = gameplaySolo_EN.GetLabelContent("ClearRankedLabelText");
                clearRankedLabelText.font = gameplaySoloENFont;
                clearRankingButtonText.text = gameplaySolo_EN.GetLabelContent("ClearRankingButtonText");
                clearRankingButtonText.font = gameplaySoloENFont;
                clearRestartButtonText.text = gameplaySolo_EN.GetLabelContent("ClearRestartButtonText");
                clearRestartButtonText.font = gameplaySoloENFont;
                clearTitleButtonText.text = gameplaySolo_EN.GetLabelContent("ClearTitleButtonText");
                clearTitleButtonText.font = gameplaySoloENFont;
                clearRankingReturnLabelText.text = gameplaySolo_EN.GetLabelContent("ClearRankingReturnLabelText");
                clearRankingReturnLabelText.font = gameplaySoloENFont;
                break;
            case Language.DisplayLanguage.Japanese:
                playerNameLabelText.text = gameplaySolo_JP.GetLabelContent("PlayerNameLabelText");
                playerNameLabelText.font = gameplaySoloJPFont;
                playerNameLabelText.fontStyle = FontStyle.Bold;
                playerLifeLabelText.text = gameplaySolo_JP.GetLabelContent("PlayerLifeLabelText");
                playerLifeLabelText.font = gameplaySoloJPFont;
                playerLifeLabelText.fontStyle = FontStyle.Bold;
                playerSpeedLabelText.text = gameplaySolo_JP.GetLabelContent("SpeedLabelText");
                playerSpeedLabelText.font = gameplaySoloJPFont;
                playerSpeedLabelText.fontStyle = FontStyle.Bold;
                remainingTimeLabelText.text = gameplaySolo_JP.GetLabelContent("RemainingTimeLabelText");
                remainingTimeLabelText.font = gameplaySoloJPFont;
                remainingTimeLabelText.fontStyle = FontStyle.Bold;
                timeElapsedLabelText.text = gameplaySolo_JP.GetLabelContent("TimeElapsedLabelText");
                timeElapsedLabelText.font = gameplaySoloJPFont;
                timeElapsedLabelText.fontStyle = FontStyle.Bold;
                finalPositionLabelText.text = gameplaySolo_JP.GetLabelContent("FinalPositionLabelText");
                finalPositionLabelText.font = gameplaySoloJPFont;
                finalPositionLabelText.fontStyle = FontStyle.Bold;
                rankingLabelText.text = gameplaySolo_JP.GetLabelContent("RankingLabelText");
                rankingLabelText.font = gameplaySoloJPFont;
                rankingLabelText.fontStyle = FontStyle.Bold;
                rankingPlayerNameLabelText.text = gameplaySolo_JP.GetLabelContent("RankingPlayerNameLabelText");
                rankingPlayerNameLabelText.font = gameplaySoloJPFont;
                rankingPlayerNameLabelText.fontStyle = FontStyle.Bold;
                rankingFinalPositionLabelText.text = gameplaySolo_JP.GetLabelContent("RankingFinalPositionLabelText");
                rankingFinalPositionLabelText.font = gameplaySoloJPFont;
                rankingFinalPositionLabelText.fontStyle = FontStyle.Bold;
                rankingRemainingTimeLabelText.text = gameplaySolo_JP.GetLabelContent("RankingRemainingTimeLabelText");
                rankingRemainingTimeLabelText.font = gameplaySoloJPFont;
                rankingRemainingTimeLabelText.fontStyle = FontStyle.Bold;
                rankingTimeElapsedLabelText.text = gameplaySolo_JP.GetLabelContent("RankingTimeElapsedLabelText");
                rankingTimeElapsedLabelText.font = gameplaySoloJPFont;
                rankingTimeElapsedLabelText.fontStyle = FontStyle.Bold;
                pauseLabelText.text = gameplaySolo_JP.GetLabelContent("PausedLabelText");
                pauseLabelText.font = gameplaySoloJPFont;
                pauseLabelText.fontStyle = FontStyle.Bold;
                clearNotInRankingLabelText.text = gameplaySolo_JP.GetLabelContent("ClearNotInRankingText").Replace("|", Environment.NewLine);
                clearNotInRankingLabelText.font = gameplaySoloJPFont;
                clearNotInRankingLabelText.fontStyle = FontStyle.Bold;
                gameOverLabelText.text = gameplaySolo_JP.GetLabelContent("GameOverLabelText");
                gameOverLabelText.font = gameplaySoloJPFont;
                gameOverLabelText.fontStyle = FontStyle.Bold;
                sliderStartText.text = gameplaySolo_JP.GetLabelContent("SliderStartText");
                sliderStartText.font = gameplaySoloJPFont;
                sliderStartText.fontStyle = FontStyle.Bold;
                sliderGoalText.text = gameplaySolo_JP.GetLabelContent("SliderGoalText");
                sliderGoalText.font = gameplaySoloJPFont;
                sliderGoalText.fontStyle = FontStyle.Bold;
                clearLabelText.text = gameplaySolo_JP.GetLabelContent("ClearLabelText");
                clearLabelText.font = gameplaySoloJPFont;
                clearLabelText.fontStyle = FontStyle.Bold;
                clearThankToyForPlayingLabelText.text = gameplaySolo_JP.GetLabelContent("ThankYouForPlayingText");
                clearThankToyForPlayingLabelText.font = gameplaySoloJPFont;
                clearThankToyForPlayingLabelText.fontStyle = FontStyle.Bold;
                gameOverThankYouForPlayingLabelText.text = gameplaySolo_JP.GetLabelContent("ThankYouForPlayingText");
                gameOverThankYouForPlayingLabelText.font = gameplaySoloJPFont;
                gameOverThankYouForPlayingLabelText.fontStyle = FontStyle.Bold;
                pauseResumeLabelText.text = gameplaySolo_JP.GetLabelContent("PauseResumeLabelText");
                pauseResumeLabelText.font = gameplaySoloJPFont;
                pauseResumeLabelText.fontStyle = FontStyle.Bold;
                pauseRestartLabelText.text = gameplaySolo_JP.GetLabelContent("PauseRestartLabelText");
                pauseRestartLabelText.font = gameplaySoloJPFont;
                pauseRestartLabelText.fontStyle = FontStyle.Bold;
                pauseTitleLabelText.text = gameplaySolo_JP.GetLabelContent("PauseTitleLabelText");
                pauseTitleLabelText.font = gameplaySoloJPFont;
                pauseTitleLabelText.fontStyle = FontStyle.Bold;
                gameOverNotInRankingLabelText.text = gameplaySolo_JP.GetLabelContent("GameOverNotInRankingLabelText").Replace("|", Environment.NewLine);
                gameOverNotInRankingLabelText.font = gameplaySoloJPFont;
                gameOverNotInRankingLabelText.fontStyle = FontStyle.Bold;
                gameOverRankedLabelText.text = gameplaySolo_JP.GetLabelContent("GameOverRankedLabelText");
                gameOverRankedLabelText.font = gameplaySoloJPFont;
                gameOverRankedLabelText.fontStyle = FontStyle.Bold;
                gameOverRankingButtonText.text = gameplaySolo_JP.GetLabelContent("GameOverRankingButtonText");
                gameOverRankingButtonText.font = gameplaySoloJPFont;
                gameOverRankingButtonText.fontStyle = FontStyle.Bold;
                gameOverRestartButtonText.text = gameplaySolo_JP.GetLabelContent("GameOverRestartButtonText");
                gameOverRestartButtonText.font = gameplaySoloJPFont;
                gameOverRestartButtonText.fontStyle = FontStyle.Bold;
                gameOverTitleButtonText.text = gameplaySolo_JP.GetLabelContent("GameOverTitleButtonText");
                gameOverTitleButtonText.font = gameplaySoloJPFont;
                gameOverTitleButtonText.fontStyle = FontStyle.Bold;
                clearRankedLabelText.text = gameplaySolo_JP.GetLabelContent("ClearRankedLabelText");
                clearRankedLabelText.font = gameplaySoloJPFont;
                clearRankedLabelText.fontStyle = FontStyle.Bold;
                clearRankingButtonText.text = gameplaySolo_JP.GetLabelContent("ClearRankingButtonText");
                clearRankingButtonText.font = gameplaySoloJPFont;
                clearRankingButtonText.fontStyle = FontStyle.Bold;
                clearRestartButtonText.text = gameplaySolo_JP.GetLabelContent("ClearRestartButtonText");
                clearRestartButtonText.font = gameplaySoloJPFont;
                clearRestartButtonText.fontStyle = FontStyle.Bold;
                clearTitleButtonText.text = gameplaySolo_JP.GetLabelContent("ClearTitleButtonText");
                clearTitleButtonText.font = gameplaySoloJPFont;
                clearTitleButtonText.fontStyle = FontStyle.Bold;
                clearRankingReturnLabelText.text = gameplaySolo_JP.GetLabelContent("ClearRankingReturnLabelText");
                clearRankingReturnLabelText.font = gameplaySoloJPFont;
                clearRankingReturnLabelText.fontStyle = FontStyle.Bold;
                break;
        }
    }

    private void Update()
    {
        UpdatePlayerLifeText();
        switch (currentGameState)
        {
            case GameState.CountDown:
                countDownTimeText.enabled = true;
                countDownTimer -= Time.deltaTime;
                CountDown(countDownTimer);
                break;
            case GameState.GameStart:
                UpdatePlayerBoostText(); // For Debug
                UpdatePlayerSpeedText();
                CalculateRemainingDistance();
                ShowFinalPosition();
                CheckRemainingTime();
                UpdateRemainingTimeAndTimeElapsed();
                RespondToPauseGame();
                break;
            case GameState.Win:
            case GameState.GameOver:
                ShowFinalPosition();
                UpdatePlayerSpeedText();
                break;
            case GameState.Pause:
                RespondToPauseGame();
                break;
            default:
                break;
        }
    }

    private void ChangeGameState(GameState targetGameState)
    {
        currentGameState = targetGameState;
    }


    public void UpdateFinalPosition(string positionName, int checkPointIndex)
    {
       finalPosition = positionName;
       currentCheckPointIndex = checkPointIndex;
    }


    private void ShowFinalPosition()
    {
        switch (Language.gameDisplayLanguage)
        {
            case Language.DisplayLanguage.English:
                finalPositionText.text = finalPosition;
                finalPositionText.font = gameplaySoloENFont;
                break;
            case Language.DisplayLanguage.Japanese:
                finalPositionText.text = finalPosition.Replace("Start", gameplaySolo_JP.GetLabelContent("StartPositionText"))
                                                      .Replace("Check Point", gameplaySolo_JP.GetLabelContent("CheckPointPositionText"))
                                                      .Replace("Goal", gameplaySolo_JP.GetLabelContent("GoalPositionText"));
                finalPositionText.font = gameplaySoloJPFont;
                finalPositionText.fontStyle = FontStyle.Bold;
                break;
        }
    }

    internal void SaveLatestCheckPoint(Transform checkPointPos)
    {
        lastCheckPointPosition = checkPointPos;
    }

    private void DisablePlayerMovement()
    {
        playerRocket.GetComponent<MovementSolo>().enabled = false;
    }
    private void DisablePlayerCollision()
    {
        playerRocket.GetComponent<CollisionHandlerSolo>().enabled = false;
    }

    private void RespondToPauseGame()
    {

        if(currentGameState == GameState.GameStart)
        {
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetButtonDown("1PPause"))
            {
                //Debug.Log("Pause Game Test");
                PauseGame();
            }
        }
        else if (currentGameState == GameState.Pause)
        {
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetButtonDown("1PPause"))
            {
                //Debug.Log("Resume Game Test");
                ResumeGame();
            }
        }
    }


    public void ResetPlayerToStartPosition(GameObject player)
    {
        if(lastCheckPointPosition != null)
        {
            player.transform.position = lastCheckPointPosition.transform.position + new Vector3(checkPointSpawnPositionOffsetX, checkPointSpawnPositionOffsetY, 0f);
        }
        else if (startPosition != null)
        {
            player.transform.position = startPosition.transform.position + new Vector3(0f, startPointSpawnPositionOffsetY, 0f);
        }
        ResetPlayerRotation(player);
    }

    public void ResetPlayerRotation(GameObject player)
    {
        player.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        player.GetComponent<MovementSolo>().StopMovement();
    }
    public void ActiviateAllFuelObjects()
    {
        foreach(GameObject fuel in fuelObjects)
        {
            if(fuel.GetComponent<Fuel>() != null)
            {
                fuel.GetComponent<Fuel>().ActivateFuelObject();
            }
        }
    }

    public void Clear()
    {
        UpdateFinalPosition("Goal", 99);
        UpdateRanking();
        if (clearCanvas == null) { return; }
        clearCanvas.enabled = true;
        StartCoroutine(ShowClearPanel());
        Instance.ChangeGameState(GameState.Win);
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        Instance.ChangeGameState(GameState.Pause);
        pauseCanvas.enabled = true;
        playerRocket.GetComponent<MovementSolo>().DisablePlayerControl();
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        Instance.ChangeGameState(GameState.GameStart);
        pauseCanvas.enabled = false;
        playerRocket.GetComponent<MovementSolo>().EnablePlayerControl();
    }
    public void RestartGame()
    {
        PlayTimeTempSaveSolo.totalTimeElapsed = Time.time;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GameOver()
    {
        UpdateRanking();
        if (gameOverCanvas == null) { return; }
        gameOverCanvas.enabled = true;
        StartCoroutine(ShowGameOverPanel());
        Instance.ChangeGameState(GameState.GameOver);
    }

    public void ToTitle()
    {
        SceneManager.LoadScene("Title");
    }

    private IEnumerator ShowClearPanel()
    {
        if (clearPanel != null)
        {
            clearPanel.SetActive(true);
        }
        yield return new WaitForSeconds(showGameOverPanelTime);

        if (clearPanel2 != null)
        {
            clearPanel2.SetActive(true);
        }
    }
    private IEnumerator ShowGameOverPanel()
    {
        yield return new WaitForSeconds(showGameOverPanelTime);
        if(gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }


    public GameState GetCurrentGameState()
    {
        return currentGameState;
    }
}
