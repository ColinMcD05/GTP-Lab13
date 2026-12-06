using UnityEngine;

public class Billboard : MonoBehaviour
{
    Renderer objectRenderer;

    private void Awake()
    {
        objectRenderer = gameObject.GetComponent<Renderer>();
    }

    private void OnEnable()
    {
        BillboardManager.OnSendImage += ChangeImage;
    }

    private void OnDisable()
    {
        BillboardManager.OnSendImage -= ChangeImage;
    }

    void ChangeImage(Texture2D newImage)
    {
        if (objectRenderer == null)
            return;

        objectRenderer.material.mainTexture = newImage;
    }
}
