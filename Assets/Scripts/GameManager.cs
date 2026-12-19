using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance {get; private set;}
    public float StartTime = 0f;
    public TextMeshProUGUI TimeText;
    public TextMeshProUGUI LiveText;
    public TextMeshProUGUI TotalOrderText;
    public int lives=3;
    public GameObject LoseGameOverPanel;
    public GameObject StartGamePanel;
    public GameObject WinScreen;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if(Instance== null)
        {
            Instance= this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        Time.timeScale=0f;
        LiveText.text= "Lives: "+ lives.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        StartTime +=Time.deltaTime;
        TimeText.text= "Time: "+ Mathf.Round(StartTime).ToString();
    }
    public void LoseLife(int LifeLost)
    {
        lives -=LifeLost;
        LiveText.text= "Lives: "+ lives.ToString();
        if (lives <= 0)
        {
           int SavedCustomerOrder= PlayerPrefs.GetInt("Orders",0);
            if (CustomerOrder.Instance.order > SavedCustomerOrder||CustomerOrder.Instance.order<SavedCustomerOrder)
            {
                SavedCustomerOrder = CustomerOrder.Instance.order;
                PlayerPrefs.SetInt("Orders",SavedCustomerOrder);
            }
             TotalOrderText.text="Your Total Order: "+ SavedCustomerOrder;
           LoseGameOverPanel.SetActive(true);
           Time.timeScale=0f;
          
        }
       
    }
    public void RestartGame()
    {
        Time.timeScale=1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        TotalOrderText.text="Your Total Order: "+ 0;

    }
    public void StartGame()
    {
        if (StartGamePanel.activeSelf==true)
        {
            StartGamePanel.SetActive(false);
           
            Time.timeScale=1f;
        }
         // CustomerOrder.Instance.OrderText.text= CustomerOrder.Instance.orders[Random.Range(0,CustomerOrder.Instance.orders.Length)].ToString();
    }
    
}
