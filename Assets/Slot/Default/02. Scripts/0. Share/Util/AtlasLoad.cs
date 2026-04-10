using TEMP.Data;
using UnityEngine;
using UnityEngine.U2D;

public class AtlasLoad : MonoBehaviour {

    private void Awake() {
        AtlasLoad[] instances = FindObjectsByType<AtlasLoad>(FindObjectsSortMode.None);

        if (instances != null && instances.Length > 1) {
            Destroy(gameObject);
            return;
        } else {
            DontDestroyOnLoad(gameObject);
        }

        SpriteAtlasManager.atlasRequested += AtlasRequested;
    }

    void AtlasRequested(string spriteAtlasName, System.Action<SpriteAtlas> action) {
        var request = Global_AssetBundleManager.LoadShareSceneAsset().LoadAsset<SpriteAtlas>(spriteAtlasName);

        if (request == null) {
            //Global_EventSystem.Event.CallEvent(eEventType.OneButtonT1, new PopupData("에셋번들에서 리소스를 찾지 못하였습니다."));
            //Debug.LogError("Share 에셋번들에서 리소스를 찾지 못하였습니다. " + spriteAtlasName);

            request = Global_AssetBundleManager.LoadSceneAsset().LoadAsset<SpriteAtlas>(spriteAtlasName);

            if (request == null) {
                //Global_EventSystem.Event.CallEvent(eEventType.OneButtonT1, new PopupData("에셋번들에서 리소스를 찾지 못하였습니다."));
                Debug.LogError("에셋번들에서 리소스를 찾지 못하였습니다. " + spriteAtlasName);
            } else
                action.Invoke(request);
        } else
            action.Invoke(request);

    }
}
