using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
    [SerializeField] TextMeshProUGUI powerText;
    [SerializeField] GameObject powerBarImg;

    private PlayerMovement playerMovement;

    private float powerBarWidth;
    private float powerBarHeight;

    void Start()
    {
        power = 100;

        playerMovement = gameObject.GetComponent<PlayerMovement>();
        InvokeRepeating(nameof(DecreasePower), 0f, 1.0f);
        powerText.text = power.ToString();
        this.powerBarImg.GetComponent<Image>().color = Color.green;

        powerBarWidth = this.powerBarImg.GetComponent<RectTransform>().rect.width;
        powerBarHeight = this.powerBarImg.GetComponent<RectTransform>().rect.height;
    }

    void DecreasePower()
    {
        if (playerMovement.playerState == PlayerMovement.PlayerState.Swimming)
        {
            if (this.power > 0)
            {
                this.power -= 1;
                ChangePowerColor(this.power);
                ChangePowerBarLength(this.power);
                this.powerText.text = power.ToString();

                if (this.power == 0)
                {
                    Debug.Log("Power is gone");
                }
            }
        }
    }

    private void ChangePowerColor(int power)
    {
        if (power <= 25)
        {
            this.powerBarImg.GetComponent<Image>().color = Color.red;
        }
        else if (power <= 50)
        {
            this.powerBarImg.GetComponent<Image>().color = Color.yellow;
        }
        else
        {
            this.powerBarImg.GetComponent<Image>().color = Color.green;
        }
    }

    private void ChangePowerBarLength(int power)
    {
        float x = power * 0.01f;
        this.powerBarImg.GetComponent<RectTransform>().sizeDelta = new Vector2(powerBarWidth * x, powerBarHeight);
    }
}
