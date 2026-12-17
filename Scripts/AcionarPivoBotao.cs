using UnityEngine;

public class AcionarPivoBotao : MonoBehaviour
{
    public Animator animadorPivo;
    public string triggerName = "Ativar";

    public void TocarAnimacao()
    {
        if (animadorPivo != null)
        {
            animadorPivo.SetTrigger(triggerName);
        }
    }
}

