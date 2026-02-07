using TMPro;
using UnityEngine;

public class UIScript : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI expText;





    private void Update()
    {
        levelText.text = "level: " + PlayerScript.Instance.fishLevel.ToString();
        expText.text = "exp: " + PlayerScript.Instance.fishEXP.ToString();
    }

}
