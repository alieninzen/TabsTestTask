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

    // ОСТАВЛЯЕМ ТОЛЬКО ОДИН КОНСТРУКТОР — для сырых байт (картинки, текстуры и т.д.)
    public NetworkRequest(string url, Action<byte[]> onSuccess, Action<string> onError)
    {
        Url = url;
        OnSuccess = onSuccess;
        OnError = onError;
    }

    // СТАТИЧЕСКАЯ ФАБРИКА — Для текстовых запросов (JSON, строки). Железно исключает конфликты!
    public static NetworkRequest CreateText(string url, Action<string> onSuccessStr, Action<string> onError)
    {
        // Конвертируем байты в строку прямо здесь при выполнении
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

        // Возвращаем честный объект через единственный конструктор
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