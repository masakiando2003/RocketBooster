using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static GameManagerSolo;

// Option のデータリセット(確認・取消・実行)を分離した partial 片。
public partial class Option : MonoBehaviour
{
    public void ConfirmResetData(string difficulty)
    {
        selectedDifficulty = difficulty;
        mainOptionCanvas.SetActive(false);
        soloEasyRankingCanvas.SetActive(false);
        soloNormalRankingCanvas.SetActive(false);
        soloHardRankingCanvas.SetActive(false);
        resetRankingDataCanvas.SetActive(true);
        switch (difficulty)
        {
            case "Easy":
                switch (Language.gameDisplayLanguage)
                {
                    case Language.DisplayLanguage.English:
                        confirmResetDataLabelText.text = option_EN.GetLabelContent("ConfirmResetDataText") + "\"" + option_EN.GetLabelContent("EasyButtonText") + "\"?";
                        confirmResetDataLabelText.font = optionENFont;
                        break;
                    case Language.DisplayLanguage.Japanese:
                        confirmResetDataLabelText.text = "\"" + option_JP.GetLabelContent("EasyButtonText") + "\"" + option_JP.GetLabelContent("ConfirmResetDataText") +  "?";
                        confirmResetDataLabelText.font = optionJPFont;
                        break;
                }
                break;
            case "Normal":
                switch (Language.gameDisplayLanguage)
                {
                    case Language.DisplayLanguage.English:
                        confirmResetDataLabelText.text = option_EN.GetLabelContent("ConfirmResetDataText") + "\"" + option_EN.GetLabelContent("NormalButtonText") + "\"?";
                        confirmResetDataLabelText.font = optionENFont;
                        break;
                    case Language.DisplayLanguage.Japanese:
                        confirmResetDataLabelText.text = "\"" + option_JP.GetLabelContent("NormalButtonText") + "\"" + option_JP.GetLabelContent("ConfirmResetDataText") + "?";
                        confirmResetDataLabelText.font = optionJPFont;
                        break;
                }
                break;
            case "Hard":
                switch (Language.gameDisplayLanguage)
                {
                    case Language.DisplayLanguage.English:
                        confirmResetDataLabelText.text = option_EN.GetLabelContent("ConfirmResetDataText") + "\"" + option_EN.GetLabelContent("HardButtonText") + "\"?";
                        confirmResetDataLabelText.font = optionENFont;
                        break;
                    case Language.DisplayLanguage.Japanese:
                        confirmResetDataLabelText.text = "\"" + option_JP.GetLabelContent("HardButtonText") + "\"" + option_JP.GetLabelContent("ConfirmResetDataText") + "?";
                        confirmResetDataLabelText.font = optionJPFont;
                        break;
                }
                break;
        }

    }
    public void CancelResetData()
    {
        resetRankingDataCanvas.SetActive(false);
        mainOptionCanvas.SetActive(false);
        switch (selectedDifficulty)
        {
            case "Easy":
                soloNormalRankingCanvas.SetActive(false);
                soloHardRankingCanvas.SetActive(false);
                soloEasyRankingCanvas.SetActive(true);
                break;
            case "Normal":
                soloEasyRankingCanvas.SetActive(false);
                soloHardRankingCanvas.SetActive(false);
                soloNormalRankingCanvas.SetActive(true);
                break;
            case "Hard":
                soloEasyRankingCanvas.SetActive(false);
                soloNormalRankingCanvas.SetActive(false);
                soloHardRankingCanvas.SetActive(true);
                break;
        }
    }

    public void ResetData()
    {
        TextAsset rankingDataFile = null;
        switch (selectedDifficulty)
        {
            case "Easy":
                rankingDataFile = rankingDefaultDataEasyFile;
                break;
            case "Normal":
                rankingDataFile = rankingDefaultDataNormalFile;
                break;
            case "Hard":
                rankingDataFile = rankingDefaultDataHardFile;
                break;
        }
        if (rankingDataFile == null) { return; }
        RankingJson rankingJson;
        try { rankingJson = JsonUtility.FromJson<RankingJson>(rankingDataFile.text); }
        catch (System.Exception e)
        {
#if UNITY_EDITOR
            Debug.LogWarning("[Ranking] JSON parse failed in " + rankingDataFile.name + ": " + e.Message);
#endif
            return;
        }
        if (rankingJson == null || rankingJson.detail == null) { return; }
        string saveRankingData = JsonUtility.ToJson(rankingJson, true);
        //Debug.Log(saveRankingData);
        for (int i = 1; i <= numPlayers; i++)
        {
            string playerNameKey = Difficulty_1P_TempSave.chosenDifficulty + "_PlayerName_" + i.ToString();
            PlayerPrefs.SetString(playerNameKey, rankingJson.detail[i - 1].playerName);
            string playerFinalPositionKey = Difficulty_1P_TempSave.chosenDifficulty + "_FinalPosition_" + i.ToString();
            PlayerPrefs.SetString(playerFinalPositionKey, rankingJson.detail[i - 1].finalPosition);
            string playerCheckPointIndexKey = Difficulty_1P_TempSave.chosenDifficulty + "_CheckPointIndex_" + i.ToString();
            PlayerPrefs.SetInt(playerCheckPointIndexKey, rankingJson.detail[i - 1].checkPointIndex);
            string playerRemainingTimeKey = Difficulty_1P_TempSave.chosenDifficulty + "_RemainingTime_" + i.ToString();
            PlayerPrefs.SetInt(playerRemainingTimeKey, rankingJson.detail[i - 1].remainingTime);
            string playerTimeElapsedKey = Difficulty_1P_TempSave.chosenDifficulty + "_TimeElapsed_" + i.ToString();
            PlayerPrefs.SetString(playerTimeElapsedKey, rankingJson.detail[i - 1].timeElapsed);
        }
        /*
        File.WriteAllText(Application.dataPath + "/Resources/ranking_1P_" + selectedDifficulty + ".json", saveRankingData);
        #if UNITY_EDITOR
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        #endif
        */
        resetRankingDataCanvas.SetActive(false);
        switch (selectedDifficulty)
        {
            case "Easy":
                ReadRankingData("Easy");
                soloNormalRankingCanvas.SetActive(false);
                soloHardRankingCanvas.SetActive(false);
                soloEasyRankingCanvas.SetActive(true);
                break;
            case "Normal":
                ReadRankingData("Normal");
                soloEasyRankingCanvas.SetActive(false);
                soloHardRankingCanvas.SetActive(false);
                soloNormalRankingCanvas.SetActive(true);
                break;
            case "Hard":
                ReadRankingData("Hard");
                soloEasyRankingCanvas.SetActive(false);
                soloNormalRankingCanvas.SetActive(false);
                soloHardRankingCanvas.SetActive(true);
                break;
        }
    }
}
