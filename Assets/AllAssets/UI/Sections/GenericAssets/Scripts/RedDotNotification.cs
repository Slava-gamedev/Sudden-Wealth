using System;
using TMPro;
using UnityEngine;

public class RedDotNotification : MonoBehaviour
{
    [SerializeField]
    private TMP_Text _notificationText;

    public void SetNotifications(int amountOfNotifications)
    {
        if(amountOfNotifications <= 0)
        {
            gameObject.SetActive(false);
        }
        else if( amountOfNotifications > 0)
        {
            gameObject.SetActive(true);
        }
        _notificationText.text = amountOfNotifications.ToString();
    }
}
