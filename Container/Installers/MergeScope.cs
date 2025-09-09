using System.Collections.Generic;
using UnityEngine;

namespace DevKit.Scope.Container.Installers
{
    public class MergeScope : MonoBehaviour, IScopeInstaller
    {
        [SerializeField] private ScopeContainer _sourceContainer;
        [SerializeField] private List<ScopeContainer> _containers;
        
        public void Install()
        {
            foreach (var container in _containers)
            {
                _sourceContainer.AddParentContainer(container);
                container.AddChild(_sourceContainer);
            }
        }
    }
}