using DevKit.Scope.Api;
using UnityEngine;

namespace DevKit.Scope.Mono
{
    public class ScopeMonoModel : MonoBehaviour
    {
        private bool _isInitialized;
        public bool injected { get; set; } =  false;
        public bool isAwake { get; set; } =  false;
        public bool isEnable { get; set; } = false;
        public bool isStart { get; set; } = false;
        public bool isAlive { get; private set; } = false;

        private IBind[] _binds;
        private IAwake[] _awakes;
        private IOnEnable[] _onEnable;
        private IOnDisable[] _onDisable;
        private IStart[] _starts;
        private IUpdate[] _updates;
        

        public void Initialize()
        {
            _binds = GetComponents<IBind>();
            _awakes = GetComponents<IAwake>();
            _onEnable = GetComponents<IOnEnable>();
            _onDisable = GetComponents<IOnDisable>();
            _starts = GetComponents<IStart>();
            _updates = GetComponents<IUpdate>();
            Bind();
            
        }

        public void StartMono()
        {
            if(isAlive)
                return;
            isAlive = true;
            if (gameObject is { activeInHierarchy: true, activeSelf: true })
            {
                OnAwake();
                OnEnable();
                OnStart();
            }
        }

        private void Bind()
        {
            if(injected)
                return;
            injected = true;
            foreach (var bind in _binds)
                bind.Bind();
        }
        

        private void OnEnable()
        {
            if(isAlive == false)
                return;
            OnAwake();
            Enable();
        }
        
        private void OnDisable()
        {
            if(isAlive == false)
                return;
            Disable();
        }

        private void Start()
        {
            if(isAlive == false)
                return;
            OnStart();
        }

        private void Update()
        {
            if(isAlive == false)
                return;
            foreach (var callback in _updates)
                callback.OnUpdate();
        }

        private void OnAwake()
        {
            if(isAlive == false)
                return;
            if(isAwake)
                return;
            isAwake = true;
            foreach (var callback in _awakes)
                callback.OnAwake();
        }
        
        private void Enable()
        {
            if(isEnable)
                return;
            isEnable = true;
            foreach (var callback in _onEnable)
                callback.OnActivate();
        }
        
        private void Disable()
        {
            if (isEnable == false)
                return;
            isEnable = false;
            foreach (var callback in _onDisable)
                callback.OnDeactivate();
        }
        
        private void OnStart()
        {
            if(isStart)
                return;
            isStart = true;
            foreach (var callback in _starts)
                callback.OnStart();
        }
    }
}