using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static GameManagerSolo;

// Instructions_1P の各セクション表示切替を分離した partial 片。
public partial class Instructions_1P : MonoBehaviour
{
    public void ShowObjectiveSection()
    {
        controlsSection.SetActive(false);
        hintsSection.SetActive(false);
        objectionSection.SetActive(true);

        btnMission.GetComponent<Image>().color = buttonSelectedColor;
        btnControl.GetComponent<Image>().color = buttonNormalColor;
        btnHints.GetComponent<Image>().color = buttonNormalColor;
        btnKeyboard.GetComponent<Image>().color = buttonNormalColor;
        btnJoystick.GetComponent<Image>().color = buttonNormalColor;
        btnHints1.GetComponent<Image>().color = buttonNormalColor;
        btnHints2.GetComponent<Image>().color = buttonNormalColor;
        btnHints3.GetComponent<Image>().color = buttonNormalColor;
        btnHints4.GetComponent<Image>().color = buttonNormalColor;
        btnHints5.GetComponent<Image>().color = buttonNormalColor;
    }

    public void ShowControlsSection()
    {
        objectionSection.SetActive(false);
        hintsSection.SetActive(false);
        keyboardSection.SetActive(true);
        joystickSection.SetActive(false);
        controlsSection.SetActive(true);

        btnMission.GetComponent<Image>().color = buttonNormalColor;
        btnControl.GetComponent<Image>().color = buttonSelectedColor;
        btnHints.GetComponent<Image>().color = buttonNormalColor;
        btnKeyboard.GetComponent<Image>().color = buttonSelectedColor;
        btnJoystick.GetComponent<Image>().color = buttonNormalColor;
        btnHints1.GetComponent<Image>().color = buttonNormalColor;
        btnHints2.GetComponent<Image>().color = buttonNormalColor;
        btnHints3.GetComponent<Image>().color = buttonNormalColor;
        btnHints4.GetComponent<Image>().color = buttonNormalColor;
        btnHints5.GetComponent<Image>().color = buttonNormalColor;
    }

    public void ShowKeyboardSection()
    {
        joystickSection.SetActive(false);
        keyboardSection.SetActive(true);

        btnMission.GetComponent<Image>().color = buttonNormalColor;
        btnControl.GetComponent<Image>().color = buttonSelectedColor;
        btnHints.GetComponent<Image>().color = buttonNormalColor;
        btnKeyboard.GetComponent<Image>().color = buttonSelectedColor;
        btnJoystick.GetComponent<Image>().color = buttonNormalColor;
        btnHints1.GetComponent<Image>().color = buttonNormalColor;
        btnHints2.GetComponent<Image>().color = buttonNormalColor;
        btnHints3.GetComponent<Image>().color = buttonNormalColor;
        btnHints4.GetComponent<Image>().color = buttonNormalColor;
        btnHints5.GetComponent<Image>().color = buttonNormalColor;
    }

    public void ShowJoystickSection()
    {
        keyboardSection.SetActive(false);
        joystickSection.SetActive(true);

        btnMission.GetComponent<Image>().color = buttonNormalColor;
        btnControl.GetComponent<Image>().color = buttonSelectedColor;
        btnHints.GetComponent<Image>().color = buttonNormalColor;
        btnKeyboard.GetComponent<Image>().color = buttonNormalColor;
        btnJoystick.GetComponent<Image>().color = buttonSelectedColor;
        btnHints1.GetComponent<Image>().color = buttonNormalColor;
        btnHints2.GetComponent<Image>().color = buttonNormalColor;
        btnHints3.GetComponent<Image>().color = buttonNormalColor;
        btnHints4.GetComponent<Image>().color = buttonNormalColor;
        btnHints5.GetComponent<Image>().color = buttonNormalColor;
    }

    public void ShowHintsSection()
    {
        objectionSection.SetActive(false);
        controlsSection.SetActive(false);
        hints1Section.SetActive(true);
        hints2Section.SetActive(false);
        hints3Section.SetActive(false);
        hints4Section.SetActive(false);
        hints5Section.SetActive(false);
        hintsSection.SetActive(true);

        btnMission.GetComponent<Image>().color = buttonNormalColor;
        btnControl.GetComponent<Image>().color = buttonNormalColor;
        btnHints.GetComponent<Image>().color = buttonSelectedColor;
        btnKeyboard.GetComponent<Image>().color = buttonNormalColor;
        btnJoystick.GetComponent<Image>().color = buttonNormalColor;
        btnHints1.GetComponent<Image>().color = buttonSelectedColor;
        btnHints2.GetComponent<Image>().color = buttonNormalColor;
        btnHints3.GetComponent<Image>().color = buttonNormalColor;
        btnHints4.GetComponent<Image>().color = buttonNormalColor;
        btnHints5.GetComponent<Image>().color = buttonNormalColor;
    }

