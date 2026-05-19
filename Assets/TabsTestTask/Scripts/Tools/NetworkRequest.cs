using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Networking;

public class NetworkRequest
{
    public string Url { get; }
    public Action<string> OnSuccess { get; }
    public Action<string> OnError { get; }
    public bool IsCancelled { get; private set; }
    public UnityWebRequest ActiveWebRequest { get; set; }

    public NetworkRequest(string url, Action<string> onSuccess, Action<string> onError)
    {
        Url = url;
        OnSuccess = onSuccess;
        OnError = onError;
    }

    public void Cancel()
    {
        IsCancelled = true;
        if (ActiveWebRequest != null)
        {
            ActiveWebRequest.Abort(); // ћгновенно прерывает сетевой запрос Unity
        }
    }
}