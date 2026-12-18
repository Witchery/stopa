using UnityEngine;

namespace Stopa
{
    public sealed partial class StopaRoom
    {
        private GameObject phoneProp;

        // Telefón na stole sa skryje, keď je otvorený zblízka, a po návrate do izby sa ukáže.
        private void RestorePhoneProp()
        {
            if (phoneProp != null) phoneProp.SetActive(true);
        }
    }
}
