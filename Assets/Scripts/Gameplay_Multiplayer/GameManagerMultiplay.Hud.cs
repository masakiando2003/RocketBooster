using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// GameManagerMultiplay の HUD/タイマー/距離・順位表示系を分離した partial 片。
// クラスは GameManagerMultiplay と同一（挙動・シリアライズ・Inspector 配線は不変）。
public partial class GameManagerMultiplay : MonoBehaviour
{
    private void CountDown(float countDownTimer)
    {
        if (countDownTimeText == null)
        {
            Instance.ChangeGameState(GameState.GameStart);
            return;
        }

        ShowCountTimeText(countDownTimer);
        if (countDownTimer <= 0.0f)
        {
            Invoke("HideCountDownText", hideCountDownTime);
            Instance.ChangeGameState(GameState.GameStart);
            for(int i = 0; i < playerRockets.Length; i++)
            {
                playerRockets[i].GetComponent<MovementMultiplay>().EnablePlayerControl();
            }
        }
    }

    private void ShowCountTimeText(float countDownTimer)
    {
        int remainingSeconds = Mathf.FloorToInt(countDownTimer);
        switch (Language.gameDisplayLanguage)
        {
            case Language.DisplayLanguage.English:
                countDownTimeText.text = (remainingSeconds > 0) ? remainingSeconds.ToString() : gameManagerMultiplay_EN.GetLabelContent("GoText");
                countDownTimeText.font = gameManagerMultiplayENFont;
                break;
            case Language.DisplayLanguage.Japanese:
                countDownTimeText.text = (remainingSeconds > 0) ? remainingSeconds.ToString() : gameManagerMultiplay_JP.GetLabelContent("GoText");
                countDownTimeText.font = gameManagerMultiplayJPFont;
                countDownTimeText.fontStyle = FontStyle.Bold;
                break;
        }
    }

    private void HideCountDownText()
    {
        countDownTimeText.enabled = false;
        startTime = Time.time - countDownTimer;
    }


    private void UpdateTimeElapsed(int playerIndex)
    {
        float t = Time.time - PlayTimeTempSaveMultiplay.totalTimeElapsed[playerIndex] - startCountDownTime;
        string minutes = ((int)t / 60).ToString("00");
        string seconds = (t % 60).ToString("00");
        string miliseconds = (t * 60 % 60).ToString("00");
        finalElapsedTime = minutes + ":" + seconds + ":" + miliseconds;

        if (playerTimeElapsedTexts[playerIndex] == null) { return; }
        playerTimeElapsedTexts[playerIndex].text = finalElapsedTime;
    }

    private void ShowCheckPoint(int playerIndex)
    {
        string currentCheckPoint = lastCheckPointPositions[playerIndex].gameObject.name;
        //Debug.Log("currentCheckPoint: " + currentCheckPoint);
        if (currentCheckPoint.Contains("Start"))
        {
            currentCheckPoint = "Start";
        }
        switch (Language.gameDisplayLanguage)
        {
            case Language.DisplayLanguage.English:
                playerCheckPointTexts[playerIndex].text = currentCheckPoint;
                playerCheckPointTexts[playerIndex].font = gameManagerMultiplayENFont;
                break;
            case Language.DisplayLanguage.Japanese:
                playerCheckPointTexts[playerIndex].text = currentCheckPoint.Replace("Start", gameManagerMultiplay_JP.GetLabelContent("StartText"))
                                                                           .Replace("CheckPoint", gameManagerMultiplay_JP.GetLabelContent("CheckpointText"))
                                                                           .Replace("Goal", gameManagerMultiplay_JP.GetLabelContent("GoalText"));
                playerCheckPointTexts[playerIndex].font = gameManagerMultiplayJPFont;
                playerCheckPointTexts[playerIndex].fontStyle = FontStyle.Bold;
                break;
        }
    }

    private void UpdateStageMiniSlider(int playerIndex)
    {
        if (playerRockets[playerIndex - 1].transform.position.x > goalPosition.transform.position.x)
        {
            stageMiniSliders[playerIndex].value = 0;
        }
        else
        {
            stageMiniSliders[playerIndex].value = -Vector3.Distance(goalPosition.position, playerRockets[playerIndex - 1].transform.position);
        }
    }

