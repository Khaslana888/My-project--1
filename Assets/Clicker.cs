using UnityEngine;
using TMPro;

public class Clicker : MonoBehaviour
{
    public TextMeshProUGUI valText;
    public TextMeshProUGUI costText;
    public TextMeshProUGUI powText;

    public int val;
    public int pow = 1;

    public string valName = "Value";

    public int cost = 10;

    void Start()
    {
        
    }

    void Update()
    {
        updCostUI();
    }

    public void addVal(){
        val += pow;
        updVal();
    }

    public void updPow(){
        if (val >= cost){
            pow ++;
            val -= cost;
            cost += 10;
        }
        else{
            costText.text = "ead";
        }
        updPowUI();
    }

    void updPowUI(){
        powText.text = "qe: " + pow; 
    }

    void updCostUI(){
        costText.text = "qwe: " + cost;
    }

    void updVal(){
        valText.text = valName + ": " + val;
    }
}
