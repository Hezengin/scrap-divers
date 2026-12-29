using UnityEngine;


//- The player has a maximum power capacity of 100 units.
//- The player starts fully charged.
//- Power decreases by 1 unit per second while swimming.
//- Power does not decrease while walking.
//- Power consumption must be independent of FPS.
//- Power cannot fall below zero or exceed its maximum capacity.
//- A debug message is printed once when power runs out.

//Acceptance criteria
//-Swimming for 20 seconds consumes 20 units.
//- Walking does not consume any power.
//- Entering and leaving water does not reset power.
//- Power consumption behaves consistently at different frame rates.
//- Running out of power does not spam the console.


public class PlayerPower : MonoBehaviour
{
    [SerializeField] private int power = 100;
    private PlayerMovement playerMovement;

    void Start()
    {
        playerMovement = gameObject.GetComponent<PlayerMovement>();
        InvokeRepeating(nameof(DecreasePower), 0f, 1.0f);
    }

    void Update()
    {
    }

    void DecreasePower()
    {
        if (playerMovement.playerState == PlayerMovement.PlayerState.Swimming)
        {
            if (this.power > 0)
            {
                this.power -= 1;
                if (this.power == 0)
                {
                    Debug.Log("Power is gone");
                }
            }
        }
    }
}
