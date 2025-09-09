using UnityEngine;

namespace DevKit.Scope.Mono
{
    public class ScopeMono : MonoBehaviour
    {
        private ScopeMonoModel _model;
        public ScopeMonoModel scopeMonoModel
        {
            get
            {
                if (_model != null)
                    return _model;
                if (TryGetComponent(out _model) == false)
                    _model = gameObject.AddComponent<ScopeMonoModel>();
                return _model;
            }
        } 

        public bool scopeInitialized => scopeMonoModel.isAlive;
        
    }
}