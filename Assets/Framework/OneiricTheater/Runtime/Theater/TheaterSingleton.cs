using UnityEngine;
using UnityEngine.SceneManagement;

namespace Oneiric.TheaterModule {
    public partial class TheaterSingleton : MonoBehaviour {
        [SerializeField] Interlude fallbackInterludeInstance;
        internal InterludeManager interludeManager;
        void OnEnable() {
            interludeManager = new InterludeManager(fallbackInterludeInstance, transform);
        }
        internal void Awake() {
            SetupSingleton();

            _currentRoot = new Stage(SceneManager.GetActiveScene().name);
        }

        #region Singleton
        internal static TheaterSingleton _instance;
        internal static TheaterSingleton Instance {
            get {
                if (_instance == null) {
                    _instance = FindAnyObjectByType<TheaterSingleton>();
                    if (_instance == null) {
                        var obj = Resources.Load<GameObject>("OneiricTheater");
                        if (obj != null) {
                            _instance = Instantiate(obj).GetComponent<TheaterSingleton>();
                        }
                        else {
                            GameObject go = new GameObject("[Auto] Oneiric Theater");
                            _instance = go.AddComponent<TheaterSingleton>();

                        }
                    }
                }
                return _instance;
            }
        }
        internal void SetupSingleton() {
            if (_instance == null) {
                _instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else if (_instance != this) {
                Destroy(gameObject);
                return;
            }
        }
        #endregion
    }
}