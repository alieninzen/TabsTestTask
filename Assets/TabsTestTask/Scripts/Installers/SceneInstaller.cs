using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class SceneInstaller : MonoInstaller
{
    [SerializeField] private NavigationMenu navigationMenu;

    [Header("Configs")]
    [SerializeField] private ClickerConfig clickerConfig;
    [SerializeField] private EffectsPoolManager effectsPoolManager; // “€нем ссылку из инспектора
    public override void InstallBindings()
    {
        Container.Bind<ICoroutineRunner>().To<CoroutineRunner>().FromNewComponentOnNewGameObject().AsSingle();
        Container.Bind<NavigationController>().AsSingle();
        Container.BindInstance(navigationMenu).AsSingle();

        //---clicker
        Container.BindInstance(clickerConfig).AsSingle();
        Container.BindInterfacesAndSelfTo<ClickerController>().AsSingle().NonLazy();

        Container.BindInstance(effectsPoolManager).AsSingle();
    }
}
