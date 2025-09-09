using DevKit.Scope.Container;
using DevKit.Time;
using UnityEngine;

namespace DevKit.Scope.Utilities
{
    public class ScopeRunner: MonoBehaviour
    {
        [SerializeField] private ScopeContainer _container;
        [SerializeField] private bool _runAtStart;
        [SerializeField] private float _delay;

        private void Start()
        {
            Dispatcher.Call(_delay, () =>
            {
                if (_runAtStart)
                    Run();
            });

        }
        
        public void Run()
        {
            _container.Scan();
            _container.Bind();
            _container.Run();
        }
    }
}