using UnityEngine.Networking;

public interface IWebRequestQueue
{
    void EnqueueRequest(NetworkRequest request);
}