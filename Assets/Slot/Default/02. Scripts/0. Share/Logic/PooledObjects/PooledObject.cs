using UnityEngine;

namespace EZObjectPools {
    [AddComponentMenu("EZ Object Pools/Pooled Object")]
    public class PooledObject : MonoBehaviour {
        /// <summary>
        /// The object pool this object originated from.
        /// </summary>
        [HideInInspector]
        public EZObjectPool ParentPool;

        private void Awake() {
            foreach (Transform t in transform) {
                foreach (Transform tint in t)
                    tint.gameObject.layer = gameObject.layer;
                t.gameObject.layer = gameObject.layer;
            }
        }
        /// <summary>
        /// [OBSOLETE] Simply calls gameObject.SetActive(false). No longer needed in your scripts.
        /// </summary>
        public virtual void Disable() {
            if (ParentPool)
                ParentPool.AddToAvailableObjects(gameObject);
            else
                Debug.LogWarning("PooledObject " + gameObject.name + " does not have a parent pool. If this occurred during a scene transition, ignore this. Otherwise reoprt to developer.");

        }

        //void OnDisable() {
        //    transform.position = Vector3.zero;

        //    if (ParentPool)
        //        ParentPool.AddToAvailableObjects(this.gameObject);
        //    else
        //        Debug.LogWarning("PooledObject " + gameObject.name + " does not have a parent pool. If this occurred during a scene transition, ignore this. Otherwise reoprt to developer.");
        //}
    }
}