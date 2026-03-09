using UnityEngine;

namespace BTUSHMUP
{
    public class BTUAreaObjectiveDestroyTarget : BTUAreaObjective
    {
        private void OnDestroy()
        {
            CompleteObjective();
        }
    }
}