    private void UpdatePlayerSpeedText(int playerIndex)
    {
        if (playerSpeedTexts[playerIndex] == null) { return; }
        float currentSpeed;
        currentSpeed = Mathf.FloorToInt(playerRockets[playerIndex].GetComponent<Rigidbody>().linearVelocity.magnitude);
        playerSpeedTexts[playerIndex].text = currentSpeed.ToString() + "Km / s";
    }

    private void CalculatTotalDistance(int playerIndex)
    {
        if (wayPoints.Length <= 0)
        {
            playerTotalDistance[playerIndex] = Vector3.Distance(startPositions[playerIndex].position, goalPosition.position);
        }
        else if (wayPoints.Length == 1)
        {
            playerTotalDistance[playerIndex] += Vector3.Distance(startPositions[playerIndex].position, wayPoints[0].transform.position);
            playerTotalDistance[playerIndex] += Vector3.Distance(goalPosition.position, wayPoints[0].transform.position);
        }
        else
        {
            for (var i = 0; i < wayPoints.Length - 1; i++)
            {
                playerTotalDistance[playerIndex] += Vector3.Distance(wayPoints[i].transform.position, wayPoints[i + 1].transform.position);
            }
        }
        stageMiniSliders[playerIndex].minValue = 0;
        stageMiniSliders[playerIndex].maxValue = playerTotalDistance[playerIndex];
        playerRemainingDistances.Add(playerIndex, playerTotalDistance[playerIndex]);
    }

    private void CalculateRemainingDistance(int playerIndex)
    {
        Dictionary<int, float> ToPlayerDistances = new Dictionary<int, float>();
        for (var i = 0; i < wayPoints.Length; i++)
        {
            /*
            Debug.Log("i: " + i + ", Distance: " + Vector3.Distance(wayPoints[i].transform.position, playerRockets[playerIndex].transform.position) + 
                ", Direction: " + (wayPoints[i].transform.position - playerRockets[playerIndex].transform.position).normalized);
            */
            ToPlayerDistances.Add(i, Vector3.Distance(wayPoints[i].transform.position, playerRockets[playerIndex].transform.position));
        }
        int positionIndex = 0;
        float minDistance = Mathf.Infinity;
        foreach (KeyValuePair<int, float> distanceInfo in ToPlayerDistances)
        {
            if (distanceInfo.Value < minDistance)
            {
                positionIndex = distanceInfo.Key;
                minDistance = distanceInfo.Value;
            }
        }
        //Debug.Log("positionIndex: " + positionIndex);

        float totalMovedDistance = 0f;
        if (positionIndex == 0)
        {
            int direction = (playerRockets[playerIndex].transform.position.x >= wayPoints[positionIndex].transform.position.x) ? 1 : -1;
            totalMovedDistance += Vector3.Distance(wayPoints[positionIndex].transform.position, playerRockets[playerIndex].transform.position);
        }
        else if (positionIndex == wayPoints.Length - 1)
        {
            for (var i = 0; i < positionIndex; i++)
            {
                totalMovedDistance += Vector3.Distance(wayPoints[i].transform.position, wayPoints[i + 1].transform.position);
            }
            totalMovedDistance -= Vector3.Distance(wayPoints[positionIndex].transform.position, playerRockets[playerIndex].transform.position);
        }
        else
        {
            for (var i = 0; i <= positionIndex - 1; i++)
            {
                totalMovedDistance += Vector3.Distance(wayPoints[i].transform.position, wayPoints[i + 1].transform.position);
            }

            string previousDirection = wayPoints[positionIndex].GetFromPreviousWaypointDirection();
            if (previousDirection == "Left")
            {
                if (playerRockets[playerIndex].transform.position.x <= wayPoints[positionIndex].transform.position.x)
                {
                    totalMovedDistance -= Vector3.Distance(wayPoints[positionIndex].transform.position, playerRockets[playerIndex].transform.position);
                }
                else
                {
                    totalMovedDistance += Vector3.Distance(wayPoints[positionIndex].transform.position, playerRockets[playerIndex].transform.position);
                }
            }
            else if (previousDirection == "Right")
            {
                if (playerRockets[playerIndex].transform.position.x >= wayPoints[positionIndex].transform.position.x)
                {
                    totalMovedDistance -= Vector3.Distance(wayPoints[positionIndex].transform.position, playerRockets[playerIndex].transform.position);
                }
                else
                {
                    totalMovedDistance += Vector3.Distance(wayPoints[positionIndex].transform.position, playerRockets[playerIndex].transform.position);
                }
            }
            else if (previousDirection == "Up")
            {
                if (playerRockets[playerIndex].transform.position.y <= wayPoints[positionIndex].transform.position.y)
                {
                    totalMovedDistance += Vector3.Distance(wayPoints[positionIndex].transform.position, playerRockets[playerIndex].transform.position);
                }
                else
                {
                    totalMovedDistance -= Vector3.Distance(wayPoints[positionIndex].transform.position, playerRockets[playerIndex].transform.position);
                }
            }
            else if (previousDirection == "Down")
            {
                if (playerRockets[playerIndex].transform.position.y >= wayPoints[positionIndex].transform.position.y)
                {
                    totalMovedDistance += Vector3.Distance(wayPoints[positionIndex].transform.position, playerRockets[playerIndex].transform.position);
                }
                else
                {
                    totalMovedDistance -= Vector3.Distance(wayPoints[positionIndex].transform.position, playerRockets[playerIndex].transform.position);
                }
            }
        }
        stageMiniSliders[playerIndex].value = totalMovedDistance;
        playerRemainingDistances[playerIndex] = playerTotalDistance[playerIndex] - totalMovedDistance;
        //Debug.Log("Player Index: " + playerIndex + ", playerRemainingDistances: " + playerRemainingDistances[playerIndex]);
    }

