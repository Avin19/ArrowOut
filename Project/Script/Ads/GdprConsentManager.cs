using UnityEngine;
using GoogleMobileAds.Ump.Api;
using System.Collections.Generic;

public static class GdprConsentManager
{
    /// <summary>
    /// True if ads can be requested after consent flow
    /// </summary>
    public static bool CanRequestAds { get; private set; }

    private static bool isRequestInProgress;
    private static readonly List<System.Action> pendingCallbacks = new List<System.Action>();
    public static bool IsRequestInProgress => isRequestInProgress;
    public static event System.Action ConsentFlowResolved;

    /// <summary>
    /// Request GDPR consent and invoke callback once resolved
    /// </summary>
    public static void RequestConsent(System.Action onComplete)
    {
        if (isRequestInProgress)
        {
            if (onComplete != null)
                pendingCallbacks.Add(onComplete);
            return;
        }

        isRequestInProgress = true;
        if (onComplete != null)
            pendingCallbacks.Add(onComplete);

        Debug.Log("GDPR: Requesting consent…");

        ConsentRequestParameters requestParameters = new ConsentRequestParameters
        {
#if UNITY_EDITOR
            // 🔧 DEBUG ONLY — force EEA in Editor
            ConsentDebugSettings = new ConsentDebugSettings
            {
                DebugGeography = DebugGeography.EEA,
                TestDeviceHashedIds = { "TEST-DEVICE-ID" } // optional
            }
#endif
        };

        ConsentInformation.Update(requestParameters, updateError =>
        {
            if (updateError != null)
            {
                Debug.LogError("GDPR: Consent update failed: " + updateError);
                CanRequestAds = true; // fail-open (recommended)
                Finish();
                return;
            }

            Debug.Log("GDPR: Consent status = " +
                      ConsentInformation.ConsentStatus);

            // Load & show form if required
            ConsentForm.LoadAndShowConsentFormIfRequired(formError =>
            {
                if (formError != null)
                {
                    Debug.LogError("GDPR: Consent form error: " + formError);
                }

                CanRequestAds = ConsentInformation.CanRequestAds();
                Debug.Log("GDPR: CanRequestAds = " + CanRequestAds);

                Finish();
            });
        });
    }

    /// <summary>
    /// Reset consent (FOR DEBUG / QA ONLY)
    /// </summary>
    public static void ResetConsent()
    {
#if UNITY_EDITOR
        ConsentInformation.Reset();
        Debug.Log("GDPR: Consent reset (Editor only)");
#endif
    }

    private static void Finish()
    {
        isRequestInProgress = false;
        for (int i = 0; i < pendingCallbacks.Count; i++)
        {
            pendingCallbacks[i]?.Invoke();
        }
        pendingCallbacks.Clear();
        ConsentFlowResolved?.Invoke();
    }
}

