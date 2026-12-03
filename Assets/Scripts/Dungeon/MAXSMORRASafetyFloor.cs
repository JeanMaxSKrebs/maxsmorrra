using UnityEngine;

/// <summary>
/// Cria uma plataforma física sob o XR Origin no início da cena.
/// Evita que o jogador caia caso o piso do cenário/template tenha sido removido.
/// </summary>
[DefaultExecutionOrder(-100)]
public sealed class MAXSMORRASafetyFloor : MonoBehaviour
{
    [SerializeField] float platformSize = 500f;
    [SerializeField] float platformThickness = 1f;
    [SerializeField] float surfaceOffset = 0.02f;

    void Awake()
    {
        if (GameObject.Find("MAXSMORRA_SafetyFloor") != null)
            return;

        float groundY = 0f;
        CharacterController characterController = FindAnyObjectByType<CharacterController>();

        if (characterController != null)
        {
            // bounds.min acompanha a posição real do capsule do XR Origin.
            groundY = characterController.bounds.min.y + surfaceOffset;
        }
        else
        {
            GameObject xrOrigin = GameObject.Find("XR Origin");
            if (xrOrigin != null)
                groundY = xrOrigin.transform.position.y + surfaceOffset;
            else if (Camera.main != null)
                groundY = Camera.main.transform.position.y - 1.6f + surfaceOffset;
        }

        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "MAXSMORRA_SafetyFloor";
        floor.transform.position = new Vector3(0f, groundY - platformThickness * 0.5f, 0f);
        floor.transform.localScale = new Vector3(platformSize, platformThickness, platformSize);

        Collider floorCollider = floor.GetComponent<Collider>();
        if (floorCollider != null)
            floorCollider.isTrigger = false;

        Renderer floorRenderer = floor.GetComponent<Renderer>();
        if (floorRenderer != null)
            floorRenderer.enabled = false;

        Debug.Log("MAXSMORRA: plataforma de segurança criada. Altura do piso: " + groundY);
    }
}
