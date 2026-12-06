using System;
using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;

public class BillboardManager : MonoBehaviour
{
    public delegate void SendImage(Texture2D image);
    public static event SendImage OnSendImage;

    private string[] links = new string[] {
        "https://www.loc.gov/static/portals/free-to-use/public-domain/abrahamlincoln/500_500.png",
        "https://thumb.wikimedia.org/wikipedia/commons/thumb/5/55/Painted_Francolin_in_Bhigwan_August_2025_by_Tisha_Mukherjee_02.jpg/1280px-Painted_Francolin_in_Bhigwan_August_2025_by_Tisha_Mukherjee_02.jpg?utm_source=commons.wikimedia.org&utm_campaign=parser&utm_content=thumbnail",
        "https://images.pdimagearchive.org/collections/book-of-monsters/bookofmonsters00smfair_0250.jpeg?width=720&height=1200"
    };

    private string webImage;

    Dictionary<string, Texture2D> cachedImage = new Dictionary<string, Texture2D>();

    public void Start()
    {
        webImage = links[0];
        GetWebImage(SendImages);
    }

    public IEnumerator DownloadImage(Action<Texture2D> callback)
    {

        UnityWebRequest request = UnityWebRequestTexture.GetTexture(webImage);
        yield return request.SendWebRequest();

        Texture2D downloadedImage = DownloadHandlerTexture.GetContent(request);

        callback(downloadedImage);
        cachedImage.Add(webImage, downloadedImage);
    }

    public void GetWebImage(Action<Texture2D> callback)
    {
        if(cachedImage.ContainsKey(webImage))
        {
            callback(cachedImage[webImage]);
        }
        else
        {
            StartCoroutine(DownloadImage(callback));
        }
    }

    public void SendImages(Texture2D image)
    {
        OnSendImage?.Invoke(image);
    }

    public void ChangeImage(int index)
    {
        webImage = links[index];

        GetWebImage(SendImages);
    }
}
