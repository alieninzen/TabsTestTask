using System;
using System.Text;
using UnityEngine.Networking;

public class NetworkRequest
{
    public string Url { get; }
    public Action<byte[]> OnSuccess { get; }
    public Action<string> OnError { get; }
    public bool IsCancelled { get; private set; }
    public UnityWebRequest ActiveWebRequest { get; set; }

    public NetworkRequest(string url, Action<byte[]> onSuccess, Action<string> onError)
    {
        Url = url;
        OnSuccess = onSuccess;
        OnError = onError;
    }


    public static NetworkRequest CreateText(string url, Action<string> onSuccessStr, Action<string> onError)
    {
        Action<byte[]> byteCallback = (byteData) =>
        {
            try
            {
                if (byteData != null && byteData.Length > 0)
                {
                    string textResponse = Encoding.UTF8.GetString(byteData);
                    onSuccessStr?.Invoke(textResponse);
                }
                else
                {
                    onSuccessStr?.Invoke(string.Empty);
                }
            }
            catch (Exception ex)
            {
                onError?.Invoke($"Encoding error: {ex.Message}");
            }
        };

        return new NetworkRequest(url, byteCallback, onError);
    }

    public void Cancel()
    {
        IsCancelled = true;
        if (ActiveWebRequest != null)
        {
            ActiveWebRequest.Abort();
        }
    }
}