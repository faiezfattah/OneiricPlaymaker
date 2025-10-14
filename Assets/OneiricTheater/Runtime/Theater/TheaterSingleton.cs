using System.Linq;
using UnityEngine;

namespace Oneiric.Theater {
    public partial class Theater : MonoBehaviour {
        internal static Theater _instance;
        internal static Theater Instance {
            get {
                if (_instance == null) {
                    _instance = FindAnyObjectByType<Theater>();
                    if (_instance == null) {
                        var obj = Resources.Load<GameObject>("OneiricTheater");
                        if (obj != null) {
                            _instance = Instantiate(obj).GetComponent<Theater>();
                        }
                        else {
                            GameObject go = new GameObject("[Auto] Oneiric Theater");
                            _instance = go.AddComponent<Theater>();

                        }
                    }
                }
                return _instance;
            }
        }

        internal void Awake() {
            if (_instance == null) {
                _instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else if (_instance != this) {
                Destroy(gameObject);
            }
            availableFixtures = GetComponentsInChildren<MonoBehaviour>(true).Where(x => x != this).ToList();
        }
    }
}