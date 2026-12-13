using System;
using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

public class OpenMeteoManager : MonoBehaviour
{
    [Header("Fallback Location (used if GPS fails)")]
    [SerializeField] private float latitude = 13.55f;
    [SerializeField] private float longitude = 76.46f;

    [Header("UI")]
    [SerializeField] private TMP_Text locationText;
    [SerializeField] private TMP_Text temperatureText;
    [SerializeField] private TMP_Text conditionText;
    [SerializeField] private TMP_Text humidityText;

    private const string WeatherUrl = "https://api.open-meteo.com/v1/forecast";
    private const string GeocodeUrl = "https://api.bigdatacloud.net/data/reverse-geocode-client";

    private bool isBusy;
    private bool hasGpsFix;
    private float currentLat;
    private float currentLon;

    private void Start() => Refresh();

    // Hook this to a UI button if needed
    public void Refresh()
    {
        if (!isBusy) StartCoroutine(RefreshRoutine());
    }

    private void OnDisable()
    {
        isBusy = false;
        Input.location.Stop();
    }

    private IEnumerator RefreshRoutine()
    {
        isBusy = true;
        conditionText.text = "Locating...";

        yield return GetDeviceLocation();
        yield return GetLocationName();
        yield return GetWeather();

        isBusy = false;
    }

    private IEnumerator GetDeviceLocation()
    {
        hasGpsFix = false;
        currentLat = latitude;
        currentLon = longitude;

#if UNITY_ANDROID && !UNITY_EDITOR
        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            bool answered = false;
            var callbacks = new PermissionCallbacks();
            callbacks.PermissionGranted += _ => answered = true;
            callbacks.PermissionDenied += _ => answered = true;
            Permission.RequestUserPermission(Permission.FineLocation, callbacks);

            float waitUntil = Time.realtimeSinceStartup + 30f;
            while (!answered && Time.realtimeSinceStartup < waitUntil)
                yield return null;
        }
#endif

        if (!Input.location.isEnabledByUser)
        {
            Debug.LogWarning("Location disabled or denied. Using fallback.");
            yield break;
        }

        // Weather does not need metre-level accuracy
        Input.location.Start(500f, 500f);

        float timeout = Time.realtimeSinceStartup + 20f;
        while (Input.location.status == LocationServiceStatus.Initializing &&
               Time.realtimeSinceStartup < timeout)
            yield return null;

        if (Input.location.status == LocationServiceStatus.Running)
        {
            currentLat = Input.location.lastData.latitude;
            currentLon = Input.location.lastData.longitude;
            hasGpsFix = true;
        }
        else
        {
            Debug.LogWarning("GPS fix failed. Using fallback.");
        }

        Input.location.Stop();
    }

    private IEnumerator GetLocationName()
    {
        if (!hasGpsFix)
        {
            locationText.text = "Factory Location";
            yield break;
        }

        string url = string.Format(CultureInfo.InvariantCulture,
            "{0}?latitude={1}&longitude={2}&localityLanguage=en",
            GeocodeUrl, currentLat, currentLon);

        using UnityWebRequest request = UnityWebRequest.Get(url);
        request.timeout = 10;
        yield return request.SendWebRequest();

        locationText.text = "Current Location";

        if (request.result != UnityWebRequest.Result.Success) yield break;

        GeocodeResponse geo =
            JsonUtility.FromJson<GeocodeResponse>(request.downloadHandler.text);

        if (geo == null) yield break;

        string place = !string.IsNullOrEmpty(geo.city) ? geo.city : geo.locality;

        if (!string.IsNullOrEmpty(place))
            locationText.text = string.IsNullOrEmpty(geo.principalSubdivision)
                ? place
                : $"{place}, {geo.principalSubdivision}";
    }

    private IEnumerator GetWeather()
    {
        string url = string.Format(CultureInfo.InvariantCulture,
            "{0}?latitude={1}&longitude={2}" +
            "&current=temperature_2m,relative_humidity_2m,weather_code&timezone=auto",
            WeatherUrl, currentLat, currentLon);

        using UnityWebRequest request = UnityWebRequest.Get(url);
        request.timeout = 15;
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Weather API Error: " + request.error);
            conditionText.text = "Weather unavailable";
            yield break;
        }

        WeatherResponse response =
            JsonUtility.FromJson<WeatherResponse>(request.downloadHandler.text);

        if (response == null || response.current == null)
        {
            Debug.LogError("Invalid weather response.");
            conditionText.text = "Weather unavailable";
            yield break;
        }

        UpdateWeatherUI(response.current);
    }

    private void UpdateWeatherUI(CurrentWeather weather)
    {
        temperatureText.text = $"{weather.temperature_2m:0.0} °C";
        humidityText.text = $"Humidity : {weather.relative_humidity_2m}%";
        conditionText.text = GetWeatherCondition(weather.weather_code);
    }

    private string GetWeatherCondition(int code)
    {
        return code switch
        {
            0 => "Clear Sky",
            1 => "Mainly Clear",
            2 => "Partly Cloudy",
            3 => "Overcast",
            45 or 48 => "Fog",
            51 or 53 or 55 => "Drizzle",
            56 or 57 => "Freezing Drizzle",
            61 or 63 or 65 => "Rain",
            66 or 67 => "Freezing Rain",
            71 or 73 or 75 => "Snow",
            77 => "Snow Grains",
            80 or 81 or 82 => "Rain Showers",
            85 or 86 => "Snow Showers",
            95 => "Thunderstorm",
            96 or 99 => "Thunderstorm with Hail",
            _ => "Unknown"
        };
    }
}

[Serializable]
public class WeatherResponse
{
    public CurrentWeather current;
}

[Serializable]
public class CurrentWeather
{
    public float temperature_2m;
    public int relative_humidity_2m;
    public int weather_code;
    public string time;
}

[Serializable]
public class GeocodeResponse
{
    public string city;
    public string locality;
    public string principalSubdivision;
}