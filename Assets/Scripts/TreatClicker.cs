using UnityEngine;
public class TreatClicker : MonoBehaviour
{
    
[Header("The Treat Price")]
 
    public float price= 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
     void OnMouseDown() 
    {
       CustomerOrder.Instance.AddTreatToOrder(gameObject.name,price);
    } 
   
}
