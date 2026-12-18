using UnityEngine;
using System.Collections;

public class ModoAuto : MonoBehaviour
{
    //Bloque de variables
    public GameObject[] BloquesColores;
    public bool flag;
    private Coroutine miCorrutina;


    //Corrutina
    private IEnumerator CorrutinaRotarAutomatico()
    {
        CambiarRojo();
        yield return new WaitForSeconds(2.5f);
        CambiarAmarillo();
        yield return new WaitForSeconds(2.5f);
        CambiarVerde();
        yield return new WaitForSeconds(2.5f);
        //Cambio el flag para poder volver a entrar a la condicion
        flag = false;
        RotarAutomatico();
    }
    //Función que llama a la corrutina
    public void RotarAutomatico()
    {
        //Compruebo el flag
        if (flag == false)
        {
            //Cambio el flag para evitar entradas repetidas
            flag = true;
            miCorrutina = StartCoroutine(CorrutinaRotarAutomatico());
        }
    }

    public void DetenerCorrutinas()
    {
        //Detiene todas la corutinas que esten activas en la escena
        StopAllCoroutines(); 
    }

    public void DetenerUnaCorrutina()
    { 
        //Detiene la corrutina que le he especificado (miCorrutina)
        StopCoroutine(miCorrutina);
        //Buena practica
        miCorrutina = null;
    }


    public void CambiarRojo()
    {
        //Cojo el índice 0 del array que sé que es rojo y lo enciende
        BloquesColores[0].SetActive(true);
        //Cojo el indices 1 y 2 que son el bloque amarillo y el bloque verde y los apago
        BloquesColores[1].SetActive(false);
        BloquesColores[2].SetActive(false);
    }
    public void CambiarAmarillo()
    {
        BloquesColores[0].SetActive(false);
        BloquesColores[1].SetActive(true);
        BloquesColores[2].SetActive(false);
    }
    public void CambiarVerde()
    {
        BloquesColores[0].SetActive(false);
        BloquesColores[1].SetActive(false);
        BloquesColores[2].SetActive(true);
    }
}

