using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using Zenject;

public class WebRequestQueue : IWebRequestQueue, IInitializable, IDisposable
{
    private readonly ICoroutineRunner _coroutineRunner;
    private readonly NavigationController _navigationController;
    private readonly Queue<NetworkRequest> _queue = new Queue<NetworkRequest>();
    private bool _isProcessing;

    public WebRequestQueue(ICoroutineRunner coroutineRunner, NavigationController navigationController)
    {
        _coroutineRunner = coroutineRunner;
        _navigationController = navigationController;
    }

    public void Initialize()
    {
        _navigationController.OnTabChanged += HandleTabChanged;
    }

    public void Dispose()
    {
        _navigationController.OnTabChanged -= HandleTabChanged;
    }

    private void HandleTabChanged(TabType newTab)
    {
        CancelAllRequests();
    }

    public void EnqueueRequest(NetworkRequest request)
    {
        _queue.Enqueue(request);

        if (!_isProcessing)
        {
            _coroutineRunner.StartExtensionCoroutine(ProcessQueueRoutine());
        }
    }

    public void CancelAllRequests()
    {
        foreach (var request in _queue)
        {
            request.Cancel();
        }

        _queue.Clear();
    }

    private IEnumerator ProcessQueueRoutine()
    {
        _isProcessing = true;

        while (_queue.Count > 0)
        {
            NetworkRequest nextRequest = _queue.Dequeue();

            if (nextRequest.IsCancelled) continue;
            yield return _coroutineRunner.StartExtensionCoroutine(SendRequestRoutine(nextRequest));
        }

        _isProcessing = false;
    }

    private IEnumerator SendRequestRoutine(NetworkRequest request)
    {

        using (UnityWebRequest webRequest = UnityWebRequest.Get(request.Url))
        {
            webRequest.SetRequestHeader("User-Agent", "UnityClickerWeatherApp/1.0");
            request.ActiveWebRequest = webRequest;

            yield return webRequest.SendWebRequest();

            if (request.IsCancelled) yield break;

            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                byte[] rawData = webRequest.downloadHandler.data;
                request.OnSuccess?.Invoke(rawData);
            }
            else
            {
                request.OnError?.Invoke(webRequest.error);
            }
        }
    }
}