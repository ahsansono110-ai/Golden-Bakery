using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
using UnityEngine.UI;
public class CustomerOrder : MonoBehaviour
{
  public static CustomerOrder Instance {get; private set;}
    public TextMeshProUGUI OrderText;
    public string[] orders = {"Bread", "Donut", "Cake" };
    public TextMeshProUGUI TreatText1;
    public TextMeshProUGUI TreatText2;
 public TextMeshProUGUI RunningTotalText;
 public float totalPrice=0f;
 
    void Awake()
  {
    if(Instance == null)
    {
      Instance= this;
    }
    else
    {
      Destroy(gameObject);
    }
  }
      // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OrderText.color= Color.yellow;
        OrderText.fontStyle=FontStyles.Bold;
        TreatText1.color= Color.yellow;
        TreatText1.fontStyle=FontStyles.Bold;
        TreatText2.color= Color.yellow;
        TreatText2.fontStyle=FontStyles.Bold;
        OrderText.text=orders[Random.Range(0, orders.Length)].ToString();
         RunningTotalText.text="Total: "+ "$"+ 0;
        
         
    }
 public void AddTreatToOrder(string treatName, float treatPrice)
  {
   
   TreatText1.text += treatName+ " - $" + treatPrice.ToString()+"\n";

    totalPrice += treatPrice;
    RunningTotalText.text= "Total: $" + totalPrice.ToString();

  }
    
    public void ClearOrder()
  {
    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
   
  }
}
