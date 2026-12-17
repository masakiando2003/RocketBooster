using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// GameManagerSolo の HUD/タイマー/距離表示系を分離した partial 片。
// クラスは GameManagerSolo と同一（挙動・シリアライズ・Inspector 配線は不変）。
public partial class GameManagerSolo : MonoBehaviour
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
            PlayTimeTempSaveSolo.soloStageStartTime = Time.time;
            Invoke("HideCountDownText", hideCountDownTime);
            Instance.ChangeGameState(GameState.GameStart);
            playerRocket.GetComponent<MovementSolo>().EnablePlayerControl();
        }
    }

    private void ShowCountTimeText(float countDownTimer)
    {
        int remainingSeconds = Mathf.FloorToInt(countDownTimer);
        string startGameLabelText;
        switch (Language.gameDisplayLanguage)
        {
            case Language.DisplayLanguage.English:
                startGameLabelText = gameplaySolo_EN.GetLabelContent("StartGameLabelText");
                countDownTimeText.text = (remainingSeconds > 0) ? remainingSeconds.ToString() : startGameLabelText;
                break;
            case Language.DisplayLanguage.Japanese:
                startGameLabelText = gameplaySolo_JP.GetLabelContent("StartGameLabelText");
                countDownTimeText.text = (remainingSeconds > 0) ? remainingSeconds.ToString() : startGameLabelText;
                break;
        }
    }

    private void HideCountDownText()
    {
        countDownTimeText.enabled = false;
        startTime = Time.time - countDownTimer;
    }

    private void InitializeRemainingTime()
    {
        remainingTimeText.text = Mathf.FloorToInt(remainingTime).ToString();
    }


    private void UpdateRemainingTimeAndTimeElapsed()
    {
        remainingTime -= Time.deltaTime;

        if (remainingTimeText == null) { return; }
        if (remainingTime >= 0.0f)
        {
            remainingTimeText.text = Mathf.FloorToInt(remainingTime).ToString();
        }

        float t = Time.time - PlayTimeTempSaveSolo.soloStageStartTime;
        string minutes = ((int)t / 60).ToString("00");
        string seconds = (t % 60).ToString("00");
        string miliseconds = (t * 60 % 60).ToString("00");
        finalElapsedTime = minutes + ":" + seconds + ":" + miliseconds;

        if (timeElapsedText == null) { return; }
        timeElapsedText.text = finalElapsedTime;
    }

    private void CheckRemainingTime()
    {
        if (remainingTime <= 0.0f)
        {
            DisablePlayerMovement();
            DisablePlayerCollision();
            GameOver();
        }
    }

    public void RecoverRemainingTime(float recoverRemainingTime)
    {
        remainingTime += recoverRemainingTime;
        if(recoverRemainingTime >= maxRemainingTime)
        {
            recoverRemainingTime = maxRemainingTime;
        }
    }

    private void CalculatTotalDistance()
    {
        if (wayPoints.Length <= 0)
        {
            totalDistance = Vector3.Distance(startPosition.position, goalPosition.position);
        }
        else if (wayPoints.Length == 1)
        {
            totalDistance += Vector3.Distance(startPosition.position, wayPoints[0].transform.position);
            totalDistance += Vector3.Distance(goalPosition.position, wayPoints[0].transform.position);
        }
        else
        {
            for(var i = 0; i < wayPoints.Length - 1; i++)
            {
                totalDistance += Vector3.Distance(wayPoints[i].transform.position, wayPoints[i+1].transform.position);
            }
        }
        //Debug.Log("Calculated Total Distance: "+totalDistance);
        stageMiniSlider.minValue = 0;
        stageMiniSlider.maxValue = totalDistance;
    }

    private void CalculateRemainingDistance()
    {
        Dictionary<int, float> ToPlayerDistances = new Dictionary<int, float>();
        for (var i = 0; i < wayPoints.Length; i++)
        {
            //Debug.Log("i: "+i+", Distance: "+ Vector3.Distance(wayPoints[i].transform.position, playerRocket.transform.position)+", Direction: "+ (wayPoints[i].transform.position - playerRocket.transform.position).normalized);
            ToPlayerDistances.Add(i, Vector3.Distance(wayPoints[i].transform.position, playerRocket.transform.position));
        }
        int positionIndex = 0;
        float minDistance = Mathf.Infinity;
        foreach(KeyValuePair<int, float> distanceInfo in ToPlayerDistances)
        {
            if(distanceInfo.Value < minDistance)
            {
                positionIndex = distanceInfo.Key;
                minDistance = distanceInfo.Value;
            }
        }
        //Debug.Log("positionIndex: " + positionIndex);

        float totalMovedDistance = 0f;
        if (positionIndex == 0)
        {
            totalMovedDistance += Vector3.Distance(wayPoints[positionIndex].transform.position, playerRocket.transform.position);
        }
        else if (positionIndex == wayPoints.Length - 1)
        {
            for (var i = 0; i < positionIndex; i++)
            {
                totalMovedDistance += Vector3.Distance(wayPoints[i].transform.position, wayPoints[i+1].transform.position);
            }
            totalMovedDistance -= Vector3.Distance(wayPoints[positionIndex].transform.position, playerRocket.transform.position);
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
                if (playerRocket.transform.position.x <= wayPoints[positionIndex].transform.position.x)
                {
                    totalMovedDistance -= Vector3.Distance(wayPoints[positionIndex].transform.position, playerRocket.transform.position);
                }
                else
                {
                    totalMovedDistance += Vector3.Distance(wayPoints[positionIndex].transform.position, playerRocket.transform.position);
                }
            }
            else if (previousDirection == "Right")
            {
                if (playerRocket.transform.position.x >= wayPoints[positionIndex].transform.position.x)
                {
                    totalMovedDistance -= Vector3.Distance(wayPoints[positionIndex].transform.position, playerRocket.transform.position);
                }
                else
                {
                    totalMovedDistance += Vector3.Distance(wayPoints[positionIndex].transform.position, playerRocket.transform.position);
                }
            }
            else if (previousDirection == "Up")
            {
                if (playerRocket.transform.position.y <= wayPoints[positionIndex].transform.position.y)
                {
                    totalMovedDistance += Vector3.Distance(wayPoints[positionIndex].transform.position, playerRocket.transform.position);
                }
                else
                {
                    totalMovedDistance -= Vector3.Distance(wayPoints[positionIndex].transform.position, playerRocket.transform.position);
                }
            }
            else if (previousDirection == "Down")
            {
                if (playerRocket.transform.position.y >= wayPoints[positionIndex].transform.position.y)
                {
                    totalMovedDistance += Vector3.Distance(wayPoints[positionIndex].transform.position, playerRocket.transform.position);
                }
                else
                {
                    totalMovedDistance -= Vector3.Distance(wayPoints[positionIndex].transform.position, playerRocket.transform.position);
                }
            }
        }
        //Debug.Log("totalMovedDistance: "+ totalMovedDistance);
        stageMiniSlider.value = totalMovedDistance;
    }

    private void UpdatePlayerLifeText()
    {
        if(playerLifeText == null) { return; }
        playerLifeText.text = playerRocket.GetComponent<PlayerStatusSolo>().GetCurrentLife().ToString();
    }

    private void UpdatePlayerSpeedText()
    {
        if(playerSpeedText == null) { return; }
        float currentSpeed;
        currentSpeed = Mathf.FloorToInt(playerRocket.GetComponent<Rigidbody>().linearVelocity.magnitude);
        /*
        if (playerRocket.GetComponent<Rigidbody>().velocity.magnitude > playerRocket.GetComponent<Movement>().GetLimitedMaxVelocity())
        {
            currentSpeed = playerRocket.GetComponent<Movement>().GetLimitedMaxVelocity();
        }
        else
        {
            currentSpeed = Mathf.FloorToInt(playerRocket.GetComponent<Rigidbody>().velocity.magnitude);
        }
        */
        playerSpeedText.text = currentSpeed.ToString() + "Km / s";
    }

    private void UpdatePlayerBoostText()
    {
        if (playerBoostText == null) { return; }
        int playerBoost = Mathf.FloorToInt(playerRocket.GetComponent<PlayerStatusSolo>().GetCurrentBoost());
        if(playerBoost < 0)
        {
            playerBoost = 0;
        }
        playerBoostText.text = playerBoost.ToString();
    }
}
