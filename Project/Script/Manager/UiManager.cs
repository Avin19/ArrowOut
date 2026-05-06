using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    [SerializeField] private Image[] hearts;
    [Header("Sprite")]
    [SerializeField] private Sprite filledHeart;
    [SerializeField] private Sprite emptyHeart;

    [Header("Panel")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject bgPanel;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject lossPanel;

    [Header("Button")]
    [SerializeField] private Button playbtn;
    [SerializeField] private Button backbtn;
    [SerializeField] private Button refreshBtn;

    [Header("TextMesh")]
    [SerializeField] private TextMeshProUGUI levelText;


    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        SetAllPanelFalse();
        if (bgPanel != null)
        {
            bgPanel.SetActive(true);
        }
    }

    void OnEnable()
    {
        if (playbtn != null)
        {
            playbtn.onClick.AddListener(OnPlayClick);
        }

        if (backbtn != null)
        {
            backbtn.onClick.AddListener(OnBackClick);
        }

        if (refreshBtn != null)
        {
            refreshBtn.onClick.AddListener(OnRefreshClick);
        }
    }
    void OnDisable()
    {
        if (playbtn != null)
        {
            playbtn.onClick.RemoveListener(OnPlayClick);
        }

        if (backbtn != null)
        {
            backbtn.onClick.RemoveListener(OnBackClick);
        }

        if (refreshBtn != null)
        {
            refreshBtn.onClick.RemoveListener(OnRefreshClick);
        }
    }

    private void OnRefreshClick()
    {
        SetAllPanelFalse();
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(true);
        }
    }

    private void OnBackClick()
    {
        SetAllPanelFalse();
        if (bgPanel != null)
        {
            bgPanel.SetActive(true);
        }
    }

    private void SetAllPanelFalse()
    {
        if (winPanel != null) winPanel.SetActive(false);
        if (lossPanel != null) lossPanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (bgPanel != null) bgPanel.SetActive(false);

    }

    private void OnPlayClick()
    {
        SetAllPanelFalse();
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(true);
        }
        UpdateHeart(3);
        UpdateText(1);

    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void UpdateText(int level)
    {
        if (levelText != null)
        {
            levelText.text = $"Level {level}";
        }
    }

    public void UpdateHeart(int lives)
    {
        if (hearts == null)
        {
            return;
        }

        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] != null)
            {
                hearts[i].sprite = i < lives ? filledHeart : emptyHeart;
            }
        }
    }
}
