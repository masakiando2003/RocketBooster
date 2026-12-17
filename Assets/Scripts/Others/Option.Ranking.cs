using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static GameManagerSolo;

// Option のランキング読込・表示を分離した partial 片。
public partial class Option : MonoBehaviour
{
    public void Show1PlayerRankingData(string difficulty)
    {
        mainOptionCanvas.SetActive(false);
        switch (difficulty)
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

    private void ReadRankingData(string difficulty)
    {
        int index = 0;
        TextAsset rankingDataFile = null;
        switch (difficulty)
        {
            case "Easy":
                rankingDataFile = rankingDataEasyFile;
                break;
            case "Normal":
                rankingDataFile = rankingDataNormalFile;
                break;
            case "Hard":
                rankingDataFile = rankingDataHardFile;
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
        foreach (RankingData data in rankingJson.detail)
        {
            switch (difficulty)
            {
                case "Easy":
                    if (PlayerPrefs.HasKey("Easy_PlayerName_" + (index + 1)))
                    {
                        rankingEasyPlayerNameText[index].text = PlayerPrefs.GetString("Easy_PlayerName_" + (index + 1));
                        rankingEasyPlayerNameText[index].font = optionENFont;
                    }
                    else
                    {
                        rankingEasyPlayerNameText[index].text = data.playerName;
                        PlayerPrefs.SetString("Easy_PlayerName_" + (index + 1), data.playerName);
                    }
                    switch (Language.gameDisplayLanguage)
                    {
                        case Language.DisplayLanguage.English:
                            rankingEasyFinalPositionText[index].text = data.finalPosition.Replace("Goal", option_EN.GetLabelContent("GoalText"))
                                                                                         .Replace("Check Point", option_EN.GetLabelContent("CheckPointText"))
                                                                                         .Replace("Start", option_EN.GetLabelContent("StartText"));
                            rankingEasyFinalPositionText[index].font = optionENFont;
                            rankingEasyRemainingTimeText[index].font = optionENFont;
                            rankingEasyTimeElaspedText[index].font = optionENFont;
                            break;
                        case Language.DisplayLanguage.Japanese:
                            rankingEasyFinalPositionText[index].text = data.finalPosition.Replace("Goal", option_JP.GetLabelContent("GoalText"))
                                                                                         .Replace("Check Point", option_JP.GetLabelContent("CheckPointText"))
                                                                                         .Replace("Start", option_JP.GetLabelContent("StartText"));
                            rankingEasyPlayerNameText[index].font = optionJPFont;
                            rankingEasyPlayerNameText[index].fontStyle = FontStyle.Bold;
                            rankingEasyFinalPositionText[index].font = optionJPFont;
                            rankingEasyFinalPositionText[index].fontStyle = FontStyle.Bold;
                            rankingEasyRemainingTimeText[index].font = optionJPFont;
                            rankingEasyRemainingTimeText[index].fontStyle = FontStyle.Bold;
                            rankingEasyTimeElaspedText[index].font = optionJPFont;
                            rankingEasyTimeElaspedText[index].fontStyle = FontStyle.Bold;
                            break;
                    }
                    rankingEasyRemainingTimeText[index].text = data.remainingTime.ToString();
                    rankingEasyTimeElaspedText[index].text = data.timeElapsed;
                    break;
                case "Normal":
                    if (PlayerPrefs.HasKey("Normal_PlayerName_" + (index + 1)))
                    {
                        rankingNormalPlayerNameText[index].text = PlayerPrefs.GetString("Normal_PlayerName_" + (index + 1));
                        rankingNormalPlayerNameText[index].font = optionENFont;
                    }
                    else
                    {
                        rankingNormalPlayerNameText[index].text = data.playerName;
                        PlayerPrefs.SetString("Normal_PlayerName_" + (index + 1), data.playerName);
                    }
                    switch (Language.gameDisplayLanguage)
                    {
                        case Language.DisplayLanguage.English:
                            rankingNormalFinalPositionText[index].text = data.finalPosition.Replace("Goal", option_EN.GetLabelContent("GoalText"))
                                                                                         .Replace("Check Point", option_EN.GetLabelContent("CheckPointText"))
                                                                                         .Replace("Start", option_EN.GetLabelContent("StartText"));
                            rankingNormalFinalPositionText[index].font = optionENFont;
                            rankingNormalRemainingTimeText[index].font = optionENFont;
                            rankingNormalTimeElaspedText[index].font = optionENFont;
                            break;
                        case Language.DisplayLanguage.Japanese:
                            rankingNormalFinalPositionText[index].text = data.finalPosition.Replace("Goal", option_JP.GetLabelContent("GoalText"))
                                                                                         .Replace("Check Point", option_JP.GetLabelContent("CheckPointText"))
                                                                                         .Replace("Start", option_JP.GetLabelContent("StartText"));
                            rankingNormalPlayerNameText[index].font = optionJPFont;
                            rankingNormalPlayerNameText[index].fontStyle = FontStyle.Bold;
                            rankingNormalFinalPositionText[index].font = optionJPFont;
                            rankingNormalFinalPositionText[index].fontStyle = FontStyle.Bold;
                            rankingNormalRemainingTimeText[index].font = optionJPFont;
                            rankingNormalRemainingTimeText[index].fontStyle = FontStyle.Bold;
                            rankingNormalTimeElaspedText[index].font = optionJPFont;
                            rankingNormalTimeElaspedText[index].fontStyle = FontStyle.Bold;
                            break;
                    }
                    rankingNormalRemainingTimeText[index].text = data.remainingTime.ToString();
                    rankingNormalTimeElaspedText[index].text = data.timeElapsed;
                    break;
                case "Hard":

                    if (PlayerPrefs.HasKey("Hard_PlayerName_" + (index + 1)))
                    {
                        rankingHardPlayerNameText[index].text = PlayerPrefs.GetString("Hard_PlayerName_" + (index + 1));
                        rankingHardPlayerNameText[index].font = optionENFont;
                    }
                    else
                    {
                        rankingHardPlayerNameText[index].text = data.playerName;
                        PlayerPrefs.SetString("Hard_PlayerName_" + (index + 1), data.playerName);
                    }
                    switch (Language.gameDisplayLanguage)
                    {
                        case Language.DisplayLanguage.English:
                            rankingHardFinalPositionText[index].text = data.finalPosition.Replace("Goal", option_EN.GetLabelContent("GoalText"))
                                                                                         .Replace("Check Point", option_EN.GetLabelContent("CheckPointText"))
                                                                                         .Replace("Start", option_EN.GetLabelContent("StartText"));
                            rankingHardFinalPositionText[index].font = optionENFont;
                            rankingHardRemainingTimeText[index].font = optionENFont;
                            rankingHardTimeElaspedText[index].font = optionENFont;
                            break;
                        case Language.DisplayLanguage.Japanese:
                            rankingHardFinalPositionText[index].text = data.finalPosition.Replace("Goal", option_JP.GetLabelContent("GoalText"))
                                                                                         .Replace("Check Point", option_JP.GetLabelContent("CheckPointText"))
                                                                                         .Replace("Start", option_JP.GetLabelContent("StartText"));
                            rankingHardPlayerNameText[index].font = optionJPFont;
                            rankingHardPlayerNameText[index].fontStyle = FontStyle.Bold;
                            rankingHardFinalPositionText[index].font = optionJPFont;
                            rankingHardFinalPositionText[index].fontStyle = FontStyle.Bold;
                            rankingHardRemainingTimeText[index].font = optionJPFont;
                            rankingHardRemainingTimeText[index].fontStyle = FontStyle.Bold;
                            rankingHardTimeElaspedText[index].font = optionJPFont;
                            rankingHardTimeElaspedText[index].fontStyle = FontStyle.Bold;
                            break;
                    }
                    rankingHardRemainingTimeText[index].text = data.remainingTime.ToString();
                    rankingHardTimeElaspedText[index].text = data.timeElapsed;
                    break;
            }
            index++;
        }
    }
}
