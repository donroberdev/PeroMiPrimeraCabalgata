using UnityEngine;
using TMPro;
public class Variables : MonoBehaviour
{
    //Declarar variables

    public string myName = "Roberto28";
    public int edad = 29;

    [SerializeField] private TMP_InputField _inputfield;
    [SerializeField] private TMP_Text _saludo;
    

    // Update is called once per frame
    void Update()
    {
        myName = _inputfield.text;
        _saludo.text = "Hola " + myName;
    
    }
}
