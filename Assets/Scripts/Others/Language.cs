using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Language : MonoBehaviour
{
    public enum DisplayLanguage
    {
        None = 0,
        English,
        Japanese
    }

    public static DisplayLanguage gameDisplayLanguage = DisplayLanguage.None;
}
