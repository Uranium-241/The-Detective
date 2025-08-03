using UnityEngine;
using Inworld;

public class GazeCharacterSwitch : MonoBehaviour
{
    private CharacterHandler characterHandler;

    public float maxRaycastDistance = 10f;
    public LayerMask characterLayer;

    private void Start()
    {
        // Access CharacterHandler through its Instance property
        characterHandler = CharacterHandler.Instance;
    }

    public void talk()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, maxRaycastDistance, characterLayer))
        {
            InworldCharacter hitCharacter = hit.collider.GetComponent<InworldCharacter>();

            if (hitCharacter && hitCharacter != characterHandler.CurrentCharacter)
            {
                // Update current character
                characterHandler.CurrentCharacter = hitCharacter;
            }
        }
    }
}
