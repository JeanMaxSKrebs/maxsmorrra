using UnityEngine;

public class DungeonPlacementPreview : MonoBehaviour
{
    [SerializeField] Color validColor = new Color(0.25f, 0.9f, 1f, 0.45f);
    [SerializeField] Color invalidColor = new Color(1f, 0.25f, 0.25f, 0.55f);

    Renderer[] renderers;
    MaterialPropertyBlock block;

    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
        block = new MaterialPropertyBlock();
    }

    public void SetValid(bool valid)
    {
        if (renderers == null) Awake();
        foreach (Renderer rendererItem in renderers)
        {
            rendererItem.GetPropertyBlock(block);
            block.SetColor("_BaseColor", valid ? validColor : invalidColor);
            block.SetColor("_Color", valid ? validColor : invalidColor);
            rendererItem.SetPropertyBlock(block);
        }
    }
}
