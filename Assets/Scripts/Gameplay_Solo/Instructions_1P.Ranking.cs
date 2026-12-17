using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static GameManagerSolo;

// Instructions_1P のランキング読込・表示を分離した partial 片。
public partial class Instructions_1P : MonoBehaviour
{
    private void ReadRankingData(TextAsset rankingDataFile)
    {
        if (rankingDataFile == null) { return; }
        int index = 0;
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
            if(PlayerPrefs.HasKey(Difficulty_1P_TempSave.chosenDifficulty + "_PlayerName_" + (index + 1)))
            {
                rankingPlayerNameText[index].text = PlayerPrefs.GetString(Difficulty_1P_TempSave.chosenDifficulty + "_PlayerName_" + (index + 1));
                switch (Language.gameDisplayLanguage)
                {
                    case Language.DisplayLanguage.English:
                        rankingPlayerNameText[index].font = instructionENFont;
                        break;
                    case Language.DisplayLanguage.Japanese:
                        rankingPlayerNameText[index].font = instructionJPFont;
                        rankingPlayerNameText[index].fontStyle = FontStyle.Bold;
                        break;
                }
            }
            else
            {
                rankingPlayerNameText[index].text = data.playerName;
                switch (Language.gameDisplayLanguage)
                {
                    case Language.DisplayLanguage.English:
                        rankingPlayerNameText[index].font = instructionENFont;
                        break;
                    case Language.DisplayLanguage.Japanese:
                        rankingPlayerNameText[index].font = instructionJPFont;
                        rankingPlayerNameText[index].fontStyle = FontStyle.Bold;
                        break;
                }
                PlayerPrefs.SetString(Difficulty_1P_TempSave.chosenDifficulty + "_PlayerName_" + (index+1), data.playerName);
            }
            if (PlayerPrefs.HasKey(Difficulty_1P_TempSave.chosenDifficulty + "_FinalPosition_" + (index + 1)))
            {
                switch (Language.gameDisplayLanguage)
                {
                    case Language.DisplayLanguage.English:
                        rankingFinalPositionText[index].text = PlayerPrefs.GetString(Difficulty_1P_TempSave.chosenDifficulty + "_FinalPosition_" + (index + 1))
                                                                                                 .Replace("Goal", instruction1P_EN.GetLabelContent("GoalText"))
                                                                                                 .Replace("Check Point", instruction1P_EN.GetLabelContent("CheckPointText"))
                                                                                                 .Replace("Start", instruction1P_EN.GetLabelContent("StartText"));
                        rankingFinalPositionText[index].font = instructionENFont;
                        break;
                    case Language.DisplayLanguage.Japanese:
                        rankingFinalPositionText[index].text = PlayerPrefs.GetString(Difficulty_1P_TempSave.chosenDifficulty + "_FinalPosition_" + (index + 1))
                                                                                                 .Replace("Goal", instruction1P_JP.GetLabelContent("GoalText"))
                                                                                                 .Replace("Check Point", instruction1P_JP.GetLabelContent("CheckPointText"))
                                                                                                 .Replace("Start", instruction1P_JP.GetLabelContent("StartText"));
                        rankingFinalPositionText[index].font = instructionJPFont;
                        rankingFinalPositionText[index].fontStyle = FontStyle.Bold;
                        break;
                }
            }
            else
            {
                rankingFinalPositionText[index].text = data.finalPosition;
                switch (Language.gameDisplayLanguage)
                {
                    case Language.DisplayLanguage.English:
                        rankingFinalPositionText[index].font = instructionENFont;
                        break;
                    case Language.DisplayLanguage.Japanese:
                        rankingFinalPositionText[index].font = instructionJPFont;
                        rankingFinalPositionText[index].fontStyle = FontStyle.Bold;
                        break;
                }
                PlayerPrefs.SetString(Difficulty_1P_TempSave.chosenDifficulty + "_FinalPosition_" + (index + 1), data.finalPosition);
            }
            if (PlayerPrefs.HasKey(Difficulty_1P_TempSave.chosenDifficulty + "_RemainingTime_" + (index + 1)))
            {
                rankingRemainingTimeText[index].text = PlayerPrefs.GetInt(Difficulty_1P_TempSave.chosenDifficulty + "_RemainingTime_" + (index + 1)).ToString();
                switch (Language.gameDisplayLanguage)
                {
                    case Language.DisplayLanguage.English:
                        rankingRemainingTimeText[index].font = instructionENFont;
                        break;
                    case Language.DisplayLanguage.Japanese:
                        rankingRemainingTimeText[index].font = instructionJPFont;
                        rankingRemainingTimeText[index].fontStyle = FontStyle.Bold;
                        break;
                }
            }
            else
            {
                rankingRemainingTimeText[index].text = data.remainingTime.ToString();
                switch (Language.gameDisplayLanguage)
                {
                    case Language.DisplayLanguage.English:
                        rankingRemainingTimeText[index].font = instructionENFont;
                        break;
                    case Language.DisplayLanguage.Japanese:
                        rankingRemainingTimeText[index].font = instructionJPFont;
                        rankingRemainingTimeText[index].fontStyle = FontStyle.Bold;
                        break;
                }
                PlayerPrefs.SetInt(Difficulty_1P_TempSave.chosenDifficulty + "_RemainingTime_" + (index + 1), data.remainingTime);
            }
            if (PlayerPrefs.HasKey(Difficulty_1P_TempSave.chosenDifficulty + "_TimeElapsed_" + (index + 1)))
            {
                rankingTimeElaspedText[index].text = PlayerPrefs.GetString(Difficulty_1P_TempSave.chosenDifficulty + "_TimeElapsed_" + (index + 1));
                switch (Language.gameDisplayLanguage)
                {
                    case Language.DisplayLanguage.English:
                        rankingTimeElaspedText[index].font = instructionENFont;
                        break;
                    case Language.DisplayLanguage.Japanese:
                        rankingTimeElaspedText[index].font = instructionJPFont;
                        rankingTimeElaspedText[index].fontStyle = FontStyle.Bold;
                        break;
                }
            }
            else
            {
                rankingTimeElaspedText[index].text = data.timeElapsed;
                switch (Language.gameDisplayLanguage)
                {
                    case Language.DisplayLanguage.English:
                        rankingTimeElaspedText[index].font = instructionENFont;
                        break;
                    case Language.DisplayLanguage.Japanese:
                        rankingTimeElaspedText[index].font = instructionJPFont;
                        rankingTimeElaspedText[index].fontStyle = FontStyle.Bold;
                        break;
                }
                PlayerPrefs.SetString(Difficulty_1P_TempSave.chosenDifficulty + "_TimeElapsed_" + (index + 1), data.timeElapsed);
            }
            index++;
        }
    }
}
