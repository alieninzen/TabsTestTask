using System.Collections;
using System.Collections.Generic;
using UnityEngine.Networking;

public class WebRequestQueue : IWebRequestQueue
{
    private readonly ICoroutineRunner _coroutineRunner;
    private readonly Queue<NetworkRequest> _queue = new Queue<NetworkRequest>();
    private bool _isProcessing;

    public WebRequestQueue(ICoroutineRunner coroutineRunner)
    {
        _coroutineRunner = coroutineRunner;
    }

    public void EnqueueRequest(NetworkRequest request)
    {
        _queue.Enqueue(request);

        if (!_isProcessing)
        {
            _coroutineRunner.StartExtensionCoroutine(ProcessQueueRoutine());
        }
    }

    private IEnumerator ProcessQueueRoutine()
    {
        _isProcessing = true;

        while (_queue.Count > 0)
        {
            NetworkRequest nextRequest = _queue.Dequeue();

            // Если запрос был отменен, пока висел в очереди — просто пропускаем его
            if (nextRequest.IsCancelled) continue;

            yield return _coroutineRunner.StartExtensionCoroutine(SendRequestRoutine(nextRequest));
        }

        _isProcessing = false;
    }

    private IEnumerator SendRequestRoutine(NetworkRequest request)
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(request.Url))
        {
            request.ActiveWebRequest = webRequest;

            yield return webRequest.SendWebRequest();

            // Если за время ожидания ответа запрос отменили — игнорируем результат
            if (request.IsCancelled) yield break;

            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                request.OnSuccess?.Invoke(webRequest.downloadHandler.text);
            }
            else
            {
                request.OnError?.Invoke(webRequest.error);
            }
        }
    }
}