    public void ShowHints1Section()
    {
        hints1Section.SetActive(true);
        hints2Section.SetActive(false);
        hints3Section.SetActive(false);
        hints4Section.SetActive(false);
        hints5Section.SetActive(false);

        btnMission.GetComponent<Image>().color = buttonNormalColor;
        btnControl.GetComponent<Image>().color = buttonNormalColor;
        btnHints.GetComponent<Image>().color = buttonSelectedColor;
        btnKeyboard.GetComponent<Image>().color = buttonNormalColor;
        btnJoystick.GetComponent<Image>().color = buttonNormalColor;
        btnHints1.GetComponent<Image>().color = buttonSelectedColor;
        btnHints2.GetComponent<Image>().color = buttonNormalColor;
        btnHints3.GetComponent<Image>().color = buttonNormalColor;
        btnHints4.GetComponent<Image>().color = buttonNormalColor;
        btnHints5.GetComponent<Image>().color = buttonNormalColor;
    }

    public void ShowHints2Section()
    {
        hints1Section.SetActive(false);
        hints2Section.SetActive(true);
        hints3Section.SetActive(false);
        hints4Section.SetActive(false);
        hints5Section.SetActive(false);

        btnMission.GetComponent<Image>().color = buttonNormalColor;
        btnControl.GetComponent<Image>().color = buttonNormalColor;
        btnHints.GetComponent<Image>().color = buttonSelectedColor;
        btnKeyboard.GetComponent<Image>().color = buttonNormalColor;
        btnJoystick.GetComponent<Image>().color = buttonNormalColor;
        btnHints1.GetComponent<Image>().color = buttonNormalColor;
        btnHints2.GetComponent<Image>().color = buttonSelectedColor;
        btnHints3.GetComponent<Image>().color = buttonNormalColor;
        btnHints4.GetComponent<Image>().color = buttonNormalColor;
        btnHints5.GetComponent<Image>().color = buttonNormalColor;
    }

    public void ShowHints3Section()
    {
        hints1Section.SetActive(false);
        hints2Section.SetActive(false);
        hints3Section.SetActive(true);
        hints4Section.SetActive(false);
        hints5Section.SetActive(false);

        btnMission.GetComponent<Image>().color = buttonNormalColor;
        btnControl.GetComponent<Image>().color = buttonNormalColor;
        btnHints.GetComponent<Image>().color = buttonSelectedColor;
        btnKeyboard.GetComponent<Image>().color = buttonNormalColor;
        btnJoystick.GetComponent<Image>().color = buttonNormalColor;
        btnHints1.GetComponent<Image>().color = buttonNormalColor;
        btnHints2.GetComponent<Image>().color = buttonNormalColor;
        btnHints3.GetComponent<Image>().color = buttonSelectedColor;
        btnHints4.GetComponent<Image>().color = buttonNormalColor;
        btnHints5.GetComponent<Image>().color = buttonNormalColor;
    }
    public void ShowHints4Section()
    {
        hints1Section.SetActive(false);
        hints2Section.SetActive(false);
        hints3Section.SetActive(false);
        hints4Section.SetActive(true);
        hints5Section.SetActive(false);

        btnMission.GetComponent<Image>().color = buttonNormalColor;
        btnControl.GetComponent<Image>().color = buttonNormalColor;
        btnHints.GetComponent<Image>().color = buttonSelectedColor;
        btnKeyboard.GetComponent<Image>().color = buttonNormalColor;
        btnJoystick.GetComponent<Image>().color = buttonNormalColor;
        btnHints1.GetComponent<Image>().color = buttonNormalColor;
        btnHints2.GetComponent<Image>().color = buttonNormalColor;
        btnHints3.GetComponent<Image>().color = buttonNormalColor;
        btnHints4.GetComponent<Image>().color = buttonSelectedColor;
        btnHints5.GetComponent<Image>().color = buttonNormalColor;
    }
    public void ShowHints5Section()
    {
        hints1Section.SetActive(false);
        hints2Section.SetActive(false);
        hints3Section.SetActive(false);
        hints4Section.SetActive(false);
        hints5Section.SetActive(true);

        btnMission.GetComponent<Image>().color = buttonNormalColor;
        btnControl.GetComponent<Image>().color = buttonNormalColor;
        btnHints.GetComponent<Image>().color = buttonSelectedColor;
        btnKeyboard.GetComponent<Image>().color = buttonNormalColor;
        btnJoystick.GetComponent<Image>().color = buttonNormalColor;
        btnHints1.GetComponent<Image>().color = buttonNormalColor;
        btnHints2.GetComponent<Image>().color = buttonNormalColor;
        btnHints3.GetComponent<Image>().color = buttonNormalColor;
        btnHints4.GetComponent<Image>().color = buttonNormalColor;
        btnHints5.GetComponent<Image>().color = buttonSelectedColor;
    }
}