    private void SortPositions()
    {
        playerRemainingDistances = playerRemainingDistances.OrderBy(key => key.Value).ToDictionary(x => x.Key, x => x.Value);

    }

    private void DisplayPosition(int playerIndex)
    {
        switch (playerRemainingDistances.Keys.ToList().IndexOf(playerIndex))
        {
            case 0:
                switch (Language.gameDisplayLanguage)
                {
                    case Language.DisplayLanguage.English:
                        playerPositionTexts[playerIndex].text = "1st";
                        playerPositionTexts[playerIndex].font = gameManagerMultiplayENFont;
                        break;
                    case Language.DisplayLanguage.Japanese:
                        playerPositionTexts[playerIndex].text = "1��";
                        playerPositionTexts[playerIndex].font = gameManagerMultiplayJPFont;
                        playerPositionTexts[playerIndex].fontStyle = FontStyle.Bold;
                        break;
                }
                break;
            case 1:
                switch (Language.gameDisplayLanguage)
                {
                    case Language.DisplayLanguage.English:
                        playerPositionTexts[playerIndex].text = "2nd";
                        playerPositionTexts[playerIndex].font = gameManagerMultiplayENFont;
                        break;
                    case Language.DisplayLanguage.Japanese:
                        playerPositionTexts[playerIndex].text = "2��";
                        playerPositionTexts[playerIndex].font = gameManagerMultiplayJPFont;
                        playerPositionTexts[playerIndex].fontStyle = FontStyle.Bold;
                        break;
                }
                break;
            case 2:
                switch (Language.gameDisplayLanguage)
                {
                    case Language.DisplayLanguage.English:
                        playerPositionTexts[playerIndex].text = "3rd";
                        playerPositionTexts[playerIndex].font = gameManagerMultiplayENFont;
                        break;
                    case Language.DisplayLanguage.Japanese:
                        playerPositionTexts[playerIndex].text = "3��";
                        playerPositionTexts[playerIndex].font = gameManagerMultiplayJPFont;
                        playerPositionTexts[playerIndex].fontStyle = FontStyle.Bold;
                        break;
                }
                break;
            case 3:
                switch (Language.gameDisplayLanguage)
                {
                    case Language.DisplayLanguage.English:
                        playerPositionTexts[playerIndex].text = "4th";
                        playerPositionTexts[playerIndex].font = gameManagerMultiplayENFont;
                        break;
                    case Language.DisplayLanguage.Japanese:
                        playerPositionTexts[playerIndex].text = "4��";
                        playerPositionTexts[playerIndex].font = gameManagerMultiplayJPFont;
                        playerPositionTexts[playerIndex].fontStyle = FontStyle.Bold;
                        break;
                }
                break;
        }
    }
}
