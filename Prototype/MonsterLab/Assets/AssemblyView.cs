using UnityEngine;
using UnityEngine.UI;

public sealed class AssemblyView : MonoBehaviour
{
    public Transform model;
    public GameObject arm, armX, leg, legX;
    public Button[] options;
    public Text summary, ability;
    public Slider rotation;
    bool dragging;
    float previous;

    void Awake()
    {
        for (int i = 0; i < options.Length; i++)
        {
            int index = i;
            options[i].onClick.AddListener(() => Select(index));
        }
        rotation.onValueChanged.AddListener(angle => model.localRotation = Quaternion.Euler(0, angle, 0));
        Select(4);
    }

    void Select(int index)
    {
        bool a = index < 2 ? index == 1 : index < 4 ? armX.activeSelf : index == 5;
        bool l = index < 2 ? legX.activeSelf : index < 4 ? index == 3 : index == 5;
        arm.SetActive(!a);
        armX.SetActive(a);
        leg.SetActive(!l);
        legX.SetActive(l);
        summary.text = a && l ? "Два протеза" : a ? "Механическая рука" : l ? "Механическая нога" : "Человек";
        ability.text = l ? "Особый удар доступен" : "Для особого удара выберите роботическую ногу";
        for (int i = 0; i < 4; i++)
        {
            bool selected = i == (a ? 1 : 0) || i == (l ? 3 : 2);
            options[i].image.color = selected ? new Color32(64,228,198,255) : new Color32(28,48,68,255);
            options[i].GetComponentInChildren<Text>().color = selected ? new Color32(8,24,34,255) : Color.white;
        }
    }

    void Update()
    {
        float x = Input.mousePosition.x;
        if (Input.GetMouseButtonDown(0))
            dragging = x > Screen.width * .28f && x < Screen.width * .72f && Input.mousePosition.y > Screen.height * .15f;
        if (!Input.GetMouseButton(0)) dragging = false;
        if (dragging && !Input.GetMouseButtonDown(0))
            rotation.value = Mathf.Repeat(rotation.value + (x - previous) * 540f / Screen.width + 180f, 360f) - 180f;
        previous = x;
    }
}
