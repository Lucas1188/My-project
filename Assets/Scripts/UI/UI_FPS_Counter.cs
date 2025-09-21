using TMPro;
using UnityEngine;

public class UI_FPS_Counter : MonoBehaviour
{
    private TextMeshProUGUI textMeshPro;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textMeshPro = this.gameObject.GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.deltaTime > 0)
            textMeshPro.SetText($"{string.Format("{0:000}", 1 / Time.deltaTime)} FPS");
    }
}
