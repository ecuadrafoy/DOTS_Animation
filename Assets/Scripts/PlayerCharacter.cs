using System.Xml.Serialization;
using UnityEngine;

public class PlayerCharacter : MonoBehaviour
{
    private PlayerControllerAdv playerController;
    private PlayerAnimator playerAnimator;
    private void Awake()
    {
        playerController = GetComponent<PlayerControllerAdv>();
        playerAnimator = GetComponent<PlayerAnimator>();
    }

    void Start()
    {

    }


    void Update()
    {/*
        if (playerController.currentSpeed > 0)
        {
            playerAnimator.UpdateWalk(playerController.currentSpeed);
        }
        else
        {
            playerAnimator.UpdateWalk(0);
        }
        */
        playerAnimator.UpdateWalk(playerController.currentSpeed);
    }
}
