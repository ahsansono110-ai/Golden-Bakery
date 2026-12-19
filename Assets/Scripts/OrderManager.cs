using UnityEngine;

public class OrderManager : MonoBehaviour
{
   
 
    public void OrderCount()
    {
        CustomerOrder.Instance.ClearOrder(1);
    }
   
   
}
