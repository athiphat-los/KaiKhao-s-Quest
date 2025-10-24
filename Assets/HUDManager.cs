using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class HUDManager : MonoBehaviour
{
    public TextMeshProUGUI coinType1Text;
    public TextMeshProUGUI coinType2Text;
    public TextMeshProUGUI coinType3Text;

    private int coinType1 = 0;
    private int coinType2 = 0;
    private int coinType3 = 0;

    private int coinType1Goal = 40; // จำนวน CoinType1 ที่ต้องเก็บเพื่อกลับไป Scene 0
    private int coinType2Goal = 10; // จำนวน CoinType2 ที่ต้องเก็บเพื่อกลับไป Scene 0
    private int coinType3Goal = 3;  // จำนวน CoinType3 ที่ต้องเก็บเพื่อกลับไป Scene 0

    // Reference to PlayerController
    public PlayerController player;

    void Start()
    {
        UpdateCoinText(); // อัปเดตค่าเริ่มต้นของเหรียญบน HUD
    }

    void Update()
    {
        // ตรวจสอบเงื่อนไขการชนะเกม
        if (coinType1 >= coinType1Goal && coinType2 >= coinType2Goal && coinType3 >= coinType3Goal)
        {
            SceneManager.LoadScene(2); // โหลดซีน 0 เมื่อเก็บเหรียญครบ
        }

        // ตรวจสอบสถานะการตายของผู้เล่น
        if (player.IsDead())
        {
            SceneManager.LoadScene(3); // โหลดซีน 0 เมื่อผู้เล่นตาย
        }
    }

    // ฟังก์ชันเพิ่มเหรียญแต่ละประเภท
    public void AddCoinType1()
    {
        coinType1++;
        UpdateCoinText(); // อัปเดต HUD
    }

    public void AddCoinType2()
    {
        coinType2++;
        UpdateCoinText(); // อัปเดต HUD
    }

    public void AddCoinType3()
    {
        coinType3++;
        UpdateCoinText(); // อัปเดต HUD
    }

    // อัปเดตข้อความเหรียญใน HUD
    private void UpdateCoinText()
    {
        coinType1Text.text = coinType1 +  " ->40";
        coinType2Text.text = coinType2 +  " ->15";
        coinType3Text.text =  coinType3+  " ->03";
    }
}