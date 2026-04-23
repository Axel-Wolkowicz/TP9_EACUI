using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DecrementadorUI : MonoBehaviour
{
    public TMP_InputField ingresar_numero;
    public TextMeshProUGUI resultado;
    // Start is called before the first frame update
    public void Start(){
        ingresar_numero.text = "Ingrese Numero";
    }
    public void decrementar()
    {
        int numero = int.Parse(ingresar_numero.text);
        numero = numero - 1;
        if (numero < 0){
            numero = 0;
        }
        ingresar_numero.text = numero.ToString();
        resultado.text = numero.ToString();
    }
}
