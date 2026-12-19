using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
using UnityEngine.UI;
public class CustomerOrder : MonoBehaviour
{
   public static CustomerOrder Instance {get; private set;}
     public string[] orders = {"Bread, Donut", "Donut, Cake", "Cake, Bread","Cake","Bread, Donut, Cake","Bread" };
   [Header("UI elements")]
   public TextMeshProUGUI OrderText;
   public TextMeshProUGUI TreatText1;
   public TextMeshProUGUI RunningTotalText;
   public TextMeshProUGUI TotalOrder;
   public TextMeshProUGUI YourOrderText;
   [Header("References of Total")]
   private float RunningTotal=0f;
   public int order =0;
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
        OrderText.text=orders[Random.Range(0, orders.Length)].ToString();
         RunningTotalText.text="Total: "+ "$"+ 0;
         TotalOrder.text="Order: "+0;
        YourOrderText.text="Your Total Order: "+ 0;
         
    }
 public void AddTreatToOrder(string treatName, float treatPrice)
  {
   
   TreatText1.text += treatName+ " - $" + treatPrice.ToString()+"\n";

  if(TreatText1.text.StartsWith("B").Equals(OrderText.text.StartsWith("B"))&&
     TreatText1.text.StartsWith("D").Equals(OrderText.text.StartsWith("D"))&&
     TreatText1.text.StartsWith("C").Equals(OrderText.text.StartsWith("C")))
   {
    RunningTotal += treatPrice;
    RunningTotalText.text= "Total: $" + RunningTotal.ToString();
   }
    else
    {
      // Here the life lost when the Treat order not match with each other.
      GameManager.Instance.LoseLife(1);
    }

  }
    
    public void ClearOrder(int orderCleared)
  {
   RunningTotalText.text= "Total: $"+ 0;
   RunningTotal=0f;
   TreatText1.text= "";
   OrderText.text=orders[Random.Range(0, orders.Length)].ToString();
   GameManager.Instance.StartTime=0f;
    order+=orderCleared;
    if (order >= 0)
    {
      TotalOrder.text="Order: "+ order.ToString();
    }
     if (order >= 5)
    {
        int TotalSavedOrder= PlayerPrefs.GetInt("SavedOrder",0);
      if (order > TotalSavedOrder)
      {
        TotalSavedOrder= order;
        PlayerPrefs.SetInt("SavedOrder",TotalSavedOrder);
      }
      GameManager.Instance.WinScreen.SetActive(true);
      YourOrderText.text="Your total Order: "+ TotalSavedOrder;
      Time.timeScale=0f;
    }
  }
 
  
}
